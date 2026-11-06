using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class ToolStripTextBoxLabel : ToolStripTextBox, IItemWithDetailInfo
	{
		public event CancelEventHandler NameChanged;

		public ToolStripTextBoxLabel()
		{
			if (QEnvironment.RightToLeft)
			{
				base.TextBox.RightToLeft = RightToLeft.Yes;
			}
			this.textBoxWindowSubclass = new WindowSubclass(base.TextBox.Handle, new WindowSubclass.SubclassingProcedure(this.textBoxSubclassProc));
		}

		public ToolStripTextBoxLabel(string labelText) : this()
		{
			string text = labelText.Replace("&&", string.Empty).ToLower();
			int num = text.IndexOf("&");
			if (num != -1 && num < text.Length - 1)
			{
				this.mnemomic = text[num + 1];
			}
			this.Text = (this.strLabelText = MenuUtility.RemoveAmps(labelText));
		}

		protected override void OnSubscribeControlEvents(Control control)
		{
			TextBox textBox = control as TextBox;
			if (textBox != null)
			{
				textBox.GotFocus += this.TextBox_GotFocus;
				textBox.LostFocus += this.TextBox_LostFocus;
				textBox.MouseEnter += this.TextBox_MouseEnter;
				textBox.MouseLeave += this.TextBox_MouseLeave;
			}
			base.OnSubscribeControlEvents(control);
		}

		protected override void OnUnsubscribeControlEvents(Control control)
		{
			TextBox textBox = control as TextBox;
			if (textBox != null)
			{
				textBox.GotFocus -= this.TextBox_GotFocus;
				textBox.LostFocus -= this.TextBox_LostFocus;
				textBox.MouseEnter -= this.TextBox_MouseEnter;
				textBox.MouseLeave -= this.TextBox_MouseLeave;
			}
			base.OnUnsubscribeControlEvents(control);
		}

		public void SetTextToEdit(string textToEdit)
		{
			this.strTextToEidt = textToEdit;
		}

		public void SetMenuItem(string textToEdit, ToolStripMenuItem tsmi)
		{
			this.strTextToEidt = textToEdit;
			this.Text = textToEdit;
			this.tsmi = tsmi;
			base.ImageKey = this.tsmi.ImageKey;
			this.rctImage = ReflectionUtil.ImageRectangle(tsmi);
		}

		public byte[] IDL { get; set; }

		protected override void Dispose(bool disposing)
		{
			if (this.textBoxWindowSubclass != null)
			{
				this.textBoxWindowSubclass.ReleaseHandleAsync();
				this.textBoxWindowSubclass = null;
			}
			base.Dispose(disposing);
		}

		protected override bool ProcessCmdKey(ref Message m, Keys keyData)
		{
			if (this.Focused)
			{
				if (keyData == Keys.Down || keyData == Keys.Up)
				{
					if (this.tsmi != null && this.NameChanged != null && this.strTextToEidt != this.Text && this.Text.Length > 0)
					{
						CancelEventArgs cancelEventArgs = new CancelEventArgs();
						this.NameChanged(this, cancelEventArgs);
						if (cancelEventArgs.Cancel)
						{
							return true;
						}
					}
					ToolStripItem nextItem = base.Parent.GetNextItem(this, (keyData == Keys.Down) ? ArrowDirection.Down : ArrowDirection.Up);
					if (nextItem != null)
					{
						ToolStripMenuItem toolStripMenuItem = this.tsmi;
						ToolStrip parent = base.Parent;
						base.Parent.Focus();
						if (toolStripMenuItem != null && parent != null && keyData == Keys.Up)
						{
							nextItem = parent.GetNextItem(toolStripMenuItem, ArrowDirection.Up);
							if (nextItem != null)
							{
								nextItem.Select();
							}
						}
						else
						{
							nextItem.Select();
						}
						return true;
					}
				}
				else
				{
					if (keyData == Keys.Return)
					{
						if (this.NameChanged != null && this.Text.Length > 0)
						{
							if (this.strTextToEidt != this.Text)
							{
								CancelEventArgs cancelEventArgs2 = new CancelEventArgs();
								this.NameChanged(this, cancelEventArgs2);
								if (!cancelEventArgs2.Cancel)
								{
									if (this.tsmi != null)
									{
										this.Vanish(false);
									}
									else
									{
										this.strTextToEidt = base.TextBox.Text;
									}
								}
							}
							else
							{
								this.Vanish(true);
							}
						}
						return true;
					}
					if (keyData == Keys.Escape)
					{
						if (this.tsmi != null)
						{
							this.Vanish(true);
							return true;
						}
					}
					else if (keyData == Keys.F2 && this.tsmi != null && Config.Bool(Scts.ViewF2ChangeTextSelection) && this.Text.Length > 0)
					{
						int num = this.Text.LastIndexOf(".");
						if (num != -1)
						{
							int num2 = base.SelectionStart;
							int num3 = num2 + base.SelectionLength;
							if (num2 == 0 && num3 == num)
							{
								num3 = (num2 = num);
							}
							else if (num2 == num3 && num3 == num)
							{
								num2 = num + 1;
								num3 = this.Text.Length;
							}
							else if (num2 == num + 1 && num3 == this.Text.Length)
							{
								num2 = 0;
								num3 = base.TextLength;
							}
							else if (num2 == 0 && num3 == this.Text.Length)
							{
								num2 = 0;
								num3 = 0;
							}
							else
							{
								num2 = 0;
								num3 = num;
							}
							base.SelectionStart = num2;
							base.SelectionLength = num3 - num2;
						}
					}
				}
			}
			return base.ProcessCmdKey(ref m, keyData);
		}

		bool textBoxSubclassProc(ref Message msg)
		{
			if (msg.Msg == 133)
			{
				IntPtr windowDC = PInvoke.GetWindowDC(msg.HWnd);
				try
				{
					Graphic.FillRectangleRTL(windowDC, this.BackColor, new Rectangle(Point.Empty, base.TextBox.Size), QEnvironment.RightToLeft, false);
					using (Graphics graphics = Graphics.FromHdcInternal(windowDC))
					{
						using (Pen pen = new Pen((this.fMouseOver || (base.Enabled && this.Focused)) ? Color.Gray : this.BackColor))
						{
							graphics.DrawRectangle(pen, 0, 0, base.TextBox.Width - 1, base.TextBox.Height - 1);
						}
					}
				}
				finally
				{
					PInvoke.ReleaseDC(msg.HWnd, windowDC);
				}
				msg.Result = IntPtr.Zero;
				return true;
			}
			return false;
		}

		void TextBox_GotFocus(object sender, EventArgs e)
		{
			this.Text = this.strTextToEidt;
		}

		void TextBox_LostFocus(object sender, EventArgs e)
		{
			if (this.tsmi != null)
			{
				this.Vanish(true);
				return;
			}
			this.Text = this.strLabelText;
		}

		void TextBox_MouseEnter(object sender, EventArgs e)
		{
			this.fMouseOver = true;
		}

		void TextBox_MouseLeave(object sender, EventArgs e)
		{
			this.fMouseOver = false;
			if (!this.Focused)
			{
				base.Invalidate();
			}
		}

		void Vanish(bool fRaiseEvent)
		{
			ToolStripMenuItem toolStripMenuItem = this.tsmi;
			this.tsmi = null;
			this.rctImage = Rectangle.Empty;
			if (toolStripMenuItem != null)
			{
				ToolStripDropDown toolStripDropDown = base.Owner as ToolStripDropDown;
				if (toolStripDropDown != null)
				{
					int index = toolStripDropDown.Items.IndexOf(this);
					toolStripDropDown.SuspendLayout();
					toolStripDropDown.Items.RemoveAt(index);
					toolStripDropDown.Items.Insert(index, toolStripMenuItem);
					toolStripDropDown.ResumeLayout();
				}
			}
			if (fRaiseEvent && this.NameChanged != null)
			{
				this.NameChanged(this, new CancelEventArgs(true));
			}
		}

		public void Commit()
		{
			if (this.tsmi != null)
			{
				if (this.NameChanged != null && this.Text.Length > 0 && this.strTextToEidt != this.Text)
				{
					CancelEventArgs cancelEventArgs = new CancelEventArgs();
					this.NameChanged(this, cancelEventArgs);
					if (!cancelEventArgs.Cancel)
					{
						this.Vanish(false);
						return;
					}
				}
				this.Vanish(true);
			}
		}

		public ToolStripMenuItem ToolStripMenuItem
		{
			get
			{
				return this.tsmi;
			}
		}

		public Rectangle ImageRectangle
		{
			get
			{
				return this.rctImage;
			}
		}

		public string Details { get; set; }

		public bool IsMnemonic(char charCode)
		{
			return this.mnemomic == charCode;
		}

		public static int GetLeftMargin(float scaling)
		{
			if (QEnvironment.RightToLeft)
			{
				MenuRenderingMode mode = RendererProvider.Mode;
				if (mode != MenuRenderingMode.WindowsXP)
				{
					return Graphic.SelectValueByScaling<int>(scaling, 0, 1, 3);
				}
				return Graphic.SelectValueByScaling<int>(scaling, 6, 7, 9);
			}
			else
			{
				switch (RendererProvider.Mode)
				{
				case MenuRenderingMode.Windows7:
				case MenuRenderingMode.Windows8:
					if (QEnvironment.IsWindows10AndLater)
					{
						return Graphic.SelectValueByScaling<int>(scaling, 0, 3, 6);
					}
					if (!QEnvironment.IsWindows8)
					{
						return Graphic.SelectValueByScaling<int>(scaling, 0, 3, 6);
					}
					return Graphic.SelectValueByScaling<int>(scaling, 0, 3, 6);
				case MenuRenderingMode.WindowsXP:
					if (QEnvironment.IsWindows10AndLater)
					{
						return Graphic.SelectValueByScaling<int>(scaling, -6, -5, -4);
					}
					if (!QEnvironment.IsWindows8)
					{
						return Graphic.SelectValueByScaling<int>(scaling, -6, -5, -4);
					}
					return Graphic.SelectValueByScaling<int>(scaling, -6, -5, -4);
				case MenuRenderingMode.Net:
					if (QEnvironment.IsWindows10AndLater)
					{
						return Graphic.SelectValueByScaling<int>(scaling, 0, 1, 2);
					}
					if (!QEnvironment.IsWindows8)
					{
						return Graphic.SelectValueByScaling<int>(scaling, 0, 1, 2);
					}
					return Graphic.SelectValueByScaling<int>(scaling, 0, 1, 2);
				case MenuRenderingMode.Windows10:
					if (QEnvironment.IsWindows10AndLater)
					{
						return Graphic.SelectValueByScaling<int>(scaling, 1, 3, 10);
					}
					if (!QEnvironment.IsWindows8)
					{
						return Graphic.SelectValueByScaling<int>(scaling, 5, 9, 14);
					}
					return Graphic.SelectValueByScaling<int>(scaling, 5, 9, 14);
				default:
					throw new Exception();
				}
			}
		}

		string strTextToEidt;

		string strLabelText;

		bool fMouseOver;

		WindowSubclass textBoxWindowSubclass;

		ToolStripMenuItem tsmi;

		Rectangle rctImage;

		public char mnemomic;
	}
}
