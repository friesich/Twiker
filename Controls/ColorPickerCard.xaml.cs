using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Twiker.Helpers;

namespace Twiker.Controls
{
    public partial class ColorPickerCard : UserControl
    {
        private Color selectedColor = Color.FromRgb(0, 120, 215);
        private double hue = 206.5, sat = 1.0, val = 0.843;

        private readonly SolidColorBrush swatchBrush = new SolidColorBrush();
        private readonly SolidColorBrush hueBrush = new SolidColorBrush();

        public event EventHandler ColorChanged;

        public ColorPickerCard()
        {
            InitializeComponent();
            ColorSwatch.Background = swatchBrush;
            HueRect.Fill = hueBrush;
        }

        public UIElement[] AnimatedLabels
        {
            get { return new UIElement[] { LblTitle, LblSub, LblHue }; }
        }

        public string TitleText
        {
            get { return LblTitle.Text; }
            set { LblTitle.Text = value; }
        }

        public string SubtitleText
        {
            get { return LblSub.Text; }
            set { LblSub.Text = value; }
        }

        public string HueLabelText
        {
            get { return LblHue.Text; }
            set { LblHue.Text = value; }
        }

        public Color SelectedColor
        {
            get { return selectedColor; }
            set
            {
                selectedColor = value;
                ColorHelper.RgbToHsv(value.R, value.G, value.B, out hue, out sat, out val);
                RefreshVisuals();
            }
        }

        private void RefreshVisuals()
        {
            swatchBrush.Color = selectedColor;
            hueBrush.Color = ColorHelper.HueToRgb(hue);
            GlowEffect.Color = selectedColor;

            if (!TxtHex.IsFocused)
            {
                TxtHex.Text = ColorHelper.ToHexString(selectedColor);
            }

            UpdateReticlePosition();
        }

        private void NotifyColorChanged()
        {
            RefreshVisuals();
            EventHandler handler = ColorChanged;
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        private void UpdateReticlePosition()
        {
            if (SatValCanvas.ActualWidth > 0 && SatValCanvas.ActualHeight > 0)
            {
                double x = sat * SatValCanvas.ActualWidth - (Reticle.Width / 2.0);
                double y = (1.0 - val) * SatValCanvas.ActualHeight - (Reticle.Height / 2.0);
                Reticle.Margin = new Thickness(
                    Math.Max(-7, Math.Min(x, SatValCanvas.ActualWidth - 7)),
                    Math.Max(-7, Math.Min(y, SatValCanvas.ActualHeight - 7)),
                    0, 0);
            }
        }

        private void PickSatVal(Point pt)
        {
            if (SatValCanvas.ActualWidth <= 0 || SatValCanvas.ActualHeight <= 0) return;

            sat = Math.Max(0.0, Math.Min(1.0, pt.X / SatValCanvas.ActualWidth));
            val = Math.Max(0.0, Math.Min(1.0, 1.0 - (pt.Y / SatValCanvas.ActualHeight)));

            byte r, g, b;
            ColorHelper.HsvToRgb(hue, sat, val, out r, out g, out b);
            selectedColor = Color.FromRgb(r, g, b);
            NotifyColorChanged();
        }

        private void PickHue(Point pt)
        {
            if (HueBar.ActualWidth <= 0) return;

            double ratio = Math.Max(0.0, Math.Min(1.0, pt.X / HueBar.ActualWidth));
            hue = Math.Min(359.9, ratio * 360.0);

            byte r, g, b;
            ColorHelper.HsvToRgb(hue, sat, val, out r, out g, out b);
            selectedColor = Color.FromRgb(r, g, b);
            NotifyColorChanged();
        }

        private void SatValCanvas_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            UpdateReticlePosition();
        }

        private void SatValCanvas_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                PickSatVal(e.GetPosition(SatValCanvas));
                SatValCanvas.CaptureMouse();
            }
        }

        private void SatValCanvas_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (SatValCanvas.IsMouseCaptured)
            {
                SatValCanvas.ReleaseMouseCapture();
            }
        }

        private void SatValCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (!SatValCanvas.IsMouseCaptured) return;
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                PickSatVal(e.GetPosition(SatValCanvas));
            }
            else
            {
                SatValCanvas.ReleaseMouseCapture();
            }
        }

        private void HueBar_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                PickHue(e.GetPosition(HueBar));
                HueBar.CaptureMouse();
            }
        }

        private void HueBar_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (HueBar.IsMouseCaptured)
            {
                HueBar.ReleaseMouseCapture();
            }
        }

        private void HueBar_MouseMove(object sender, MouseEventArgs e)
        {
            if (!HueBar.IsMouseCaptured) return;
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                PickHue(e.GetPosition(HueBar));
            }
            else
            {
                HueBar.ReleaseMouseCapture();
            }
        }

        private void TxtHex_LostFocus(object sender, RoutedEventArgs e)
        {
            ApplyHexInput();
        }

        private void TxtHex_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                e.Handled = true;
                ApplyHexInput();
                Keyboard.ClearFocus();
            }
        }

        private void ApplyHexInput()
        {
            Color parsed;
            if (ColorHelper.TryParseHex(TxtHex.Text, out parsed))
            {
                SelectedColor = parsed;
                EventHandler handler = ColorChanged;
                if (handler != null)
                {
                    handler(this, EventArgs.Empty);
                }
            }
            else
            {
                RefreshVisuals();
            }
        }
    }
}
