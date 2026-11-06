using System;
using System.Drawing;
using System.Windows.Forms;
using QTPlugin;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class ToolStripTrackBar : ToolStripControlHost, IItemWithDetailInfo, ICommandButton
	{
		public event EventHandler ValueChanged;

		public ToolStripTrackBar(string text) : base(new TrackBar())
		{
			TrackBar trackBar = (TrackBar)base.Control;
			trackBar.MaximumSize = Graphic.ScaleBy(DpiManager.SystemScaling, new Size(80, 24));
			trackBar.Maximum = 255;
			trackBar.Minimum = 20;
			trackBar.Value = 255;
			trackBar.SmallChange = 15;
			trackBar.LargeChange = 26;
			trackBar.TickFrequency = 26;
			PInvoke.SetWindowLongPtr(trackBar.Handle, GWL.STYLE, PInvoke.Ptr_OP_OR(PInvoke.GetWindowLongPtr(trackBar.Handle, GWL.STYLE), 4096U));
			this.Text = text;
		}

		public int Value
		{
			get
			{
				return ((TrackBar)base.Control).Value;
			}
		}

		public void SetValueWithoutEvent(int value)
		{
			TrackBar trackBar = (TrackBar)base.Control;
			if (trackBar.Minimum <= value && value <= trackBar.Maximum)
			{
				this.fSuppressEvent = true;
				trackBar.Value = value;
				this.fSuppressEvent = false;
			}
		}

		protected override void OnSubscribeControlEvents(Control control)
		{
			TrackBar trackBar = control as TrackBar;
			if (trackBar != null)
			{
				trackBar.ValueChanged += this.OnValueChange;
			}
			base.OnSubscribeControlEvents(control);
		}

		protected override void OnUnsubscribeControlEvents(Control control)
		{
			TrackBar trackBar = control as TrackBar;
			if (trackBar != null)
			{
				trackBar.ValueChanged -= this.OnValueChange;
			}
			base.OnUnsubscribeControlEvents(control);
		}

		void OnValueChange(object sender, EventArgs e)
		{
			if (!this.fSuppressEvent && this.ValueChanged != null)
			{
				this.ValueChanged(this, e);
			}
		}

		public string Details { get; set; }

		public CommandButtonInfo ButtonInfo { get; set; }

		public IPluginClient PluginClient { get; set; }

		public bool ContextMenued { get; set; }

		public int FullTextWidth
		{
			get
			{
				return base.Width;
			}
			set
			{
			}
		}

		bool fSuppressEvent;

		const int DRAG_GRIPWIDTH = 6;
	}
}
