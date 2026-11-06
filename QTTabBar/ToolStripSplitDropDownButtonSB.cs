using System;
using System.Drawing;
using System.Windows.Forms;

namespace QTTabBarLib
{
	sealed class ToolStripSplitDropDownButtonSB : ToolStripDropDownButtonSB
	{
		public event EventHandler CheckedChanged;

		public event EventHandler ButtonClick;

		public ToolStripSplitDropDownButtonSB(CommandButtonInfo cbi) : base(cbi)
		{
			this.ButtonEnabled = true;
			this.DropDownButtonEnabled = true;
		}

		protected override void OnMouseDown(MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left && this.ButtonBounds.Contains(e.Location))
			{
				if (this.ButtonEnabled)
				{
					if (this.HasDropDownItems && base.DropDown.Visible)
					{
						base.DropDown.Close(ToolStripDropDownCloseReason.CloseCalled);
					}
					this.ButtonPressed = true;
					base.Invalidate();
				}
				return;
			}
			if (this.DropDownButtonEnabled)
			{
				base.OnMouseDown(e);
			}
		}

		protected override void OnMouseMove(MouseEventArgs e)
		{
			ToolStripSplitDropDownButtonSB.ItemPart itemPart = this.ButtonBounds.Contains(e.Location) ? ToolStripSplitDropDownButtonSB.ItemPart.Button : ToolStripSplitDropDownButtonSB.ItemPart.DropDownButton;
			if (itemPart != this.previousItemPart)
			{
				this.previousItemPart = itemPart;
				base.Invalidate();
			}
			base.OnMouseMove(e);
		}

		protected override void OnMouseLeave(EventArgs e)
		{
			this.previousItemPart = ToolStripSplitDropDownButtonSB.ItemPart.None;
			this.ButtonPressed = false;
			base.Invalidate();
			base.OnMouseLeave(e);
		}

		protected override void OnMouseUp(MouseEventArgs e)
		{
			if (this.ButtonPressed)
			{
				this.ButtonPressed = false;
				base.Invalidate();
				if (this.ButtonBounds.Contains(e.Location))
				{
					this.OnButtonClick();
				}
				return;
			}
			base.OnMouseUp(e);
		}

		protected override void OnClick(EventArgs e)
		{
		}

		void OnButtonClick()
		{
			ToolStripEx toolStripEx = base.Owner as ToolStripEx;
			if (toolStripEx != null)
			{
				toolStripEx.OnSplitButtonClick(new ToolStripItemClickedEventArgs(this));
			}
			if (this.CheckOnClick)
			{
				this.Checked = !this.Checked;
			}
			if (this.ButtonClick != null)
			{
				this.ButtonClick(this, EventArgs.Empty);
			}
		}

		public void PerformButtonClick()
		{
			if (this.ButtonEnabled)
			{
				this.OnButtonClick();
			}
		}

		public Rectangle ButtonBounds
		{
			get
			{
				if (base.OwnerIsVertical)
				{
					return new Rectangle(0, 0, base.Width, base.Height - this.DropDownButtonWidth);
				}
				if (QEnvironment.RightToLeft)
				{
					return new Rectangle(this.DropDownButtonWidth, 0, base.Width - this.DropDownButtonWidth, base.Height);
				}
				return new Rectangle(0, 0, base.Width - this.DropDownButtonWidth, base.Height);
			}
		}

		public Rectangle DropDownButtonBounds
		{
			get
			{
				if (base.OwnerIsVertical)
				{
					return new Rectangle(0, base.Height - this.DropDownButtonWidth, base.Width, this.DropDownButtonWidth);
				}
				if (QEnvironment.RightToLeft)
				{
					return new Rectangle(0, 0, this.DropDownButtonWidth, base.Height);
				}
				return new Rectangle(base.Width - this.DropDownButtonWidth, 0, this.DropDownButtonWidth, base.Height);
			}
		}

		public override void SetExtraButtonSize(int iconSize, bool fVertical)
		{
			base.SetExtraButtonSize(iconSize, fVertical);
			base.ExtraButtonSize += 4;
			if (fVertical)
			{
				base.ExtraButtonSize += 4;
			}
			this.DropDownButtonWidth = base.ExtraButtonSize;
		}

		public override bool UseLargeArrow
		{
			get
			{
				return base.IconSize >= 48;
			}
		}

		public int DropDownButtonWidth { get; set; }

		public bool Checked
		{
			get
			{
				return this.fChecked;
			}
			set
			{
				if (value != this.fChecked)
				{
					this.fChecked = value;
					base.Invalidate();
					if (this.CheckedChanged != null)
					{
						this.CheckedChanged(this, EventArgs.Empty);
					}
				}
			}
		}

		public bool ButtonEnabled
		{
			get
			{
				return this.fButtonEnabled;
			}
			set
			{
				if (this.fButtonEnabled != value)
				{
					this.fButtonEnabled = value;
					base.Invalidate();
				}
			}
		}

		public bool DropDownButtonEnabled
		{
			get
			{
				return this.fDropDownButtonEnabled;
			}
			set
			{
				if (this.fDropDownButtonEnabled != value)
				{
					this.fDropDownButtonEnabled = value;
					base.Invalidate();
				}
			}
		}

		public override bool Enabled
		{
			get
			{
				return base.Enabled;
			}
			set
			{
			}
		}

		public void InitializeDropDownClickedEvent(ToolStripItemClickedEventHandler handler)
		{
			this.dropdownClickedHandler = handler;
		}

		protected override void OnDropDownItemClicked(ToolStripItemClickedEventArgs e)
		{
			if (this.dropdownClickedHandler != null)
			{
				this.dropdownClickedHandler(base.DropDown, e);
				return;
			}
			base.OnDropDownItemClicked(e);
		}

		public bool CheckOnClick { get; set; }

		public bool UseAltImage { get; set; }

		public bool ButtonPressed { get; set; }

		public bool DropDownButtonPressed
		{
			get
			{
				return base.DropDown.Visible;
			}
		}

		public ToolStripSplitDropDownButtonSB.ItemPart CurrentItemPart
		{
			get
			{
				return this.previousItemPart;
			}
		}

		bool fChecked;

		bool fButtonEnabled;

		bool fDropDownButtonEnabled;

		ToolStripSplitDropDownButtonSB.ItemPart previousItemPart;

		ToolStripItemClickedEventHandler dropdownClickedHandler;

		internal enum ItemPart
		{
			None,
			Button,
			DropDownButton
		}
	}
}
