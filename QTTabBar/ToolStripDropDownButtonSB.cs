using System;
using System.Drawing;
using System.Windows.Forms;
using QTPlugin;

namespace QTTabBarLib
{
	class ToolStripDropDownButtonSB : ToolStripDropDownButton, IItemWithDetailInfo, ICommandButton
	{
		public ToolStripDropDownButtonSB()
		{
			this.Initialize();
		}

		public ToolStripDropDownButtonSB(CommandButtonInfo cbi) : base(cbi.DisplayText)
		{
			this.ButtonInfo = cbi;
			this.Initialize();
		}

		protected void Initialize()
		{
			base.ImageScaling = ToolStripItemImageScaling.None;
		}

		protected bool OwnerIsVertical
		{
			get
			{
				return base.Owner != null && base.Owner.Orientation == Orientation.Vertical;
			}
		}

		protected override Point DropDownLocation
		{
			get
			{
				Point dropDownLocation = base.DropDownLocation;
				if (dropDownLocation != Point.Empty && this.HasDropDownItems)
				{
					ToolStrip owner = base.Owner;
					if (owner != null && !Screen.FromPoint(owner.PointToScreen(this.Bounds.Location)).Bounds.Contains(dropDownLocation))
					{
						dropDownLocation.X = owner.PointToScreen(this.Bounds.Location).X - base.DropDown.Width;
					}
				}
				return dropDownLocation;
			}
		}

		public override Size GetPreferredSize(Size constrainingSize)
		{
			int fullTextWidth;
			Size preferredSize = ToolStripRendererHelper.GetPreferredSize(base.GetPreferredSize(constrainingSize), this, out fullTextWidth);
			this.FullTextWidth = fullTextWidth;
			return preferredSize;
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			CommandButtonInfo buttonInfo = this.ButtonInfo;
			bool contextMenued = this.ContextMenued;
			bool fDragImage = false;
			IObjectWithDpi objectWithDpi = base.Owner as IObjectWithDpi;
			if (!ToolStripRendererHelper.OnPaintToolStripButtonCore(e, this, buttonInfo, contextMenued, fDragImage, (objectWithDpi != null) ? objectWithDpi.Scaling : DpiManager.SystemScaling))
			{
				base.OnPaint(e);
			}
			this.ContextMenued = false;
		}

		public virtual void SetExtraButtonSize(int iconSize, bool fVertical)
		{
			this.IconSize = iconSize;
			this.ExtraButtonSize = 10;
			if (iconSize == 24)
			{
				this.ExtraButtonSize = 12;
				return;
			}
			if (iconSize == 32)
			{
				this.ExtraButtonSize = 14;
				return;
			}
			if (iconSize == 48)
			{
				this.ExtraButtonSize = 16;
				return;
			}
			if (iconSize > 48)
			{
				this.ExtraButtonSize = (int)((double)iconSize * 0.3);
			}
		}

		public int IconSize { get; protected set; }

		public int ExtraButtonSize { get; protected set; }

		public Rectangle ExtraBounds
		{
			get
			{
				if (this.OwnerIsVertical)
				{
					return new Rectangle(0, base.Height - this.ExtraButtonSize, base.Width, this.ExtraButtonSize);
				}
				if (!QEnvironment.RightToLeft)
				{
					return new Rectangle(base.Width - this.ExtraButtonSize, 0, this.ExtraButtonSize, base.Height);
				}
				return new Rectangle(0, 0, this.ExtraButtonSize, base.Height);
			}
		}

		public virtual bool UseLargeArrow
		{
			get
			{
				return this.IconSize >= 48;
			}
		}

		public string Details { get; set; }

		public CommandButtonInfo ButtonInfo { get; set; }

		public IPluginClient PluginClient { get; set; }

		public bool ContextMenued { get; set; }

		public int FullTextWidth { get; set; }
	}
}
