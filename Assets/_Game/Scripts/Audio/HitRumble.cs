using System;

namespace Game.Audio
{
    /// <summary>
    /// Builds the short bass rumble that sits under a confirmed hit.
    /// The existing hit sounds already carry a punchy 50 Hz thump, so this layer is
    /// a rougher, slower swell of filtered noise that rolls on after that thump.
    /// Most of its energy stays below the telegraph range.
    /// </summary>
    public static class HitRumble
    {
        public const int SampleRate = 24000;
        public const float Seconds = 0.55f;
        /// <summary>Peak of the generated samples, about -6 dBFS.</summary>
        public const float Peak = 0.5f;

        struct Biquad
        {
            double _b0, _b1, _b2, _a1, _a2, _z1, _z2;

            public static Biquad Make(double cutoff, double q, bool highPass)
            {
                double w = 2.0 * Math.PI * cutoff / SampleRate;
                double cos = Math.Cos(w);
                double alpha = Math.Sin(w) / (2.0 * q);
                double a0 = 1.0 + alpha;
                double b0 = highPass ? (1.0 + cos) / 2.0 : (1.0 - cos) / 2.0;
                double b1 = highPass ? -(1.0 + cos) : 1.0 - cos;
                return new Biquad
                {
                    _b0 = b0 / a0,
                    _b1 = b1 / a0,
                    _b2 = b0 / a0,
                    _a1 = -2.0 * cos / a0,
                    _a2 = (1.0 - alpha) / a0
                };
            }

            public double Run(double x)
            {
                double y = _b0 * x + _z1;
                _z1 = _b1 * x - _a1 * y + _z2;
                _z2 = _b2 * x - _a2 * y;
                return y;
            }
        }

        /// <summary>Playback volume. Stays well under the main hit sound.</summary>
        public static float LevelFor(in Game.Combat.HitFeedbackCue cue)
        {
            if (cue.VictimIsPlayer)
                return cue.Heavy ? 0.65f : 0.5f;
            if (cue.Remote)
                return 0.25f;
            return cue.Heavy ? 0.6f : 0.4f;
        }

        public static float[] Generate(int seed)
        {
            var random = new Random(seed);
            int count = (int)(SampleRate * Seconds);
            var raw = new double[count];

            var lowA = Biquad.Make(140, 0.9, false);
            var lowB = Biquad.Make(150, 0.7, false);
            var high = Biquad.Make(38, 0.7, true);
            var flutterFilter = Biquad.Make(28, 0.7, false);
            var outLow = Biquad.Make(360, 0.7, false);
            var outHigh = Biquad.Make(34, 0.7, true);

            // Let the filters settle before the audible part starts.
            for (int i = 0; i < SampleRate / 5; i++)
            {
                high.Run(lowB.Run(lowA.Run(Noise(random))));
                flutterFilter.Run(Noise(random));
            }

            double phase = random.NextDouble() * Math.PI;
            double wobble = random.NextDouble() * Math.PI * 2.0;
            double endHz = 46.0 + random.NextDouble() * 6.0;

            for (int i = 0; i < count; i++)
            {
                double t = i / (double)SampleRate;
                double noise = high.Run(lowB.Run(lowA.Run(Noise(random)))) * 7.0;
                double flutter = Math.Max(0.25, Math.Min(1.6, 1.0 + flutterFilter.Run(Noise(random)) * 14.0));

                double hz = endHz + 24.0 * Math.Exp(-t / 0.08);
                phase += 2.0 * Math.PI * hz / SampleRate;
                double body = Math.Sin(phase) + 0.5 * Math.Sin(2.0 * phase) + 0.35 * Math.Sin(3.0 * phase) + 0.12 * Math.Sin(4.0 * phase);
                double roll = 0.8 + 0.2 * Math.Sin(wobble + 2.0 * Math.PI * 17.0 * t);

                double attack = Math.Min(1.0, t / 0.025);
                attack = attack * attack * (3.0 - 2.0 * attack);
                double decay = Math.Exp(-Math.Max(0.0, t - 0.08) / 0.17);
                double envelope = attack * decay;

                double mixed = Math.Tanh(1.6 * (0.75 * noise * flutter + 0.55 * body * roll));
                raw[i] = outHigh.Run(outLow.Run(mixed * envelope));
            }

            int fade = SampleRate / 10;
            double peak = 1e-9;
            for (int i = 0; i < count; i++)
            {
                int left = count - 1 - i;
                if (left < fade)
                    raw[i] *= 0.5 - 0.5 * Math.Cos(Math.PI * left / fade);
                peak = Math.Max(peak, Math.Abs(raw[i]));
            }

            var samples = new float[count];
            for (int i = 0; i < count; i++)
                samples[i] = (float)(raw[i] / peak * Peak);
            return samples;
        }

        static double Noise(Random random)
        {
            return random.NextDouble() * 2.0 - 1.0;
        }
    }
}
