using System;
using System.Collections.Generic;
using System.Collections.Specialized;

namespace QTTabBarLib
{
	sealed class BitVectorArray
	{
		public BitVectorArray(int[] data)
		{
			for (int i = 0; i < data.Length; i++)
			{
				this.vectors.Add(new BitVector32(data[i]));
			}
		}

		public static BitVectorArray.Section CreateSection(short maxValue)
		{
			return new BitVectorArray.Section(BitVector32.CreateSection(maxValue), 0, maxValue);
		}

		public static BitVectorArray.Section CreateSection(short maxValue, BitVectorArray.Section previous)
		{
			int num = previous.VectorIndex;
			short num2 = (short)(previous.Offset + BitVectorArray.CountBitsSet(previous.Mask));
			short num3 = BitVectorArray.CountBitsSet(BitVectorArray.CreateMaskFromHighValue(maxValue));
			BitVector32.Section section;
			if (num2 + num3 > 32)
			{
				num++;
				section = BitVector32.CreateSection(maxValue);
			}
			else
			{
				section = BitVector32.CreateSection(maxValue, previous.BitVector32Section);
			}
			return new BitVectorArray.Section(section, num, maxValue);
		}

		public int this[BitVectorArray.Section s]
		{
			get
			{
				if (s.VectorIndex > this.vectors.Count - 1)
				{
					throw new ArgumentOutOfRangeException("Section s", s, "s.VectorIndex is out of range of this.vectors. This may mean Config Default does not have enough length.");
				}
				return this.vectors[s.VectorIndex][s.BitVector32Section];
			}
			set
			{
				while (s.VectorIndex > this.vectors.Count - 1)
				{
					this.vectors.Add(default(BitVector32));
				}
				BitVector32 value2 = this.vectors[s.VectorIndex];
				value2[s.BitVector32Section] = value;
				this.vectors[s.VectorIndex] = value2;
			}
		}

		public int[] Data
		{
			get
			{
				int[] array = new int[this.vectors.Count];
				for (int i = 0; i < this.vectors.Count; i++)
				{
					array[i] = this.vectors[i].Data;
				}
				return array;
			}
		}

		public bool GetBoolean(BitVectorArray.Section s)
		{
			if (s.Mask != 1)
			{
				throw new ArgumentException("Section s", "s.Mask is not 1. s.Mask is " + s.Mask.ToString() + ", s.VectorIndex is " + s.VectorIndex.ToString());
			}
			return this[s] != 0;
		}

		static short CountBitsSet(short mask)
		{
			short num = 0;
			while ((mask & 1) != 0)
			{
				num += 1;
				mask = (short)(mask >> 1);
			}
			return num;
		}

		static short CreateMaskFromHighValue(short highValue)
		{
			short num = 16;
			while (((int)highValue & 32768) == 0)
			{
				num -= 1;
				highValue = (short)(highValue << 1);
			}
			ushort num2 = 0;
			while (num > 0)
			{
				num -= 1;
				num2 = (ushort)(num2 << 1);
				num2 |= 1;
			}
			return (short)num2;
		}

		List<BitVector32> vectors = new List<BitVector32>();

		public struct Section
		{
			public Section(BitVector32.Section section, int vectorIndex, short maxValue)
			{
				this.section = section;
				this.vectorIndex = vectorIndex;
				this.maxValue = maxValue;
			}

			public short Mask
			{
				get
				{
					return this.section.Mask;
				}
			}

			public short Offset
			{
				get
				{
					return this.section.Offset;
				}
			}

			public int VectorIndex
			{
				get
				{
					return this.vectorIndex;
				}
			}

			public int MaxValue
			{
				get
				{
					return (int)this.maxValue;
				}
			}

			internal BitVector32.Section BitVector32Section
			{
				get
				{
					return this.section;
				}
			}

			public static bool operator ==(BitVectorArray.Section a, BitVectorArray.Section b)
			{
				return a.Equals(b);
			}

			public static bool operator !=(BitVectorArray.Section a, BitVectorArray.Section b)
			{
				return !(a == b);
			}

			public override bool Equals(object obj)
			{
				return obj is BitVectorArray.Section && this.Equals((BitVectorArray.Section)obj);
			}

			public bool Equals(BitVectorArray.Section obj)
			{
				return obj.vectorIndex == this.vectorIndex && obj.maxValue == this.maxValue && obj.section == this.section;
			}

			public override int GetHashCode()
			{
				return base.GetHashCode();
			}

			int vectorIndex;

			short maxValue;

			BitVector32.Section section;
		}
	}
}
