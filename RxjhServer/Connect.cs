using DNGuard;
using RxjhServer.HelperTools;
using RxjhServer.Network;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Timers;

namespace RxjhServer
{
	[SecureMethod]
	public class Connect
	{
		private System.Timers.Timer timer_0;

		private Socket socket_0;

		private byte[] dataReceive;

		public Connect()
		{
			dataReceive = new byte[102400];
			timer_0 = new System.Timers.Timer(5000.0);
			timer_0.Elapsed += timer_0_Elapsed;
			timer_0.AutoReset = true;
			timer_0.Enabled = true;
		}

		private void timer_0_Elapsed(object sender, ElapsedEventArgs e)
		{
			int num;
			num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					Sestup();
					num = 1;
					continue;
				}
				if (!socket_0.Connected)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public void Sestup()
		{
			int num;
			num = 9;
			try
			{
				IPEndPoint remoteEP;
				remoteEP = new IPEndPoint(IPAddress.Parse(World.帐号验证服务器IP), World.帐号验证服务器端口);
				socket_0 = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
				socket_0.BeginConnect(remoteEP, method_0, socket_0);
			}
			catch (Exception ex)
			{
				Form1.WriteLine(2, "连接帐号验证服务器出错      " + World.帐号验证服务器端口 + "      IP      " + World.帐号验证服务器IP.ToString() + "      " + ex.Message);
			}
		}

		public void Dispose()
		{
			if (timer_0 != null)
			{
				timer_0.Enabled = false;
				timer_0.Close();
				timer_0.Dispose();
			}
			try
			{
				socket_0.Shutdown(SocketShutdown.Both);
			}
			catch
			{
			}
			if (socket_0 != null)
			{
				socket_0.Close();
			}
			socket_0 = null;
		}

		public void 复查用户登陆()
		{
			int num;
			num = 15;
			try
			{
				int num2;
				num2 = 0;
				NetState netState;
				netState = null;
				string text;
				text = null;
				int num3;
				num3 = 0;
				int num4;
				num4 = 0;
				string text2;
				text2 = null;
				string text3;
				text3 = null;
				int num5;
				num5 = 0;
				string text4;
				text4 = null;
				string text5;
				text5 = null;
				Players players;
				players = null;
				StringBuilder stringBuilder;
				stringBuilder = new StringBuilder();
				IEnumerator<NetState> enumerator;
				enumerator = World.list.Values.GetEnumerator();
				num2 = 1;
				try
				{
					num2 = 5;
					while (true)
					{
						num2 = 8;
						if (!enumerator.MoveNext())
						{
							break;
						}
						netState = enumerator.Current;
						text = "NULL";
						num3 = 0;
						num2 = 0;
						if (netState.挂机)
						{
							num2 = 6;
							num3 = 1;
							num2 = 7;
						}
						num4 = 0;
						text2 = string.Empty;
						text3 = string.Empty;
						num5 = 0;
						text4 = string.Empty;
						text5 = string.Empty;
						players = World.检查玩家世界ID(netState.WorldId);
						num2 = 3;
						if (players != null)
						{
							num2 = 4;
							text = players.UserName;
							num4 = players.原服务器序号;
							text2 = players.原服务器IP;
							text3 = players.原服务器端口.ToString();
							num5 = players.原服务器ID;
							text4 = players.银币广场服务器IP;
							text5 = players.银币广场服务器端口.ToString();
							num2 = 2;
						}
                        var unused = stringBuilder.Append(netState.Player.Userid);
                        stringBuilder.Append("-");
						stringBuilder.Append(netState.ToString());
						stringBuilder.Append("-");
						stringBuilder.Append(netState.绑定帐号);
						stringBuilder.Append("-");
						stringBuilder.Append(num3);
						stringBuilder.Append("-");
						stringBuilder.Append(text);
						stringBuilder.Append("-");
						stringBuilder.Append(num4);
						stringBuilder.Append("-");
						stringBuilder.Append(text2);
						stringBuilder.Append("-");
						stringBuilder.Append(text3);
						stringBuilder.Append("-");
						stringBuilder.Append(num5);
						stringBuilder.Append("-");
						stringBuilder.Append(text4);
						stringBuilder.Append("-");
						stringBuilder.Append(text5);
						stringBuilder.Append("-");
						stringBuilder.Append(netState.WorldId);
						stringBuilder.Append(",");
						num2 = 1;
					}
					num2 = 9;
					num2 = 10;
				}
				finally
				{
					num2 = 1;
					while (true)
					{
						switch (num2)
						{
						case 2:
							break;
						case 0:
							enumerator.Dispose();
							num2 = 2;
							continue;
						default:
							if (enumerator != null)
							{
								num2 = 0;
								continue;
							}
							break;
						}
						break;
					}
				}
				num2 = 2;
				if (stringBuilder.Length > 0)
				{
					num2 = 0;
					stringBuilder.Remove(stringBuilder.Length - 1, 1);
					num2 = 4;
				}
				num2 = 3;
				World.conn.发送("复查用户登陆|" + stringBuilder);
				num2 = 5;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "复查用户登陆      错误" + ex.Message);
			}
		}

		private void method_0(IAsyncResult iasyncResult_0)
		{
			int num;
			num = 6;
			try
			{
				((Socket)iasyncResult_0.AsyncState).EndConnect(iasyncResult_0);
				try
				{
					发送("服务器连接登陆|" + World.服务器ID + "|" + World.最大在线 + "|" + CRC32.GetEXECRC32());
					Form1.WriteLine(2, "帐号服务器连接成功      端口      " + World.帐号验证服务器端口 + "      IP      " + World.帐号验证服务器IP);
					socket_0.BeginReceive(dataReceive, 0, dataReceive.Length, SocketFlags.None, OnReceiveData, this);
					Thread.Sleep(500);
					发送("更新服务器端口|" + World.服务器ID + "|" + World.游戏服务器端口2);
					复查用户登陆();
				}
				catch (Exception ex)
				{
					Form1.WriteLine(1, "验证服务器ConnectCallback出错：" + ex.Message);
				}
			}
			catch (Exception ex2)
			{
				Form1.WriteLine(1, "帐号服务器连接出错：" + ex2.Message);
			}
		}

		public virtual void OnReceiveData(IAsyncResult iasyncResult_0)
		{
			int num;
			num = 10;
			try
			{
				int num2;
				num2 = socket_0.EndReceive(iasyncResult_0);
				if (num2 > 0 && socket_0.Connected)
				{
					ProcessDataReceived(dataReceive, num2);
					socket_0.BeginReceive(dataReceive, 0, dataReceive.Length, SocketFlags.None, OnReceiveData, this);
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "帐号服务器      接收出错：" + ex.Message);
			}
		}

		public static byte[] Compress(byte[] byte_0)
		{
			try
			{
				MemoryStream memoryStream;
				memoryStream = new MemoryStream();
				GZipStream gZipStream;
				gZipStream = new GZipStream(memoryStream, CompressionMode.Compress, true);
				gZipStream.Write(byte_0, 0, byte_0.Length);
				gZipStream.Close();
				byte[] array;
				array = new byte[memoryStream.Length];
				memoryStream.Position = 0L;
				memoryStream.Read(array, 0, array.Length);
				memoryStream.Close();
				return array;
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}
		}

		public static string CompressString(string string_0)
		{
			return Convert.ToBase64String(Compress(Encoding.GetEncoding("UTF-8").GetBytes(string_0)));
		}

		public void 发送(string string_0)
		{
			int num;
			num = 5;
			try
			{
				if (socket_0 != null && socket_0.Connected)
				{
					byte[] bytes;
					bytes = Encoding.Default.GetBytes(string_0);
					Send(bytes, bytes.Length);
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "验证服务器发送出错 Máy chủ xác thực đã gửi lỗi ：" + string_0 + ex.Message);
			}
		}

		public virtual void Send(byte[] byte_0, int int_0)
		{
			int num;
			num = 1;
			try
			{
				byte[] array;
				array = new byte[int_0 + 6];
				array[0] = 204;
				array[1] = 153;
				System.Buffer.BlockCopy(Buffer.GetBytes(int_0), 0, array, 2, 4);
				System.Buffer.BlockCopy(byte_0, 0, array, 6, int_0);
				socket_0.BeginSend(array, 0, int_0 + 6, SocketFlags.None, OnSended2, this);
			}
			catch (SocketException ex)
			{
				Form1.WriteLine(1, "帐号服务器      发送出错：" + ex.Message);
			}
			catch (Exception ex2)
			{
				Form1.WriteLine(1, "帐号服务器      发送出错：" + ex2.Message);
			}
		}

		public void OnSended2(IAsyncResult iasyncResult_0)
		{
			int num;
			num = 16;
			try
			{
				socket_0.EndSend(iasyncResult_0);
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "帐号服务器      发送出错：" + ex.Message);
			}
		}

		public void ProcessDataReceived(byte[] byte_0, int int_0)
		{
			int num;
			num = 2;
			try
			{
				int num2;
				num2 = 0;
				byte[] array;
				array = null;
				int num3;
				num3 = 0;
				if (204 == byte_0[0] && 153 == byte_0[1])
				{
					array = new byte[4];
					System.Buffer.BlockCopy(byte_0, 2, array, 0, 4);
					num2 = Buffer.ToInt32(array, 0);
					if (int_0 < num2 + 6)
					{
						return;
					}
					while (true)
					{
						byte[] array2;
						array2 = new byte[num2];
						System.Buffer.BlockCopy(byte_0, num3 + 6, array2, 0, num2);
						num3 += num2 + 6;
						DataReceived(array2, num2);
						if (num3 < int_0 && byte_0[num3] == 204 && byte_0[num3 + 1] == 153)
						{
							System.Buffer.BlockCopy(byte_0, num3 + 2, array, 0, 4);
							num2 = Buffer.ToInt16(array, 0);
							continue;
						}
						break;
					}
					return;
				}
				Form1.WriteLine(1, "LoginServer错包：" + byte_0[0] + "      " + byte_0[1]);
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "出错：" + ex.Message);
				Console.WriteLine(ex.Message);
				Console.WriteLine(ex.Source);
				Console.WriteLine(ex.StackTrace);
			}
		}

		public void DataReceived(byte[] byte_0, int int_0)
		{
			int num;
			num = 0;
			int num2;
			num2 = 0;
			string @string;
			@string = Encoding.Default.GetString(byte_0);
			try
			{
				uint num3;
				num3 = 0u;
				NetState value;
				value = null;
				int num4;
				num4 = 0;
				Players players;
				players = null;
				Players players2;
				players2 = null;
				int num5;
				num5 = 0;
				NetState value2;
				value2 = null;
				string[] array;
				array = @string.Split('|');
				string text;
				text = array[0];
				num2 = 130;
				if (text != null)
				{
					num2 = 115;
					num3 = Class3.smethod_0(text);
					num2 = 165;
					if (num3 <= 1930274563)
					{
						num2 = 65;
						num2 = 81;
						if (num3 <= 1115043000)
						{
							num2 = 142;
							num2 = 157;
							if (num3 <= 293814719)
							{
								num2 = 29;
								num2 = 150;
								if (num3 != 12574353)
								{
									num2 = 99;
									num2 = 82;
									if (num3 != 293814719)
									{
										num2 = 85;
										num2 = 105;
									}
									else
									{
										num2 = 12;
										if (text == "开启宝盒")
										{
											num2 = 145;
											开启宝盒(array[1], array[2], array[3]);
											num2 = 135;
										}
									}
								}
								else
								{
									num2 = 87;
									if (text == "势力战掉线")
									{
										num2 = 93;
										num2 = 50;
										if (World.势力战掉线玩家 != null)
										{
											num2 = 25;
											num2 = 147;
											if (!World.势力战掉线玩家.ContainsKey(array[1]))
											{
												num2 = 49;
												World.势力战掉线玩家.Add(array[1], array[2]);
												num2 = 139;
											}
										}
									}
								}
							}
							else
							{
								num2 = 64;
								if (num3 != 935011129)
								{
									num2 = 41;
									num2 = 158;
									if (num3 != 936733853)
									{
										num2 = 32;
										num2 = 31;
										if (num3 != 1115043000)
										{
											num2 = 37;
											num2 = 6;
										}
										else
										{
											num2 = 151;
											if (text == "狮吼功")
											{
												num2 = 114;
												狮吼功(array[1], array[2], array[3]);
												num2 = 146;
											}
										}
									}
									else
									{
										num2 = 128;
										if (text == "狮子吼")
										{
											num2 = 126;
											num2 = 156;
											if (Buffer.IsEquals(array[1], "OK"))
											{
												num2 = 79;
												World.发送全服狮子吼消息广播数据(int.Parse(array[2]), array[3], int.Parse(array[4]), array[5], int.Parse(array[6]), int.Parse(array[7]), int.Parse(array[8]));
												num2 = 48;
											}
											else
											{
												num2 = 95;
												if (World.list.TryGetValue(int.Parse(array[2]), out value))
												{
													num2 = 153;
													value.Player.GameMessage("Tiêìng râÌm cuÒa sý týÒ hôìng xiêìp haÌng.....");
													num2 = 13;
												}
											}
										}
									}
								}
								else
								{
									num2 = 39;
									if (text == "获取服务器列表")
									{
										num2 = 103;
										players2 = World.检查玩家(array[1]);
										num2 = 70;
										if (players2 != null)
										{
											num2 = 33;
											num5 = 2;
											num2 = 28;
											while (true)
											{
												num2 = 40;
												if (num5 >= array.Length - 1)
												{
													break;
												}
												players2.更新服务器列表(array[num5]);
												num5++;
												num2 = 91;
											}
											num2 = 110;
											num2 = 52;
										}
									}
								}
							}
						}
						else
						{
							num2 = 34;
							if (num3 <= 1613984784)
							{
								num2 = 46;
								num2 = 1;
								if (num3 != 1306863018)
								{
									num2 = 141;
									num2 = 44;
									if (num3 != 1409266929)
									{
										num2 = 74;
										num2 = 21;
										if (num3 != 1613984784)
										{
											num2 = 92;
											num2 = 73;
										}
										else
										{
											num2 = 61;
											if (text == "移除势力战掉线")
											{
												num2 = 7;
												num2 = 22;
												if (World.势力战掉线玩家 != null)
												{
													num2 = 164;
													num2 = 2;
													if (World.势力战掉线玩家.ContainsKey(array[1]))
													{
														num2 = 76;
														World.势力战掉线玩家.Remove(array[1]);
														num2 = 89;
													}
												}
											}
										}
									}
									else
									{
										num2 = 111;
										if (text == "传音消息")
										{
											num2 = 122;
											World.发送传音消息(int.Parse(array[1]), array[2], array[3], array[4], int.Parse(array[5]), array[6]);
											num2 = 155;
										}
									}
								}
								else
								{
									num2 = 30;
									if (text == "PK提示")
									{
										num2 = 19;
										PK提示(array[1], array[2]);
										num2 = 83;
									}
								}
							}
							else
							{
								num2 = 51;
								if (num3 != 1658660851)
								{
									num2 = 161;
									num2 = 125;
									if (num3 != 1846846822)
									{
										num2 = 23;
										num2 = 84;
										if (num3 != 1930274563)
										{
											num2 = 10;
											num2 = 94;
										}
										else
										{
											num2 = 15;
											if (text == "情侣提示")
											{
												num2 = 3;
												情侣提示(array[1], array[2]);
												num2 = 60;
											}
										}
									}
									else
									{
										num2 = 27;
										if (text == "更新配置")
										{
											num2 = 129;
											更新配置(array[1], array[2]);
											num2 = 149;
										}
									}
								}
								else
								{
									num2 = 63;
									if (text == "势力战进程")
									{
										num2 = 38;
										World.势力战进程 = int.Parse(array[1]);
										num2 = 69;
									}
								}
							}
						}
					}
					else
					{
						num2 = 112;
						if (num3 <= 2888238993u)
						{
							num2 = 20;
							num2 = 96;
							if (num3 <= 2048662807)
							{
								num2 = 72;
								num2 = 118;
								if (num3 != 2045065696)
								{
									num2 = 133;
									num2 = 160;
									if (num3 != 2048662807)
									{
										num2 = 137;
										num2 = 24;
									}
									else
									{
										num2 = 120;
										if (text == "势力战人数")
										{
											num2 = 43;
											World.势力战正人数 = int.Parse(array[1]);
											World.势力战邪人数 = int.Parse(array[2]);
											num2 = 88;
										}
									}
								}
								else
								{
									num2 = 106;
									if (text == "帮派消息")
									{
										num2 = 140;
										byte[] array2;
										array2 = smethod_0(array[2]);
										World.发送帮派消息(array[1], array2, array2.Length);
										num2 = 62;
									}
								}
							}
							else
							{
								num2 = 9;
								if (num3 != 2124471572)
								{
									num2 = 127;
									num2 = 4;
									if (num3 != 2831938062u)
									{
										num2 = 55;
										num2 = 16;
										if (num3 != 2888238993u)
										{
											num2 = 67;
											num2 = 100;
										}
										else
										{
											num2 = 144;
											if (text == "PVP")
											{
												num2 = 119;
												num4 = 1;
												num2 = 104;
												while (true)
												{
													num2 = 66;
													if (num4 >= array.Length)
													{
														break;
													}
													players = World.FindPlayerByName(array[num4]);
													num2 = 75;
													if (players != null)
													{
														num2 = 113;
														players.FLD_VIP = 1;
														players.更新人物数据(players);
														num2 = 78;
													}
													num4++;
													num2 = 109;
												}
												num2 = 124;
												num2 = 143;
											}
										}
									}
									else
									{
										num2 = 107;
										if (text == "刷怪掉宝")
										{
											num2 = 47;
											刷怪掉宝(array[1], array[2], array[3]);
											num2 = 18;
										}
									}
								}
								else
								{
									num2 = 17;
									if (text == "用户踢出")
									{
										num2 = 56;
										num2 = 59;
										if (array[1].Length != 0)
										{
											num2 = 14;
											用户踢出(int.Parse(array[1]));
											num2 = 68;
										}
									}
								}
							}
						}
						else
						{
							num2 = 0;
							if (num3 <= 3264094646u)
							{
								num2 = 152;
								num2 = 86;
								if (num3 != 2956427845u)
								{
									num2 = 57;
									num2 = 98;
									if (num3 != 2978865490u)
									{
										num2 = 131;
										num2 = 108;
										if (num3 != 3264094646u)
										{
											num2 = 138;
											num2 = 136;
										}
										else
										{
											num2 = 35;
											if (text == "帐号服务器断开连接")
											{
												num2 = 90;
												num2 = 134;
												if (socket_0 != null)
												{
													num2 = 163;
													socket_0.Close();
													num2 = 53;
												}
											}
										}
									}
									else
									{
										num2 = 8;
										if (text == "用户换线登陆")
										{
											num2 = 154;
											Form1.WriteLine(1, "收到LS：" + @string);
											用户换线登陆(int.Parse(array[4]), array[1], array[2], array[3], array[7], array[8], array[9], array[10], array[11], array[12], array[13], array[6], array[14]);
											num2 = 132;
										}
									}
								}
								else
								{
									num2 = 97;
									if (text == "用户登陆")
									{
										num2 = 102;
										用户登陆(int.Parse(array[2]), array[1], array[3], array[4], array[5], array[6], array[7], array[8], array[9]);
										num2 = 36;
									}
								}
							}
							else
							{
								num2 = 71;
								if (num3 != 3727864345u)
								{
									num2 = 162;
									num2 = 26;
									if (num3 != 4014676641u)
									{
										num2 = 121;
										num2 = 123;
										if (num3 != 4253856169u)
										{
											num2 = 54;
											num2 = 159;
										}
										else
										{
											num2 = 117;
											if (text == "OpClient")
											{
												num2 = 5;
												try
												{
													while (true)
													{
														Players players3;
														players3 = World.检查玩家世界ID(int.Parse(array[1]));
														num2 = 4;
														int num6;
														num6 = 4;
														while (true)
														{
															switch ((players3 != null) ? 1 : 9)
															{
															case 8:
																goto end_IL_0a34;
															case 1:
																num2 = 10;
																num6 = 10;
																goto case 10;
															case 9:
																if (World.list.TryGetValue(int.Parse(array[1]), out value2))
																{
																	num2 = 11;
																	num6 = 11;
																	goto case 11;
																}
																goto case 2;
															case 10:
																if (players3.Client != null)
																{
																	num2 = 6;
																	num6 = 6;
																	goto case 6;
																}
																goto case 2;
															case 6:
																players3.OpClient(int.Parse(array[2]));
																num2 = 2;
																num6 = 2;
																goto case 2;
															case 11:
																num2 = 5;
																num6 = 5;
																goto case 5;
															case 5:
															{
																if (value2.Player != null)
																{
																	num2 = 0;
																	num6 = 0;
																	goto case 0;
																}
																byte[] array3;
																array3 = Converter.hexStringToByte("AA5512000100BB00040001000000000000000000000055AA");
																System.Buffer.BlockCopy(Buffer.GetBytes(int.Parse(array[2])), 0, array3, 10, 2);
																System.Buffer.BlockCopy(Buffer.GetBytes(int.Parse(array[1])), 0, array3, 4, 2);
																value2.Send(array3, array3.Length);
																num2 = 3;
																num6 = 3;
																goto case 2;
															}
															case 0:
																value2.Player.OpClient(int.Parse(array[2]));
																num2 = 7;
																num6 = 7;
																goto case 2;
															case 2:
															case 3:
															case 7:
																num2 = 8;
																num6 = 8;
																goto end_IL_0a34;
															case 4:
																continue;
															}
															break;
														}
													}
													end_IL_0a34:;
												}
												catch
												{
												}
											}
										}
									}
									else
									{
										num2 = 42;
										if (text == "发送公告")
										{
											num2 = 148;
											发送公告(int.Parse(array[1]), array[2]);
											num2 = 58;
										}
									}
								}
								else
								{
									num2 = 116;
									if (text == "用户踢出ID")
									{
										num2 = 45;
										num2 = 77;
										if (array[1].Length != 0)
										{
											num2 = 80;
											用户踢出ID(array[1]);
											num2 = 11;
										}
									}
								}
							}
						}
					}
				}
				num2 = 101;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "验证服务器接收出错：" + @string + ex.Message);
			}
		}

		private static byte[] smethod_0(string string_0)
		{
			int num;
			num = 15;
			byte[] array;
			array = null;
			int num2;
			num2 = 0;
			string_0 = string_0.Replace("      ", string.Empty);
			if (string_0.Length % 2 != 0)
			{
				string_0 += "      ";
			}
			array = new byte[string_0.Length / 2];
			for (num2 = 0; num2 < array.Length; num2++)
			{
				array[num2] = Convert.ToByte(string_0.Substring(num2 * 2, 2), 16);
			}
			return array;
		}

		public void 更新配置(string string_0, string string_1)
		{
			Players players;
			players = World.检查玩家(string_0);
			if (players != null)
			{
				if (players.快捷栏.Contains(1008000044))
				{
					players.人物追加最大_HP += 300;
				}
				if (players.快捷栏.Contains(1008000045))
				{
					players.人物追加最大_MP += 200;
				}
				if (!players.是否更新配置)
				{
					byte[] array;
					array = Converter.hexStringToByte(string_1);
					System.Buffer.BlockCopy(Buffer.GetBytes(players.UserSessionID), 0, array, 4, 2);
					players.换线更新配置(array, array.Length);
				}
				players.客户端设置 = string_1;
				players.更新HP_MP_SP();
			}
		}

		public void 用户登陆(int int_0, string string_0, string string_1, string string_2, string string_3, string string_4, string string_5, string string_6, string string_7)
		{
			int num;
			num = 12;
			try
			{
				NetState value;
				value = null;
				if (World.list.TryGetValue(int_0, out value))
				{
					value.Player.连接登陆2(string_0, string_1, string_2, string_3, string_4, string_5, string_6, string_7);
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "验证服务器用户登陆出错：" + ex.Message);
			}
		}

		public void 用户换线登陆(int int_0, string string_0, string string_1, string string_2, string string_3, string string_4, string string_5, string string_6, string string_7, string string_8, string string_9, string string_10, string string_11)
		{
			int num;
			num = 8;
			try
			{
				NetState value;
				value = null;
				if (World.list.TryGetValue(int_0, out value))
				{
					value.Player.换线账号登陆(string_0, int.Parse(string_1), int.Parse(string_2), int_0, string_3, string_4, string_5, string_6, string_7, string_8, string_9, string_10, string_11);
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "验证用户换线登陆：" + ex.Message);
			}
		}

		public void 狮吼功(string string_0, string string_1, string string_2)
		{
			int num;
			num = 6;
			try
			{
				IEnumerator<Players> enumerator;
				enumerator = World.allConnectedChars.Values.GetEnumerator();
				try
				{
					Players players;
					players = null;
					while (enumerator.MoveNext())
					{
						enumerator.Current?.GameMessage(string_1, 21, string_0 + "：Xiêìp haÌng：" + string_2 + "Ðõòi");
					}
				}
				finally
				{
					int num2;
					num2 = 2;
					while (true)
					{
						switch (num2)
						{
						case 1:
							break;
						case 0:
							enumerator.Dispose();
							num2 = 1;
							continue;
						default:
							if (enumerator != null)
							{
								num2 = 0;
								continue;
							}
							break;
						}
						break;
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "发送狮吼功出错：" + ex.Message);
			}
		}

		public void 刷怪掉宝(string string_0, string string_1, string string_2)
		{
			int num;
			num = 10;
			try
			{
				World.全局提示("Kho báu sinh sản quái vật: dòng :" + string_2 + "hàng ", 22, string_1);
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "发送刷怪掉宝出错：" + ex.Message);
			}
		}

		public void 情侣提示(string string_0, string string_1)
		{
			int num;
			num = 14;
			try
			{
				World.全局提示("Lời khuyên cho cặp đôi :", 20, string_1);
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "发送刷怪掉宝出错：" + ex.Message);
			}
		}

		public void PK提示(string string_0, string string_1)
		{
			int num;
			num = 3;
			try
			{
				World.全局提示("Lời nhắc PK :", 24, string_1);
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "发送刷怪掉宝出错：" + ex.Message);
			}
		}

		public void 开启宝盒(string string_0, string string_1, string string_2)
		{
			int num;
			num = 16;
			try
			{
				World.全局提示("Mở hộp kho báu: dòng :" + string_2 + "hàng", 22, string_1);
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "发送开启宝盒出错：" + ex.Message);
			}
		}

		public void 发送公告(int int_0, string string_0)
		{
			int num;
			num = 3;
			try
			{
				IEnumerator<Players> enumerator;
				enumerator = World.allConnectedChars.Values.GetEnumerator();
				try
				{
					Players players;
					players = null;
					while (enumerator.MoveNext())
					{
						players = enumerator.Current;
						if (players != null)
						{
							switch (int_0)
							{
							case 0:
								players.THONG_BA0_HE_THONG_Gg(string_0);
								break;
							case 1:
								players.THONG_BA0_CHUYEN_KHAI_HE_THONG(string_0);
								break;
							case 2:
								players.GameMessage(string_0, 10, "GameMessage");
								break;
							}
						}
					}
				}
				finally
				{
					int num2;
					num2 = 0;
					while (true)
					{
						switch (num2)
						{
						case 1:
							break;
						default:
							if (enumerator != null)
							{
								num2 = 2;
								continue;
							}
							break;
						case 2:
							enumerator.Dispose();
							num2 = 1;
							continue;
						}
						break;
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "发送公告出错：" + ex.Message);
			}
		}

		public void 用户踢出(int int_0)
		{
			int num;
			num = 8;
			try
			{
				NetState value;
				value = null;
				Players players;
				players = World.检查玩家世界ID(int_0);
				string text;
				text = string.Empty;
				string text2;
				text2 = string.Empty;
				string text3;
				text3 = string.Empty;
				if (players != null)
				{
					text = players.Userid;
					text2 = players.UserName;
					text3 = players.Client.ToString();
					if (players.Client.挂机)
					{
						players.Client.DisposedOffline();
						World.离线数量--;
						if (World.离线数量 < 0)
						{
							World.离线数量 = 0;
						}
					}
					else
					{
						players.kickidlog("用户踢出()");
						players.OpClient(1);
						players.Logout();
						players.Client.Dispose();
					}
				}
				if (World.list.TryGetValue(int_0, out value))
				{
					value.delWorldIdd(int_0);
					value.Dispose();
				}
				Form1.WriteLine(3, "用户踢出      [" + text + "]-[" + text2 + "]" + text3);
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "验证服务器用户踢出出错：" + int_0 + "      " + ex.Message);
			}
		}

		public void 用户踢出ID(string string_0)
		{
			int num;
			num = 16;
			try
			{
				Players players;
				players = World.检查玩家(string_0);
				if (players == null)
				{
					return;
				}
				string userid;
				userid = players.Userid;
				string userName;
				userName = players.UserName;
				players.Client.ToString();
				if (players.Client.挂机)
				{
					players.Client.DisposedOffline();
					World.离线数量--;
					if (World.离线数量 < 0)
					{
						World.离线数量 = 0;
					}
				}
				else
				{
					players.OpClient(1);
					players.kickidlog("玩家重复登陆      -      用户踢出ID()");
					players.Logout();
					players.Client.Dispose();
				}
				World.conn.发送("踢出玩家ID|" + World.服务器ID + "|" + string_0);
				Form1.WriteLine(3, "玩家重复登陆      -      用户踢出ID      [" + players.Userid + "]-[" + players.UserName + "]" + players.Client.ToString());
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "验证服务器用户踢出出错：" + string_0 + "      " + ex.Message);
			}
		}
	}
}
