using System;
using UnityEngine;


// See visualizations of these functions on https://easings.net/
namespace GameTools.Easing
{
    public static class IntegratedEasing
    {
        public static float Lerp(EasingMode mode, float p, float stepSize = 0.01f)
        {
    
            p = Mathf.Clamp(p, 0f, 1f);
            switch (mode)
            {
                case EasingMode.Linear: return Linear(p);
                case EasingMode.QuadraticEaseOut: return QuadraticEaseOut(p);
                case EasingMode.QuadraticEaseIn: return QuadraticEaseIn(p);
                case EasingMode.QuadraticEaseInOut: return QuadraticEaseInOut(p);
                case EasingMode.CubicEaseIn: return CubicEaseIn(p);
                case EasingMode.CubicEaseOut: return CubicEaseOut(p);
                case EasingMode.CubicEaseInOut: return CubicEaseInOut(p);
                case EasingMode.QuarticEaseIn: return QuarticEaseIn(p);
                case EasingMode.QuarticEaseOut: return QuarticEaseOut(p);
                case EasingMode.QuarticEaseInOut: return QuarticEaseInOut(p);
                case EasingMode.QuinticEaseIn: return QuinticEaseIn(p);
                case EasingMode.QuinticEaseOut: return QuinticEaseOut(p);
                case EasingMode.QuinticEaseInOut: return QuinticEaseInOut(p);
               case EasingMode.SineEaseIn: return SineEaseIn(p);
                case EasingMode.SineEaseOut: return SineEaseOut(p);
                case EasingMode.SineEaseInOut: return SineEaseInOut(p);
                case EasingMode.CircularEaseIn: return CircularEaseIn(p);
                case EasingMode.CircularEaseOut: return CircularEaseOut(p);
                case EasingMode.CircularEaseInOut: return CircularEaseInOut(p);
                case EasingMode.ExponentialEaseIn: return ExponentialEaseIn(p);
                case EasingMode.ExponentialEaseOut: return ExponentialEaseOut(p);
                case EasingMode.ExponentialEaseInOut: return ExponentialEaseInOut(p);
               case EasingMode.ElasticEaseIn: return ElasticEaseIn(p);
                case EasingMode.ElasticEaseOut: return ElasticEaseOut(p);
                 case EasingMode.ElasticEaseInOut: return ElasticEaseInOut(p);
                 case EasingMode.BackEaseIn: return BackEaseIn(p);
                case EasingMode.BackEaseOut: return BackEaseOut(p);
                case EasingMode.BackEaseInOut: return BackEaseInOut(p);
                case EasingMode.BounceEaseIn: return BounceEaseIn(p);
                case EasingMode.BounceEaseOut: return BounceEaseOut(p);
                case EasingMode.BounceEaseInOut: return BounceEaseInOut(p);
                case EasingMode.Constant: return Constant(p);
            }
            return TrapezoidalLerp(mode, p, stepSize);
        }
        
        // 用梯形计算积分
        public static float TrapezoidalLerp(EasingMode mode, float p, float stepSize = 0.01f)
        {
            p = Mathf.Clamp(p, 0f, 1f);
            stepSize = Mathf.Max(0.0001f, stepSize);

            if (p <= 0f)
                return 0f;

            float area = 0f;
            float t0 = 0f;
            float v0 = Easing.Lerp(mode, t0);

            int fullSteps = Mathf.FloorToInt(p / stepSize);

            for (int i = 1; i <= fullSteps; i++)
            {
                float t1 = i * stepSize;
                float v1 = Easing.Lerp(mode, t1);
                area += (v0 + v1) * 0.5f * stepSize;
                t0 = t1;
                v0 = v1;
            }
            if (t0 < p)
            {
                float t1 = p;
                float v1 = Easing.Lerp(mode, t1);
                area += (v0 + v1) * 0.5f * (t1 - t0);
            }
            return area;
        }
        
        /// <summary>  Constant Pi. </summary>
        private const float PI = Mathf.PI;

        /// <summary> Constant Pi / 2. </summary>
        private const float HALFPI = Mathf.PI / 2.0f;
        
         
        public static float Constant(float p)
        {
            return p;
        }

        /// <summary> Integral of Linear: ∫ x dx = x^2 / 2. </summary>
        public static float Linear(float p)
        {
           return 0.5f * p * p;
        }

        /// <summary> Integral of QuadraticEaseIn: ∫ x^2 dx = x^3 / 3. </summary>
        public static float QuadraticEaseIn(float p)
        {
            return p * p * p / 3f;
        }
        
        /// <summary> Integral of QuadraticEaseOut: ∫ -x^2 + 2x dx = - x^3 / 3+ x^2. </summary>
        public static float QuadraticEaseOut(float p)
        {
            return p * p * (1f - p / 3f);
        }
        
        /// <summary> Integral of QuadraticEaseInOut</summary>
        public static float QuadraticEaseInOut(float p)
        { 
            if (p < 0.5f)
            {
                return QuadraticEaseIn(2f * p) / 4f;
            }
            else
            {
                float t = 2f * p - 1f;
                return (1/3f + QuadraticEaseOut(t) + t) / 4f;
            }
        }

        /// <summary> Integral of CubicEaseIn: ∫ x^3 dx = x^4/4.  </summary>
        public static float CubicEaseIn(float p)
        {
            return  p * p * p * p / 4f;
        }

        /// <summary> Integral of CubicEaseOut: ∫ 1 + (x - 1)^3  = p + (p - 1)^4/4 -1/4 = x^4/4 -x^3 + 3x^2/2 </summary>
        public static float CubicEaseOut(float p)
        {
            float f = p - 1f;
            return p + (f * f * f * f - 1) / 4f;
        }

        /// <summary> Integral of CubicEaseInOut </summary>
        public static float CubicEaseInOut(float p)
        {
            if (p < 0.5f)
            {
                return CubicEaseIn(2f * p) / 4f;
            }
            else
            {
                float t = 2f * p - 1f;
                return (1/4f + CubicEaseOut(t) + t) / 4f;
            }
        }

        /// <summary> Integral of QuarticEaseIn: ∫ x^4 = x^5/5 </summary>
        public static float QuarticEaseIn(float p)
        {
            return p * p * p * p * p / 5f;
        }

        /// <summary> Integral of QuarticEaseOut ∫ 1 - (x - 1)^4 = p - (p-1)^5/5 -1/5 </summary>
        public static float QuarticEaseOut(float p)
        {
            float f = p - 1f;
            return p - (f * f * f * f * f + 1) / 5f;
        }

        /// <summary>Integral of QuarticEaseInOut </summary>
        public static float QuarticEaseInOut(float p)
        {
            if (p < 0.5f)
            {
                return QuarticEaseIn(2f * p) / 4f;
            }
            else
            {
                float t = 2f * p - 1f;
                return (1/5f + QuarticEaseOut(t) + t) / 4f;
            }
        }

        /// <summary>
        /// Integral of QuinticEaseIn: ∫ x^5 dx = x^6/6.
        /// </summary>
        public static float QuinticEaseIn(float p)
        {
            return p * p * p * p * p * p / 6f;
        }

        /// <summary>
        /// Integral of QuinticEaseOut: ∫ (x - 1)^5 + 1 = x + (x-1)^6/6  - 1/6
        /// </summary>
        public static float QuinticEaseOut(float p)
        {
            float f = p - 1f;
            return p + (f * f * f * f * f *f - 1) / 6f ;
        }

        /// <summary> Integral of QuinticEaseInOut </summary>
        public static float QuinticEaseInOut(float p)
        {
            if (p < 0.5f)
            {
                return QuinticEaseIn(2f * p) / 4f;
            }
            else
            {
                float t = 2f * p - 1f;
                return (1/6f + QuinticEaseOut(t) + t) / 4f;
            }
        }

        /// <summary>
        /// Integral of SineEaseIn
        /// </summary>
        public static float SineEaseIn(float p)
        {
           return p -  Mathf.Sin(HALFPI * p) / HALFPI;
        }

        /// <summary>
        ///Integral of SineEaseOut
        /// </summary>
        public static float SineEaseOut(float p)
        {
            return  (1 - Mathf.Cos(p * HALFPI)) / HALFPI;
        }

        /// <summary>
        /// Modeled after half sine wave
        /// </summary>
        public static float SineEaseInOut(float p)
        {
            return 0.5f * p - Mathf.Sin(PI * p) / (2f * PI);
        }

        /// <summary>
        /// Integral of CircularEaseIn
        /// </summary>
        public static float CircularEaseIn(float p)
        {
            return p - 0.5f * p * Mathf.Sqrt(1 - p * p) - 0.5f * Mathf.Asin(p);;
        }

        /// <summary>
        /// Integral of CircularEaseOut
        /// </summary>
        public static float CircularEaseOut(float p)
        {
            return 0.5f * ((p - 1f) * Mathf.Sqrt((2f - p) * p) + Mathf.Asin(p - 1f)) + Mathf.PI * 0.25f;
        }

        /// <summary>	
        /// Integral of CircularEaseInOut
        /// </summary>
        public static float CircularEaseInOut(float p)
        {
            if (p < 0.5f)
            {
                return CircularEaseIn(2f * p) / 4f;
            }
            else
            {
                float t = 2f * p - 1f;
                return (1 - PI/4 + CircularEaseOut(t) + t) / 4f;
            }
        }

        /// <summary>
        /// Integral of ExponentialEaseIn
        /// </summary>
        public static float ExponentialEaseIn(float p)
        {
            float a = Mathf.Pow(2f, -10f);
            float ln2 = Mathf.Log(2f);
            float y = Mathf.Pow(2f, 10f * (p - 1f));
            return ((y - a) / (10f * ln2) - a * p) / (1f - a);
        }

        /// <summary>
        /// Integral of ExponentialEaseOut
        /// </summary>
        public static float ExponentialEaseOut(float p)
        {
            float a =  Mathf.Pow(2f, -10f);
            float b = 10f * Mathf.Log(2f);
            float y = p + Mathf.Pow(2f, -10f * p) / b;
            return (y - 1 / b)/ (1-a);
        }

        /// <summary>
        /// Integral of ExponentialEaseInOut
        /// </summary>
        public static float ExponentialEaseInOut(float p)
        {
            if (p < 0.5f)
            {
                return ExponentialEaseIn(2f * p) / 4f;
            }
            else
            {
                float t = 2f * p - 1f;
                return (ExponentialEaseIn(1) + ExponentialEaseOut(t) + t) / 4f;
            }
        }

        /// <summary>
        /// Integral of ElasticEaseIn
        /// </summary>
        public static float ElasticEaseIn(float p)
        {
            float w = 13f * HALFPI;          // HALFPI = PI / 2
            float a = 10f * Mathf.Log(2f);   // ln(2) * 10
            float y = Mathf.Pow(2f, 10f * (p - 1f));
            float c = Mathf.Pow(2f, -10f);
            return (y * (a * Mathf.Sin(w * p) - w * Mathf.Cos(w * p)) + c * w) / (a * a + w * w);
        }

        /// <summary>
        ///  Integral of ElasticEaseOut
        /// </summary>
        public static float ElasticEaseOut(float p)
        {
            float w = 13f * HALFPI;          // HALFPI = PI / 2
            float a = 10f * Mathf.Log(2f);   // 10 ln 2
            float y = Mathf.Pow(2f, -10f * p);
            return p + (y * (a * Mathf.Sin(w * (p + 1f)) + w * Mathf.Cos(w * (p + 1f))) - a) / (a * a + w * w);
        }

        /// <summary>
        /// Integral of ElasticEaseInOut
        /// </summary>
        public static float ElasticEaseInOut(float p)
        {
            if (p < 0.5f)
            {
                return ElasticEaseIn(2f * p) / 4f;
            }
            else
            {
                float t = 2f * p - 1f;
                return (ElasticEaseIn(1) + ElasticEaseOut(t) + t) / 4f;
            }
        }

        /// <summary>
        /// Integral of BackEaseIn
        /// </summary>
        public static float BackEaseIn(float p)
        {
            return p * p * p * p / 4 + p * Mathf.Cos(PI * p) / PI - Mathf.Sin(PI * p) / (PI * PI);
        }

        /// <summary>
        /// Integral of BackEaseOut
        /// </summary>	
        public static float BackEaseOut(float p)
        {
            return 1.5f * p * p
                   - p * p * p
                   + p * p * p * p / 4f
                   + (1f - (1f - p) * Mathf.Cos(Mathf.PI * p)) / Mathf.PI
                   - Mathf.Sin(PI * p) / (PI * PI);
        }

        /// <summary>
        /// Integral of BackEaseInOut
        /// </summary>
        public static float BackEaseInOut(float p)
        {
            if (p < 0.5f)
            {
                return BackEaseIn(2f * p) / 4f;
            }
            else
            {
                float t = 2f * p - 1f;
                return (BackEaseIn(1) + BackEaseOut(t) + t) / 4f;
            }
        }

        /// <summary>
        /// Integral of BounceEaseIn
        /// </summary>
        public static float BounceEaseIn(float p)
        {
            return p - BounceEaseOut(1f) + BounceEaseOut(1f - p);
        }

        /// <summary>
        /// Integral of BounceEaseOut
        /// </summary>
        public static float BounceEaseOut(float p)
        { 
            if (p < 4f / 11f)
            {
                return 121f / 48f * p * p * p;
            }
            else if (p < 8f / 11f)
            {
                return 121f / 40f * p * p * p
                       - 99f / 20f * p * p
                       + 17f / 5f * p
                       - 20f / 33f;
            }
            else if (p < 9f / 10f)
            {
                return 1452f / 361f * p * p * p
                       - 17721f / 1805f * p * p
                       + 16061f / 1805f * p
                       - 143764f / 59565f;
            }
            else
            {
                return 18f / 5f * p * p * p
                       - 513f / 50f * p * p
                       + 268f / 25f * p
                       - 558907f / 165000f;
            }
        }

        /// <summary>
        /// Integral of BounceEaseInOut
        /// </summary>
        public static float BounceEaseInOut(float p)
        {
            if (p < 0.5f)
            {
                return BounceEaseIn(2f * p) / 4f;
            }
            else
            {
                float t = 2f * p - 1f;
                return (BounceEaseIn(1) + BounceEaseOut(t) + t) / 4f;
            }
        }


    }
}