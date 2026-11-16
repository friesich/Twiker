using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using Twiker.Core;
using Twiker.Helpers;
using Twiker.Models;
using Twiker.Services;

namespace Twiker
{
    public partial class MainWindow : Window
    {
        private Color appliedFill = SystemThemeService.DefaultFillColor;
        private Color appliedBorder = SystemThemeService.DefaultBorderColor;

        private bool isMinimizing;
        private bool isClosing;
        private string activeHubTab;
        private LanguageSwitcher languageSwitcher;

        public MainWindow()
        {
            InitializeComponent();
            InitLanguageSwitcher();
            Deactivated += delegate { Mouse.Synchronize(); };
        }

        private void InitLanguageSwitcher()
        {
            var flagMap = new Dictionary<AppLang, FlagElements>
            {
                { AppLang.PL, new FlagElements { FlagGrid = FlagG_PL, Bar = Bar_PL, Box = Box_PL, Flash = Flash_PL } },
                { AppLang.RU, new FlagElements { FlagGrid = FlagG_RU, Bar = Bar_RU, Box = Box_RU, Flash = Flash_RU } },
                { AppLang.UA, new FlagElements { FlagGrid = FlagG_UA, Bar = Bar_UA, Box = Box_UA, Flash = Flash_UA } },
                { AppLang.EN, new FlagElements { FlagGrid = FlagG_EN, Bar = Bar_EN, Box = Box_EN, Flash = Flash_EN } }
            };

            List<UIElement> labels = new List<UIElement>(15);
            labels.AddRange(FillPicker.AnimatedLabels);
            labels.AddRange(BorderPicker.AnimatedLabels);
            labels.Add(TxtApplyBtn);
            labels.Add(TxtResetBtn);
            labels.Add(LblRegistryPrefix);
            labels.Add(TxtHubSelection);
            labels.Add(TxtHubSystem);
            labels.Add(TxtHubInterface);
            labels.Add(TxtHubCleanup);
            labels.Add(TxtHubTitle);
            labels.Add(TxtHubSubtitle);

            languageSwitcher = new LanguageSwitcher(flagMap, labels.ToArray(), BtnReset, LocalizationService.LoadLanguage());
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            IntPtr hwnd = new WindowInteropHelper(this).Handle;
            HwndSource source = HwndSource.FromHwnd(hwnd);
            if (source != null)
            {
                source.AddHook(WndProc);
            }
        }

        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == NativeMethods.WM_SYSCOMMAND)
            {
                int cmd = wParam.ToInt32() & 0xFFF0;
                if (cmd == NativeMethods.SC_MINIMIZE)
                {
                    handled = true;
                    AnimateMinimize();
                    return IntPtr.Zero;
                }
                if (cmd == NativeMethods.SC_RESTORE)
                {
                    handled = true;
                    WindowState = WindowState.Normal;
                    AnimateWindowTransition(true);
                    return IntPtr.Zero;
                }
                if (cmd == NativeMethods.SC_CLOSE)
                {
                    handled = true;
                    AnimateClose();
                    return IntPtr.Zero;
                }
            }
            else if (msg == NativeMethods.WM_MOVING && WindowBoundsService.TryClampMovingRect(hwnd, lParam))
            {
                handled = true;
                return new IntPtr(1);
            }
            return IntPtr.Zero;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            AnimateWindowTransition(true);
            ApplyLanguageStrings(languageSwitcher.CurrentLang);
            languageSwitcher.InitializeVisuals();
            LoadCurrentRegistryColors();
        }

        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                DragMove();
            }
        }

        private void AnimateWindowTransition(bool show, Action onCompleted = null)
        {
            if (RootBorder == null || WindowScale == null || WindowTranslate == null) return;

            double fromOpacity = show ? 0.0 : 1.0;
            double toOpacity = show ? 1.0 : 0.0;
            double fromScale = show ? 0.92 : 1.0;
            double toScale = show ? 1.0 : 0.92;
            double fromY = show ? 14.0 : 0.0;
            double toY = show ? 0.0 : 16.0;
            TimeSpan duration = TimeSpan.FromMilliseconds(show ? 180 : 140);
            IEasingFunction easing = show ? (IEasingFunction)AnimationHelper.EaseOut : AnimationHelper.EaseIn;

            if (show)
            {
                RootBorder.Opacity = fromOpacity;
                WindowScale.ScaleX = fromScale;
                WindowScale.ScaleY = fromScale;
                WindowTranslate.Y = fromY;
            }

            DoubleAnimation fade = new DoubleAnimation(fromOpacity, toOpacity, duration) { EasingFunction = easing };
            DoubleAnimation scaleX = new DoubleAnimation(fromScale, toScale, duration) { EasingFunction = easing };
            DoubleAnimation scaleY = new DoubleAnimation(fromScale, toScale, duration) { EasingFunction = easing };
            DoubleAnimation transY = new DoubleAnimation(fromY, toY, duration) { EasingFunction = easing };

            if (onCompleted != null)
            {
                fade.Completed += delegate { onCompleted(); };
            }

            RootBorder.BeginAnimation(UIElement.OpacityProperty, fade);
            WindowScale.BeginAnimation(ScaleTransform.ScaleXProperty, scaleX);
            WindowScale.BeginAnimation(ScaleTransform.ScaleYProperty, scaleY);
            WindowTranslate.BeginAnimation(TranslateTransform.YProperty, transY);
        }

        private void AnimateMinimize()
        {
            if (isMinimizing) return;
            isMinimizing = true;
            AnimateWindowTransition(false, () =>
            {
                WindowState = WindowState.Minimized;
                isMinimizing = false;
            });
        }

        private void AnimateClose()
        {
            if (isClosing) return;
            isClosing = true;
            AnimateWindowTransition(false, Close);
        }

        private void BtnMinimize_Click(object sender, RoutedEventArgs e)
        {
            AnimateMinimize();
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            AnimateClose();
        }

        private void Window_StateChanged(object sender, EventArgs e)
        {
            if (WindowState == WindowState.Normal && !isMinimizing)
            {
                AnimateWindowTransition(true);
            }
        }

        private void LoadCurrentRegistryColors()
        {
            Color fill, border;
            SystemThemeService.ReadColors(out fill, out border);

            appliedFill = fill;
            appliedBorder = border;

            FillPicker.SelectedColor = fill;
            BorderPicker.SelectedColor = border;
            UpdateStatusText();
        }

        private void ApplyColorsToSystem(Color fill, Color border)
        {
            if (fill == appliedFill && border == appliedBorder)
            {
                return;
            }

            appliedFill = fill;
            appliedBorder = border;

            SystemThemeService.ApplyColors(fill, border, () =>
            {
                Dispatcher.BeginInvoke(new Action(UpdateStatusText));
            });
        }

        private void ColorPicker_ColorChanged(object sender, EventArgs e)
        {
            UpdateStatusText();
        }

        private void UpdateStatusText()
        {
            if (TxtStatusRegistry != null && FillPicker != null && BorderPicker != null)
            {
                TxtStatusRegistry.Text = string.Format("Hilight: {0} | HotTrackingColor: {1}",
                    ColorHelper.ToRgbString(FillPicker.SelectedColor),
                    ColorHelper.ToRgbString(BorderPicker.SelectedColor));
            }
        }

        private void FlagBtn_Click(object sender, MouseButtonEventArgs e)
        {
            AppLang targetLang;
            if (LanguageSwitcher.TryGetFlagLang(sender, out targetLang))
            {
                languageSwitcher.SwitchLanguage(targetLang, ApplyLanguageStrings);
            }
        }

        private void FlagBtn_MouseEnter(object sender, MouseEventArgs e)
        {
            languageSwitcher.OnFlagMouseEnter(sender);
        }

        private void FlagBtn_MouseLeave(object sender, MouseEventArgs e)
        {
            languageSwitcher.OnFlagMouseLeave(sender);
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            activeHubTab = null;
            LocalizedStrings s = LocalizationService.GetStrings(languageSwitcher.CurrentLang);
            TxtHubTitle.Text = "Twiker";
            TxtHubSubtitle.Text = s.HubSubtitle;
            MarqueeView.Visibility = Visibility.Collapsed;
            HubView.Visibility = Visibility.Visible;
            BtnBack.Visibility = Visibility.Collapsed;
            AnimationHelper.AnimateDouble(HubView, UIElement.OpacityProperty, 0.0, 1.0, 140);
        }

        private void HubTab_Click(object sender, RoutedEventArgs e)
        {
            System.Windows.Controls.Button btn = sender as System.Windows.Controls.Button;
            string tag = btn != null ? btn.Tag as string : null;
            if (tag == "Selection")
            {
                activeHubTab = null;
                HubView.Visibility = Visibility.Collapsed;
                MarqueeView.Visibility = Visibility.Visible;
                BtnBack.Visibility = Visibility.Visible;
                AnimationHelper.AnimateDouble(MarqueeView, UIElement.OpacityProperty, 0.0, 1.0, 140);
            }
            else if (tag != null)
            {
                activeHubTab = tag;
                LocalizedStrings s = LocalizationService.GetStrings(languageSwitcher.CurrentLang);
                TxtHubTitle.Text = GetHubTabTitle(tag, s);
                TxtHubSubtitle.Text = s.HubInDev;
            }
        }

        private static string GetHubTabTitle(string tag, LocalizedStrings s)
        {
            switch (tag)
            {
                case "System": return s.HubSystem;
                case "Interface": return s.HubInterface;
                case "Cleanup": return s.HubCleanup;
                default: return "Twiker";
            }
        }

        private void ApplyLanguageStrings(AppLang lang)
        {
            LocalizedStrings s = LocalizationService.GetStrings(lang);
            FillPicker.TitleText = s.FillTitle;
            FillPicker.HueLabelText = s.Hue;
            BorderPicker.TitleText = s.BorderTitle;
            BorderPicker.HueLabelText = s.Hue;
            TxtApplyBtn.Text = s.Apply;
            TxtResetBtn.Text = s.Reset;
            LblRegistryPrefix.Text = s.RegistryPrefix;
            TxtHubSelection.Text = s.HubSelection;
            TxtHubSystem.Text = s.HubSystem;
            TxtHubInterface.Text = s.HubInterface;
            TxtHubCleanup.Text = s.HubCleanup;

            if (activeHubTab != null)
            {
                TxtHubTitle.Text = GetHubTabTitle(activeHubTab, s);
                TxtHubSubtitle.Text = s.HubInDev;
            }
            else
            {
                TxtHubTitle.Text = "Twiker";
                TxtHubSubtitle.Text = s.HubSubtitle;
            }
        }

        private void BtnApply_Click(object sender, RoutedEventArgs e)
        {
            ApplyColorsToSystem(FillPicker.SelectedColor, BorderPicker.SelectedColor);
        }

        private void BtnReset_Click(object sender, RoutedEventArgs e)
        {
            FillPicker.SelectedColor = SystemThemeService.DefaultFillColor;
            BorderPicker.SelectedColor = SystemThemeService.DefaultBorderColor;
            UpdateStatusText();
            ApplyColorsToSystem(SystemThemeService.DefaultFillColor, SystemThemeService.DefaultBorderColor);
        }
    }
}
