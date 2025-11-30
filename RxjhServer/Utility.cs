using System.IO;
using System.Text;

namespace RxjhServer
{
	public static class Utility
	{
		private static Encoding encoding_0;

		public static Encoding UTF8
		{
			get
			{
				int num;
				num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						encoding_0 = new UTF8Encoding(false, false);
						num = 1;
						continue;
					default:
						if (encoding_0 == null)
						{
							num = 0;
							continue;
						}
						break;
					case 1:
						break;
					}
					break;
				}
				return encoding_0;
			}
		}

		public static void FormatBuffer(TextWriter textWriter_0, Stream stream_0, int int_0)
		{
			int num;
			num = 7;
			int num4;
			num4 = 0;
			int num5;
			num5 = 0;
			int num6;
			num6 = 0;
			StringBuilder stringBuilder;
			stringBuilder = null;
			int num7;
			num7 = 0;
			StringBuilder stringBuilder2;
			stringBuilder2 = null;
			int num8;
			num8 = 0;
			StringBuilder stringBuilder3;
			stringBuilder3 = null;
			StringBuilder stringBuilder4;
			stringBuilder4 = null;
			textWriter_0.WriteLine("        0  1  2  3  4  5  6  7   8  9  A  B  C  D  E  F");
			textWriter_0.WriteLine("       -- -- -- -- -- -- -- --  -- -- -- -- -- -- -- --");
			int num9;
			num9 = 0;
			int num10;
			num10 = int_0 >> 4;
			int num11;
			num11 = (int_0 & 0xF);
			int num2;
			num2 = 0;
			num4 = 17;
			int num3;
			num3 = 17;
			bool flag5;
			flag5 = true;
			while (true)
			{
				bool flag;
				flag = true;
				while (true)
				{
					IL_054b:
					num4 = 1;
					num3 = 1;
					bool flag6;
					flag6 = true;
					while (true)
					{
						if (num2 >= num10)
						{
							num4 = 24;
							num3 = 24;
							bool flag2;
							flag2 = true;
							bool flag7;
							flag7 = true;
							while (true)
							{
								IL_008d:
								num4 = 14;
								num3 = 14;
								bool flag3;
								flag3 = true;
								bool flag8;
								flag8 = true;
								while (true)
								{
									IL_009e:
									if (num11 != 0)
									{
										stringBuilder = new StringBuilder(49);
										stringBuilder3 = new StringBuilder(num11);
										num6 = 0;
										num4 = 0;
										num3 = 0;
										bool flag4;
										flag4 = true;
										bool flag9;
										flag9 = true;
										while (true)
										{
											IL_00d0:
											num4 = 28;
											num3 = 28;
											while (true)
											{
												switch ((num6 >= 16) ? 34 : 33)
												{
												case 25:
													return;
												case 1:
													break;
												case 24:
													goto IL_008d;
												case 14:
													goto IL_009e;
												case 0:
												case 22:
													goto IL_00d0;
												case 33:
													if (num6 < num11)
													{
														num4 = 18;
														num3 = 18;
														goto case 18;
													}
													stringBuilder.Append("   ");
													num4 = 8;
													num3 = 8;
													goto case 4;
												case 18:
													num7 = stream_0.ReadByte();
													stringBuilder.Append(num7.ToString("X2"));
													num4 = 31;
													num3 = 31;
													goto case 31;
												case 31:
													if (num6 != 7)
													{
														num4 = 7;
														num3 = 7;
														goto case 7;
													}
													stringBuilder.Append("  ");
													num4 = 35;
													num3 = 35;
													goto case 9;
												case 7:
													stringBuilder.Append(' ');
													num4 = 9;
													num3 = 9;
													goto case 9;
												case 9:
												case 35:
													num4 = 12;
													num3 = 12;
													goto case 12;
												case 12:
													if (num7 >= 32)
													{
														num4 = 15;
														num3 = 15;
														goto case 15;
													}
													goto IL_0368;
												case 15:
													num4 = 32;
													num3 = 32;
													goto case 32;
												case 32:
													if (num7 < 128)
													{
														num4 = 23;
														num3 = 23;
														goto case 23;
													}
													goto IL_0368;
												case 23:
													stringBuilder3.Append((char)num7);
													num4 = 11;
													num3 = 11;
													goto case 4;
												case 4:
												case 8:
												case 11:
													num6++;
													num4 = 22;
													num3 = 22;
													goto IL_00d0;
												default:
													textWriter_0.WriteLine("        0  1  2  3  4  5  6  7   8  9  A  B  C  D  E  F");
													textWriter_0.WriteLine("       -- -- -- -- -- -- -- --  -- -- -- -- -- -- -- --");
													num9 = 0;
													num10 = int_0 >> 4;
													num11 = (int_0 & 0xF);
													num2 = 0;
													num4 = 17;
													num3 = 17;
													goto IL_054b;
												case 34:
													textWriter_0.Write(num9.ToString("X4"));
													textWriter_0.Write("   ");
													textWriter_0.Write(stringBuilder.ToString());
													textWriter_0.Write("  ");
													textWriter_0.WriteLine(stringBuilder3.ToString());
													return;
												case 28:
													continue;
												case 30:
													goto IL_03d1;
												case 21:
													goto IL_03e9;
												case 27:
													goto IL_0408;
												case 2:
												case 29:
													goto IL_0412;
												case 3:
													goto IL_041a;
												case 16:
													goto IL_0453;
												case 5:
													goto IL_04b4;
												case 6:
													goto IL_04f4;
												case 20:
												case 36:
													goto IL_0508;
												case 13:
												case 26:
													goto IL_0519;
												case 10:
													goto IL_0523;
												case 17:
												case 19:
													goto IL_054b;
													IL_0368:
													stringBuilder3.Append('.');
													num4 = 4;
													num3 = 4;
													goto case 4;
												}
												break;
											}
											break;
										}
										break;
									}
									num4 = 25;
									num3 = 25;
									return;
								}
								break;
							}
							continue;
						}
						stringBuilder4 = new StringBuilder(49);
						stringBuilder2 = new StringBuilder(16);
						num5 = 0;
						num4 = 2;
						num3 = 2;
						goto IL_0412;
						IL_03d1:
						stringBuilder2.Append((char)num8);
						num4 = 36;
						num3 = 36;
						goto IL_0508;
						IL_03e9:
						if (num8 < 128)
						{
							num4 = 30;
							num3 = 30;
							goto IL_03d1;
						}
						goto IL_04e0;
						IL_0408:
						num4 = 21;
						num3 = 21;
						goto IL_03e9;
						IL_0412:
						num4 = 3;
						num3 = 3;
						goto IL_041a;
						IL_041a:
						if (num5 < 16)
						{
							num8 = stream_0.ReadByte();
							stringBuilder4.Append(num8.ToString("X2"));
							num4 = 5;
							num3 = 5;
							goto IL_04b4;
						}
						num4 = 16;
						num3 = 16;
						goto IL_0453;
						IL_0453:
						textWriter_0.Write(num9.ToString("X4"));
						textWriter_0.Write("   ");
						textWriter_0.Write(stringBuilder4.ToString());
						textWriter_0.Write("  ");
						textWriter_0.WriteLine(stringBuilder2.ToString());
						num2++;
						num9 += 16;
						num4 = 19;
						num3 = 19;
						break;
						IL_04b4:
						if (num5 != 7)
						{
							num4 = 6;
							num3 = 6;
							goto IL_04f4;
						}
						stringBuilder4.Append("  ");
						num4 = 26;
						num3 = 26;
						goto IL_0519;
						IL_04e0:
						stringBuilder2.Append('.');
						num4 = 20;
						num3 = 20;
						goto IL_0508;
						IL_04f4:
						stringBuilder4.Append(' ');
						num4 = 13;
						num3 = 13;
						goto IL_0519;
						IL_0508:
						num5++;
						num4 = 29;
						num3 = 29;
						goto IL_0412;
						IL_0519:
						num4 = 10;
						num3 = 10;
						goto IL_0523;
						IL_0523:
						if (num8 >= 32)
						{
							num4 = 27;
							num3 = 27;
							goto IL_0408;
						}
						goto IL_04e0;
					}
					break;
				}
			}
		}
	}
}
