using UnityEngine;

namespace Assets.NewFeatures.SlapRipple
{
    public static class SlapRippleConfig
    {
        public const int Slots = 4;
        public const float MaxLife = 3f;

        public static bool Enabled = true;
        public static float Amplitude = 0.018f;
        public static float MinStrengthScale = 0.35f;
        public static float HardPartScale = 0.5f;
        public static float Speed = 0.4f;
        public static float Wavelength = 0.09f;
        public static float Train = 0.045f;
        public static float DecayTime = 0.7f;
        public static float Reach = 0.18f;
        public static float Shade = 1.2f;
        public static float Delay = 0f;
        public static float TouchWait = 0.15f;
        public static float CaptureWindow = 0.1f;

        public static float HeightFor(float strength01, bool softPart)
        {
            if (float.IsNaN(strength01))
                return 0f;

            float minScale = Mathf.Clamp01(MinStrengthScale);
            float t = Mathf.Clamp01(strength01);
            float scale = Mathf.Lerp(minScale, 1f, t);
            float amp = Mathf.Max(0f, Amplitude);
            float partScale = softPart ? 1f : Mathf.Clamp01(HardPartScale);
            return amp * scale * partScale;
        }

        public static float Life()
        {
            float speed = Mathf.Max(0.05f, Speed);
            float reach = Mathf.Max(0.01f, Reach);
            float decay = Mathf.Max(0.02f, DecayTime);
            return Mathf.Min(MaxLife, reach / speed + decay * 4f);
        }
    }
}
