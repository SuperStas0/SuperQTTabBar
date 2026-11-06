using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace QTTabBarLib
{
	sealed class OutlinedLabel : Label
	{
		public OutlinedLabel()
		{
			this.Shadow = Brushes.Black;
			base.Padding = new Thickness(0.0);
		}

		protected override void OnRender(DrawingContext drawingContext)
		{
			if (this.DrawShadow && this.text != null)
			{
				Thickness padding = base.Padding;
				drawingContext.PushClip(new RectangleGeometry(new Rect(padding.Left - 1.0, padding.Top - 1.0, base.RenderSize.Width - padding.Left - padding.Right + 2.0, base.RenderSize.Height - padding.Top - padding.Bottom + 2.0)));
				FormattedText formattedText = new FormattedText(this.text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface(base.FontFamily, base.FontStyle, base.FontWeight, base.FontStretch), base.FontSize, this.Shadow);
				Point origin = new Point(base.Padding.Left, base.Padding.Top);
				for (int i = 0; i < 8; i++)
				{
					origin.Offset((double)OutlinedLabel.offSets[i][0], (double)OutlinedLabel.offSets[i][1]);
					drawingContext.DrawText(formattedText, origin);
				}
				drawingContext.Pop();
			}
			base.OnRender(drawingContext);
		}

		protected override void OnContentChanged(object oldContent, object newContent)
		{
			if (this.DrawShadow)
			{
				base.InvalidateVisual();
			}
			base.OnContentChanged(oldContent, newContent);
		}

		public Brush Shadow { get; set; }

		public bool DrawShadow
		{
			get
			{
				return this.fDrawShadow;
			}
			set
			{
				this.fDrawShadow = value;
				if (value)
				{
					base.Foreground = Brushes.White;
				}
			}
		}

		public string Text
		{
			get
			{
				return this.text;
			}
			set
			{
				if (value != null)
				{
					this.text = value;
					base.Content = this.text.Replace("_", "__");
					return;
				}
				this.text = null;
				base.Content = null;
			}
		}

		// Note: this type is marked as 'beforefieldinit'.
		static OutlinedLabel()
		{
			int[][] array = new int[8][];
			int num = 0;
			int[] array2 = new int[2];
			array2[0] = 1;
			array[num] = array2;
			int num2 = 1;
			int[] array3 = new int[2];
			array3[0] = -2;
			array[num2] = array3;
			array[2] = new int[]
			{
				1,
				-1
			};
			array[3] = new int[]
			{
				0,
				2
			};
			int num3 = 4;
			int[] array4 = new int[2];
			array4[0] = 1;
			array[num3] = array4;
			array[5] = new int[]
			{
				0,
				-2
			};
			int num4 = 6;
			int[] array5 = new int[2];
			array5[0] = -2;
			array[num4] = array5;
			array[7] = new int[]
			{
				0,
				2
			};
			OutlinedLabel.offSets = array;
		}

		bool fDrawShadow;

		string text;

		static int[][] offSets;
	}
}
