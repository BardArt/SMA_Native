using UnityEngine;

namespace Assets.NewFeatures.SlapRipple
{
    public static class SlapRippleWave
    {
        public static float Front(float age)
        {
            return Mathf.Max(0f, age) * Mathf.Max(0.05f, SlapRippleConfig.Speed);
        }

        public static float HeightNow(float height0, float age)
        {
            if (age < 0f || age > SlapRippleConfig.Life())
                return 0f;

            float decay = Mathf.Max(0.02f, SlapRippleConfig.DecayTime);
            return height0 * Mathf.Exp(-age / decay);
        }

        public static float CaptureGain(float distance, float reach, float facing)
        {
            if (reach <= 0f || distance >= reach)
                return 0f;

            float f = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((facing + 0.2f) * 2f));
            float edge = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(reach * 0.6f, reach, distance));
            float core = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((distance - 0.01f) / 0.03f));
            float gain = f * edge * core;
            return gain > 0.001f ? gain : 0f;
        }

        public static float CrestLift(float distance)
        {
            float wl = Mathf.Max(0.005f, SlapRippleConfig.Wavelength);
            float reach = Mathf.Clamp(SlapRippleConfig.Reach, 0.03f, 0.6f);
            float height = SlapRippleConfig.HeightFor(1f, true);
            float gain = CaptureGain(distance, reach, 1f);
            return Lift(distance, gain, distance + wl * 0.25f, height, wl, SlapRippleConfig.Train);
        }

        public static float Lift(float distance, float gain, float front, float height, float wavelength, float train)
        {
            float behind = front - distance;
            if (distance < 0f || height <= 0f || behind <= 0f)
                return 0f;

            float wl = Mathf.Max(0.005f, wavelength);
            float tr = Mathf.Max(0.005f, train);
            float lead = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0f, wl * 0.25f, behind));
            float tail = Mathf.Exp(-behind / tr);
            float spread = 1f / Mathf.Sqrt(1f + distance / 0.03f);
            return gain * height * lead * tail * spread * Mathf.Sin(6.2831853f / wl * behind);
        }
    }
}
