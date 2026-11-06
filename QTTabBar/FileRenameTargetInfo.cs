using System;
using System.IO;

namespace QTTabBarLib
{
	sealed class FileRenameTargetInfo : ComparableObject<FileRenameTargetInfo>
	{
		public FileRenameTargetInfo(FileSystemInfo fsi)
		{
			this.Path = fsi.FullName;
			this.Name = fsi.Name;
			this.DirectoryName = System.IO.Path.GetDirectoryName(this.Path);
			this.NewName = string.Empty;
			this.Modified = fsi.LastWriteTime;
			this.Created = fsi.CreationTime;
			this.IsFolder = (fsi is DirectoryInfo);
			this.Size = (this.IsFolder ? -1L : ((FileInfo)fsi).Length);
			this.FileType = FileTypeCache.Get(this.Path, this.IsFolder);
		}

		public string Name { get; set; }

		public string DirectoryName { get; set; }

		public string Path { get; set; }

		public string NewName { get; set; }

		public DateTime Modified { get; set; }

		public DateTime Created { get; set; }

		public long Size { get; set; }

		public string FileType { get; set; }

		public bool IsFolder { get; set; }

		public bool Filtered { get; set; }

		public bool Excluded { get; set; }

		public bool Skipped { get; set; }

		public bool Invalid { get; set; }

		protected override int CompareCore(FileRenameTargetInfo other, int currentSort, int ascending)
		{
			if (this.Excluded)
			{
				if (!other.Excluded)
				{
					return 1;
				}
				if (this.Filtered)
				{
					if (!other.Filtered)
					{
						return 1;
					}
				}
				else if (other.Filtered)
				{
					return -1;
				}
			}
			else if (other.Excluded)
			{
				return -1;
			}
			switch (currentSort)
			{
			case 1:
				return this.NewName.CompareTo(other.NewName) * ascending;
			case 2:
				return this.DirectoryName.CompareTo(other.DirectoryName) * ascending;
			case 3:
				return this.Modified.CompareTo(other.Modified) * ascending;
			case 4:
				return this.Created.CompareTo(other.Created) * ascending;
			case 5:
				return this.Size.CompareTo(other.Size) * ascending;
			case 6:
				return (this.IsFolder ? (other.IsFolder ? 0 : -1) : (other.IsFolder ? 1 : this.FileType.CompareTo(other.FileType))) * ascending;
			default:
				return this.Name.CompareTo(other.Name) * ascending;
			}
		}
	}
}
