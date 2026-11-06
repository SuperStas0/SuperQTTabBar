using System;
using System.IO;
using System.Security.Cryptography;

namespace QTTabBarLib
{
	static class CasualEncryptor
	{
		public static void EncryptStream(Stream streamIn, Stream streamOut, string password)
		{
			using (AesManaged aesManaged = new AesManaged())
			{
				aesManaged.BlockSize = 128;
				aesManaged.KeySize = 128;
				aesManaged.Mode = CipherMode.CBC;
				aesManaged.Padding = PaddingMode.PKCS7;
				byte[] array = new byte[16];
				new RNGCryptoServiceProvider().GetNonZeroBytes(array);
				byte[] bytes = new Rfc2898DeriveBytes(password, array, 1000).GetBytes(16);
				aesManaged.Key = bytes;
				aesManaged.IV = array;
				streamOut.Write(array, 0, 16);
				using (CryptoStream cryptoStream = new CryptoStream(streamOut, aesManaged.CreateEncryptor(aesManaged.Key, aesManaged.IV), CryptoStreamMode.Write))
				{
					byte[] buffer = new byte[4096];
					streamIn.Seek(0L, SeekOrigin.Begin);
					int count;
					while ((count = streamIn.Read(buffer, 0, 4096)) > 0)
					{
						cryptoStream.Write(buffer, 0, count);
					}
				}
			}
		}

		public static void DecryptStream(Stream streamIn, Stream streamOut, string password)
		{
			streamIn.Seek(0L, SeekOrigin.Begin);
			using (AesManaged aesManaged = new AesManaged())
			{
				aesManaged.BlockSize = 128;
				aesManaged.KeySize = 128;
				aesManaged.Mode = CipherMode.CBC;
				aesManaged.Padding = PaddingMode.PKCS7;
				byte[] array = new byte[16];
				if (16 != streamIn.Read(array, 0, 16))
				{
					throw new InvalidDataException("streamIn.Length");
				}
				aesManaged.IV = array;
				byte[] bytes = new Rfc2898DeriveBytes(password, array, 1000).GetBytes(16);
				aesManaged.Key = bytes;
				using (CryptoStream cryptoStream = new CryptoStream(streamIn, aesManaged.CreateDecryptor(aesManaged.Key, aesManaged.IV), CryptoStreamMode.Read))
				{
					byte[] buffer = new byte[4096];
					int count;
					while ((count = cryptoStream.Read(buffer, 0, 4096)) > 0)
					{
						streamOut.Write(buffer, 0, count);
					}
					streamOut.Seek(0L, SeekOrigin.Begin);
				}
			}
		}
	}
}
