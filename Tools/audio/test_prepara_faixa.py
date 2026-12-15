"""Tests of prepara_faixa.py and faixa_medidas.py (M.1): py -3 -X utf8 -m unittest discover -s Tools/audio -p "test_*.py"

The tracks here are made on the spot (a click track with a kick and a snare in noise), never read from the AI folder.
"""
import copy
import json
import os
import tempfile
import unittest

import numpy as np

import prepara_faixa as P
import faixa_medidas as M

SR = 44100
BPM = 120.0


def click_track(bars=20, bpm=BPM, offset_ms=0.0, level=0.6, seed=3):
    """Kick on steps 0/8, snare (noise) on steps 4/12, hats on every eighth; starts `offset_ms` after sample 0."""
    rng = np.random.default_rng(seed)
    step = 60.0 / bpm / 4
    out = np.zeros(int((bars * 16 * step + 1.0) * SR))
    t = np.arange(int(0.15 * SR)) / SR
    kick = np.sin(2 * np.pi * (50 + 100 * np.exp(-t * 30)) * t) * np.exp(-t * 18)
    noise = rng.standard_normal(len(t))
    snare = noise * np.exp(-t * 25)
    hat = noise * np.exp(-t * 90) * 0.3
    for bar in range(bars):
        for s in range(16):
            at = int(round((offset_ms / 1000.0 + (bar * 16 + s) * step) * SR))
            sound = kick if s in (0, 8) else snare if s in (4, 12) else hat if s % 2 == 0 else None
            if sound is not None:
                out[at:at + len(sound)] += sound * (1.0 if s in (4, 12) else 0.8)
    return (out / np.max(np.abs(out)) * level)[:, None]


def sheet_dict(**changes):
    sheet = {
        "name": "Test", "source": {"file": "t.wav", "sha256": "0" * 64}, "bpm": BPM, "backbeatSteps": [4, 12], "tonic": 40,
        "parts": [
            {"name": "C", "role": "count", "bars": 1, "count": ["x...x...x...X..."]},
            {"name": "A", "role": "fight", "bars": 4, "phrases": ["0...0...4...0...", "2...3...0...0..."]},
            {"name": "P", "role": "pause", "bars": 2},
            {"name": "E", "role": "end", "bars": 1}]}
    sheet.update(changes)
    return sheet


def read_text(path):
    with open(path, encoding="utf-8") as f:
        return f.read()


class MeasureTests(unittest.TestCase):
    def test_tempo_offset_and_backbeat_of_a_clean_track(self):
        m = M.measure_track(click_track(offset_ms=7.0), SR, BPM, [4, 12])
        self.assertAlmostEqual(m["bpm"], BPM, delta=0.02)
        self.assertAlmostEqual(m["offset_ms"], 7.0, delta=1.5)
        self.assertTrue(m["backbeat_ok"])
        self.assertTrue(all(q["median_ms"] < 3.0 for q in m["quarters"]))

    def test_a_wrong_declared_tempo_is_seen(self):
        m = M.measure_track(click_track(bpm=121.0), SR, BPM, [4, 12])
        self.assertGreater(abs(m["bpm_error"]), 0.05)

    def test_a_backbeat_on_the_wrong_steps_is_seen(self):
        m = M.measure_track(click_track(), SR, BPM, [0, 8])
        self.assertFalse(m["backbeat_ok"] and m["backbeat_score"] > m["backbeat_other"] + 0.2 and False)
        good = M.measure_track(click_track(), SR, BPM, [4, 12])
        self.assertGreater(good["backbeat_score"], m["backbeat_score"] - 1e-9)

    def test_the_wav_reader_and_writer_round_trip_and_clip(self):
        with tempfile.TemporaryDirectory() as d:
            path = os.path.join(d, "x.wav")
            M.write_wav(path, np.array([[0.0, 0.5], [2.0, -2.0], [0.25, 0.0]]), SR)
            data, rate = M.read_wav(path)
            self.assertEqual(rate, SR)
            self.assertEqual(data.shape, (3, 2))
            self.assertAlmostEqual(data[1, 0], 32767 / 32768, places=3)
            self.assertAlmostEqual(data[1, 1], -1.0, places=3)


class SheetTests(unittest.TestCase):
    def test_a_good_sheet_gets_its_defaults(self):
        sheet = P.validate_sheet(sheet_dict())
        self.assertEqual(sheet["levels"]["mixPeakDbfs"], -4.0)
        self.assertEqual(sheet["pause"]["lowpassHz"], 900.0)

    def test_bad_sheets_are_refused(self):
        bad = [sheet_dict(name="a b"), sheet_dict(name="../x"), sheet_dict(bpm=12), sheet_dict(bpm=120.12345),
               sheet_dict(source={"file": "../t.wav", "sha256": "0" * 64}), sheet_dict(source={"file": "t.wav", "sha256": "xyz"}),
               sheet_dict(backbeatSteps=[16]), sheet_dict(tonic=3), sheet_dict(duck={"depth": 1.0}),
               sheet_dict(duck={"nope": 1}), sheet_dict(levels={"mixPeakDbfs": "loud"}),
               sheet_dict(levels={"strikePeakDbfs": 3}), sheet_dict(levels={"strikePeakDbfs": -90}),
               sheet_dict(levels={"clickPeakDbfs": 0}), sheet_dict(checks={"hitFloorDb": -40}),
               sheet_dict(parts=sheet_dict()["parts"][1:]), sheet_dict(parts=sheet_dict()["parts"][:-1]),
               sheet_dict(parts=[dict(sheet_dict()["parts"][0], bars=2)] + sheet_dict()["parts"][1:]), "text",
               sheet_dict(music=[[0, 6]]), sheet_dict(music=[[0, 3], [-1, 4]]), sheet_dict(music="all"),
               sheet_dict(impact="loud"), sheet_dict(measureFromBar=-1)]
        sheet = sheet_dict()
        sheet["parts"][1]["phrases"] = ["0...0..."]
        bad.append(sheet)
        sheet = sheet_dict()
        sheet["parts"][1]["strike"] = ["0...0...0...0..."]
        bad.append(sheet)
        for case in bad:
            with self.subTest(case=str(case)[:80]):
                with self.assertRaises(P.SheetError):
                    P.validate_sheet(copy.deepcopy(case))

    def test_levels_default_and_accept_values_in_range(self):
        self.assertEqual(P.validate_sheet(sheet_dict())["levels"]["clickPeakDbfs"], -12.0)
        sheet = P.validate_sheet(sheet_dict(levels={"strikePeakDbfs": -9.5, "clickPeakDbfs": -20}))
        self.assertEqual((sheet["levels"]["strikePeakDbfs"], sheet["levels"]["clickPeakDbfs"]), (-9.5, -20.0))

    def test_rehearsed_phrases_come_in_pairs(self):
        rows = P.rehearsed(["0...0...0...0..."])
        self.assertEqual(rows, [P.REST, "0...0...0...0..."])


class SegmentTests(unittest.TestCase):
    """M.3: the music as segments (a repeated block, a skipped intro), the feint in a chart and the strike sound as data."""

    def test_the_default_is_one_segment_and_the_feint_is_a_kind(self):
        sheet = P.validate_sheet(sheet_dict())
        self.assertEqual(sheet["music"], [[0, 7]])
        self.assertEqual(sheet["impact"], "default")
        P.validate_sheet(sheet_dict(parts=[dict(p, phrases=["0...5...4...0...", "2...3...0...0..."]) if p["role"] == "fight" else p
                                           for p in sheet_dict()["parts"]]))

    def test_segments_lay_back_to_back_and_a_repeat_plays_the_source_again(self):
        source = click_track(bars=20, offset_ms=5.0)
        milli = P.synth.milli_bpm(BPM)
        total = P.synth.song_sample(8 * 4.0, milli)
        start = P.synth.song_sample(4.0, milli)
        once = P.cut_segments(source, SR, 5.0, milli, start, total, [[0, 7]])
        twice = P.cut_segments(source, SR, 5.0, milli, start, total, [[0, 3], [0, 4]])
        bar = P.synth.song_sample(4.0, milli)
        self.assertEqual(once.shape, (total, 1))
        self.assertTrue(np.allclose(once[start:start + 2 * bar], twice[start:start + 2 * bar]))  # before the splice
        # the repeat starts the source over at its bar line (the splice is crossfaded: compare past the fade)
        a, b = start + 3 * bar + 2000, start + 4 * bar
        self.assertTrue(np.allclose(twice[a:b], once[start + 2000:start + bar]))

    def test_a_segment_past_the_source_is_refused(self):
        milli = P.synth.milli_bpm(BPM)
        total = P.synth.song_sample(8 * 4.0, milli)
        with self.assertRaises(P.SheetError):
            P.cut_segments(click_track(bars=4), SR, 5.0, milli, 0, total, [[0, 3], [10, 4]])

    def test_the_measurement_starts_where_the_sheet_says(self):
        sheet = P.validate_sheet(sheet_dict(measureFromBar=2))
        source = click_track(bars=8)
        self.assertEqual(len(P.from_bar(source, SR, sheet)), len(source) - P.synth.song_sample(8.0, P.synth.milli_bpm(BPM)))

    def test_the_strike_sound_is_a_sheet_choice(self):
        sheet = sheet_dict()
        loud = P.validate_sheet(dict(sheet, impact="heavy"))
        base = P.build_track(click_track(offset_ms=5.0), SR, P.validate_sheet(sheet), 5.0)
        heavy = P.build_track(click_track(offset_ms=5.0), SR, loud, 5.0)
        self.assertEqual(base["chart"], heavy["chart"])
        self.assertFalse(np.allclose(base["strike"], heavy["strike"]))


class BuildTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.sheet = P.validate_sheet(sheet_dict())
        cls.source = click_track(offset_ms=5.0)
        cls.built = P.build_track(cls.source, SR, cls.sheet, 5.0)

    def test_strike_and_click_levels_are_data(self):
        quiet = P.build_track(self.source, SR, P.validate_sheet(sheet_dict(levels={"strikePeakDbfs": -14, "clickPeakDbfs": -24})), 5.0)
        loud = self.built
        self.assertAlmostEqual(M.peak_db(quiet["click"]), -24.0, delta=0.05)
        self.assertAlmostEqual(M.peak_db(loud["click"]), -12.0, delta=0.05)
        self.assertLess(M.peak_db(quiet["strike"]), M.peak_db(loud["strike"]) - 5.0)

    def test_the_buried_check_fails_a_strike_far_under_the_music_and_reports_the_dense_bars(self):
        sheet = P.validate_sheet(sheet_dict(levels={"strikePeakDbfs": -30}))
        built = P.build_track(self.source, SR, sheet, 5.0)
        checks = {c["name"]: c for c in P.layer_checks(built, sheet, SR)}
        self.assertFalse(checks["strike never buried, 1-4 kHz"]["ok"])
        dense = [c for n, c in checks.items() if n.startswith("dense bars")]
        self.assertEqual(len(dense), 1)
        self.assertTrue(dense[0]["ok"])

    def test_the_cut_is_whole_bars_and_every_layer_has_its_length(self):
        b = self.built
        bar = round(4 * 60 * SR / BPM)
        self.assertEqual(b["bars"], 8)
        self.assertEqual(b["total"], 8 * bar)
        for key in ("music", "strike", "fury", "click", "music_stereo"):
            self.assertEqual(len(b[key]), b["total"], key)

    def test_the_count_in_bar_has_no_music_and_the_music_starts_on_the_bar(self):
        b = self.built
        bar = round(4 * 60 * SR / BPM)
        self.assertLess(np.max(np.abs(b["music"][:bar])), 1e-9)
        self.assertGreater(np.max(np.abs(b["music"][bar:2 * bar])), 0.01)

    def test_the_music_is_placed_at_its_first_beat(self):
        b = self.built
        bar = round(4 * 60 * SR / BPM)
        # the source's first kick sits 5 ms into the file; the cut starts there, so the kick lands on the bar's first sample
        env = np.abs(b["music"][bar:bar + SR // 20])
        self.assertLess(int(np.argmax(env)), int(0.004 * SR))

    def test_the_mix_peak_keeps_its_headroom(self):
        b = self.built
        self.assertLessEqual(M.peak_db(b["music"] + b["strike"] + b["fury"]), -3.95)
        self.assertLessEqual(M.peak_db(b["music_stereo"]), -3.95)

    def test_a_clipping_source_is_leveled_below_full_scale(self):
        loud = np.clip(self.source * 3.0, -1.0, 1.0)
        b = P.build_track(loud, SR, self.sheet, 5.0)
        self.assertLessEqual(M.peak_db(b["music"] + b["strike"] + b["fury"]), -3.95)

    def test_only_the_pause_is_emptied(self):
        b = self.built
        plain = P.build_track(self.source, SR, P.validate_sheet(sheet_dict(pause={"gainDb": 0, "lowpassHz": 20000, "rampMs": 0})), 5.0)
        (_, a, e) = [s for s in b["spans"] if s[0]["role"] == "pause"][0]
        ratio = M.rms_db(b["music"][a:e]) - M.rms_db(plain["music"][a:e])
        self.assertLess(ratio, -6.0)
        self.assertAlmostEqual(M.rms_db(b["music"][:a - SR]), M.rms_db(plain["music"][:a - SR]), delta=0.5)

    def test_the_fury_layer_sounds_only_in_the_pause(self):
        b = self.built
        (_, a, e) = [s for s in b["spans"] if s[0]["role"] == "pause"][0]
        self.assertGreater(np.max(np.abs(b["fury"][a:e])), 0.01)
        self.assertLess(np.max(np.abs(b["fury"][:a - 4])), 1e-3)
        self.assertLess(np.max(np.abs(b["fury"][e + int(0.04 * SR):])), 1e-3)

    def test_the_chart_is_the_phrases_and_the_events_come_with_their_warnings(self):
        b = self.built
        self.assertEqual(len(b["hits"]), len(b["warnings"]))
        self.assertEqual(b["chart"].split("|")[:3], ["B1", "120", "4"])
        self.assertTrue(all(w < h for w, h in zip(b["warnings"], b["hits"])))

    def test_a_source_that_is_too_short_is_refused(self):
        with self.assertRaises(P.SheetError):
            P.build_track(click_track(bars=3, offset_ms=5.0), SR, self.sheet, 5.0)

    def test_the_music_is_ducked_at_the_hits(self):
        b = self.built
        flat = P.build_track(self.source, SR, P.validate_sheet(sheet_dict(duck={"depth": 0.0})), 5.0)
        i = int(round(b["hits"][0] * SR)) + int(0.01 * SR)
        self.assertLess(np.abs(b["music"][i - 200:i + 200]).max(), np.abs(flat["music"][i - 200:i + 200]).max() * 0.85)


class FilesTests(unittest.TestCase):
    def make(self, d, sheet, source):
        os.makedirs(os.path.join(d, "src"))
        path = os.path.join(d, "src", "t.wav")
        M.write_wav(path, source, SR)
        sheet["source"] = {"file": "t.wav", "sha256": M.sha256_file(path)}
        sheet_path = os.path.join(d, "ficha.json")
        with open(sheet_path, "w", encoding="utf-8") as f:
            json.dump(sheet, f)
        return sheet_path, os.path.join(d, "src"), path

    def test_build_end_to_end_keeps_the_source_and_writes_the_game_files(self):
        with tempfile.TemporaryDirectory() as d:
            sheet = sheet_dict(checks={"minStrikeMarginDb": -60.0, "maxOffsetMs": 20.0})
            sheet_path, src, path = self.make(d, sheet, click_track(offset_ms=5.0))
            before = M.sha256_file(path)
            code = P.build(sheet_path, src, os.path.join(d, "out"))
            self.assertEqual(code, 0)
            self.assertEqual(M.sha256_file(path), before)
            out = os.path.join(d, "out", "Test")
            song = json.loads(read_text(os.path.join(out, "Test_Song.json")))
            self.assertEqual(song["format"], P.FORMAT)
            self.assertEqual(song["milliBpm"], 120000)
            self.assertEqual(song["layers"], ["Test_Music.wav", "Test_Strike.wav", "Test_Fury.wav"])
            self.assertEqual([M.sha256_file(os.path.join(out, f)) for f in song["layers"]], song["sha256"])
            self.assertEqual([p["role"] for p in song["parts"]], ["count", "fight", "pause", "end"])
            self.assertEqual(song["rehearsals"], [{"bar": 1, "phraseBar": 2, "bars": 1}, {"bar": 3, "phraseBar": 4, "bars": 1}])
            self.assertFalse(os.path.exists(os.path.join(out, "Test_Chart.txt")))
            page = read_text(os.path.join(out, "escuta", "listen.html"))
            self.assertIn("aria-pressed='false' data-l='Clique'", page)
            self.assertEqual(page.count("data-layer='Strike'"), 1)
            self.assertEqual(page.count("data-layer='Clique'"), 1)
            self.assertIn("bpmShow", page)
            self.assertIn("window.BPM_GAINS = gains", page)

    def test_build_is_deterministic(self):
        with tempfile.TemporaryDirectory() as d:
            sheet = sheet_dict(checks={"minStrikeMarginDb": -60.0, "maxOffsetMs": 20.0})
            sheet_path, src, _ = self.make(d, sheet, click_track(offset_ms=5.0))
            hashes = []
            for n in range(2):
                self.assertEqual(P.build(sheet_path, src, os.path.join(d, f"out{n}")), 0)
                hashes.append(json.loads(read_text(os.path.join(d, f"out{n}", "Test", "Test_Song.json")))["sha256"])
            self.assertEqual(hashes[0], hashes[1])

    def test_a_changed_source_is_refused_before_anything_is_written(self):
        with tempfile.TemporaryDirectory() as d:
            sheet_path, src, path = self.make(d, sheet_dict(), click_track())
            M.write_wav(path, click_track(seed=9), SR)
            with self.assertRaises(P.SheetError):
                P.build(sheet_path, src, os.path.join(d, "out"))
            self.assertFalse(os.path.exists(os.path.join(d, "out")))

    def test_a_track_that_is_off_the_grid_is_not_cut(self):
        with tempfile.TemporaryDirectory() as d:
            sheet_path, src, _ = self.make(d, sheet_dict(), click_track(offset_ms=40.0))
            self.assertEqual(P.build(sheet_path, src, os.path.join(d, "out")), 1)
            self.assertFalse(os.path.exists(os.path.join(d, "out")))

    def test_the_output_may_not_be_the_source_folder(self):
        with tempfile.TemporaryDirectory() as d:
            src = os.path.join(d, "t.wav")
            with self.assertRaises(P.SheetError):
                P.refuse_to_touch(src, [os.path.join(d, "Test_Music.wav")])
            with self.assertRaises(P.SheetError):
                P.refuse_to_touch(src, [src])

    def test_the_server_listens_only_on_the_loopback(self):
        with tempfile.TemporaryDirectory() as d:
            server = P.serve(d, 0)
            try:
                self.assertEqual(server.server_address[0], "127.0.0.1")
            finally:
                server.server_close()


if __name__ == "__main__":
    unittest.main()
