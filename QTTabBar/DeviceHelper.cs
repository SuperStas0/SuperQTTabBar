using System;
using System.Runtime.InteropServices;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	static class DeviceHelper
	{
		public static void OpenTray(string drive)
		{
			if (PathString.IsDrive(drive) && PInvoke.mciSendString("open " + drive + " type cdaudio shareable alias qttabbar", null, 0, IntPtr.Zero) == 0)
			{
				PInvoke.mciSendString("set qttabbar door open", null, 0, IntPtr.Zero);
				PInvoke.mciSendString("close qttabbar", null, 0, IntPtr.Zero);
			}
		}

		static string MakeDevicePath(string path)
		{
			if (path != null && path.Length > 1 && (('a' <= path[0] && path[0] <= 'z') || ('A' <= path[0] && path[0] <= 'Z')) && path[1] == ':')
			{
				return "\\\\.\\" + path.Substring(0, 2);
			}
			return null;
		}

		public unsafe static STORAGE_DEVICE_NUMBER GetDeviceNumbers(string path)
		{
			string text = DeviceHelper.MakeDevicePath(path);
			if (text != null)
			{
				IntPtr intPtr = PInvoke.CreateFile(text, 0, 3, IntPtr.Zero, 3, 0, IntPtr.Zero);
				if (intPtr != W32.INVALID_HANDLE_VALUE)
				{
					try
					{
						STORAGE_DEVICE_NUMBER* ptr = stackalloc STORAGE_DEVICE_NUMBER[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(STORAGE_DEVICE_NUMBER))];
						int num;
						if (PInvoke.DeviceIoControl(intPtr, W32.IOCTL_STORAGE_GET_DEVICE_NUMBER, IntPtr.Zero, 0, (IntPtr)((void*)ptr), Marshal.SizeOf(typeof(STORAGE_DEVICE_NUMBER)), out num, IntPtr.Zero))
						{
							return *ptr;
						}
					}
					finally
					{
						PInvoke.CloseHandle(intPtr);
					}
				}
			}
			return new STORAGE_DEVICE_NUMBER
			{
				DeviceType = 21,
				DeviceNumber = -1,
				PartitionNumber = -1
			};
		}
	}
}
