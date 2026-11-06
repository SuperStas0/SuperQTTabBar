using System;

namespace QTTabBarLib
{
	sealed class PathValidatingEventArg : EventArgs
	{
		public PathValidatingEventArg(string pathLink, string pathTarget, LinkType type)
		{
			this.LinkPath = pathLink;
			this.TargetPath = pathTarget;
			this.LinkType = type;
		}

		public string LinkPath { get; set; }

		public string TargetPath { get; set; }

		public LinkType LinkType { get; set; }

		public bool OK { get; set; }
	}
}
