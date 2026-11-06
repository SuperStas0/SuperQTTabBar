using System;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;

namespace QTTabBarLib
{
	sealed class XXHash64 : HashAlgorithm
	{
		unsafe static XXHash64()
		{
			if (BitConverter.IsLittleEndian)
			{
				XXHash64.FuncGetLittleEndianUInt32 = delegate(byte[] x, int i)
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
				XXHash64.FuncGetLittleEndianUInt64 = delegate(byte[] x, int i)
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
					return (ulong)(*(long*)(ptr + i));
				};
				XXHash64.FuncGetFinalHashUInt64 = ((ulong i) => (i & 255UL) << 56 | (i & 65280UL) << 40 | (i & 16711680UL) << 24 | (i & (ulong)-16777216) << 8 | (i & 1095216660480UL) >> 8 | (i & 280375465082880UL) >> 24 | (i & 71776119061217280UL) >> 40 | (i & 18374686479671623680UL) >> 56);
				return;
			}
			XXHash64.FuncGetLittleEndianUInt32 = delegate(byte[] x, int i)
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
			XXHash64.FuncGetLittleEndianUInt64 = delegate(byte[] x, int i)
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
				return (ulong)ptr[i++] | (ulong)ptr[i++] << 8 | (ulong)ptr[i++] << 16 | (ulong)ptr[i++] << 24 | (ulong)ptr[i++] << 32 | (ulong)ptr[i++] << 40 | (ulong)ptr[i++] << 48 | (ulong)ptr[i] << 56;
			};
			XXHash64.FuncGetFinalHashUInt64 = ((ulong i) => i);
		}

		public new static XXHash64 Create()
		{
			return new XXHash64();
		}

		public new static XXHash64 Create(string algName)
		{
			throw new NotSupportedException("This method is not be supported.");
		}

		public XXHash64()
		{
			this.Initialize(0UL);
		}

		public XXHash64(uint seed)
		{
			this.Initialize((ulong)seed);
		}

		public ulong HashUInt64
		{
			get
			{
				if (this.State != 0)
				{
					throw new InvalidOperationException("Computation has not yet completed.");
				}
				return this._Hash64;
			}
		}

		public ulong Seed
		{
			get
			{
				return this._Seed64;
			}
			set
			{
				if (value != this._Seed64)
				{
					if (this.State != 0)
					{
						throw new InvalidOperationException("Computation has not yet completed.");
					}
					this._Seed64 = value;
					this.Initialize();
				}
			}
		}

		public override void Initialize()
		{
			this._ACC64_1 = this._Seed64 + 11400714785074694791UL + 14029467366897019727UL;
			this._ACC64_2 = this._Seed64 + 14029467366897019727UL;
			this._ACC64_3 = this._Seed64;
			this._ACC64_4 = this._Seed64 - 11400714785074694791UL;
		}

		protected override void HashCore(byte[] array, int ibStart, int cbSize)
		{
			if (this.State != 1)
			{
				this.State = 1;
			}
			int num = cbSize - ibStart;
			this._RemainingLength = (num & 31);
			if (cbSize >= 32)
			{
				int num2 = num - this._RemainingLength;
				do
				{
					this._ACC64_1 = XXHash64.Round64(this._ACC64_1, XXHash64.FuncGetLittleEndianUInt64(array, ibStart));
					ibStart += 8;
					this._ACC64_2 = XXHash64.Round64(this._ACC64_2, XXHash64.FuncGetLittleEndianUInt64(array, ibStart));
					ibStart += 8;
					this._ACC64_3 = XXHash64.Round64(this._ACC64_3, XXHash64.FuncGetLittleEndianUInt64(array, ibStart));
					ibStart += 8;
					this._ACC64_4 = XXHash64.Round64(this._ACC64_4, XXHash64.FuncGetLittleEndianUInt64(array, ibStart));
					ibStart += 8;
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
			if (this._TotalLength >= 32L)
			{
				this._Hash64 = XXHash64.RotateLeft64_1(this._ACC64_1) + XXHash64.RotateLeft64_7(this._ACC64_2) + XXHash64.RotateLeft64_12(this._ACC64_3) + XXHash64.RotateLeft64_18(this._ACC64_4);
				this._Hash64 = XXHash64.MergeRound64(this._Hash64, this._ACC64_1);
				this._Hash64 = XXHash64.MergeRound64(this._Hash64, this._ACC64_2);
				this._Hash64 = XXHash64.MergeRound64(this._Hash64, this._ACC64_3);
				this._Hash64 = XXHash64.MergeRound64(this._Hash64, this._ACC64_4);
			}
			else
			{
				this._Hash64 = this._Seed64 + 2870177450012600261UL;
			}
			this._Hash64 += (ulong)this._TotalLength;
			while (this._RemainingLength >= 8)
			{
				this._Hash64 = XXHash64.RotateLeft64_27(this._Hash64 ^ XXHash64.Round64(0UL, XXHash64.FuncGetLittleEndianUInt64(this._CurrentArray, this._CurrentIndex))) * 11400714785074694791UL + 9650029242287828579UL;
				this._CurrentIndex += 8;
				this._RemainingLength -= 8;
			}
			while (this._RemainingLength >= 4)
			{
				this._Hash64 = XXHash64.RotateLeft64_23(this._Hash64 ^ (ulong)XXHash64.FuncGetLittleEndianUInt32(this._CurrentArray, this._CurrentIndex) * 11400714785074694791UL) * 14029467366897019727UL + 1609587929392839161UL;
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
				ulong hash = this._Hash64;
				int num2 = ptr;
				num = this._CurrentIndex;
				this._CurrentIndex = num + 1;
				this._Hash64 = XXHash64.RotateLeft64_11(hash ^ (ulong)(*(num2 + num)) * 2870177450012600261UL) * 11400714785074694791UL;
			}
			array = null;
			this._Hash64 = (this._Hash64 ^ this._Hash64 >> 33) * 14029467366897019727UL;
			this._Hash64 = (this._Hash64 ^ this._Hash64 >> 29) * 1609587929392839161UL;
			this._Hash64 ^= this._Hash64 >> 32;
			this._TotalLength = (long)(this.State = 0);
			return BitConverter.GetBytes(XXHash64.FuncGetFinalHashUInt64(this._Hash64));
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		static ulong MergeRound64(ulong input, ulong value)
		{
			return (input ^ XXHash64.Round64(0UL, value)) * 11400714785074694791UL + 9650029242287828579UL;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		static ulong Round64(ulong input, ulong value)
		{
			return XXHash64.RotateLeft64_31(input + value * 14029467366897019727UL) * 11400714785074694791UL;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		static ulong RotateLeft64_1(ulong value)
		{
			return value << 1 | value >> 63;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		static ulong RotateLeft64_7(ulong value)
		{
			return value << 7 | value >> 57;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		static ulong RotateLeft64_11(ulong value)
		{
			return value << 11 | value >> 53;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		static ulong RotateLeft64_12(ulong value)
		{
			return value << 12 | value >> 52;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		static ulong RotateLeft64_18(ulong value)
		{
			return value << 18 | value >> 46;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		static ulong RotateLeft64_23(ulong value)
		{
			return value << 23 | value >> 41;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		static ulong RotateLeft64_27(ulong value)
		{
			return value << 27 | value >> 37;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		static ulong RotateLeft64_31(ulong value)
		{
			return value << 31 | value >> 33;
		}

		void Initialize(ulong seed)
		{
			this.HashSizeValue = 64;
			this._Seed64 = seed;
			this.Initialize();
		}

		const ulong PRIME64_1 = 11400714785074694791UL;

		const ulong PRIME64_2 = 14029467366897019727UL;

		const ulong PRIME64_3 = 1609587929392839161UL;

		const ulong PRIME64_4 = 9650029242287828579UL;

		const ulong PRIME64_5 = 2870177450012600261UL;

		static readonly Func<byte[], int, uint> FuncGetLittleEndianUInt32;

		static readonly Func<byte[], int, ulong> FuncGetLittleEndianUInt64;

		static readonly Func<ulong, ulong> FuncGetFinalHashUInt64;

		ulong _Seed64;

		ulong _ACC64_1;

		ulong _ACC64_2;

		ulong _ACC64_3;

		ulong _ACC64_4;

		ulong _Hash64;

		int _RemainingLength;

		long _TotalLength;

		int _CurrentIndex;

		byte[] _CurrentArray;
	}
}
