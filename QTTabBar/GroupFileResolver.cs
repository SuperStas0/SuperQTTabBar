using System;

namespace QTTabBarLib
{
	sealed class GroupFileResolver
	{
		public GroupFileResolver(string path)
		{
			this.Path = path;
		}

		public GroupFileResolver(GroupItemInfo[] groupItemInfos)
		{
			this.GroupItemInfos = groupItemInfos;
		}

		public GroupItemInfo[] Resolve()
		{
			if (this.GroupItemInfos == null)
			{
				if (string.IsNullOrEmpty(this.Path))
				{
					return new GroupItemInfo[0];
				}
				this.GroupItemInfos = GroupItemInfo.FromNames(QGroupOpener.ReadGroupFiles(this.Path.AsArray<string>(), true, IntPtr.Zero).ToArray());
			}
			return this.GroupItemInfos;
		}

		public string Path { get; set; }

		public GroupItemInfo[] GroupItemInfos { get; set; }
	}
}
