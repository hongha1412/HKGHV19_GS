using System;
using System.IO;
using System.Text;

namespace RxjhServer.Network
{
	public class PacketReader
	{
		private byte[] m_Data;

		private int int_0;

		private int int_1;

		public byte[] Buffer => m_Data;

		public int Size => int_0;

		public PacketReader(byte[] byte_0, int int_2, bool bool_0)
		{
			m_Data = byte_0;
			int_0 = int_2;
			int_1 = (bool_0 ? 1 : 3);
		}

		public void Trace(NetState netState_0)
		{
			int num;
			num = 14;
			try
			{
				StreamWriter streamWriter;
				streamWriter = new StreamWriter("Packets.log", true);
				try
				{
					MemoryStream memoryStream;
					memoryStream = null;
					byte[] data;
					data = m_Data;
					int num2;
					num2 = 4;
					if (data.Length != 0)
					{
						num2 = 1;
						streamWriter.WriteLine("Client: {0}: Unhandled 包ID 0x{1:X2}{2:X2} 包长{3} 时间{4}", netState_0, data[8], data[7], data.Length, DateTime.Now);
						num2 = 0;
					}
					memoryStream = new MemoryStream(data);
					num2 = 2;
					try
					{
						Utility.FormatBuffer(streamWriter, memoryStream, data.Length);
					}
					finally
					{
						num2 = 2;
						while (true)
						{
							switch (num2)
							{
							case 1:
								break;
							case 0:
								((IDisposable)memoryStream).Dispose();
								num2 = 1;
								continue;
							default:
								if (memoryStream != null)
								{
									num2 = 0;
									continue;
								}
								break;
							}
							break;
						}
					}
					streamWriter.WriteLine();
					streamWriter.WriteLine();
					num2 = 3;
				}
				finally
				{
					int num3;
					num3 = 2;
					while (true)
					{
						switch (num3)
						{
						case 1:
							break;
						case 0:
							((IDisposable)streamWriter).Dispose();
							num3 = 1;
							continue;
						default:
							if (streamWriter != null)
							{
								num3 = 0;
								continue;
							}
							break;
						}
						break;
					}
				}
			}
			catch
			{
			}
		}

		public int Seek(int int_2, SeekOrigin seekOrigin_0)
		{
			int num;
			num = 5;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = 3;
					continue;
				case 1:
				case 2:
				case 3:
				case 4:
					return int_1;
				}
				switch (seekOrigin_0)
				{
				default:
					num = 0;
					break;
				case SeekOrigin.Begin:
					int_1 = int_2;
					num = 1;
					break;
				case SeekOrigin.Current:
					int_1 += int_2;
					num = 2;
					break;
				case SeekOrigin.End:
					int_1 = int_0 - int_2;
					num = 4;
					break;
				}
			}
		}

		public int ReadInt32()
		{
			if (int_1 + 4 > int_0)
			{
				return 0;
			}
			return m_Data[int_1++] | (m_Data[int_1++] << 8) | (m_Data[int_1++] << 16) | (m_Data[int_1++] << 24);
		}

		public int ReadInt16()
		{
			if (int_1 + 2 > int_0)
			{
				return 0;
			}
			return m_Data[int_1++] | (m_Data[int_1++] << 8);
		}

		public int ReadInt8()
		{
			if (int_1 + 1 > int_0)
			{
				return 0;
			}
			return m_Data[int_1++];
		}

		public float Readfloat()
		{
			if (int_1 + 4 > int_0)
			{
				return 0f;
			}
			double num;
			num = BitConverter.ToSingle(m_Data, int_1);
			int_1 += 4;
			return (float)num;
		}

		public uint ReadUInt32()
		{
			if (int_1 + 4 > int_0)
			{
				return 0u;
			}
			return (uint)(m_Data[int_1++] | (m_Data[int_1++] << 8) | (m_Data[int_1++] << 16) | (m_Data[int_1++] << 24));
		}

		public ushort ReadUInt16()
		{
			if (int_1 + 2 > int_0)
			{
				return 0;
			}
			return (ushort)(m_Data[int_1++] | (m_Data[int_1++] << 8));
		}

		public byte ReadByte()
		{
			if (int_1 + 1 > int_0)
			{
				return 0;
			}
			return m_Data[int_1++];
		}

		public sbyte ReadSByte()
		{
			if (int_1 + 1 > int_0)
			{
				return 0;
			}
			return (sbyte)m_Data[int_1++];
		}

		public bool ReadBoolean()
		{
			if (int_1 + 1 <= int_0)
			{
				return m_Data[int_1++] > 0;
			}
			return false;
		}

		public string ReadUnicodeStringLE()
		{
			int num;
			num = 0;
			byte b;
			b = 0;
			int num2;
			num2 = 0;
			StringBuilder stringBuilder;
			stringBuilder = new StringBuilder();
			while (int_1 + 1 < int_0)
			{
				b = m_Data[int_1++];
				num2 = m_Data[int_1++] << 8;
				if ((num = (b | num2)) == 0)
				{
					break;
				}
				stringBuilder.Append((char)num);
			}
			return stringBuilder.ToString();
		}

		public string ReadUnicodeStringLESafe(int int_2)
		{
			StringBuilder stringBuilder;
			stringBuilder = null;
			int num;
			num = 0;
			byte b;
			b = 0;
			int num2;
			num2 = 0;
			int num3;
			num3 = int_1 + (int_2 << 1);
			int num4;
			num4 = num3;
			if (num3 > int_0)
			{
				num3 = int_0;
			}
			stringBuilder = new StringBuilder();
			while (int_1 + 1 < num3)
			{
				b = m_Data[int_1++];
				num2 = m_Data[int_1++] << 8;
				if ((num = (b | num2)) == 0)
				{
					break;
				}
				if (IsSafeChar(num))
				{
					stringBuilder.Append((char)num);
				}
			}
			int_1 = num4;
			return stringBuilder.ToString();
		}

		public string ReadUnicodeStringLESafe()
		{
			int num;
			num = 0;
			byte b;
			b = 0;
			int num2;
			num2 = 0;
			StringBuilder stringBuilder;
			stringBuilder = new StringBuilder();
			while (int_1 + 1 < int_0)
			{
				b = m_Data[int_1++];
				num2 = m_Data[int_1++] << 8;
				if ((num = (b | num2)) == 0)
				{
					break;
				}
				if (IsSafeChar(num))
				{
					stringBuilder.Append((char)num);
				}
			}
			return stringBuilder.ToString();
		}

		public string ReadUnicodeStringSafe()
		{
			int num;
			num = 0;
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			StringBuilder stringBuilder;
			stringBuilder = new StringBuilder();
			while (int_1 + 1 < int_0)
			{
				num2 = m_Data[int_1++] << 8;
				num3 = m_Data[int_1++];
				if ((num = (num2 | num3)) == 0)
				{
					break;
				}
				if (IsSafeChar(num))
				{
					stringBuilder.Append((char)num);
				}
			}
			return stringBuilder.ToString();
		}

		public string ReadUnicodeString()
		{
			int num;
			num = 0;
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			StringBuilder stringBuilder;
			stringBuilder = new StringBuilder();
			while (int_1 + 1 < int_0)
			{
				num = m_Data[int_1++] << 8;
				num2 = m_Data[int_1++];
				if ((num3 = (num | num2)) == 0)
				{
					break;
				}
				stringBuilder.Append((char)num3);
			}
			return stringBuilder.ToString();
		}

		public bool IsSafeChar(int int_2)
		{
			if (int_2 >= 32)
			{
				return int_2 < 65534;
			}
			return false;
		}

		public string ReadUTF8StringSafe(int int_2)
		{
			int num;
			num = 0;
			num = 6;
			int num3;
			num3 = 0;
			string text;
			text = null;
			byte[] array;
			array = null;
			bool flag;
			flag = false;
			int num4;
			num4 = 0;
			int num5;
			num5 = 0;
			int num6;
			num6 = 0;
			int num7;
			num7 = 0;
			int num8;
			num8 = 0;
			StringBuilder stringBuilder;
			stringBuilder = null;
			int num9;
			num9 = 0;
			int num10;
			num10 = 6;
			bool flag3;
			flag3 = true;
			while (true)
			{
				IL_04ff:
				if (int_1 < int_0)
				{
					num3 = int_1 + int_2;
					num = 16;
					num10 = 16;
					bool flag4;
					flag4 = true;
					bool flag8;
					flag8 = true;
					while (true)
					{
						if (num3 > int_0)
						{
							num = 7;
							num10 = 7;
							goto IL_007a;
						}
						goto IL_04e1;
						IL_007a:
						num3 = int_0;
						num = 15;
						num10 = 15;
						goto IL_04e1;
						IL_04e1:
						while (true)
						{
                            num7 = 0;
							num9 = int_1;
							num8 = int_1;
							num = 31;
							num10 = 31;
							while (true)
							{
								bool flag9;
								flag9 = true;
								while (true)
								{
									IL_00bb:
									num = 9;
									num10 = 9;
									bool flag5;
									flag5 = true;
									bool flag10;
									flag10 = true;
									while (true)
									{
										IL_00cc:
										if (num9 < num3)
										{
											num = 8;
											num10 = 8;
											goto IL_04a9;
										}
										goto IL_049f;
										IL_00e5:
										if (m_Data[num9++] != 0)
										{
											goto IL_04c8;
										}
										num = 26;
										num10 = 26;
										goto IL_049f;
										IL_049f:
										while (true)
										{
											num6 = 0;
											array = new byte[num7];
											num = 25;
											num10 = 25;
											while (true)
											{
												bool flag11;
												flag11 = true;
												int num2;
												while (true)
												{
													IL_0134:
													num = 28;
													num10 = 28;
													bool flag6;
													flag6 = true;
													bool flag12;
													flag12 = true;
													while (true)
													{
														IL_0145:
														if (int_1 < num3)
														{
															num = 30;
															num10 = 30;
															goto IL_0461;
														}
														goto IL_0457;
														IL_0164:
														if ((num2 = m_Data[int_1++]) != 0)
														{
															goto IL_0480;
														}
														num = 2;
														num10 = 2;
														goto IL_0457;
														IL_0457:
														while (true)
														{
															text = Utility.UTF8.GetString(array);
															flag = true;
															num4 = 0;
															num = 10;
															num10 = 10;
															while (true)
															{
																bool flag13;
																flag13 = true;
																while (true)
																{
																	IL_01c8:
																	num = 19;
																	num10 = 19;
																	bool flag7;
																	flag7 = true;
																	bool flag14;
																	flag14 = true;
																	while (true)
																	{
																		IL_01d9:
																		if (flag)
																		{
																			num = 29;
																			num10 = 29;
																			goto IL_040d;
																		}
																		goto IL_0403;
																		IL_01f1:
																		if (num4 < text.Length)
																		{
																			goto IL_042e;
																		}
																		num = 22;
																		num10 = 22;
																		goto IL_0403;
																		IL_0403:
																		while (true)
																		{
																			int_1 = num8 + int_2;
																			num = 1;
																			num10 = 1;
																			bool flag15;
																			flag15 = true;
																			while (true)
																			{
																				IL_0230:
																				if (!flag)
																				{
																					stringBuilder = new StringBuilder(text.Length);
																					num5 = 0;
																					num = 17;
																					num10 = 17;
																					bool flag2;
																					flag2 = true;
																					bool flag16;
																					flag16 = true;
																					while (true)
																					{
																						IL_0260:
																						num = 21;
																						num10 = 21;
																						while (true)
																						{
																							switch ((num5 >= text.Length) ? 11 : 27)
																							{
																							case 16:
																								break;
																							case 7:
																								goto IL_007a;
																							case 12:
																							case 31:
																								goto IL_00bb;
																							case 9:
																								goto IL_00cc;
																							case 0:
																								goto IL_00e5;
																							case 23:
																							case 25:
																								goto IL_0134;
																							case 28:
																								goto IL_0145;
																							case 3:
																								goto IL_0164;
																							case 10:
																							case 24:
																								goto IL_01c8;
																							case 19:
																								goto IL_01d9;
																							case 20:
																								goto IL_01f1;
																							case 1:
																								goto IL_0230;
																							case 13:
																							case 17:
																								goto IL_0260;
																							case 27:
																								if (IsSafeChar(text[num5]))
																								{
																									num = 18;
																									num10 = 18;
																									goto case 18;
																								}
																								goto case 4;
																							case 18:
																								stringBuilder.Append(text[num5]);
																								num = 4;
																								num10 = 4;
																								goto case 4;
																							case 4:
																								num5++;
																								num = 13;
																								num10 = 13;
																								goto IL_0260;
																							case 11:
																								return stringBuilder.ToString();
																							case 21:
																								continue;
																							case 14:
																								goto IL_03f0;
																							case 22:
																								goto IL_0403;
																							case 29:
																								goto IL_040d;
																							case 2:
																								goto IL_0457;
																							case 30:
																								goto IL_0461;
																							case 26:
																								goto IL_049f;
																							case 8:
																								goto IL_04a9;
																							case 15:
																								goto IL_04e1;
																							default:
																								goto IL_04ff;
																							case 5:
																								goto end_IL_04ff;
																							}
																							break;
																						}
																						break;
																					}
																					break;
																				}
																				num = 14;
																				num10 = 14;
																				goto IL_03f0;
																				IL_03f0:
																				return text;
																			}
																			break;
																		}
																		break;
																		IL_040d:
																		num = 20;
																		num10 = 20;
																		goto IL_01f1;
																	}
																	break;
																}
																break;
																IL_042e:
																flag = IsSafeChar(text[num4]);
																num4++;
																num = 24;
																num10 = 24;
															}
															break;
														}
														break;
														IL_0461:
														num = 3;
														num10 = 3;
														goto IL_0164;
													}
													break;
												}
												break;
												IL_0480:
												array[num6++] = (byte)num2;
												num = 23;
												num10 = 23;
											}
											break;
										}
										break;
										IL_04a9:
										num = 0;
										num10 = 0;
										goto IL_00e5;
									}
									break;
								}
								break;
								IL_04c8:
								num7++;
								num = 12;
								num10 = 12;
							}
							break;
						}
					}
				}
				num = 5;
				num10 = 5;
				break;
				continue;
				end_IL_04ff:
				break;
			}
			int_1 += int_2;
			return string.Empty;
		}

		public string ReadUTF8StringSafe()
		{
			int num;
			num = 0;
			num = 3;
			int num2;
			num2 = 0;
			string text;
			text = null;
			bool flag;
			flag = false;
			byte[] array;
			array = null;
			int num3;
			num3 = 0;
			StringBuilder stringBuilder;
			stringBuilder = null;
			int num4;
			num4 = 0;
			int num5;
			num5 = 0;
			int num6;
			num6 = 0;
			int num7;
			num7 = 3;
			bool flag3;
			flag3 = true;
			while (true)
			{
				IL_046f:
				if (int_1 < int_0)
				{
					num6 = 0;
					num4 = int_1;
					num = 22;
					num7 = 22;
					while (true)
					{
						bool flag7;
						flag7 = true;
						while (true)
						{
							num = 14;
							num7 = 14;
							bool flag4;
							flag4 = true;
							bool flag8;
							flag8 = true;
							while (true)
							{
								IL_0073:
								if (num4 < int_0)
								{
									num = 21;
									num7 = 21;
									goto IL_042d;
								}
								goto IL_0423;
								IL_0093:
								if (m_Data[num4++] != 0)
								{
									goto IL_044c;
								}
								num = 5;
								num7 = 5;
								goto IL_0423;
								IL_0423:
								while (true)
								{
									num5 = 0;
									array = new byte[num6];
									num = 23;
									num7 = 23;
									while (true)
									{
										bool flag9;
										flag9 = true;
										int num8;
										while (true)
										{
											IL_00e1:
											num = 20;
											num7 = 20;
											bool flag5;
											flag5 = true;
											bool flag10;
											flag10 = true;
											while (true)
											{
												IL_00f2:
												if (int_1 < int_0)
												{
													num = 28;
													num7 = 28;
													goto IL_03e4;
												}
												goto IL_03da;
												IL_0116:
												if ((num8 = m_Data[int_1++]) != 0)
												{
													goto IL_0403;
												}
												num = 25;
												num7 = 25;
												goto IL_03da;
												IL_03da:
												while (true)
												{
													text = Utility.UTF8.GetString(array);
													flag = true;
													num2 = 0;
													num = 6;
													num7 = 6;
													while (true)
													{
														bool flag11;
														flag11 = true;
														while (true)
														{
															IL_0179:
															num = 8;
															num7 = 8;
															bool flag6;
															flag6 = true;
															bool flag12;
															flag12 = true;
															while (true)
															{
																IL_0188:
																if (flag)
																{
																	num = 4;
																	num7 = 4;
																	goto IL_0394;
																}
																goto IL_038a;
																IL_019d:
																if (num2 < text.Length)
																{
																	goto IL_03b5;
																}
																num = 12;
																num7 = 12;
																goto IL_038a;
																IL_038a:
																while (true)
																{
																	num = 19;
																	num7 = 19;
																	bool flag13;
																	flag13 = true;
																	while (true)
																	{
																		IL_01d3:
																		if (!flag)
																		{
																			stringBuilder = new StringBuilder(text.Length);
																			num3 = 0;
																			num = 13;
																			num7 = 13;
																			bool flag2;
																			flag2 = true;
																			bool flag14;
																			flag14 = true;
																			while (true)
																			{
																				IL_0202:
																				num = 18;
																				num7 = 18;
																				while (true)
																				{
																					switch ((num3 >= text.Length) ? 16 : 24)
																					{
																					case 17:
																					case 22:
																						break;
																					case 14:
																						goto IL_0073;
																					case 1:
																						goto IL_0093;
																					case 23:
																					case 26:
																						goto IL_00e1;
																					case 20:
																						goto IL_00f2;
																					case 7:
																						goto IL_0116;
																					case 6:
																					case 11:
																						goto IL_0179;
																					case 8:
																						goto IL_0188;
																					case 27:
																						goto IL_019d;
																					case 19:
																						goto IL_01d3;
																					case 2:
																					case 13:
																						goto IL_0202;
																					case 24:
																						if (IsSafeChar(text[num3]))
																						{
																							num = 15;
																							num7 = 15;
																							goto case 15;
																						}
																						goto case 9;
																					case 15:
																						stringBuilder.Append(text[num3]);
																						num = 9;
																						num7 = 9;
																						goto case 9;
																					case 9:
																						num3++;
																						num = 2;
																						num7 = 2;
																						goto IL_0202;
																					case 16:
																						return stringBuilder.ToString();
																					case 18:
																						continue;
																					case 10:
																						goto IL_0377;
																					case 12:
																						goto IL_038a;
																					case 4:
																						goto IL_0394;
																					case 25:
																						goto IL_03da;
																					case 28:
																						goto IL_03e4;
																					case 5:
																						goto IL_0423;
																					case 21:
																						goto IL_042d;
																					default:
																						goto IL_046f;
																					case 0:
																						goto end_IL_046f;
																					}
																					break;
																				}
																				break;
																			}
																			break;
																		}
																		num = 10;
																		num7 = 10;
																		goto IL_0377;
																		IL_0377:
																		return text;
																	}
																	break;
																}
																break;
																IL_0394:
																num = 27;
																num7 = 27;
																goto IL_019d;
															}
															break;
														}
														break;
														IL_03b5:
														flag = IsSafeChar(text[num2]);
														num2++;
														num = 11;
														num7 = 11;
													}
													break;
												}
												break;
												IL_03e4:
												num = 7;
												num7 = 7;
												goto IL_0116;
											}
											break;
										}
										break;
										IL_0403:
										array[num5++] = (byte)num8;
										num = 26;
										num7 = 26;
									}
									break;
								}
								break;
								IL_042d:
								num = 1;
								num7 = 1;
								goto IL_0093;
							}
						}
						IL_044c:
						num6++;
						num = 17;
						num7 = 17;
					}
				}
				num = 0;
				num7 = 0;
				break;
				continue;
				end_IL_046f:
				break;
			}
			return string.Empty;
		}

		public string ReadUTF8String()
		{
			int num;
			num = 0;
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			byte[] array;
			array = null;
			if (int_1 >= int_0)
			{
				return string.Empty;
			}
			num2 = 0;
			num = int_1;
			while (num < int_0 && m_Data[num++] != 0)
			{
				num2++;
			}
			num3 = 0;
			array = new byte[num2];
			int num4;
			while (int_1 < int_0 && (num4 = m_Data[int_1++]) != 0)
			{
				array[num3++] = (byte)num4;
			}
			return Utility.UTF8.GetString(array);
		}

		public string ReadString()
		{
			StringBuilder stringBuilder;
			stringBuilder = new StringBuilder();
			int num;
			while (int_1 < int_0 && (num = m_Data[int_1++]) != 0)
			{
				stringBuilder.Append((char)num);
			}
			return stringBuilder.ToString();
		}

		public string ReadStringSafe()
		{
			int num;
			num = 0;
			bool flag;
			flag = true;
			while (true)
			{
				IL_0129:
				StringBuilder stringBuilder;
				stringBuilder = new StringBuilder();
				int num2;
				num2 = 4;
				int num3;
				num3 = 4;
				bool flag4;
				flag4 = true;
				while (true)
				{
					num2 = 6;
					num3 = 6;
					bool flag2;
					flag2 = true;
					bool flag5;
					flag5 = true;
					while (true)
					{
						IL_002e:
						if (int_1 < int_0)
						{
							num2 = 5;
							num3 = 5;
							bool flag3;
							flag3 = true;
							bool flag6;
							flag6 = true;
							while (true)
							{
								IL_0055:
								num2 = 1;
								num3 = 1;
								while (true)
								{
									switch (((num = m_Data[int_1++]) != 0) ? 3 : 0)
									{
									case 4:
									case 7:
										break;
									case 6:
										goto IL_002e;
									case 5:
										goto IL_0055;
									case 3:
										if (!IsSafeChar(num))
										{
											break;
										}
										num2 = 2;
										num3 = 2;
										goto case 2;
									case 2:
										stringBuilder.Append((char)num);
										num2 = 7;
										num3 = 7;
										break;
									case 1:
										continue;
									case 0:
										goto IL_010b;
									default:
										goto IL_0129;
									}
									break;
								}
								break;
							}
							break;
						}
						goto IL_010b;
						IL_010b:
						return stringBuilder.ToString();
					}
				}
			}
		}

		public string ReadUnicodeStringSafe(int int_2)
		{
			int num;
			num = 0;
			StringBuilder stringBuilder;
			stringBuilder = null;
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			int num4;
			num4 = int_1 + (int_2 << 1);
			int num5;
			num5 = num4;
			if (num4 > int_0)
			{
				num4 = int_0;
			}
			stringBuilder = new StringBuilder();
			while (int_1 + 1 < num4)
			{
				num2 = m_Data[int_1++] << 8;
				num3 = m_Data[int_1++];
				if ((num = (num2 | num3)) == 0)
				{
					break;
				}
				if (IsSafeChar(num))
				{
					stringBuilder.Append((char)num);
				}
			}
			int_1 = num5;
			return stringBuilder.ToString();
		}

		public string ReadUnicodeString(int int_2)
		{
			StringBuilder stringBuilder;
			stringBuilder = null;
			int num;
			num = 0;
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			int num4;
			num4 = int_1 + (int_2 << 1);
			int num5;
			num5 = num4;
			if (num4 > int_0)
			{
				num4 = int_0;
			}
			stringBuilder = new StringBuilder();
			while (int_1 + 1 < num4)
			{
				num2 = m_Data[int_1++] << 8;
				num3 = m_Data[int_1++];
				if ((num = (num2 | num3)) == 0)
				{
					break;
				}
				stringBuilder.Append((char)num);
			}
			int_1 = num5;
			return stringBuilder.ToString();
		}

		public string ReadStringSafe(int int_2)
		{
			int num;
			num = 0;
			StringBuilder stringBuilder;
			stringBuilder = null;
			int num2;
			num2 = 0;
			bool flag;
			flag = true;
			while (true)
			{
				IL_01b2:
				int num3;
				num3 = int_1 + int_2;
				int num4;
				num4 = num3;
				num = 0;
				int num5;
				num5 = 0;
				bool flag4;
				flag4 = true;
				while (true)
				{
					if (num3 > int_0)
					{
						num = 6;
						num5 = 6;
						goto IL_0046;
					}
					goto IL_019f;
					IL_0046:
					num3 = int_0;
					num = 2;
					num5 = 2;
					goto IL_019f;
					IL_019f:
					while (true)
					{
						//IL_019f:
						stringBuilder = new StringBuilder();
						num = 10;
						num5 = 10;
						bool flag5;
						flag5 = true;
						while (true)
						{
							IL_0073:
							num = 3;
							num5 = 3;
							bool flag2;
							flag2 = true;
							bool flag6;
							flag6 = true;
							while (true)
							{
								IL_0082:
								if (int_1 < num3)
								{
									num = 7;
									num5 = 7;
									bool flag3;
									flag3 = true;
									bool flag7;
									flag7 = true;
									while (true)
									{
										IL_00a5:
										num = 4;
										num5 = 4;
										while (true)
										{
											switch (((num2 = m_Data[int_1++]) != 0) ? 1 : 5)
											{
											case 0:
												break;
											case 6:
												goto IL_0046;
											case 9:
											case 10:
												goto IL_0073;
											case 3:
												goto IL_0082;
											case 7:
												goto IL_00a5;
											case 1:
												if (!IsSafeChar(num2))
												{
													goto IL_0073;
												}
												num = 8;
												num5 = 8;
												goto case 8;
											case 8:
												stringBuilder.Append((char)num2);
												num = 9;
												num5 = 9;
												goto IL_0073;
											case 4:
												continue;
											case 5:
												goto IL_0178;
											case 2:
												goto IL_019f;
											default:
												goto IL_01b2;
											}
											break;
										}
										break;
									}
									break;
								}
								goto IL_0178;
								IL_0178:
								int_1 = num4;
								return stringBuilder.ToString();
							}
							break;
						}
						break;
					}
				}
			}
		}

		public string ReadString(int int_2)
		{
			StringBuilder stringBuilder;
			stringBuilder = null;
			int num;
			num = int_1 + int_2;
			int num2;
			num2 = num;
			if (num > int_0)
			{
				num = int_0;
			}
			stringBuilder = new StringBuilder();
			int num3;
			while (int_1 < num && (num3 = m_Data[int_1++]) != 0)
			{
				stringBuilder.Append((char)num3);
			}
			int_1 = num2;
			return stringBuilder.ToString();
		}
	}
}
