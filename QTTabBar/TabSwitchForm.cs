using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed partial class TabSwitchForm : DpiAwareForm
	{
		int WIDTH_INFO
		{
			get
			{
				return Graphic.ScaleBy(base.Scaling, 250);
			}
		}

		public event ItemCheckEventHandler Switched;

		public TabSwitchForm()
		{
			this.InitializeComponent();
			this.CreateFonts();
			this.fAeroDisableByUser = !Config.Bool(Scts.TabSwitcherAero);
			base.ScaleBeforeHandleIsCreated(base.Location);
			this.SetCompositionState();
		}

		void CreateFonts()
		{
			Font font = this.fntMenuBold;
			Font font2 = this.fntMenu;
			Font font3 = this.fntInfo;
			using (Font menuFont = SystemFonts.MenuFont)
			{
				float fontPixelSize = Graphic.GetFontPixelSize(menuFont.SizeInPoints, base.Scaling);
				this.fntMenuBold = new Font(menuFont.FontFamily, fontPixelSize, FontStyle.Bold, GraphicsUnit.Pixel);
				this.fntMenu = new Font(menuFont.FontFamily, fontPixelSize, FontStyle.Regular, GraphicsUnit.Pixel);
				this.fntInfo = new Font(menuFont.FontFamily, Graphic.GetSmallerFontSize(this.fntMenu.SizeInPoints, base.Dpi, 1));
			}
			if (font != null)
			{
				font.Dispose();
			}
			if (font2 != null)
			{
				font2.Dispose();
			}
			if (font3 != null)
			{
				font3.Dispose();
			}
		}

		protected override void WndProc(ref Message m)
		{
			int msg = m.Msg;
			if (msg <= 132)
			{
				if (msg == 33)
				{
					if (MCR.GET_Y_LPARAM(m.LParam) == 513 && this.iHoveredIndex != -1)
					{
						Point pt = base.PointToClient(Control.MousePosition);
						foreach (int num in new Dictionary<int, Rectangle>(this.dicItemRcts).Keys)
						{
							if (num == this.iHoveredIndex)
							{
								if (this.dicItemRcts[num].Contains(pt))
								{
									base.Invalidate(this.dicItemRcts[num]);
									break;
								}
								break;
							}
						}
					}
					m.Result = (IntPtr)4;
					return;
				}
				if (msg == 132)
				{
					base.WndProc(ref m);
					int num2 = (int)m.Result;
					if (num2 - 10 <= 7)
					{
						m.Result = (IntPtr)18;
					}
					return;
				}
			}
			else
			{
				if (msg != 514)
				{
					if (msg != 798)
					{
						goto IL_192;
					}
				}
				else
				{
					if (this.iHoveredIndex == -1)
					{
						goto IL_192;
					}
					Point pt2 = MCR.GET_POINT_LPARAM(m.LParam);
					using (Dictionary<int, Rectangle>.KeyCollection.Enumerator enumerator = new Dictionary<int, Rectangle>(this.dicItemRcts).Keys.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							int num3 = enumerator.Current;
							if (num3 == this.iHoveredIndex)
							{
								if (this.dicItemRcts[num3].Contains(pt2))
								{
									this.HideSwitcherInner(true, true);
									break;
								}
								break;
							}
						}
						goto IL_192;
					}
				}
				this.SetCompositionState();
			}
			IL_192:
			base.WndProc(ref m);
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			if (this.fCompositionEnabled)
			{
				IntPtr hdc = e.Graphics.GetHdc();
				TabSwitchForm.DrawTextOnGlass(hdc, string.Empty, this.fntMenu, new Rectangle(0, 0, base.Width, base.Height), 4, TextFormatFlags.Default);
				e.Graphics.ReleaseHdc(hdc);
			}
			if (this.lstPaths.Count > 0)
			{
				this.DrawItems(e.Graphics);
			}
			if (this.fDoubleBufferRequired)
			{
				base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
				this.fDoubleBufferRequired = false;
			}
		}

		protected override void OnMouseMove(MouseEventArgs e)
		{
			base.OnMouseMove(e);
			try
			{
				Dictionary<int, Rectangle> dictionary = new Dictionary<int, Rectangle>(this.dicItemRcts);
				foreach (int num in dictionary.Keys)
				{
					if (dictionary[num].Contains(e.Location))
					{
						if (this.iHoveredIndex != num)
						{
							base.SuspendLayout();
							if (dictionary.ContainsKey(this.iHoveredIndex))
							{
								base.Invalidate(dictionary[this.iHoveredIndex]);
							}
							this.iHoveredIndex = num;
							base.Invalidate(dictionary[num]);
							if (-1 < this.iHoveredIndex && this.iHoveredIndex < this.lstPaths.Count)
							{
								string text = TabSwitchForm.GetTitleText(this.lstPaths[this.iHoveredIndex]);
								if (!string.IsNullOrEmpty(this.lstPaths[this.iHoveredIndex].strInfo))
								{
									text = text + "\n" + this.lstPaths[this.iHoveredIndex].strInfo;
								}
								this.toolTipSwitcher.Active = false;
								this.toolTipSwitcher.SetToolTip(this, text);
								this.toolTipSwitcher.Active = true;
								base.ResumeLayout();
								base.Update();
							}
							else
							{
								this.iHoveredIndex = -1;
							}
						}
						return;
					}
				}
				if (this.iHoveredIndex != -1)
				{
					base.Invalidate();
					this.iHoveredIndex = -1;
				}
				this.toolTipSwitcher.Active = false;
			}
			catch (Exception)
			{
			}
		}

		protected override void OnMouseLeave(EventArgs e)
		{
			base.OnMouseLeave(e);
			if (this.iHoveredIndex != -1)
			{
				this.iHoveredIndex = -1;
				base.Invalidate();
			}
		}

		protected override bool ShowWithoutActivation
		{
			get
			{
				return true;
			}
		}

		protected override void OnDpiChanged(DpiChangedEventArgs e)
		{
			base.OnDpiChanged(e);
			this.CreateFonts();
		}

		public int SelectedIndex
		{
			get
			{
				return this.selectedIndex;
			}
		}

		public void ShowSwitcher(IntPtr hwndExplr, int indexCurrent, List<PathData> lstPaths)
		{
			base.Location = PInvoke.GetWindowRect(hwndExplr).Location;
			if (!base.IsHandleCreated)
			{
				this.CreateHandle();
			}
			this.selectedIndex = indexCurrent;
			this.initialSelectedIndex = indexCurrent;
			this.lstPaths = lstPaths;
			TabSwitchForm.menuHeight = Graphic.ScaleBy(base.Scaling, SystemInformation.MenuHeight);
			int val = Math.Min(Config.TabSwitchItemCount, lstPaths.Count);
			int num = this.InfoAreaVisible ? this.WIDTH_INFO : 0;
			int num2 = Graphic.ScaleBy(base.Scaling, 18) + TabSwitchForm.menuHeight * (Math.Max(val, 6) + 1);
			int num3 = Graphic.ScaleBy(base.Scaling, 388) + num;
			RECT rect;
			PInvoke.GetWindowRect(hwndExplr, out rect);
			int x = rect.left + (rect.Width - num3) / 2;
			int y = rect.top + (rect.Height - num2) / 2;
			base.SuspendLayout();
			base.TopMost = true;
			base.Location = new Point(x, y);
			base.ClientSize = new Size(num3, num2);
			base.ResumeLayout();
			base.Show();
		}

		public void HideSwitcher(bool fSwitch)
		{
			this.HideSwitcherInner(false, fSwitch);
		}

		void HideSwitcherInner(bool fClickClose, bool fSwitch)
		{
			if (base.Visible)
			{
				if (this.fCompositionEnabled)
				{
					base.SetStyle(ControlStyles.OptimizedDoubleBuffer, false);
					this.fDoubleBufferRequired = true;
				}
				this.panelBusyAnimation.Visible = false;
				base.Visible = false;
				if (fSwitch && this.Switched != null)
				{
					ItemCheckEventArgs e = new ItemCheckEventArgs(fClickClose ? this.iHoveredIndex : this.selectedIndex, CheckState.Checked, CheckState.Checked);
					this.Switched(this, e);
				}
				this.TabBar = null;
			}
		}

		public int Switch(bool fShift)
		{
			this.selectedIndex += (fShift ? -1 : 1);
			this.iHoveredIndex = -1;
			if (this.selectedIndex < 0)
			{
				this.selectedIndex = this.lstPaths.Count - 1;
			}
			else if (this.selectedIndex > this.lstPaths.Count - 1)
			{
				this.selectedIndex = 0;
			}
			if (this.toolTipSwitcher.Active)
			{
				this.toolTipSwitcher.Hide(this);
			}
			base.Invalidate();
			return this.selectedIndex;
		}

		void SetCompositionState()
		{
			if (!this.fAeroDisableByUser && 0 <= PInvoke.DwmIsCompositionEnabled(out this.fCompositionEnabled) && this.fCompositionEnabled)
			{
				MARGINS margins = default(MARGINS);
				margins.cxLeftWidth = -1;
				if (0 <= PInvoke.DwmExtendFrameIntoClientArea(base.Handle, ref margins))
				{
					base.SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint, true);
					this.BackColor = Color.Black;
					this.fCompositionEnabled = (this.fDoubleBufferRequired = true);
					return;
				}
			}
			this.BackColor = SystemColors.Window;
			base.SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
		}

		public TabBarBase TabBar { get; set; }

		void DrawItems(Graphics g)
		{
			this.dicItemRcts.Clear();
			int num = this.InfoAreaVisible ? this.WIDTH_INFO : 0;
			int num2 = Graphic.ScaleBy(base.Scaling, this.fCompositionEnabled ? 2 : 6);
			int num3 = Graphic.ScaleBy(base.Scaling, this.fCompositionEnabled ? 0 : 2);
			int y = Graphic.ScaleBy(base.Scaling, 4);
			int num4 = base.ClientSize.Width - (this.InfoAreaVisible ? this.WIDTH_INFO : 0);
			int width = base.ClientSize.Width - Graphic.ScaleBy(base.Scaling, 4) - num3;
			int num5 = TabSwitchForm.menuHeight;
			int width2 = Graphic.GetSmallIconSize(base.Scaling).Width;
			int num6 = Graphic.ScaleBy(base.Scaling, 48);
			int num7 = Math.Max((num5 - width2) / 2, 0);
			int count = this.lstPaths.Count;
			int num8 = (Config.TabSwitchItemCount - 1) / 2;
			bool flag = count > Config.TabSwitchItemCount;
			int num9 = flag ? num8 : ((count - 1) / 2);
			int num10 = flag ? num8 : (count - 1 - num9);
			int num11 = 2;
			int num12 = TabSwitchForm.menuHeight + Graphic.ScaleBy(base.Scaling, 12);
			int num13 = this.selectedIndex - num9;
			if (num13 < 0)
			{
				num13 += count;
			}
			this.DrawText(g, TabSwitchForm.GetTitleText(this.lstPaths[this.selectedIndex]), new Rectangle(num3, y, width, num5), false, false, StringAlignment.Center);
			if (count < 6)
			{
				num12 += num5 * ((6 - count) / 2);
			}
			for (int i = 0; i < num9; i++)
			{
				int num14 = i + num13;
				if (num14 < 0)
				{
					num14 += count;
				}
				else if (num14 > count - 1)
				{
					num14 -= count;
				}
				Rectangle rct = new Rectangle(num2 + num, num12 + num11, Graphic.ScaleBy(base.Scaling, 24), num5);
				Rectangle rect = new Rectangle(rct.Right + Graphic.ScaleBy(base.Scaling, 12), num12 + num7, width2, width2);
				Rectangle rct2 = new Rectangle(rect.Right + Graphic.ScaleBy(base.Scaling, 12), num12 + num11, base.Width - (rect.Right + Graphic.ScaleBy(base.Scaling, 12)), num5);
				Rectangle rectangle = new Rectangle(num, num12, num4 - 8, num5);
				bool fBold = num14 == this.initialSelectedIndex;
				if (!this.fCompositionEnabled && num14 == this.iHoveredIndex)
				{
					this.DrawSelection(g, rectangle, Control.MouseButtons == MouseButtons.Left);
				}
				this.DrawText(g, (num14 + 1).ToString(), rct, false, fBold, StringAlignment.Far);
				g.DrawImage(TabSwitchForm.GetImage(this.lstPaths[num14]), rect);
				this.DrawText(g, this.lstPaths[num14].strDisplay, rct2, false, fBold, StringAlignment.Near);
				this.dicItemRcts[num14] = rectangle;
				if (this.fCompositionEnabled && num14 == this.iHoveredIndex)
				{
					this.DrawSelection(g, rectangle, true);
				}
				num12 += num5;
			}
			Rectangle rct3 = new Rectangle(num2 + num, num12 + num11, Graphic.ScaleBy(base.Scaling, 24), num5);
			Rectangle rect2 = new Rectangle(rct3.Right + Graphic.ScaleBy(base.Scaling, 12), num12 + num7, width2, width2);
			Rectangle rct4 = new Rectangle(rect2.Right + Graphic.ScaleBy(base.Scaling, 12), num12 + num11, base.Width - (rect2.Right + Graphic.ScaleBy(base.Scaling, 12)), num5);
			Rectangle rectangle2 = new Rectangle(num, num12, num4 - 8, num5);
			bool fBold2 = this.selectedIndex == this.initialSelectedIndex;
			if (!this.fCompositionEnabled)
			{
				this.DrawSelection(g, rectangle2, true);
			}
			this.DrawText(g, (this.selectedIndex + 1).ToString(), rct3, true, fBold2, StringAlignment.Far);
			g.DrawImage(TabSwitchForm.GetImage(this.lstPaths[this.selectedIndex]), rect2);
			this.DrawText(g, this.lstPaths[this.selectedIndex].strDisplay, rct4, true, fBold2, StringAlignment.Near);
			if (this.fCompositionEnabled)
			{
				this.DrawSelection(g, rectangle2, true);
			}
			this.dicItemRcts[this.selectedIndex] = rectangle2;
			num12 += num5;
			for (int j = 0; j < num10; j++)
			{
				int num15 = j + this.selectedIndex + 1;
				if (num15 < 0)
				{
					num15 += count;
				}
				else if (num15 > count - 1)
				{
					num15 -= count;
				}
				Rectangle rct5 = new Rectangle(num2 + num, num12 + num11, Graphic.ScaleBy(base.Scaling, 24), num5);
				Rectangle rect3 = new Rectangle(rct5.Right + Graphic.ScaleBy(base.Scaling, 12), num12 + num7, width2, width2);
				Rectangle rct6 = new Rectangle(rect3.Right + Graphic.ScaleBy(base.Scaling, 12), num12 + num11, base.Width - (rect3.Right + Graphic.ScaleBy(base.Scaling, 12)), num5);
				Rectangle rectangle3 = new Rectangle(num, num12, num4 - 8, num5);
				bool fBold3 = num15 == this.initialSelectedIndex;
				if (!this.fCompositionEnabled && num15 == this.iHoveredIndex)
				{
					this.DrawSelection(g, rectangle3, Control.MouseButtons == MouseButtons.Left);
				}
				this.DrawText(g, (num15 + 1).ToString(), rct5, false, fBold3, StringAlignment.Far);
				g.DrawImage(TabSwitchForm.GetImage(this.lstPaths[num15]), rect3);
				this.DrawText(g, this.lstPaths[num15].strDisplay, rct6, false, fBold3, StringAlignment.Near);
				this.dicItemRcts[num15] = rectangle3;
				if (this.fCompositionEnabled && num15 == this.iHoveredIndex)
				{
					this.DrawSelection(g, rectangle3, true);
				}
				num12 += num5;
			}
			if (this.InfoAreaVisible)
			{
				Image image = null;
				PathData pathData = this.lstPaths[this.selectedIndex];
				if (pathData.strImageKey == "folder")
				{
					image = Graphic.GetImage(string.Empty, null, SHIL.EXTRALARGE);
				}
				if (image == null)
				{
					image = Graphic.GetImage(pathData.strPath, pathData.idl, SHIL.EXTRALARGE);
				}
				if (image != null)
				{
					g.DrawImage(image, new Rectangle(Graphic.ScaleBy(base.Scaling, 18), base.ClientSize.Height / 2 - num6 - TabSwitchForm.menuHeight, num6, num6));
					image.Dispose();
				}
				if (pathData.Resolved)
				{
					this.panelBusyAnimation.Visible = false;
					string strInfo = pathData.strInfo;
					Rectangle rectangle4 = new Rectangle(Graphic.ScaleBy(base.Scaling, 12), base.ClientSize.Height / 2 - TabSwitchForm.menuHeight, num - Graphic.ScaleBy(base.Scaling, 10) - 12, base.ClientSize.Height - (TabSwitchForm.menuHeight + num6 + Graphic.ScaleBy(base.Scaling, 22) + 6));
					TextFormatFlags textFormatFlags = TextFormatFlags.EndEllipsis | TextFormatFlags.ModifyString | TextFormatFlags.NoPrefix | TextFormatFlags.WordBreak;
					if (this.fCompositionEnabled)
					{
						IntPtr hdc = g.GetHdc();
						TabSwitchForm.DrawTextOnGlass(hdc, pathData.strDisplay, this.fntMenuBold, rectangle4, 8, textFormatFlags);
						rectangle4.Offset(0, TabSwitchForm.menuHeight);
						TabSwitchForm.DrawTextOnGlass(hdc, strInfo, this.fntInfo, rectangle4, 8, textFormatFlags);
						g.ReleaseHdc(hdc);
						return;
					}
					TextRenderer.DrawText(g, pathData.strDisplay, this.fntMenuBold, rectangle4, SystemColors.ControlText, textFormatFlags);
					rectangle4.Offset(0, TabSwitchForm.menuHeight);
					TextRenderer.DrawText(g, strInfo, this.fntInfo, rectangle4, SystemColors.ControlText, textFormatFlags);
					return;
				}
				else
				{
					if (this.pdNowResolving != pathData)
					{
						this.pdNowResolving = pathData;
						QConcurrent.GetSlowTip(pathData, this);
					}
					this.panelBusyAnimation.Visible = true;
				}
			}
		}

		void DrawText(Graphics g, string text, Rectangle rct, bool fSelect, bool fBold, StringAlignment horizontalAlign)
		{
			if (this.fCompositionEnabled)
			{
				TextFormatFlags textFormatFlags = TextFormatFlags.ModifyString | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;
				switch (horizontalAlign)
				{
				case StringAlignment.Near:
					textFormatFlags |= TextFormatFlags.EndEllipsis;
					break;
				case StringAlignment.Center:
					textFormatFlags |= (TextFormatFlags.HorizontalCenter | TextFormatFlags.PathEllipsis);
					break;
				case StringAlignment.Far:
					textFormatFlags |= TextFormatFlags.Right;
					break;
				}
				IntPtr hdc = g.GetHdc();
				TabSwitchForm.DrawTextOnGlass(hdc, text, fBold ? this.fntMenuBold : this.fntMenu, rct, 8, textFormatFlags);
				g.ReleaseHdc(hdc);
				return;
			}
			TextFormatFlags textFormatFlags2 = TextFormatFlags.Default;
			switch (horizontalAlign)
			{
			case StringAlignment.Near:
				textFormatFlags2 = TextFormatFlags.EndEllipsis;
				break;
			case StringAlignment.Center:
				textFormatFlags2 = (TextFormatFlags.HorizontalCenter | TextFormatFlags.PathEllipsis);
				break;
			case StringAlignment.Far:
				textFormatFlags2 = (TextFormatFlags.EndEllipsis | TextFormatFlags.Right);
				break;
			}
			textFormatFlags2 |= (TextFormatFlags.ExpandTabs | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter);
			TextRenderer.DrawText(g, text, fBold ? this.fntMenuBold : this.fntMenu, rct, SystemColors.MenuText, textFormatFlags2);
		}

		void DrawSelection(Graphics g, Rectangle rct, bool fHot)
		{
			Graphic.DrawImageWithSizingMargin(fHot ? this.imageCache[BmpCacheKey.MenuSelectionWin7Hot] : this.imageCache[BmpCacheKey.MenuSelectionWin7], g, new Padding(3), new Rectangle(rct.X + 3, rct.Y, rct.Width - 5, rct.Height));
		}

		static void DrawTextOnGlass(IntPtr hDC, string text, Font font, Rectangle rct, int iGlowSize, TextFormatFlags dwFlags)
		{
			RECT rect = default(RECT);
			RECT rect2 = default(RECT);
			rect.left = rct.Left;
			rect.right = rct.Right;
			rect.top = rct.Top;
			rect.bottom = rct.Bottom;
			rect2.left = 4;
			rect2.top = 0;
			rect2.right = rect.Width - 4;
			rect2.bottom = rect.Height;
			IntPtr intPtr = PInvoke.CreateCompatibleDC(hDC);
			if (intPtr != IntPtr.Zero)
			{
				BITMAPINFO bitmapinfo = default(BITMAPINFO);
				bitmapinfo.bmiHeader.biSize = Marshal.SizeOf(typeof(BITMAPINFOHEADER));
				bitmapinfo.bmiHeader.biWidth = rect.Width;
				bitmapinfo.bmiHeader.biHeight = -rect.Height;
				bitmapinfo.bmiHeader.biPlanes = 1;
				bitmapinfo.bmiHeader.biBitCount = 32;
				bitmapinfo.bmiHeader.biCompression = 0;
				IntPtr intPtr3;
				IntPtr intPtr2 = PInvoke.CreateDIBSection(intPtr, ref bitmapinfo, 0U, out intPtr3, IntPtr.Zero, 0U);
				if (intPtr2 != IntPtr.Zero)
				{
					IntPtr hgdiobj = PInvoke.SelectObject(intPtr, intPtr2);
					IntPtr intPtr4 = font.ToHfont();
					IntPtr hgdiobj2 = PInvoke.SelectObject(intPtr, intPtr4);
					VisualStyleRenderer visualStyleRenderer = new VisualStyleRenderer(VisualStyleElement.Window.Caption.Active);
					DTTOPTS dttopts = default(DTTOPTS);
					dttopts.dwSize = Marshal.SizeOf(typeof(DTTOPTS));
					dttopts.dwFlags = 10240U;
					dttopts.iGlowSize = iGlowSize;
					PInvoke.DrawThemeTextEx(visualStyleRenderer.Handle, intPtr, 0, 0, text, -1, dwFlags, ref rect2, ref dttopts);
					PInvoke.BitBlt(hDC, rect.left, rect.top, rect.Width, rect.Height, intPtr, 0, 0, 13369376U);
					PInvoke.SelectObject(intPtr, hgdiobj);
					PInvoke.SelectObject(intPtr, hgdiobj2);
					PInvoke.DeleteObject(intPtr2);
					PInvoke.DeleteObject(intPtr4);
				}
				PInvoke.DeleteDC(intPtr);
			}
		}

		static Image GetImage(PathData pathData)
		{
			string key = pathData.strImageKey;
			if (!Graphic.ImageList.Images.ContainsKey(key))
			{
				key = Graphic.GetImageKey(pathData.strPath, null, null, null, Graphic.ImageList, true);
			}
			return Graphic.ImageList.Images[key];
		}

		static string GetTitleText(PathData pathData)
		{
			if (PathString.IsNamespace(pathData.strPath))
			{
				return pathData.strDisplay;
			}
			return pathData.strPath;
		}

		bool InfoAreaVisible
		{
			get
			{
				return true;
			}
		}

		int selectedIndex;

		int initialSelectedIndex;

		List<PathData> lstPaths = new List<PathData>();

		bool fCompositionEnabled;

		bool fAeroDisableByUser;

		bool fDoubleBufferRequired;

		Dictionary<int, Rectangle> dicItemRcts = new Dictionary<int, Rectangle>();

		int iHoveredIndex = -1;

		PathData pdNowResolving;

		static int menuHeight;

		const int MINHEIGHTITEM = 6;
	}
}
