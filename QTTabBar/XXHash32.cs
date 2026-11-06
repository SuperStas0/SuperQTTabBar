using System;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;

namespace QTTabBarLib
{
	sealed class XXHash32 : HashAlgorithm
	{
		unsafe static XXHash32()
		{
			if (BitConverter.IsLittleEndian)
			{
				XXHash32.FuncGetLittleEndianUInt32 = delegate(byte[] x, int i)
				{
					byte* ptr;
					if (x == null || x.Length == 0)
					{
						ptr = null;
					}
					else
					{
						ptr = &x[0];
					}
					return *(uint*)(ptr + i);
				};
				XXHash32.FuncGetFinalHashUInt32 = ((uint i) => (i & 255U) << 24 | (i & 65280U) << 8 | (i & 16711680U) >> 8 | (i & 4278190080U) >> 24);
				return;
			}
			XXHash32.FuncGetLittleEndianUInt32 = delegate(byte[] x, int i)
			{
				byte* ptr;
				if (x == null || x.Length == 0)
				{
					ptr = null;
				}
				else
				{
					ptr = &x[0];
				}
				return (uint)((int)ptr[i++] | (int)ptr[i++] << 8 | (int)ptr[i++] << 16 | (int)ptr[i] << 24);
			};
			XXHash32.FuncGetFinalHashUInt32 = ((uint i) => i);
		}

		public new static XXHash32 Create()
		{
			return new XXHash32();
		}

		public new static XXHash32 Create(string algName)
		{
			throw new NotSupportedException("This method is not be supported.");
		}

		public XXHash32()
		{
			this.Initialize(0U);
		}

		public XXHash32(uint seed)
		{
			this.Initialize(seed);
		}

		public uint HashUInt32
		{
			get
			{
				if (this.State != 0)
				{
					throw new InvalidOperationException("Hash computation has not yet completed.");
				}
				return this._Hash32;
			}
		}

		public uint Seed
		{
			get
			{
				return this._Seed32;
			}
			set
			{
				if (value != this._Seed32)
				{
					if (this.State != 0)
					{
						throw new InvalidOperationException("Hash computation has not yet completed.");
					}
					this._Seed32 = value;
					this.Initialize();
				}
			}
		}

		public override void Initialize()
		{
			this._ACC32_1 = this._Seed32 + 2654435761U + 2246822519U;
			this._ACC32_2 = this._Seed32 + 2246822519U;
			this._ACC32_3 = this._Seed32;
			this._ACC32_4 = this._Seed32 - 2654435761U;
		}

		protected override void HashCore(byte[] array, int ibStart, int cbSize)
		{
			if (this.State != 1)
			{
				this.State = 1;
			}
			int num = cbSize - ibStart;
			this._RemainingLength = (num & 15);
			if (cbSize >= 16)
			{
				int num2 = num - this._RemainingLength;
				do
				{
					this._ACC32_1 = XXHash32.Round32(this._ACC32_1, XXHash32.FuncGetLittleEndianUInt32(array, ibStart));
					ibStart += 4;
					this._ACC32_2 = XXHash32.Round32(this._ACC32_2, XXHash32.FuncGetLittleEndianUInt32(array, ibStart));
					ibStart += 4;
					this._ACC32_3 = XXHash32.Round32(this._ACC32_3, XXHash32.FuncGetLittleEndianUInt32(array, ibStart));
					ibStart += 4;
					this._ACC32_4 = XXHash32.Round32(this._ACC32_4, XXHash32.FuncGetLittleEndianUInt32(array, ibStart));
					ibStart += 4;
				}
				while (ibStart < num2);
			}
			this._TotalLength += (long)cbSize;
			if (this._RemainingLength != 0)
			{
				this._CurrentArray = array;
				this._CurrentIndex = ibStart;
			}
		}

		protected unsafe override byte[] HashFinal()
		{
			if (this._TotalLength >= 16L)
			{
				this._Hash32 = XXHash32.RotateLeft32_1(this._ACC32_1) + XXHash32.RotateLeft32_7(this._ACC32_2) + XXHash32.RotateLeft32_12(this._ACC32_3) + XXHash32.RotateLeft32_18(this._ACC32_4);
			}
			else
			{
				this._Hash32 = this._Seed32 + 374761393U;
			}
			this._Hash32 += (uint)this._TotalLength;
			while (this._RemainingLength >= 4)
			{
				this._Hash32 = XXHash32.RotateLeft32_17(this._Hash32 + XXHash32.FuncGetLittleEndianUInt32(this._CurrentArray, this._CurrentIndex) * 3266489917U) * 668265263U;
				this._CurrentIndex += 4;
				this._RemainingLength -= 4;
			}
			byte[] array;
			byte* ptr;
			if ((array = this._CurrentArray) == null || array.Length == 0)
			{
				ptr = null;
			}
			else
			{
				ptr = &array[0];
			}
			for (;;)
			{
				int num = this._RemainingLength;
				this._RemainingLength = num - 1;
				if (num < 1)
				{
					break;
				}
				uint hash = this._Hash32;
				int num2 = ptr;
				num = this._CurrentIndex;
				this._CurrentIndex = num + 1;
				this._Hash32 = XXHash32.RotateLeft32_11(hash + (uint)(*(num2 + num)) * 374761393U) * 2654435761U;
			}
			array = null;
			this._Hash32 = (this._Hash32 ^ this._Hash32 >> 15) * 2246822519U;
			this._Hash32 = (this._Hash32 ^ this._Hash32 >> 13) * 3266489917U;
			this._Hash32 ^= this._Hash32 >> 16;
			this._TotalLength = (long)(this.State = 0);
			return BitConverter.GetBytes(XXHash32.FuncGetFinalHashUInt32(this._Hash32));
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		static uint Round32(uint input, uint value)
		{
			return XXHash32.RotateLeft32_13(input + value * 2246822519U) * 2654435761U;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		static uint RotateLeft32_1(uint value)
		{
			return value << 1 | value >> 31;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		static uint RotateLeft32_7(uint value)
		{
			return value << 7 | value >> 25;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		static uint RotateLeft32_11(uint value)
		{
			return value << 11 | value >> 21;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		static uint RotateLeft32_12(uint value)
		{
			return value << 12 | value >> 20;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		static uint RotateLeft32_13(uint value)
		{
			return value << 13 | value >> 19;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		static uint RotateLeft32_17(uint value)
		{
			return value << 17 | value >> 15;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		static uint RotateLeft32_18(uint value)
		{
			return value << 18 | value >> 14;
		}

		void Initialize(uint seed)
		{
			this.HashSizeValue = 32;
			this._Seed32 = seed;
			this.Initialize();
		}

		const uint PRIME32_1 = 2654435761U;

		const uint PRIME32_2 = 2246822519U;

		const uint PRIME32_3 = 3266489917U;

		const uint PRIME32_4 = 668265263U;

		const uint PRIME32_5 = 374761393U;

		static readonly Func<byte[], int, uint> FuncGetLittleEndianUInt32;

		static readonly Func<uint, uint> FuncGetFinalHashUInt32;

		uint _Seed32;

		uint _ACC32_1;

		uint _ACC32_2;

		uint _ACC32_3;

		uint _ACC32_4;

		uint _Hash32;

		int _RemainingLength;

		long _TotalLength;

		int _CurrentIndex;

		byte[] _CurrentArray;
	}
}
