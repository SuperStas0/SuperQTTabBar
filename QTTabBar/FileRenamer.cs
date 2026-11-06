using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class FileRenamer
	{
		public FileRenamer(FileOperationProxy fileOperationProxy, IWin32Window parentWindow)
		{
			this.fileOperationProxy = fileOperationProxy;
			this.ownerWindow = parentWindow;
			this.progressSink = new FileOperationProgressSink(false);
			this.progressSink.Site = OperationLogger.LogSite.Renamer;
		}

		public void FetchTargets(FileRenameCommand command)
		{
			command.CreateRegex();
			command.FetchedItems = null;
			command.UnfetchedItems = new List<FileRenameTargetInfo>();
			FileRenameMode mode = command.Mode;
			if (mode != FileRenameMode.Replace)
			{
				if (mode != FileRenameMode.List)
				{
					return;
				}
				if (command.Regex != null)
				{
					Task.Factory.StartNew(delegate()
					{
						try
						{
							FileRenamer __4__this = this;
							int num = this.FindID + 1;
							__4__this.FindID = num;
							int num2 = num;
							List<FileRenameTargetInfo> list = new List<FileRenameTargetInfo>();
							int num3 = 0;
							bool fRemoveOldExt = FileRenamerHelper.NamesContainExtension(command.Names);
							List<FileRenameTargetInfo> list2 = (from fsi in this.CreateCurrentSources(command.SelectionScope)
							select new FileRenameTargetInfo(fsi)).ToList<FileRenameTargetInfo>();
							list2.StableSort<FileRenameTargetInfo>();
							foreach (FileRenameTargetInfo fileRenameTargetInfo in list2)
							{
								if (num2 != this.FindID)
								{
									command.Canceled = true;
									throw new OperationCanceledException();
								}
								if (command.Regex.IsMatch(fileRenameTargetInfo.Name))
								{
									if (command.Names.Count > num3)
									{
										list.Add(fileRenameTargetInfo);
										if (string.IsNullOrEmpty(command.Names[num3]))
										{
											fileRenameTargetInfo.Skipped = true;
										}
										else
										{
											if (command.UseRegex)
											{
												fileRenameTargetInfo.NewName = FileRenamer.CreateSubstitutedNameForList(fileRenameTargetInfo.Name, command.Names[num3], PathString.GetExtension(fileRenameTargetInfo.Path), command);
											}
											else if (command.PreserveExt)
											{
												fileRenameTargetInfo.NewName = FileOperationHelper.BuildName(command.Names[num3], PathString.GetExtension(fileRenameTargetInfo.Path), fRemoveOldExt);
											}
											else
											{
												fileRenameTargetInfo.NewName = command.Names[num3];
											}
											fileRenameTargetInfo.Invalid = !PathString.IsValidFileName(fileRenameTargetInfo.NewName);
										}
										num3++;
									}
									else
									{
										fileRenameTargetInfo.Excluded = true;
										command.UnfetchedItems.Add(fileRenameTargetInfo);
									}
								}
								else
								{
									fileRenameTargetInfo.Filtered = true;
									fileRenameTargetInfo.Excluded = true;
									command.UnfetchedItems.Add(fileRenameTargetInfo);
								}
							}
							command.FetchedItems = list;
							command.UnfetchedItems.StableSort<FileRenameTargetInfo>();
						}
						catch (Exception)
						{
						}
						command.FetchCallback(command);
					});
					return;
				}
				command.FetchCallback(command);
				return;
			}
			else
			{
				if (command.Regex != null)
				{
					Task.Factory.StartNew(delegate()
					{
						try
						{
							FileRenamer __4__this = this;
							int num = this.FindID + 1;
							__4__this.FindID = num;
							int num2 = num;
							List<FileRenameTargetInfo> list = new List<FileRenameTargetInfo>();
							List<FileRenameTargetInfo> list2 = new List<FileRenameTargetInfo>();
							foreach (FileSystemInfo fileSystemInfo in this.CreateCurrentSources(command.SelectionScope))
							{
								if (num2 != this.FindID)
								{
									command.Canceled = true;
									throw new OperationCanceledException();
								}
								if (command.Subfolder)
								{
									DirectoryInfo directoryInfo = fileSystemInfo as DirectoryInfo;
									if (directoryInfo != null)
									{
										this.FetchTargetsSubDirectory(directoryInfo, 0, command, num2, list);
									}
								}
								if (FileRenamer.IsTarget(fileSystemInfo, command) && command.Regex.IsMatch(fileSystemInfo.Name))
								{
									list2.Add(new FileRenameTargetInfo(fileSystemInfo));
								}
								else
								{
									command.UnfetchedItems.Add(new FileRenameTargetInfo(fileSystemInfo)
									{
										Excluded = true
									});
								}
							}
							if (command.Subfolder && command.Consecutive && command.ConsecutivePerFolder)
							{
								list2.StableSort<FileRenameTargetInfo>();
								command.UnfetchedItems.StableSort<FileRenameTargetInfo>();
								int start = command.Start;
								foreach (FileRenameTargetInfo fileRenameTargetInfo in list2)
								{
									fileRenameTargetInfo.NewName = FileRenamer.CreateSubstitutedName(fileRenameTargetInfo.Name, command, ref start);
									fileRenameTargetInfo.Invalid = !PathString.IsValidFileName(fileRenameTargetInfo.NewName);
								}
							}
							list.AddRange(list2);
							command.FetchedItems = list;
						}
						catch (Exception)
						{
						}
						command.FetchCallback(command);
					});
					return;
				}
				command.FetchCallback(command);
				return;
			}
		}

		void FetchTargetsSubDirectory(DirectoryInfo di, int depth, FileRenameCommand command, int id, List<FileRenameTargetInfo> lstTargets)
		{
			if (command.Depth != 0 && ++depth > command.Depth)
			{
				return;
			}
			try
			{
				if ((di.Attributes & FileAttributes.ReparsePoint) != (FileAttributes)0)
				{
					using (ShellItem shellItem = new ShellItem(new ReparsePoint(di.FullName).TargetPath, IntPtr.Zero, ResolveOption.Silent, 200))
					{
						if (!shellItem.Available)
						{
							return;
						}
					}
				}
				List<FileRenameTargetInfo> list = new List<FileRenameTargetInfo>();
				IEnumerable<FileSystemInfo> enumerable2;
				if (!command.Targets.HasFlag(FileRenameTargets.File))
				{
					IEnumerable<FileSystemInfo> enumerable = di.EnumerateDirectories();
					enumerable2 = enumerable;
				}
				else
				{
					enumerable2 = di.EnumerateFileSystemInfos();
				}
				foreach (FileSystemInfo fileSystemInfo in enumerable2)
				{
					if (id != this.FindID)
					{
						throw new OperationCanceledException();
					}
					DirectoryInfo directoryInfo = fileSystemInfo as DirectoryInfo;
					if (directoryInfo != null)
					{
						this.FetchTargetsSubDirectory(directoryInfo, depth, command, id, lstTargets);
					}
					if (FileRenamer.IsTarget(fileSystemInfo, command) && command.Regex.IsMatch(fileSystemInfo.Name))
					{
						list.Add(new FileRenameTargetInfo(fileSystemInfo));
					}
				}
				if (command.Subfolder && command.Consecutive && command.ConsecutivePerFolder)
				{
					list.StableSort<FileRenameTargetInfo>();
					int start = command.Start;
					foreach (FileRenameTargetInfo fileRenameTargetInfo in list)
					{
						fileRenameTargetInfo.NewName = FileRenamer.CreateSubstitutedName(fileRenameTargetInfo.Name, command, ref start);
						fileRenameTargetInfo.Invalid = !PathString.IsValidFileName(fileRenameTargetInfo.NewName);
					}
				}
				lstTargets.AddRange(list);
			}
			catch (DirectoryNotFoundException)
			{
			}
			catch (IOException)
			{
			}
			catch
			{
			}
		}

		public bool Rename(FileRenameCommand command)
		{
			IFileOperation fileOperation = null;
			List<ShellItem> list = new List<ShellItem>();
			int dwCookie = 0;
			this.progressSink.InitializeLog();
			try
			{
				command.CreateRegex();
				if (command.Regex == null)
				{
					return false;
				}
				fileOperation = ShellMethods.CreateFileOperation();
				fileOperation.SetOwnerWindow(this.ownerWindow.Handle);
				fileOperation.SetOperationFlags(FileRenamer.MakeOperationFlags(command.Collision));
				fileOperation.Advise(this.progressSink, out dwCookie);
				List<FileRenameTargetInfo> list2 = new List<FileRenameTargetInfo>();
				foreach (FileSystemInfo fileSystemInfo in this.CreateCurrentSources(command.SelectionScope))
				{
					if (command.Subfolder)
					{
						DirectoryInfo directoryInfo = fileSystemInfo as DirectoryInfo;
						if (directoryInfo != null)
						{
							this.RenameSubDirectory(directoryInfo, 0, command);
						}
					}
					if (FileRenamer.IsTarget(fileSystemInfo, command) && command.Regex.IsMatch(fileSystemInfo.Name))
					{
						list2.Add(new FileRenameTargetInfo(fileSystemInfo));
					}
				}
				int start = command.Start;
				int num = 0;
				if (command.Consecutive)
				{
					list2.StableSort<FileRenameTargetInfo>();
				}
				foreach (FileRenameTargetInfo fileRenameTargetInfo in list2)
				{
					string text = FileRenamer.CreateSubstitutedName(fileRenameTargetInfo.Name, command, ref start);
					if (PathString.IsValidFileName(text))
					{
						if (!(fileRenameTargetInfo.Name != text))
						{
							continue;
						}
						ShellItem shellItem = new ShellItem(fileRenameTargetInfo.Path);
						list.Add(shellItem);
						IShellItem comObject = shellItem.ComObject;
						if (comObject != null && MCR.SUCCEEDED(fileOperation.RenameItem(comObject, text, null)))
						{
							num++;
							continue;
						}
					}
					this.progressSink.IncrementFailure();
				}
				if (num > 0)
				{
					fileOperation.PerformOperations();
					bool flag;
					fileOperation.GetAnyOperationsAborted(out flag);
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				if (fileOperation != null)
				{
					fileOperation.Unadvise(dwCookie);
					Marshal.ReleaseComObject(fileOperation);
				}
				foreach (ShellItem shellItem2 in list)
				{
					shellItem2.Dispose();
				}
			}
			return true;
		}

		void RenameSubDirectory(DirectoryInfo di, int depth, FileRenameCommand command)
		{
			if (command.Depth != 0 && ++depth > command.Depth)
			{
				return;
			}
			IFileOperation fileOperation = null;
			List<ShellItem> list = new List<ShellItem>();
			int dwCookie = 0;
			try
			{
				fileOperation = ShellMethods.CreateFileOperation();
				fileOperation.SetOwnerWindow(this.ownerWindow.Handle);
				fileOperation.SetOperationFlags(FileRenamer.MakeOperationFlags(command.Collision));
				fileOperation.Advise(this.progressSink, out dwCookie);
				List<FileRenameTargetInfo> list2 = new List<FileRenameTargetInfo>();
				IEnumerable<FileSystemInfo> enumerable2;
				if (!command.Targets.HasFlag(FileRenameTargets.File))
				{
					IEnumerable<FileSystemInfo> enumerable = di.EnumerateDirectories();
					enumerable2 = enumerable;
				}
				else
				{
					enumerable2 = di.EnumerateFileSystemInfos();
				}
				foreach (FileSystemInfo fileSystemInfo in enumerable2)
				{
					DirectoryInfo directoryInfo = fileSystemInfo as DirectoryInfo;
					if (directoryInfo != null)
					{
						this.RenameSubDirectory(directoryInfo, depth, command);
					}
					if (FileRenamer.IsTarget(fileSystemInfo, command) && command.Regex.IsMatch(fileSystemInfo.Name))
					{
						list2.Add(new FileRenameTargetInfo(fileSystemInfo));
					}
				}
				int start = command.Start;
				int num = 0;
				if (command.Consecutive)
				{
					list2.StableSort<FileRenameTargetInfo>();
				}
				foreach (FileRenameTargetInfo fileRenameTargetInfo in list2)
				{
					string text = FileRenamer.CreateSubstitutedName(fileRenameTargetInfo.Name, command, ref start);
					if (PathString.IsValidFileName(text))
					{
						if (!(fileRenameTargetInfo.Name != text))
						{
							continue;
						}
						ShellItem shellItem = new ShellItem(fileRenameTargetInfo.Path);
						list.Add(shellItem);
						IShellItem comObject = shellItem.ComObject;
						if (comObject != null && MCR.SUCCEEDED(fileOperation.RenameItem(comObject, text, null)))
						{
							num++;
							continue;
						}
					}
					this.progressSink.IncrementFailure();
				}
				if (num > 0)
				{
					fileOperation.PerformOperations();
					bool flag;
					fileOperation.GetAnyOperationsAborted(out flag);
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				if (fileOperation != null)
				{
					fileOperation.Unadvise(dwCookie);
					Marshal.ReleaseComObject(fileOperation);
				}
				foreach (ShellItem shellItem2 in list)
				{
					shellItem2.Dispose();
				}
			}
		}

		public bool RenameSequential(Dictionary<string, FileRenameTargetInfo> dicTarget, FileRenameCommand command)
		{
			IFileOperation fileOperation = null;
			List<ShellItem> list = new List<ShellItem>();
			int dwCookie = 0;
			this.progressSink.InitializeLog();
			try
			{
				command.CreateRegex();
				if (command.Regex == null)
				{
					return false;
				}
				fileOperation = ShellMethods.CreateFileOperation();
				fileOperation.SetOwnerWindow(this.ownerWindow.Handle);
				fileOperation.SetOperationFlags(FileRenamer.MakeOperationFlags(command.Collision));
				fileOperation.Advise(this.progressSink, out dwCookie);
				int num = 0;
				foreach (FileSystemInfo fileSystemInfo in this.CreateCurrentSources(command.SelectionScope))
				{
					if (command.Subfolder)
					{
						DirectoryInfo directoryInfo = fileSystemInfo as DirectoryInfo;
						if (directoryInfo != null)
						{
							this.RenameSubDirectorySequentially(directoryInfo, command.Regex, 0, dicTarget, command);
						}
					}
					FileRenameTargetInfo fileRenameTargetInfo;
					if (FileRenamer.IsTarget(fileSystemInfo, command) && command.Regex.IsMatch(fileSystemInfo.Name) && dicTarget.TryGetValue(fileSystemInfo.FullName, out fileRenameTargetInfo))
					{
						if (PathString.IsValidFileName(fileRenameTargetInfo.NewName))
						{
							if (!(fileSystemInfo.Name != fileRenameTargetInfo.NewName))
							{
								continue;
							}
							ShellItem shellItem = new ShellItem(fileRenameTargetInfo.Path);
							list.Add(shellItem);
							IShellItem comObject = shellItem.ComObject;
							if (comObject != null && MCR.SUCCEEDED(fileOperation.RenameItem(comObject, fileRenameTargetInfo.NewName, null)))
							{
								num++;
								continue;
							}
						}
						this.progressSink.IncrementFailure();
					}
				}
				if (num > 0)
				{
					fileOperation.PerformOperations();
					bool flag;
					fileOperation.GetAnyOperationsAborted(out flag);
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				if (fileOperation != null)
				{
					fileOperation.Unadvise(dwCookie);
					Marshal.ReleaseComObject(fileOperation);
				}
				foreach (ShellItem shellItem2 in list)
				{
					shellItem2.Dispose();
				}
			}
			return true;
		}

		void RenameSubDirectorySequentially(DirectoryInfo di, Regex re, int depth, Dictionary<string, FileRenameTargetInfo> dicTarget, FileRenameCommand options)
		{
			if (options.Depth != 0 && ++depth > options.Depth)
			{
				return;
			}
			IFileOperation fileOperation = null;
			List<ShellItem> list = new List<ShellItem>();
			int dwCookie = 0;
			try
			{
				fileOperation = ShellMethods.CreateFileOperation();
				fileOperation.SetOwnerWindow(this.ownerWindow.Handle);
				fileOperation.SetOperationFlags(FileRenamer.MakeOperationFlags(options.Collision));
				fileOperation.Advise(this.progressSink, out dwCookie);
				int num = 0;
				IEnumerable<FileSystemInfo> enumerable2;
				if (!options.Targets.HasFlag(FileRenameTargets.File))
				{
					IEnumerable<FileSystemInfo> enumerable = di.EnumerateDirectories();
					enumerable2 = enumerable;
				}
				else
				{
					enumerable2 = di.EnumerateFileSystemInfos();
				}
				foreach (FileSystemInfo fileSystemInfo in enumerable2)
				{
					string fullName = fileSystemInfo.FullName;
					DirectoryInfo directoryInfo = fileSystemInfo as DirectoryInfo;
					if (directoryInfo != null)
					{
						this.RenameSubDirectorySequentially(directoryInfo, re, depth, dicTarget, options);
					}
					FileRenameTargetInfo fileRenameTargetInfo;
					if (FileRenamer.IsTarget(fileSystemInfo, options) && re.IsMatch(fileSystemInfo.Name) && dicTarget.TryGetValue(fileSystemInfo.FullName, out fileRenameTargetInfo))
					{
						if (PathString.IsValidFileName(fileRenameTargetInfo.NewName))
						{
							if (!(fileSystemInfo.Name != fileRenameTargetInfo.NewName))
							{
								continue;
							}
							ShellItem shellItem = new ShellItem(fileRenameTargetInfo.Path);
							list.Add(shellItem);
							IShellItem comObject = shellItem.ComObject;
							if (comObject != null && MCR.SUCCEEDED(fileOperation.RenameItem(comObject, fileRenameTargetInfo.NewName, null)))
							{
								num++;
								continue;
							}
						}
						this.progressSink.IncrementFailure();
					}
				}
				if (num > 0)
				{
					fileOperation.PerformOperations();
					bool flag;
					fileOperation.GetAnyOperationsAborted(out flag);
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				if (fileOperation != null)
				{
					fileOperation.Unadvise(dwCookie);
					Marshal.ReleaseComObject(fileOperation);
				}
				foreach (ShellItem shellItem2 in list)
				{
					shellItem2.Dispose();
				}
			}
		}

		public bool RenameByList(FileRenameCommand command)
		{
			this.progressSink.InitializeLog();
			command.CreateRegex();
			List<FileRenameTargetInfo> list = (from fsi in this.CreateCurrentSources(command.SelectionScope)
			select new FileRenameTargetInfo(fsi)).ToList<FileRenameTargetInfo>();
			list.StableSort<FileRenameTargetInfo>();
			int num = 0;
			List<string> list2 = new List<string>();
			List<string> list3 = new List<string>();
			foreach (FileRenameTargetInfo fileRenameTargetInfo in list)
			{
				if (command.Names.Count <= num)
				{
					break;
				}
				if (command.Regex.IsMatch(fileRenameTargetInfo.Name))
				{
					if (fileRenameTargetInfo.Name != fileRenameTargetInfo.NewName)
					{
						list2.Add(fileRenameTargetInfo.Path);
						list3.Add(FileRenamer.CreateSubstitutedNameForList(fileRenameTargetInfo.Name, command.Names[num], PathString.GetExtension(fileRenameTargetInfo.Path), command));
					}
					num++;
				}
			}
			if (list2.Count > 0)
			{
				FileOperationHelper.RenameMultiple(list2.ToArray(), list3.ToArray(), command.PreserveExt, FileOperationCollision.Confirm, this.ownerWindow.Handle, this.progressSink);
			}
			return true;
		}

		public bool RenameItem(FileRenameTargetInfo fti, FileRenameCommand command)
		{
			this.progressSink.InitializeLog();
			return FileOperationHelper.RenameMultiple(fti.Path.AsArray<string>(), fti.NewName.AsArray<string>(), command.PreserveExt, command.Collision, this.ownerWindow.Handle, this.progressSink);
		}

		public static bool IsTarget(FileSystemInfo fsi, FileRenameCommand command)
		{
			return command.Targets.HasFlag(FileRenameTargets.Folder | FileRenameTargets.File) || (command.Targets.HasFlag(FileRenameTargets.Folder) && fsi is DirectoryInfo) || (command.Targets.HasFlag(FileRenameTargets.File) && fsi is FileInfo);
		}

		public static bool IsTarget(FileSystemInfo fsi, FileRenameTargets targets)
		{
			return targets.HasFlag(FileRenameTargets.Folder | FileRenameTargets.File) || (targets.HasFlag(FileRenameTargets.Folder) && fsi is DirectoryInfo) || (targets.HasFlag(FileRenameTargets.File) && fsi is FileInfo);
		}

		public void Undo()
		{
			this.fileOperationProxy.Undo();
		}

		public void Cancel()
		{
			this.FindID += 100;
		}

		public static string CreateSubstitutedName(string name, FileRenameCommand command, ref int num)
		{
			string text = command.ReplaceString;
			if (!command.UseRegex)
			{
				text = text.Replace("$", "$$");
			}
			if (command.Consecutive)
			{
				int num2 = num;
				num += command.Increment;
				Match match;
				while ((match = RegexLib.ConsecutiveToken.Match(text)).Success)
				{
					text = RegexLib.ConsecutiveToken.Replace(text, num2.ToString("D" + match.Length.ToString()), 1);
				}
			}
			else
			{
				text = text.Replace("?", string.Empty);
			}
			return FileRenamer.CaseCharacter(command.Regex.Replace(name, text));
		}

		public static string CreateSubstitutedNameForList(string name, string nameNew, string ext, FileRenameCommand command)
		{
			MatchCollection matches = command.Regex.Matches(name);
			string text = RegexLib.ListRenameTokens.Replace(nameNew, delegate(Match m)
			{
				string value = m.Groups[1].Value;
				if (value == "_")
				{
					return name;
				}
				if (value == "x")
				{
					return PathString.GetExtension(name).Replace(".", string.Empty);
				}
				if (value == "w")
				{
					return PathString.GetFileNameWithoutExtension(name);
				}
				int num;
				if (int.TryParse(value, out num) && matches.Count > 0)
				{
					return matches[0].Groups[num].Value;
				}
				string value2 = m.Groups[2].Value;
				if (!string.IsNullOrEmpty(value2))
				{
					if (matches.Count > 0)
					{
						return matches[0].Groups[value2].Value;
					}
					return string.Empty;
				}
				else
				{
					int num2;
					if (!int.TryParse(m.Groups[3].Value, out num) || !int.TryParse(m.Groups[4].Value, out num2))
					{
						return string.Empty;
					}
					num--;
					if (-1 < num && num < matches.Count && -1 < num2 && num2 < matches[num].Groups.Count)
					{
						return matches[num].Groups[num2].Value;
					}
					return string.Empty;
				}
			});
			text = FileRenamer.CaseCharacter(text);
			if (command.PreserveExt)
			{
				return FileOperationHelper.BuildName(text, ext, true);
			}
			return text;
		}

		static string CaseCharacter(string str)
		{
			return RegexLib.ListRenameTokens2Pass.Replace(str, delegate(Match m)
			{
				string value = m.Groups[2].Value;
				if (!string.IsNullOrEmpty(value))
				{
					return value.ToLower();
				}
				string value2 = m.Groups[3].Value;
				if (!string.IsNullOrEmpty(value2))
				{
					return value2.ToUpper();
				}
				string value3 = m.Groups[4].Value;
				if (!string.IsNullOrEmpty(value3))
				{
					string[] array = value3.Split(new char[]
					{
						' ',
						'_',
						','
					});
					for (int i = 0; i < array.Length; i++)
					{
						if (array[i].Length > 0)
						{
							array[i] = array[i][0].ToString().ToUpper() + array[i].Substring(1).ToLower();
						}
					}
					return string.Join(" ", array);
				}
				return string.Empty;
			});
		}

		public static int MakeOperationFlags(FileOperationCollision collision)
		{
			int num = 576;
			if (collision == FileOperationCollision.Rename)
			{
				return num | 8;
			}
			if (collision != FileOperationCollision.KeepNewer)
			{
				return num;
			}
			return num | 4194304 | 1024;
		}

		public IEnumerable<FileSystemInfo> CreateCurrentSources(bool fSelection)
		{
			try
			{
				if (fSelection)
				{
					List<FileSystemInfo> list = new List<FileSystemInfo>();
					foreach (string text in this.fileOperationProxy.GetSelection())
					{
						DirectoryInfo directoryInfo = new DirectoryInfo(text);
						if (directoryInfo.Exists)
						{
							list.Add(directoryInfo);
						}
						else
						{
							list.Add(new FileInfo(text));
						}
					}
					return list;
				}
				DirectoryInfo directoryInfo2 = new DirectoryInfo(this.Path);
				if (directoryInfo2.Exists)
				{
					return directoryInfo2.EnumerateFileSystemInfos();
				}
			}
			catch
			{
			}
			return Enumerable.Empty<FileSystemInfo>();
		}

		public string Path { get; set; }

		public long Success
		{
			get
			{
				return this.progressSink.Success;
			}
		}

		public long Failure
		{
			get
			{
				return this.progressSink.Failure;
			}
		}

		public long Skipped
		{
			get
			{
				return this.progressSink.Skipped;
			}
		}

		public TargetView TargetView
		{
			get
			{
				return this.fileOperationProxy.TargetView;
			}
			set
			{
				this.fileOperationProxy.TargetView = value;
			}
		}

		FileOperationProxy fileOperationProxy;

		FileOperationProgressSink progressSink;

		IWin32Window ownerWindow;

		volatile int FindID;
	}
}
