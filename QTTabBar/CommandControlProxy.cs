using System;
using System.Drawing;

namespace QTTabBarLib
{
	abstract class CommandControlProxy
	{
		public abstract ICommandControlOwner CommandControlOwner { get; }

		public abstract ExplorerManager ExplorerManager { get; }

		public abstract Size MinSize { get; set; }

		public abstract Size MaxSize { get; set; }

		public abstract IntPtr Explorer { get; }

		public abstract CommandBarType BarType { get; }

		public abstract void OnGotFocus();

		public abstract bool Shrunken { get; }

		public abstract int RestoreHeight { get; set; }

		public abstract int Height { get; set; }

		public abstract void RefreshRebar();

		public abstract bool HostedByThirdViewBar { get; }
	}
}
