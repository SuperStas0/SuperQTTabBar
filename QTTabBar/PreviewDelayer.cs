using System;
using System.Windows.Forms;

namespace QTTabBarLib
{
	sealed class PreviewDelayer : IDisposable
	{
		public PreviewDelayer(Action<bool> showPreview)
		{
			this.timer = new Timer();
			this.timer.Tick += this.timer_Tick;
			this.showPreview = showPreview;
		}

		public bool ShowPreview(QHitTestInfo hitTestInfo, bool fByKey, bool fNoDelay = false)
		{
			if (!this.disposed && (this.HitTestInfo == null || hitTestInfo.index != this.HitTestInfo.index))
			{
				this.timer.Stop();
				this.HitTestInfo = hitTestInfo;
				this.ByKey = fByKey;
				if (fNoDelay || Config.PreviewDelayOnView == 0)
				{
					this.showPreview(true);
				}
				else
				{
					this.timer.Interval = Config.PreviewDelayOnView;
					this.timer.Start();
				}
				return true;
			}
			return false;
		}

		public void Dispose()
		{
			if (!this.disposed)
			{
				this.disposed = true;
				this.timer.Dispose();
			}
		}

		public int Index
		{
			get
			{
				if (this.HitTestInfo != null)
				{
					return this.HitTestInfo.index;
				}
				return -1;
			}
		}

		public QHitTestInfo HitTestInfo { get; set; }

		public bool ByKey { get; set; }

		public bool Pending
		{
			get
			{
				return this.timer.Enabled;
			}
		}

		public void Clear()
		{
			this.timer.Stop();
			this.HitTestInfo = null;
		}

		public bool Cleared
		{
			get
			{
				return this.HitTestInfo == null;
			}
		}

		void timer_Tick(object sender, EventArgs e)
		{
			this.timer.Stop();
			this.showPreview(false);
		}

		Timer timer;

		Action<bool> showPreview;

		bool disposed;
	}
}
