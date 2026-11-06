using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class ReparsePoint
	{
		public ReparsePoint(string path)
		{
			this.Path = path;
		}

		public string Path { get; set; }

		public string TargetPath
		{
			get
			{
				if (!this.fProcessed)
				{
					this.fProcessed = true;
					this.GetSubstituteName();
				}
				return this.pathTarget;
			}
		}

		public bool IsSymbolicLink { get; set; }

		public bool IsJunction { get; set; }

		public bool Absolute { get; set; }

		void GetSubstituteName()
		{
			IntPtr intPtr = PInvoke.CreateFile(this.Path, 8, 7, IntPtr.Zero, 3, 35651584, IntPtr.Zero);
			if (intPtr != W32.INVALID_HANDLE_VALUE)
			{
				try
				{
					IntPtr intPtr2 = Marshal.AllocCoTaskMem(16384);
					try
					{
						int num;
						if (PInvoke.DeviceIoControl(intPtr, W32.FSCTL_GET_REPARSE_POINT, IntPtr.Zero, 0, intPtr2, 16384, out num, IntPtr.Zero))
						{
							REPARSE_DATA_BUFFER_HEADER reparse_DATA_BUFFER_HEADER = PInvoke.PtrToStructure<REPARSE_DATA_BUFFER_HEADER>(intPtr2);
							if (MCR.IsReparseTagMicrosoft(reparse_DATA_BUFFER_HEADER.ReparseTag))
							{
								if (reparse_DATA_BUFFER_HEADER.ReparseTag == -1610612733)
								{
									this.IsJunction = true;
									this.IsSymbolicLink = false;
									this.Absolute = true;
									if (PathString.IsNetwork(this.Path))
									{
										this.pathTarget = this.Path;
									}
									else
									{
										REPARSE_DATA_BUFFER_MOUNTPOINT reparse_DATA_BUFFER_MOUNTPOINT = PInvoke.PtrToStructure<REPARSE_DATA_BUFFER_MOUNTPOINT>(intPtr2);
										byte[] array = new byte[(int)reparse_DATA_BUFFER_MOUNTPOINT.SubstituteNameLength];
										Array.Copy(reparse_DATA_BUFFER_MOUNTPOINT.PathBuffer, (int)reparse_DATA_BUFFER_MOUNTPOINT.SubstituteNameOffset, array, 0, (int)reparse_DATA_BUFFER_MOUNTPOINT.SubstituteNameLength);
										string @string = Encoding.Unicode.GetString(array);
										if (!string.IsNullOrEmpty(@string))
										{
											if (@string.StartsWith("\\??\\Volume{"))
											{
												string[] volumePathNamesForVolumeName = PInvoke.GetVolumePathNamesForVolumeName(@string);
												if (volumePathNamesForVolumeName != null && volumePathNamesForVolumeName.Length != 0)
												{
													this.pathTarget = volumePathNamesForVolumeName[0];
												}
												else
												{
													this.pathTarget = this.Path;
												}
											}
											else if (@string.StartsWith("\\??\\"))
											{
												this.pathTarget = @string.Substring(4);
											}
											else
											{
												this.pathTarget = this.Path;
											}
										}
									}
								}
								else if (reparse_DATA_BUFFER_HEADER.ReparseTag == -1610612724)
								{
									REPARSE_DATA_BUFFER_SYMBOLICLINK reparse_DATA_BUFFER_SYMBOLICLINK = PInvoke.PtrToStructure<REPARSE_DATA_BUFFER_SYMBOLICLINK>(intPtr2);
									byte[] array2 = new byte[(int)reparse_DATA_BUFFER_SYMBOLICLINK.SubstituteNameLength];
									Array.Copy(reparse_DATA_BUFFER_SYMBOLICLINK.PathBuffer, (int)reparse_DATA_BUFFER_SYMBOLICLINK.SubstituteNameOffset, array2, 0, (int)reparse_DATA_BUFFER_SYMBOLICLINK.SubstituteNameLength);
									string string2 = Encoding.Unicode.GetString(array2);
									if (!string.IsNullOrEmpty(string2))
									{
										if (string2.StartsWith("\\??\\UNC\\"))
										{
											this.pathTarget = "\\" + string2.Substring(7);
										}
										else if (string2.StartsWith("\\??\\"))
										{
											this.pathTarget = string2.Substring(4);
										}
										else
										{
											this.pathTarget = this.Path;
										}
									}
									this.IsSymbolicLink = true;
									this.Absolute = ((reparse_DATA_BUFFER_SYMBOLICLINK.Flags & 1) == 0);
								}
							}
						}
					}
					finally
					{
						Marshal.FreeCoTaskMem(intPtr2);
					}
				}
				finally
				{
					PInvoke.CloseHandle(intPtr);
				}
			}
		}

		public static bool PathIsAllowed(string path)
		{
			if (!string.IsNullOrEmpty(path) && 'a' <= path.ToLower()[0] && path.ToLower()[0] <= 'z')
			{
				DriveInfo driveInfo = new DriveInfo(path);
				if (driveInfo.IsReady)
				{
					string driveFormat = driveInfo.DriveFormat;
					if (driveFormat == "NTFS" || driveFormat == "ReFS")
					{
						return true;
					}
				}
			}
			return false;
		}

		bool fProcessed;

		string pathTarget;
	}
}
