using System;
using System.IO;

namespace QTTabBarLib
{
	sealed class InterruptableFileStream : Stream
	{
		public InterruptableFileStream(string path, Func<IFileReadReporter, bool> callbackCancel, IFileReadReporter reporter)
		{
			this.fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
			this.path = path;
			long length = this.fs.Length;
			this.fEnoughSize = (length > 2097152L);
			this.callbackCancel = callbackCancel;
			this.reporter = reporter;
			if (this.reporter != null)
			{
				this.reporter.FileSize = length;
			}
		}

		protected override void Dispose(bool disposing)
		{
			if (this.fs != null)
			{
				this.fs.Dispose();
			}
			this.callbackCancel = null;
			base.Dispose(disposing);
		}

		public override bool CanRead
		{
			get
			{
				return this.fs.CanRead;
			}
		}

		public override bool CanSeek
		{
			get
			{
				return this.fs.CanSeek;
			}
		}

		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		public override void Flush()
		{
		}

		public override long Length
		{
			get
			{
				return this.fs.Length;
			}
		}

		public override long Position
		{
			get
			{
				return this.fs.Position;
			}
			set
			{
				this.fs.Position = value;
			}
		}

		public override int Read(byte[] buffer, int offset, int count)
		{
			if (this.fEnoughSize)
			{
				this.lCounter += (long)count;
				if (this.lCounter >= this.lCallbackInterval)
				{
					this.lCounter = 0L;
					if (this.callbackCancel != null && this.callbackCancel(this.reporter))
					{
						this.fAborted = true;
						return 0;
					}
				}
			}
			return this.fs.Read(buffer, offset, count);
		}

		public override long Seek(long offset, SeekOrigin origin)
		{
			return this.fs.Seek(offset, origin);
		}

		public override void SetLength(long value)
		{
		}

		public override void Write(byte[] buffer, int offset, int count)
		{
		}

		public bool IsAborted
		{
			get
			{
				return this.fAborted;
			}
		}

		public string Path
		{
			get
			{
				return this.path;
			}
		}

		public IFileReadReporter Reporter
		{
			get
			{
				return this.reporter;
			}
		}

		const long MIN_REPORTSIZE = 2097152L;

		FileStream fs;

		Func<IFileReadReporter, bool> callbackCancel;

		IFileReadReporter reporter;

		string path;

		long lCallbackInterval = 409600L;

		long lCounter;

		bool fEnoughSize;

		bool fAborted;
	}
}
