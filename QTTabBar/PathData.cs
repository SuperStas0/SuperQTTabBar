using System;

namespace QTTabBarLib
{
	sealed class PathData
	{
		public PathData(string strDisplay, string strPath, byte[] idl, string strImageKey)
		{
			this.strDisplay = strDisplay;
			this.strPath = strPath;
			this.idl = idl;
			this.strImageKey = strImageKey;
		}

		public string strDisplay;

		public string strPath;

		public byte[] idl;

		public string strImageKey;

		public string strInfo;

		public bool Resolving;

		public bool Resolved;

		public bool RefreshOnResolved = true;

		public bool SetTextOnResolved;
	}
}
