using System;

namespace QTTabBarLib
{
	sealed class QMediaEventArgs : EventArgs
	{
		public QMediaEventArgs(string path)
		{
			this.Path = path;
		}

		public QMediaEventArgs(string path, Exception ex)
		{
			this.Path = path;
			this.Exception = ex;
		}

		public string Path { get; set; }

		public Exception Exception { get; set; }

		public bool Paused { get; set; }
	}
}
