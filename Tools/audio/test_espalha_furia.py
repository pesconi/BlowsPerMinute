"""Tests of the fury layer spread over the fight (L.7g)."""
import unittest

import numpy as np

import trechos_ficha  # noqa: F401  (puts the studio kit's audio tools on the path)
import camada_furia
import synth

MILLI = 120000  # 120 BPM: a bar is 2 s


class SpreadTests(unittest.TestCase):
    def layer(self):
        out = np.zeros(synth.song_sample(4.0 * 12, MILLI))
        a = synth.song_sample(4.0 * 6, MILLI)
        out[a:a + 4000] = 0.5  # one click at the start of the pause (bars 6 to 8)
        return out

    def test_the_pause_is_repeated_over_every_bar_of_the_fight_and_nothing_before_it(self):
        out = camada_furia.spread(self.layer(), MILLI, (6, 2), 2)
        for bar in (2, 4, 6, 8, 10):
            at = synth.song_sample(4.0 * bar, MILLI)
            self.assertGreater(np.max(np.abs(out[at:at + 4000])), 0.4, bar)
        self.assertLess(np.max(np.abs(out[:synth.song_sample(4.0 * 2, MILLI)])), 1e-6)

    def test_nothing_sounds_from_the_last_bar_on(self):
        out = camada_furia.spread(self.layer(), MILLI, (6, 2), 2, last_bar=10)
        self.assertGreater(np.max(np.abs(out[synth.song_sample(4.0 * 8, MILLI):synth.song_sample(4.0 * 8, MILLI) + 4000])), 0.4)
        self.assertLess(np.max(np.abs(out[synth.song_sample(4.0 * 10, MILLI):])), 1e-6)

    def test_the_peak_option_keeps_the_layer_under_a_level(self):
        out = camada_furia.spread(self.layer(), MILLI, (6, 2), 2, peak=0.25)
        self.assertLessEqual(np.max(np.abs(out)), 0.25 + 1e-9)


if __name__ == "__main__":
    unittest.main()
