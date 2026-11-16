using System;
using System.Globalization;
using System.Windows.Media;

namespace Twiker.Helpers
{
    public static class ColorHelper
    {
        public static Color HueToRgb(double hue)
        {
            byte r, g, b;
            HsvToRgb(hue, 1.0, 1.0, out r, out g, out b);
            return Color.FromRgb(r, g, b);
        }

        public static void HsvToRgb(double h, double s, double v, out byte r, out byte g, out byte b)
        {
            double rd, gd, bd;
            if (s <= 0.0)
            {
                rd = gd = bd = v;
            }
            else
            {
                h = ((h % 360.0) + 360.0) % 360.0;
                double sector = h / 60.0;
                int i = (int)Math.Floor(sector);
                double f = sector - i;

                double p = v * (1.0 - s);
                double q = v * (1.0 - (s * f));
                double t = v * (1.0 - (s * (1.0 - f)));

                switch (i)
                {
                    case 0: rd = v; gd = t; bd = p; break;
                    case 1: rd = q; gd = v; bd = p; break;
                    case 2: rd = p; gd = v; bd = t; break;
                    case 3: rd = p; gd = q; bd = v; break;
                    case 4: rd = t; gd = p; bd = v; break;
                    default: rd = v; gd = p; bd = q; break;
                }
            }

            r = (byte)Math.Max(0, Math.Min(255, (int)Math.Round(rd * 255.0)));
            g = (byte)Math.Max(0, Math.Min(255, (int)Math.Round(gd * 255.0)));
            b = (byte)Math.Max(0, Math.Min(255, (int)Math.Round(bd * 255.0)));
        }

        public static void RgbToHsv(byte r, byte g, byte b, out double h, out double s, out double v)
        {
            double rd = r / 255.0;
            double gd = g / 255.0;
            double bd = b / 255.0;

            double max = Math.Max(rd, Math.Max(gd, bd));
            double min = Math.Min(rd, Math.Min(gd, bd));
            double delta = max - min;

            v = max;
            s = (max > 0.0) ? (delta / max) : 0.0;

            if (delta == 0.0)
            {
                h = 0.0;
            }
            else if (max == rd)
            {
                h = 60.0 * (((gd - bd) / delta) % 6.0);
            }
            else if (max == gd)
            {
                h = 60.0 * (((bd - rd) / delta) + 2.0);
            }
            else
            {
                h = 60.0 * (((rd - gd) / delta) + 4.0);
            }

            if (h < 0.0) h += 360.0;
        }

        public static bool TryParseHex(string hex, out Color color)
        {
            color = default(Color);
            if (string.IsNullOrEmpty(hex)) return false;
            string clean = hex.Trim().TrimStart('#');
            uint val;
            if (clean.Length == 6 && uint.TryParse(clean, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out val))
            {
                color = Color.FromRgb(
                    (byte)((val >> 16) & 0xFF),
                    (byte)((val >> 8) & 0xFF),
                    (byte)(val & 0xFF));
                return true;
            }
            return false;
        }

        public static Color ParseRgbString(string str, Color fallback)
        {
            if (!string.IsNullOrEmpty(str))
            {
                string[] parts = str.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                byte r, g, b;
                if (parts.Length >= 3 &&
                    byte.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out r) &&
                    byte.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out g) &&
                    byte.TryParse(parts[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out b))
                {
                    return Color.FromRgb(r, g, b);
                }
            }
            return fallback;
        }

        public static string ToRgbString(Color c)
        {
            return string.Format(CultureInfo.InvariantCulture, "{0} {1} {2}", c.R, c.G, c.B);
        }

        public static string ToHexString(Color c)
        {
            return string.Format(CultureInfo.InvariantCulture, "#{0:X2}{1:X2}{2:X2}", c.R, c.G, c.B);
        }

        public static uint ToWin32Color(Color c)
        {
            return (uint)(c.R | (c.G << 8) | (c.B << 16));
        }
    }
}
