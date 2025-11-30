namespace loader
{
	internal class Class8
	{
		public struct Struct8
		{
			public int int_0;

			public int int_1;

			public byte[] byte_0;
		}

		public static void smethod_0(ref Struct8 struct8_0, byte[] byte_0, int int_0)
		{
			int num;
			num = 0;
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			struct8_0.int_0 = 0;
			struct8_0.int_1 = 0;
			struct8_0.byte_0 = new byte[256];
			for (int i = 0; i < 256; i++)
			{
				struct8_0.byte_0[i] = (byte)i;
			}
			num3 = 0;
			num2 = 0;
			for (num = 0; num < 256; num++)
			{
				byte b;
				b = struct8_0.byte_0[num];
				num2 = (byte)(num2 + b + byte_0[num3]);
				struct8_0.byte_0[num] = struct8_0.byte_0[num2];
				struct8_0.byte_0[num2] = b;
				if (++num3 >= int_0)
				{
					num3 = 0;
				}
			}
		}

		public static int smethod_1(ref Struct8 struct8_0, byte[] byte_0, ref byte[] byte_1, int int_0)
		{
			int num;
			num = struct8_0.int_0;
			int num2;
			num2 = struct8_0.int_1;
			for (int i = 0; i < int_0; i++)
			{
				num = (byte)(num + 1);
				byte b;
				b = struct8_0.byte_0[num];
				num2 = (byte)(num2 + b);
				byte b2;
				struct8_0.byte_0[num] = (b2 = struct8_0.byte_0[num2]);
				struct8_0.byte_0[num2] = b;
				byte_1[i] = (byte)(byte_0[i] ^ struct8_0.byte_0[(byte)(b + b2)]);
			}
			struct8_0.int_0 = num;
			struct8_0.int_1 = num2;
			return int_0;
		}
	}
}
