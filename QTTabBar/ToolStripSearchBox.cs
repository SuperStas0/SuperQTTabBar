using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using QTPlugin;

namespace QTTabBarLib
{
	sealed class ToolStripSearchBox : ToolStripControlHost, IItemWithDetailInfo, ICommandButton, IToolStripControlHostMouseEvents
	{
		public event EventHandler ResizeComplete;

		public event EventHandler Escaped;

		public event EventHandler SearchComplete;

		public event EventHandler AutoCompleteSourceUpdated;

		public event CancelEventHandler SearchStart;

		public ToolStripSearchBox(int toolBarHeight, bool fLocked, int tbWidth, IContainer container, bool fInNightMode = false) : base(ToolStripSearchBox.CreateControlInstance(toolBarHeight, tbWidth, fInNightMode))
		{
			base.AutoSize = false;
			this.Padding = ((toolBarHeight > 16) ? new Padding(12, 0, 0, 0) : new Padding(12, 0, 0, 0));
			this.textBox = (TextBox)base.Control;
			this.fLocked = fLocked;
			this.container = container;
			this.autoCompleteSource = new QAutoCompleteSource("SearchBox", 0);
			this.autoCompleteSource.Saved += this.autoCompleteSource_Saved;
			this.textBox.AutoCompleteMode = AutoCompleteMode.Suggest;
			this.textBox.AutoCompleteCustomSource = this.autoCompleteSource;
			this.textBox.AutoCompleteSource = AutoCompleteSource.CustomSource;
		}

		static Control CreateControlInstance(int toolBarHeight, int tbWidth, bool fInNightMode)
		{
			BanneredTextBox banneredTextBox = new BanneredTextBox();
			if (fInNightMode)
			{
				banneredTextBox.BorderStyle = BorderStyle.FixedSingle;
			}
			banneredTextBox.ImeMode = ImeMode.NoControl;
			banneredTextBox.MaxLength = 512;
			banneredTextBox.Size = new Size(tbWidth, (toolBarHeight > 16) ? 24 : 18);
			using (Font iconTitleFont = SystemFonts.IconTitleFont)
			{
				banneredTextBox.Font = new Font(iconTitleFont.FontFamily, (toolBarHeight > 16) ? 9f : 8.25f);
			}
			return banneredTextBox;
		}

		protected override void OnMouseEnter(EventArgs e)
		{
			ToolStripEx toolStripEx = base.Owner as ToolStripEx;
			if (toolStripEx == null || !toolStripEx.Frozen)
			{
				this.fMouseEntered = true;
			}
			base.OnMouseEnter(e);
		}

		protected override void OnMouseMove(MouseEventArgs e)
		{
			if (!this.fLocked)
			{
				if (this.IsMouseOnTheFarEdge(e.Location))
				{
					if (this.textBox.Cursor != Cursors.VSplit)
					{
						this.textBox.Cursor = Cursors.VSplit;
					}
				}
				else
				{
					this.textBox.Cursor = null;
				}
				if (this.fResizing && 32 <= e.X && e.X <= 1024)
				{
					int val = 1024;
					ToolStrip owner = base.Owner;
					if (owner != null && !owner.Disposing && !(owner is ToolStripOverflow))
					{
						val = owner.DisplayRectangle.Width - this.Bounds.X - 24;
					}
					base.Width = Math.Min(e.X + 12, val);
				}
			}
			base.OnMouseMove(e);
		}

		protected override void OnMouseDown(MouseEventArgs e)
		{
			if (!this.fLocked && this.IsMouseOnTheFarEdge(e.Location) && e.Button == MouseButtons.Left)
			{
				this.StartDrag(true);
			}
			base.OnMouseDown(e);
		}

		protected override void OnMouseUp(MouseEventArgs mevent)
		{
			if (!this.fLocked)
			{
				this.StartDrag(false);
			}
			base.OnMouseUp(mevent);
		}

		protected override void OnMouseLeave(EventArgs e)
		{
			if (this.fMouseEntered)
			{
				this.fResizing = false;
				base.Invalidate();
			}
			base.OnMouseLeave(e);
		}

		void StartDrag(bool fStart)
		{
			this.fResizing = fStart;
			if (!fStart && this.ResizeComplete != null)
			{
				this.ResizeComplete(this, EventArgs.Empty);
			}
		}

		bool IsMouseOnTheFarEdge(Point pnt)
		{
			return pnt.X > base.Width - 18;
		}

		protected override void OnSubscribeControlEvents(Control control)
		{
			if (control != null)
			{
				control.GotFocus += this.HandleGotFocus;
				control.LostFocus += this.HandleLostFocus;
				control.TextChanged += this.HandleTextChanged;
				control.KeyDown += this.HandleKeyDown;
				control.MouseDown += this.HandleMouseDown;
				control.MouseEnter += this.HandleMouseEnter;
				control.MouseLeave += this.HandleMouseLeave;
				control.MouseMove += this.HandleMouseMove;
				control.MouseUp += this.HandleMouseUp;
			}
		}

		protected override void OnUnsubscribeControlEvents(Control control)
		{
			if (control != null)
			{
				control.GotFocus -= this.HandleGotFocus;
				control.LostFocus -= this.HandleLostFocus;
				control.TextChanged -= this.HandleTextChanged;
				control.KeyDown -= this.HandleKeyDown;
				control.MouseDown -= this.HandleMouseDown;
				control.MouseEnter -= this.HandleMouseEnter;
				control.MouseLeave -= this.HandleMouseLeave;
				control.MouseMove -= this.HandleMouseMove;
				control.MouseUp -= this.HandleMouseUp;
			}
		}

		protected override void OnLostFocus(EventArgs e)
		{
			this.fResizing = false;
			base.OnLostFocus(e);
		}

		protected override void OnTextChanged(EventArgs e)
		{
			if (!this.fSuppressTextChangeEvent)
			{
				base.OnTextChanged(e);
				if (this.Text.StartsWith("/") && (this.Text.Length < 3 || !this.Text.EndsWith("/")))
				{
					return;
				}
				if (this.timerTextChanged == null)
				{
					this.timerTextChanged = new Timer(this.container);
					this.timerTextChanged.Interval = 250;
					this.timerTextChanged.Tick += this.timerTextChanged_Tick;
				}
				this.timerTextChanged.Enabled = false;
				this.timerTextChanged.Enabled = true;
			}
		}

		protected override void OnKeyDown(KeyEventArgs e)
		{
			if (e.KeyData == Keys.Return)
			{
				if (this.Text.Length > 0)
				{
					this.startSearchCore();
					if (!this.autoCompleteSource.Contains(this.Text))
					{
						this.autoCompleteSource.Add(this.Text);
					}
				}
				e.Handled = true;
			}
			else if (e.KeyData == Keys.Escape)
			{
				if (this.Escaped != null)
				{
					this.Escaped(this, EventArgs.Empty);
				}
				e.Handled = true;
			}
			else if (e.KeyData == (Keys.RButton | Keys.MButton | Keys.Back | Keys.Space | Keys.Shift))
			{
				this.autoCompleteSource.Remove(this.textBox.Text);
			}
			base.OnKeyDown(e);
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			base.OnPaint(e);
			if (this.fMouseEntered && !this.NoGrip)
			{
				ToolStripRendererHelper.DrawGrip(e, this, 12);
			}
		}

		public bool NoGrip { get; set; }

		public void RefreshText()
		{
			this.fSuppressTextChangeEvent = true;
			this.textBox.Clear();
			this.fSuppressTextChangeEvent = false;
		}

		public void SelectAll()
		{
			this.textBox.SelectAll();
		}

		public void RefreshAutoCompleteSource()
		{
			this.autoCompleteSource.Load();
		}

		public void ClearAutoCompleteSource()
		{
			this.autoCompleteSource.Clear();
		}

		public void SetTextWithoutEvent(string str)
		{
			this.fSuppressTextChangeEvent = true;
			this.textBox.Text = str;
			this.fSuppressTextChangeEvent = false;
		}

		public bool HostedByView { get; set; }

		void startSearchCore()
		{
			if (this.SearchStart != null)
			{
				CancelEventArgs cancelEventArgs = new CancelEventArgs();
				this.SearchStart(this, cancelEventArgs);
				if (!cancelEventArgs.Cancel)
				{
					if (this.timerSearchComplete == null)
					{
						this.timerSearchComplete = new Timer(this.container);
						this.timerSearchComplete.Interval = 300;
						this.timerSearchComplete.Tick += this.timerSearchComplete_Tick;
					}
					this.timerSearchComplete.Enabled = false;
					this.timerSearchComplete.Enabled = true;
				}
			}
		}

		void timerTextChanged_Tick(object sender, EventArgs e)
		{
			this.timerTextChanged.Enabled = false;
			this.startSearchCore();
		}

		void timerSearchComplete_Tick(object sender, EventArgs e)
		{
			this.timerSearchComplete.Enabled = false;
			if (!this.timerTextChanged.Enabled && this.SearchComplete != null)
			{
				this.SearchComplete(this, EventArgs.Empty);
			}
		}

		void autoCompleteSource_Saved(object sender, EventArgs e)
		{
			if (this.AutoCompleteSourceUpdated != null)
			{
				this.AutoCompleteSourceUpdated(this, EventArgs.Empty);
			}
		}

		void HandleKeyDown(object sender, KeyEventArgs e)
		{
			this.OnKeyDown(e);
		}

		void HandleTextChanged(object sender, EventArgs e)
		{
			this.OnTextChanged(e);
		}

		void HandleGotFocus(object sender, EventArgs e)
		{
			this.OnGotFocus(e);
		}

		void HandleLostFocus(object sender, EventArgs e)
		{
			this.OnLostFocus(e);
		}

		void HandleMouseEnter(object sender, EventArgs e)
		{
			this.OnMouseEnter(e);
		}

		void HandleMouseDown(object sender, MouseEventArgs e)
		{
			this.OnMouseDown(this.TranslateEventArgs(e));
		}

		void HandleMouseMove(object sender, MouseEventArgs e)
		{
			this.OnMouseMove(this.TranslateEventArgs(e));
		}

		void HandleMouseUp(object sender, MouseEventArgs e)
		{
			this.OnMouseUp(this.TranslateEventArgs(e));
		}

		void HandleMouseLeave(object sender, EventArgs e)
		{
			Point pt = this.TranslateScreenToItemCoords(Control.MousePosition);
			if (!new Rectangle(Point.Empty, this.Size).InflateBy(0, -2, 0, -2).Contains(pt))
			{
				this.OnMouseLeave(e);
			}
		}

		MouseEventArgs TranslateEventArgs(MouseEventArgs e)
		{
			Point point = this.TranslateScreenToItemCoords(base.Control.PointToScreen(e.Location));
			return new MouseEventArgs(e.Button, e.Clicks, point.X, point.Y, e.Delta);
		}

		public void RaiseMouseEnter()
		{
			this.OnMouseEnter(EventArgs.Empty);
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

		const int MAXWIDTH = 1024;

		const int MINWIDTH = 32;

		const int RESIZING_GRIPWIDTH = 18;

		const int RESIZING_GRIPWIDTH_OUTER = 8;

		const int DRAG_GRIPWIDTH = 12;

		const int TBSIZE_LARGE = 24;

		const int TBSIZE_SMALL = 18;

		const int INTERVAL_SEARCHSTART = 250;

		const int INTERVAL_REARRANGE = 300;

		TextBox textBox;

		Timer timerTextChanged;

		Timer timerSearchComplete;

		QAutoCompleteSource autoCompleteSource;

		bool fSuppressTextChangeEvent;

		bool fResizing;

		bool fLocked;

		bool fMouseEntered;

		IContainer container;
	}
}
