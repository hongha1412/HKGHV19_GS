using System;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using System.Runtime.InteropServices;

namespace RxjhServer.Network
{
	public class Listener
	{
		private delegate void ShowMsg(string string_0);

		private AppState appState_0 = AppState.Stoped;

		public TcpServer Server = new TcpServer();

		private ShowMsg showMsg_0;

		private bool bool_0;

		private void method_0()
		{
			showMsg_0 = method_6;
			Server.Event_2 += Server_OnPrepareListen;
			Server.Event_0 += Server_OnAccept;
			Server.Event_1 += Server_OnSend;
			Server.Event_3 += Server_OnReceive;
			Server.Event_4 += Server_OnClose;
			Server.Event_5 += Server_OnShutdown;
			method_5(AppState.Stoped);
		}

		public Listener(ushort ushort_0)
		{
			try
			{
				bool_0 = false;
				method_0();
				method_1(ushort_0);
			}
			catch (Exception ex)
			{
				method_5(AppState.Error);
				method_6(ex.Message);
			}
		}

		~Listener()
		{
		}

		private void method_1(ushort ushort_0)
		{
			int num;
			num = 17;
			try
			{
				method_5(AppState.Starting);
				Server.IpAddress = "0.0.0.0";
				Server.Port = ushort_0;
				Server.SendPolicy = ((World.MainServer == 1) ? SendPolicy.Safe : SendPolicy.Direct);
				if (!Server.Start(World.ServerIDStart))
				{
					method_5(AppState.Stoped);
					throw new Exception($"监听端口失败 -> {Server.ErrorMessage}({Server.ErrorCode})");
				}
				World.主Socket = true;
				World.游戏服务器端口2 = ushort_0;
				method_6(string.Format("开始监听端口 {0}:{1}", "0.0.0.0", ushort_0));
				World.conn.发送("更新服务器端口|" + World.服务器ID + "|" + Hasher.GetIP() + "|" + ushort_0 + "|" + World.是否加密 + "|" + World.加密密钥);
				method_5(AppState.Started);
			}
			catch (Exception ex)
			{
				method_6(ex.Message);
			}
		}

		public void Stop()
		{
			int num;
			num = 4;
			try
			{
				method_5(AppState.Stoping);
				World.主Socket = false;
				if (!bool_0)
				{
					if (Server.Stop())
					{
						method_5(AppState.Stoped);
						bool_0 = true;
					}
					else
					{
						method_6("停止通信服务出错");
					}
				}
			}
			catch (Exception ex)
			{
				method_6("停止通信服务出错2 " + ex.Message);
			}
		}

		public void Dispose()
		{
			int num;
			num = 14;
			try
			{
				Server.Destroy();
			}
			catch (Exception ex)
			{
				method_6("终止通信服务出错 " + ex.Message);
			}
		}

		private HandleResult Server_OnShutdown()
		{
			method_6("停止通信组件服务");
			return HandleResult.Ok;
		}

		private void method_2(IntPtr intptr_0)
		{
			int num;
			num = 6;
			try
			{
				int num2;
				num2 = 1;
				while (true)
				{
					switch (num2)
					{
					case 0:
						return;
					case 2:
						throw new Exception($"断开连接({intptr_0}) 错误");
					}
					if (!Server.Disconnect(intptr_0))
					{
						num2 = 2;
						continue;
					}
					method_6($"$({intptr_0}) 断开连接");
					num2 = 0;
				}
			}
			catch (Exception ex)
			{
				method_6(ex.Message);
			}
		}

		private HandleResult Server_OnPrepareListen(IntPtr intptr_0)
		{
			return HandleResult.Ok;
		}

		private ClientInfo method_3(IntPtr intptr_0, string string_0, ushort ushort_0)
		{
			try
			{
				ClientInfo clientInfo;
				clientInfo = new ClientInfo();
				clientInfo.ConnId = intptr_0;
				clientInfo.IpAddress = string_0;
				clientInfo.Port = ushort_0;
				clientInfo.Server = Server;
				clientInfo.WorldId = method_4(string_0);
				return clientInfo;
			}
			catch
			{
			}
			return null;
		}

		private int method_4(string string_0)
		{
			int num;
			num = 0;
			bool flag;
			flag = false;
			NetState value;
			for (int i = World.服务器ID * 100; i < 65500; i++)
			{
				if (!World.list.TryGetValue(i, out value) && i < 3000)
				{
					return i;
				}
			}
			if (!flag)
			{
				for (num = 300; num < 65500; num++)
				{
					if (!World.list.TryGetValue(num, out value))
					{
						return num;
					}
				}
			}
			return 0;
		}

		private static long smethod_0(string string_0)
		{
			char[] separator;
			separator = new char[1]
			{
				'.'
			};
			string[] array;
			array = string_0.Split(separator);
			return (long.Parse(array[0]) << 24) | (long.Parse(array[1]) << 16) | (long.Parse(array[2]) << 8) | long.Parse(array[3]);
		}

		private HandleResult Server_OnAccept(IntPtr intptr_0, IntPtr intptr_1)
		{
			int num;
			num = 0;
			int num2;
			num2 = 0;
			ClientInfo clientInfo;
			clientInfo = null;
			IPAddress iPAddress;
			iPAddress = null;
			DateTime dateTime;
			dateTime = default(DateTime);
			int num3;
			num3 = 0;
			IEnumerator<NetState> enumerator;
			enumerator = null;
			ClientInfo clientInfo2;
			clientInfo2 = null;
			NetState netState;
			netState = null;
			TimeSpan timeSpan;
			timeSpan = default(TimeSpan);
			NetState netState2;
			netState2 = null;
			string string_;
			string_ = string.Empty;
			ushort ushort_;
			ushort_ = 0;
			num2 = 7;
			if (Server.GetRemoteAddress(intptr_0, ref string_, ref ushort_))
			{
				num2 = 6;
				num2 = 23;
				if (World.封IP)
				{
					num2 = 30;
					iPAddress = new IPAddress((uint)IPAddress.HostToNetworkOrder((int)smethod_0(string_)));
					num2 = 20;
					if (World.BipList.Contains(iPAddress))
					{
						num2 = 9;
						num2 = 24;
						if (World.断开连接)
						{
							num2 = 19;
							method_2(intptr_0);
							num2 = 10;
						}
						num2 = 28;
						if (World.关闭连接)
						{
							num2 = 1;
							Stop();
							num2 = 16;
						}
					}
					dateTime = DateTime.Now;
					num3 = 0;
					enumerator = World.list.Values.GetEnumerator();
					num2 = 25;
					try
					{
						num2 = 3;
						while (true)
						{
							num2 = 4;
							if (!enumerator.MoveNext())
							{
								break;
							}
							netState = enumerator.Current;
							num2 = 6;
							if (netState.ToString() == iPAddress.ToString())
							{
								num2 = 0;
								dateTime = netState.Ljtime;
								num3++;
								num2 = 5;
							}
						}
						num2 = 1;
						num2 = 2;
					}
					finally
					{
						num2 = 2;
						while (true)
						{
							switch (num2)
							{
							case 0:
								break;
							default:
								if (enumerator != null)
								{
									num2 = 1;
									continue;
								}
								break;
							case 1:
								enumerator.Dispose();
								num2 = 0;
								continue;
							}
							break;
						}
					}
					num2 = 15;
					if (num3 > World.游戏登陆端口最大连接数)
					{
						num2 = 18;
						timeSpan = DateTime.Now.Subtract(dateTime);
						num2 = 12;
						if ((int)timeSpan.TotalMilliseconds < World.游戏登陆端口最大连接时间数)
						{
							num2 = 17;
							Form1.WriteLine(1, "到达IP最大连接数" + iPAddress.ToString());
							num2 = 4;
							if (World.加入过滤列表)
							{
								num2 = 3;
								num2 = 13;
								if (!World.BipList.Contains(iPAddress))
								{
									num2 = 2;
									World.BipList.Add(iPAddress);
									num2 = 0;
								}
							}
							method_2(intptr_0);
							num2 = 29;
							try
							{
								Queue queue;
								queue = Queue.Synchronized(new Queue());
								IEnumerator<NetState> enumerator2;
								enumerator2 = World.list.Values.GetEnumerator();
								num2 = 2;
								try
								{
									num2 = 4;
									while (true)
									{
										num2 = 5;
										if (!enumerator2.MoveNext())
										{
											break;
										}
										netState2 = enumerator2.Current;
										num2 = 0;
										if (netState2.ToString() == iPAddress.ToString())
										{
											num2 = 6;
											queue.Enqueue(netState2);
											num2 = 2;
										}
									}
									num2 = 3;
									num2 = 1;
								}
								finally
								{
									num2 = 1;
									while (true)
									{
										switch (num2)
										{
										case 0:
											break;
										default:
											if (enumerator2 != null)
											{
												num2 = 2;
												continue;
											}
											break;
										case 2:
											enumerator2.Dispose();
											num2 = 0;
											continue;
										}
										break;
									}
								}
								while (true)
								{
									num2 = 4;
									if (queue.Count <= 0)
									{
										break;
									}
									((NetState)queue.Dequeue()).Dispose();
									num2 = 3;
								}
								num2 = 1;
								num2 = 0;
							}
							catch
							{
							}
						}
					}
					else
					{
						clientInfo2 = method_3(intptr_0, string_, ushort_);
						num2 = 27;
						if (Server.SetConnectionExtra(intptr_0, clientInfo2))
						{
							num2 = 21;
							new NetState(clientInfo2).Start();
							num2 = 14;
						}
						else
						{
							method_6($" > [{intptr_0},OnAccept] -> SetConnectionExtra(connId, ci) Error");
							num2 = 8;
						}
					}
				}
				else
				{
					clientInfo = method_3(intptr_0, string_, ushort_);
					num2 = 5;
					if (Server.SetConnectionExtra(intptr_0, clientInfo))
					{
						num2 = 31;
						new NetState(clientInfo).Start();
						num2 = 22;
					}
					else
					{
						method_6($" > [{intptr_0},OnAccept] -> SetConnectionExtra(connId, ci) Error");
						num2 = 26;
					}
				}
			}
			else
			{
				method_6($" > [{intptr_0},OnAccept] -> GetRemoteAddress(connId, ref ip, ref port) Error");
				num2 = 11;
			}
			return HandleResult.Ok;
		}

		private HandleResult Server_OnSend(IntPtr intptr_0, byte[] byte_0)
		{
			World.发送速度 += byte_0.Length;
			return HandleResult.Ok;
		}

		private HandleResult Server_OnReceive(IntPtr intptr_0, byte[] byte_0)
		{
			int num;
			num = 12;
			try
			{
				int num2;
				num2 = 0;
				int num3;
				num3 = 0;
				Lock @lock;
				@lock = null;
				ClientInfo clientInfo;
				clientInfo = null;
				IntPtr intptr_;
				intptr_ = IntPtr.Zero;
				num2 = 0;
				if (Server.GetConnectionExtra(intptr_0, ref intptr_))
				{
					num2 = 3;
					clientInfo = (ClientInfo)Marshal.PtrToStructure(intptr_, typeof(ClientInfo));
					num3 = byte_0.Length;
					num2 = 7;
					if (num3 <= 0)
					{
						num2 = 6;
						num2 = 2;
						return HandleResult.Error;
					}
					World.接收速度 += num3;
					@lock = new Lock(clientInfo.Client.m_Buffer, "this.m_Buffer");
					num2 = 1;
					try
					{
						clientInfo.Client.m_Buffer.Enqueue(byte_0, 0, num3);
					}
					finally
					{
						num2 = 0;
						while (true)
						{
							switch (num2)
							{
							case 1:
								break;
							default:
								if (@lock != null)
								{
									num2 = 2;
									continue;
								}
								break;
							case 2:
								((IDisposable)@lock).Dispose();
								num2 = 1;
								continue;
							}
							break;
						}
					}
					clientInfo.Client.HandleReceive(clientInfo.Client);
					num2 = 4;
				}
				num2 = 5;
				return HandleResult.Ok;
			}
			catch (Exception)
			{
				return HandleResult.Error;
			}
		}

		private HandleResult Server_OnClose(IntPtr intptr_0, SocketOperation socketOperation_0, int int_0)
		{
			int num;
			num = 3;
			int num2;
			num2 = 0;
			try
			{
				IntPtr intptr_;
				intptr_ = IntPtr.Zero;
				if (Server.GetConnectionExtra(intptr_0, ref intptr_))
				{
					num2 = 1;
					((ClientInfo)Marshal.PtrToStructure(intptr_, typeof(ClientInfo))).Client.logout(socketOperation_0, int_0);
					num2 = 2;
				}
				if (int_0 == 0)
				{
					method_6($"[Ngắt kết nối ID kết nối :{intptr_0} ExceStep:{num2}]");
				}
				else
				{
					method_6($"[Ngắt kết nối ID kết nối :{intptr_0} ExceStep:{num2}] -> OP:{socketOperation_0},CODE:{int_0}");
				}
				num2 = 3;
				if (!Server.SetConnectionExtra(intptr_0, null))
				{
					num2 = 4;
					method_6($"[断开错误:SetConnectionExtra({intptr_0}, null) fail ExceStep:{4}] -> OP:{socketOperation_0},CODE:{int_0}");
				}
			}
			catch (Exception ex)
			{
				method_6("断开错误 连接ID:" + intptr_0 + " OP:" + socketOperation_0.ToString() + " CODE:" + int_0 + " ExceStep:" + num2 + " ExceptionMsg:" + ex.Message);
			}
			return HandleResult.Ok;
		}

		private void method_5(AppState appState_1)
		{
			appState_0 = appState_1;
			World.SocketState = appState_0.ToString();
		}

		private void method_6(string string_0)
		{
			Form1.WriteLine(1, string_0);
		}
	}
}
