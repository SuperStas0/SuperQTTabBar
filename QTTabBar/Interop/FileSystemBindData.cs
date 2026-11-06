using System;
using System.IO;

namespace QTTabBarLib.Interop
{
	sealed class FileSystemBindData : IFileSystemBindData
	{
		public FileSystemBindData(string path, FileAttributes attributes)
		{
			this.fd.cFileName = path;
			this.fd.dwFileAttributes = attributes;
		}

		public int SetFindData(ref WIN32_FIND_DATA pfd)
		{
			this.fd = pfd;
			return 0;
		}

		public int GetFindData(out WIN32_FIND_DATA pfd)
		{
			pfd = this.fd;
			return 0;
		}

		WIN32_FIND_DATA fd;

		public const string STR_FILE_SYS_BIND_DATA = "File System Bind Data";
	}
}
