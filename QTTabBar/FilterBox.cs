using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace QTTabBarLib
{
	sealed class FilterBox : BanneredTextBox
	{
		public event EventHandler SearchStart;

		public event EventHandler Escaped;

		public event EventHandler AutoCompleteSourceUpdated;

		public FilterBox(IContainer container)
		{
			this.container = container;
			this.autoCompleteSource = new QAutoCompleteSource("SearchBox", 0);
			this.autoCompleteSource.Saved += this.autoCompleteSource_Saved;
			base.AutoCompleteMode = AutoCompleteMode.Suggest;
			base.AutoCompleteCustomSource = this.autoCompleteSource;
			base.AutoCompleteSource = AutoCompleteSource.CustomSource;
		}

		public void RefreshText(string str = null)
		{
			this.fSuppressTextChangeEvent = true;
			if (str != null)
			{
				this.Text = str;
			}
			else
			{
				base.Clear();
			}
			this.fSuppressTextChangeEvent = false;
		}

		public void RefreshThemeColors()
		{
			this.ForeColor = (QEnvironment.InNightMode ? ShellColors.Text : SystemColors.WindowText);
			this.BackColor = (QEnvironment.InNightMode ? ShellColors.Default : SystemColors.Window);
			if (QEnvironment.InNightMode)
			{
				base.BorderStyle = BorderStyle.FixedSingle;
				return;
			}
			base.BorderStyle = BorderStyle.Fixed3D;
		}

		public void RefreshAutoCompleteSource()
		{
			this.autoCompleteSource.Load();
		}

		public void ClearAutoCompleteSource()
		{
			this.autoCompleteSource.Clear();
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
				this.autoCompleteSource.Remove(this.Text);
			}
			base.OnKeyDown(e);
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

		void timerTextChanged_Tick(object sender, EventArgs e)
		{
			this.timerTextChanged.Enabled = false;
			this.startSearchCore();
		}

		void startSearchCore()
		{
			if (this.SearchStart != null)
			{
				this.SearchStart(this, EventArgs.Empty);
			}
		}

		void autoCompleteSource_Saved(object sender, EventArgs e)
		{
			if (this.AutoCompleteSourceUpdated != null)
			{
				this.AutoCompleteSourceUpdated(this, EventArgs.Empty);
			}
		}

		bool fSuppressTextChangeEvent;

		IContainer container;

		Timer timerTextChanged;

		QAutoCompleteSource autoCompleteSource;

		const int INTERVAL_SEARCHSTART = 250;

		const int INTERVAL_REARRANGE = 300;
	}
}
