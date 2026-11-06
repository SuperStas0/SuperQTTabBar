using System;
using System.Drawing;
using System.Windows.Forms;
using QTPlugin;

namespace QTTabBarLib
{
	sealed class ToolStripButtonSB : ToolStripButton, IItemWithDetailInfo, ICommandButton
	{
		public ToolStripButtonSB(CommandButtonInfo cbi) : base(cbi.DisplayText)
		{
			this.ButtonInfo = cbi;
			this.Initialize();
		}

		void Initialize()
		{
			base.ImageScaling = ToolStripItemImageScaling.None;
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

		public string Details { get; set; }

		public CommandButtonInfo ButtonInfo { get; set; }

		public IPluginClient PluginClient { get; set; }

		public bool ContextMenued { get; set; }

		public int FullTextWidth { get; set; }
	}
}
