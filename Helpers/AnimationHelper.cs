using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Twiker.Helpers
{
    public static class AnimationHelper
    {
        public static readonly CubicEase EaseInOut;
        public static readonly CubicEase EaseOut;
        public static readonly CubicEase EaseIn;

        static AnimationHelper()
        {
            EaseInOut = new CubicEase { EasingMode = EasingMode.EaseInOut };
            EaseInOut.Freeze();

            EaseOut = new CubicEase { EasingMode = EasingMode.EaseOut };
            EaseOut.Freeze();

            EaseIn = new CubicEase { EasingMode = EasingMode.EaseIn };
            EaseIn.Freeze();
        }

        public static void AnimateDouble(UIElement target, DependencyProperty prop, double from, double to, int durationMs)
        {
            if (target == null) return;
            DoubleAnimation anim = new DoubleAnimation(from, to, new Duration(TimeSpan.FromMilliseconds(durationMs)))
            {
                EasingFunction = EaseInOut
            };
            target.BeginAnimation(prop, anim);
        }

        public static void AnimateBorderBrushAlpha(Border border, double alpha, int durationMs)
        {
            if (border == null) return;
            byte a = (byte)(Math.Max(0.0, Math.Min(1.0, alpha)) * 255);
            Color targetColor = Color.FromArgb(a, 255, 255, 255);

            SolidColorBrush brush = border.BorderBrush as SolidColorBrush;
            if (brush == null || brush.IsFrozen)
            {
                brush = new SolidColorBrush(brush != null ? brush.Color : targetColor);
                border.BorderBrush = brush;
            }

            ColorAnimation anim = new ColorAnimation(brush.Color, targetColor, new Duration(TimeSpan.FromMilliseconds(durationMs)))
            {
                EasingFunction = EaseInOut
            };
            brush.BeginAnimation(SolidColorBrush.ColorProperty, anim);
        }
    }
}
