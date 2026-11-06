using System;
using System.Drawing;

namespace QTTabBarLib
{
	sealed class HSLColor
	{
		public double Hue
		{
			get
			{
				return this.hue * 240.0;
			}
			set
			{
				this.hue = this.CheckRange(value / 240.0);
			}
		}

		public double Saturation
		{
			get
			{
				return this.saturation * 240.0;
			}
			set
			{
				this.saturation = this.CheckRange(value / 240.0);
			}
		}

		public double Luminosity
		{
			get
			{
				return this.luminosity * 240.0;
			}
			set
			{
				this.luminosity = this.CheckRange(value / 240.0);
			}
		}

		double CheckRange(double value)
		{
			if (value < 0.0)
			{
				value = 0.0;
			}
			else if (value > 1.0)
			{
				value = 1.0;
			}
			return value;
		}

		public override string ToString()
		{
			return string.Format("H: {0:#0.##} S: {1:#0.##} L: {2:#0.##}", this.Hue, this.Saturation, this.Luminosity);
		}

		public string ToRGBString()
		{
			Color color = this;
			return string.Format("R: {0:#0.##} G: {1:#0.##} B: {2:#0.##}", color.R, color.G, color.B);
		}

		public static implicit operator Color(HSLColor hslColor)
		{
			double num = 0.0;
			double num2 = 0.0;
			double num3 = 0.0;
			if (hslColor.luminosity != 0.0)
			{
				if (hslColor.saturation == 0.0)
				{
					num2 = (num = (num3 = hslColor.luminosity));
				}
				else
				{
					double temp = HSLColor.GetTemp2(hslColor);
					double temp2 = 2.0 * hslColor.luminosity - temp;
					num = HSLColor.GetColorComponent(temp2, temp, hslColor.hue + 0.3333333333333333);
					num2 = HSLColor.GetColorComponent(temp2, temp, hslColor.hue);
					num3 = HSLColor.GetColorComponent(temp2, temp, hslColor.hue - 0.3333333333333333);
				}
			}
			return Color.FromArgb((int)(255.0 * num), (int)(255.0 * num2), (int)(255.0 * num3));
		}

		static double GetColorComponent(double temp1, double temp2, double temp3)
		{
			temp3 = HSLColor.MoveIntoRange(temp3);
			if (temp3 < 0.16666666666666666)
			{
				return temp1 + (temp2 - temp1) * 6.0 * temp3;
			}
			if (temp3 < 0.5)
			{
				return temp2;
			}
			if (temp3 < 0.6666666666666666)
			{
				return temp1 + (temp2 - temp1) * (0.6666666666666666 - temp3) * 6.0;
			}
			return temp1;
		}

		static double MoveIntoRange(double temp3)
		{
			if (temp3 < 0.0)
			{
				temp3 += 1.0;
			}
			else if (temp3 > 1.0)
			{
				temp3 -= 1.0;
			}
			return temp3;
		}

		static double GetTemp2(HSLColor hslColor)
		{
			double result;
			if (hslColor.luminosity < 0.5)
			{
				result = hslColor.luminosity * (1.0 + hslColor.saturation);
			}
			else
			{
				result = hslColor.luminosity + hslColor.saturation - hslColor.luminosity * hslColor.saturation;
			}
			return result;
		}

		public static implicit operator HSLColor(Color color)
		{
			return new HSLColor
			{
				hue = (double)color.GetHue() / 360.0,
				luminosity = (double)color.GetBrightness(),
				saturation = (double)color.GetSaturation()
			};
		}

		public void SetRGB(int red, int green, int blue)
		{
			HSLColor hslcolor = Color.FromArgb(red, green, blue);
			this.hue = hslcolor.hue;
			this.saturation = hslcolor.saturation;
			this.luminosity = hslcolor.luminosity;
		}

		public HSLColor()
		{
		}

		public HSLColor(Color color)
		{
			this.SetRGB((int)color.R, (int)color.G, (int)color.B);
		}

		public HSLColor(int w32Color) : this(ColorTranslator.FromWin32(w32Color))
		{
		}

		public HSLColor(int red, int green, int blue)
		{
			this.SetRGB(red, green, blue);
		}

		public HSLColor(double hue, double saturation, double luminosity)
		{
			this.Hue = hue;
			this.Saturation = saturation;
			this.Luminosity = luminosity;
		}

		double hue = 1.0;

		double saturation = 1.0;

		double luminosity = 1.0;

		const double scale = 240.0;
	}
}
