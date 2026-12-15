using System;
using System.Globalization;
using System.IO;
using System.Text;
using JungleDegree.StudioKit.Rhythm;
using UnityEngine;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// One line per fight, written when it ends (never during it): to the log (<c>[Fight]</c>, read with logcat) and to
    /// <see cref="FileName"/> in the app's own storage (read with <c>adb shell run-as</c> on a development build). The line
    /// carries the result, the counts, the player's mean error and spread, the latency in use and every timed error (ms):
    /// the calibration's acceptance is read from it. Since L.4a it also carries every answer that met a strike or a fury
    /// beat, on time or not (<c>answers</c>: kind letter, reply letter and error in ms, e.g. <c>R:O:-112</c>; reply D
    /// defence, O early or late, W wrong answer, F fury blow, M fury miss, with an <c>s</c> after it for a swipe, whose
    /// error is taken with its lead) and the shift the fight's taps gave the latency (<c>recentreMs</c>). The file keeps the last <see cref="MaxLines"/> fights.
    /// </summary>
    public static class FightLog
    {
        public const string FileName = "lutas.csv";
        public const int MaxLines = 200;
        public const string Header = "utc,song,end,stars,defences,perfect,taken,counters,fury,meanMs,spreadMs,timed,output,latencyMs,calibrated,errorsMs,answers,recentreMs";

        /// <summary>The fight's line (CSV, invariant culture; the errors joined by ';').</summary>
        public static string Line(DateTime utc, string song, FightReferee referee, int stars, LatencyProfile profile, int recentreMs)
        {
            CultureInfo invariant = CultureInfo.InvariantCulture;
            FightScore score = referee.Score;
            var line = new StringBuilder(256 + referee.ErrorCount * 6 + referee.AnswerCount * 10);
            line.Append(utc.ToString("yyyy-MM-ddTHH:mm:ssZ", invariant)).Append(',')
                .Append(song).Append(',')
                .Append(score.End).Append(',')
                .Append(stars).Append(',')
                .Append(score.Defences).Append(',')
                .Append(score.PerfectDefences).Append(',')
                .Append(score.StrikesTaken).Append(',')
                .Append(score.Counters).Append(',')
                .Append(score.FuryBlows).Append(',')
                .Append((referee.MeanError * 1000d).ToString("0.0", invariant)).Append(',')
                .Append((referee.Spread * 1000d).ToString("0.0", invariant)).Append(',')
                .Append(referee.ErrorCount).Append(',')
                .Append(profile.Current).Append(',')
                .Append(profile.LatencyMs(profile.Current)).Append(',')
                .Append(profile.IsCalibrated(profile.Current) ? 1 : 0).Append(',');
            for (int i = 0; i < referee.ErrorCount; i++)
            {
                line.Append(i == 0 ? string.Empty : ";").Append((referee.ErrorAt(i) * 1000d).ToString("0", invariant));
            }

            line.Append(',');
            for (int i = 0; i < referee.AnswerCount; i++)
            {
                FightAnswer answer = referee.AnswerAt(i);
                line.Append(i == 0 ? string.Empty : ";").Append(FightKinds.Letter(answer.Kind)).Append(':')
                    .Append(ReplyLetter(answer.Reply)).Append(answer.Tap ? string.Empty : "s").Append(':')
                    .Append((answer.ErrorSeconds * 1000d).ToString("0", invariant));
            }

            line.Append(',').Append(recentreMs.ToString(invariant));
            return line.ToString();
        }

        private static char ReplyLetter(ReplyKind reply)
        {
            switch (reply)
            {
                case ReplyKind.Defence:
                    return 'D';
                case ReplyKind.Off:
                    return 'O';
                case ReplyKind.Wrong:
                    return 'W';
                case ReplyKind.Fury:
                    return 'F';
                case ReplyKind.Uncounted:
                    return 'N';
                case ReplyKind.Bitten:
                    return 'B';
                default:
                    return 'M';
            }
        }

        /// <summary>Logs the line and appends it to the file (the oldest lines dropped past <see cref="MaxLines"/>).</summary>
        public static void Write(string line)
        {
            Debug.Log("[Fight] " + line);
            try
            {
                string path = Path.Combine(Application.persistentDataPath, FileName);
                string[] old = File.Exists(path) ? File.ReadAllLines(path) : Array.Empty<string>();
                int keep = Math.Min(Math.Max(0, old.Length - 1), MaxLines - 1);
                var text = new StringBuilder(Header.Length + (keep + 1) * 300);
                text.Append(Header).Append('\n');
                for (int i = old.Length - keep; i < old.Length; i++)
                {
                    text.Append(old[i]).Append('\n');
                }

                text.Append(line).Append('\n');
                File.WriteAllText(path, text.ToString());
            }
            catch (IOException error)
            {
                Debug.LogWarning("[Fight] log not written: " + error.Message);
            }
            catch (UnauthorizedAccessException error)
            {
                Debug.LogWarning("[Fight] log not written: " + error.Message);
            }
        }
    }
}
