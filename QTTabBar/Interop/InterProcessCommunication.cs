using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Serialization.Formatters.Binary;

namespace QTTabBarLib.Interop
{
	static class InterProcessCommunication
	{
		public unsafe static IntPtr SendStringData(IntPtr hwndDest, IntPtr hwndSource, string strMsg, int data)
		{
			if (string.IsNullOrEmpty(strMsg))
			{
				strMsg = "null";
			}
			COPYDATASTRUCT* ptr = stackalloc COPYDATASTRUCT[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(COPYDATASTRUCT))];
			ptr->lpData = Marshal.StringToCoTaskMemUni(strMsg);
			ptr->cbData = (strMsg.Length + 1) * 2;
			ptr->dwData = (IntPtr)data;
			IntPtr result = PInvoke.SendMessage(hwndDest, 74, (void*)hwndSource, (void*)ptr);
			Marshal.FreeCoTaskMem(ptr->lpData);
			return result;
		}

		public unsafe static IntPtr SendSerializedData<T>(IntPtr hwnd, IntPtr hwndSource, int message, T[] arr, int dataOpt1 = 0, int dataOpt2 = 0, int dataOpt3 = 0)
		{
			if (arr == null)
			{
				return (IntPtr)(-1);
			}
			byte[] array = arr as byte[];
			if (array == null)
			{
				using (MemoryStream memoryStream = new MemoryStream())
				{
					new BinaryFormatter().Serialize(memoryStream, arr);
					array = memoryStream.ToArray();
				}
			}
			if (array == null || array.Length == 0)
			{
				return (IntPtr)(-1);
			}
			InterProcComHeader structure = new InterProcComHeader
			{
				Message = message,
				Option1 = dataOpt1,
				Option2 = dataOpt2,
				Option3 = dataOpt3
			};
			int num = Marshal.SizeOf<InterProcComHeader>(structure);
			IntPtr intPtr = Marshal.AllocCoTaskMem(num + array.Length);
			Marshal.StructureToPtr<InterProcComHeader>(structure, intPtr, false);
			Marshal.Copy(array, 0, intPtr + num, array.Length);
			COPYDATASTRUCT* ptr = stackalloc COPYDATASTRUCT[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(COPYDATASTRUCT))];
			ptr->lpData = intPtr;
			ptr->cbData = num + array.Length;
			ptr->dwData = MCR.MAKELPARAM(message, 0);
			IntPtr result = PInvoke.SendMessage(hwnd, 74, (void*)hwndSource, (void*)ptr);
			Marshal.FreeCoTaskMem(intPtr);
			return result;
		}

		public static T[] DeserializePtr<T>(IntPtr p, int size, out InterProcComHeader header)
		{
			header = default(InterProcComHeader);
			int num = Marshal.SizeOf<InterProcComHeader>(header);
			if (p != IntPtr.Zero && size > num)
			{
				header = PInvoke.PtrToStructure<InterProcComHeader>(p);
				byte[] array = new byte[size - num];
				Marshal.Copy(p + num, array, 0, size - num);
				if (typeof(T) == typeof(byte))
				{
					return array as T[];
				}
				using (MemoryStream memoryStream = new MemoryStream(array))
				{
					return new BinaryFormatter().Deserialize(memoryStream) as T[];
				}
			}
			return null;
		}
	}
}
