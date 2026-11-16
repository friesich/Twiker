using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using Twiker.Models;
using Twiker.Services;

namespace Twiker.Helpers
{
    public struct FlagElements
    {
        public FrameworkElement FlagGrid;
        public Border Bar;
        public Border Box;
        public Border Flash;
    }

    public sealed class LanguageSwitcher
    {
        private readonly Dictionary<AppLang, FlagElements> flagMap;
        private readonly UIElement[] textLabels;
        private readonly FrameworkElement resetButton;

        public AppLang CurrentLang { get; private set; }

        public LanguageSwitcher(
            Dictionary<AppLang, FlagElements> flagMap,
            UIElement[] textLabels,
            FrameworkElement resetButton,
            AppLang initialLang)
        {
            this.flagMap = flagMap;
            this.textLabels = textLabels;
            this.resetButton = resetButton;
            CurrentLang = initialLang;
        }

        public void InitializeVisuals()
        {
            foreach (var kvp in flagMap)
            {
                UpdateFlagVisuals(kvp.Key, kvp.Key == CurrentLang, false);
            }
        }

        public static bool TryGetFlagLang(object sender, out AppLang lang)
        {
            FrameworkElement fe = sender as FrameworkElement;
            if (fe != null && fe.Tag != null)
            {
                lang = LocalizationService.ParseLangCode(fe.Tag.ToString());
                return true;
            }
            lang = AppLang.RU;
            return false;
        }

        public void OnFlagMouseEnter(object sender)
        {
            AppLang lang;
            if (TryGetFlagLang(sender, out lang) && lang != CurrentLang && flagMap.ContainsKey(lang))
            {
                FlagElements elems = flagMap[lang];
                AnimationHelper.AnimateDouble(elems.FlagGrid, UIElement.OpacityProperty, elems.FlagGrid.Opacity, 0.70, 140);
                AnimationHelper.AnimateBorderBrushAlpha(elems.Box, 0.45, 140);
            }
        }

        public void OnFlagMouseLeave(object sender)
        {
            AppLang lang;
            if (TryGetFlagLang(sender, out lang) && lang != CurrentLang && flagMap.ContainsKey(lang))
            {
                FlagElements elems = flagMap[lang];
                AnimationHelper.AnimateDouble(elems.FlagGrid, UIElement.OpacityProperty, elems.FlagGrid.Opacity, 0.35, 160);
                AnimationHelper.AnimateBorderBrushAlpha(elems.Box, 0.12, 160);
            }
        }

        public void SwitchLanguage(AppLang newLang, Action<AppLang> applyStrings)
        {
            if (newLang == CurrentLang) return;

            AppLang prevLang = CurrentLang;
            CurrentLang = newLang;
            LocalizationService.SaveLanguage(CurrentLang);

            UpdateFlagVisuals(prevLang, false, true);
            UpdateFlagVisuals(newLang, true, true);

            double oldBtnResetWidth = resetButton.ActualWidth;

            DoubleAnimation fadeOut = new DoubleAnimation(1.0, 0.0, new Duration(TimeSpan.FromMilliseconds(80)))
            {
                EasingFunction = AnimationHelper.EaseInOut
            };

            fadeOut.Completed += delegate
            {
                applyStrings(newLang);

                resetButton.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
                double targetWidth = resetButton.DesiredSize.Width;

                if (oldBtnResetWidth > 0 && Math.Abs(targetWidth - oldBtnResetWidth) > 1)
                {
                    DoubleAnimation widthAnim = new DoubleAnimation(oldBtnResetWidth, targetWidth, new Duration(TimeSpan.FromMilliseconds(220)))
                    {
                        EasingFunction = AnimationHelper.EaseOut
                    };
                    widthAnim.Completed += delegate
                    {
                        resetButton.ClearValue(FrameworkElement.WidthProperty);
                    };
                    resetButton.BeginAnimation(FrameworkElement.WidthProperty, widthAnim);
                }

                DoubleAnimation fadeIn = new DoubleAnimation(0.0, 1.0, new Duration(TimeSpan.FromMilliseconds(160)))
                {
                    EasingFunction = AnimationHelper.EaseInOut
                };

                foreach (UIElement lbl in textLabels)
                {
                    lbl.BeginAnimation(UIElement.OpacityProperty, fadeIn);
                }
            };

            foreach (UIElement lbl in textLabels)
            {
                lbl.BeginAnimation(UIElement.OpacityProperty, fadeOut);
            }
        }

        private void UpdateFlagVisuals(AppLang lang, bool isActive, bool animate)
        {
            FlagElements fe;
            if (!flagMap.TryGetValue(lang, out fe) || fe.FlagGrid == null) return;

            double targetOpacity = isActive ? 1.0 : 0.35;
            double targetBarWidth = isActive ? 16.0 : 0.0;
            double targetBarOpacity = isActive ? 1.0 : 0.0;
            double targetBorderAlpha = isActive ? 0.85 : 0.12;

            if (!animate)
            {
                fe.FlagGrid.Opacity = targetOpacity;
                fe.Bar.Width = targetBarWidth;
                fe.Bar.Opacity = targetBarOpacity;
                fe.Box.BorderBrush = new SolidColorBrush(Color.FromArgb((byte)(targetBorderAlpha * 255), 255, 255, 255));
                return;
            }

            AnimationHelper.AnimateDouble(fe.FlagGrid, UIElement.OpacityProperty, fe.FlagGrid.Opacity, targetOpacity, 220);
            AnimationHelper.AnimateBorderBrushAlpha(fe.Box, targetBorderAlpha, 220);
            AnimationHelper.AnimateDouble(fe.Bar, FrameworkElement.WidthProperty, fe.Bar.Width, targetBarWidth, 220);
            AnimationHelper.AnimateDouble(fe.Bar, UIElement.OpacityProperty, fe.Bar.Opacity, targetBarOpacity, 220);

            if (isActive && fe.Flash != null)
            {
                fe.Flash.Opacity = 0.38;
                AnimationHelper.AnimateDouble(fe.Flash, UIElement.OpacityProperty, 0.38, 0.0, 350);
            }
        }
    }
}
