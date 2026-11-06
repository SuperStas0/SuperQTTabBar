using System;

namespace QTTabBarLib.Interop
{
	sealed class ShellFileOperationArgs
	{
		public ShellFileOperationArgs(bool fCopy = true, FileOperationEventHandler postOperation = null, FileOperationFinishedEventHandler operationFinished = null, OperationLogger.LogSite site = OperationLogger.LogSite.Unknown, FileOperationCollision collision = FileOperationCollision.Default)
		{
			this.Copy = fCopy;
			this.PostOperation = postOperation;
			this.OperationFinished = operationFinished;
			this.Site = site;
			this.Collision = collision;
			this.StartTime = DateTime.Now;
			this.OperationData = new OperationHashBag();
			this.PreOperation = ShellFileOperation.CheckHashOnPreMoveCallback;
		}

		public bool Copy { get; set; }

		public DateTime StartTime { get; set; }

		public OperationLogger.LogSite Site { get; set; }

		public FileOperationCollision Collision { get; set; }

		public object OperationData { get; set; }

		public FileOperationEventHandler PreOperation { get; set; }

		public FileOperationEventHandler PostOperation { get; set; }

		public FileOperationFinishedEventHandler OperationFinished { get; set; }
	}
}
