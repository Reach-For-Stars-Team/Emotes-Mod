using System;

namespace EmotesMod.Utilities
{
    public static class MathUtilities
    {
        public static double EaseInOutBack(float x) {
            const float c1 = 1.70158f;
            const float c2 = c1 * 1.525f;

            return x < 0.5
                ? (Math.Pow(2 * x, 2) * ((c2 + 1) * 2 * x - c2)) / 2
                : (Math.Pow(2 * x - 2, 2) * ((c2 + 1) * (x * 2 - 2) + c2) + 2) / 2;

        }

        public static float EaseOutCubic(float x)
        {
            float inv = 1f - x;
            return 1f - inv * inv * inv;
        }
    }
}