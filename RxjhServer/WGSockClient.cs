using System;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;

namespace RxjhServer
{
	public class WGSockClient : IDisposable
	{
		public Socket clientSocket;

		private RemoveWGClientDelegate removeFromTheServerList;

		private byte[] dataReceive;

		private bool disposed;

		public IPAddress IP
		{
			get
			{
				try
				{
					int num;
					num = 1;
					IPAddress result;
					result = null;
					int num2;
					num2 = 1;
					while (true)
					{
						object obj;
						switch ((!disposed) ? 2 : 4)
						{
						case 2:
							num = 0;
							num2 = 0;
							goto case 0;
						case 0:
							obj = ((IPEndPoint)clientSocket.RemoteEndPoint).Address;
							goto IL_0060;
						case 4:
							obj = null;
							goto IL_0060;
						default:
							continue;
						case 3:
							break;
							IL_0060:
							result = (IPAddress)obj;
							num = 3;
							num2 = 3;
							break;
						}
						break;
					}
					return result;
				}
				catch
				{
					Dispose();
				}
				return null;
			}
		}

		[DllImport("PkEnBk.dll", CharSet = CharSet.Ansi)]
		public static extern uint send_en(Socket socket_0, string astr1, int int_0, int flags);

		public WGSockClient(Socket from, RemoveWGClientDelegate rftsl)
		{
			dataReceive = new byte[102400];
			disposed = false;
			removeFromTheServerList = rftsl;
			clientSocket = from;
		}

		public void Dispose()
		{
			if (!disposed)
			{
				disposed = true;
				try
				{
					clientSocket.Shutdown(SocketShutdown.Both);
				}
				catch
				{
				}
				if (clientSocket != null)
				{
					clientSocket.Close();
				}
				clientSocket = null;
				if (removeFromTheServerList != null)
				{
					removeFromTheServerList(this);
				}
			}
		}

		public virtual void OnReceiveData(IAsyncResult iasyncResult_0)
		{
			int num;
			num = 5;
			try
			{
				byte[] array;
				array = null;
				int num2;
				num2 = 0;
				if (disposed)
				{
					return;
				}
				num2 = clientSocket.EndReceive(iasyncResult_0);
				if (num2 <= 0)
				{
					Dispose();
					return;
				}
				array = ProcessDataReceived(dataReceive, num2);
				if (array != null)
				{
					clientSocket.BeginSend(array, 0, array.Length, SocketFlags.None, OnSended, this);
				}
				else
				{
					clientSocket.BeginReceive(dataReceive, 0, dataReceive.Length, SocketFlags.None, OnReceiveData, this);
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine("{0}", ex.Message);
				Dispose();
			}
		}

		public void OnSended(IAsyncResult iasyncResult_0)
		{
			try
			{
				if (!disposed)
				{
					clientSocket.EndSend(iasyncResult_0);
					clientSocket.BeginReceive((iasyncResult_0.AsyncState as WGSockClient).dataReceive, 0, (iasyncResult_0.AsyncState as WGSockClient).dataReceive.Length, SocketFlags.None, OnReceiveData, iasyncResult_0.AsyncState);
				}
			}
			catch
			{
			}
		}

		public void OnSended2(IAsyncResult iasyncResult_0)
		{
			try
			{
				if (!disposed)
				{
					clientSocket.EndSend(iasyncResult_0);
				}
			}
			catch (Exception)
			{
			}
		}

		public virtual byte[] ProcessDataReceived(byte[] data, int length)
		{
			return null;
		}

		public virtual byte[] DataReceived2(byte[] data, int length)
		{
			return null;
		}

		public virtual void Sendd(string string_0)
		{
			byte[] bytes;
			bytes = Encoding.Default.GetBytes(string_0);
			发送(bytes, bytes.Length);
		}

		public virtual void 发送(byte[] toSendBuff, int int_0)
		{
			int num;
			num = 19;
			try
			{
				byte[] array;
				array = new byte[int_0 + 6];
				array[0] = 170;
				array[1] = 102;
				System.Buffer.BlockCopy(Buffer.GetBytes(int_0), 0, array, 2, 4);
				System.Buffer.BlockCopy(toSendBuff, 0, array, 6, int_0);
				clientSocket.BeginSend(array, 0, int_0 + 6, SocketFlags.None, OnSended2, this);
			}
			catch (SocketException ex)
			{
				Form1.WriteLine(1, "帐号服务器 发送出错：" + ex.Message);
			}
			catch (Exception ex2)
			{
				Form1.WriteLine(1, "帐号服务器 发送出错：" + ex2.Message);
			}
		}

		public virtual void Send(byte[] toSendBuff, int int_0)
		{
			try
			{
				if (!disposed)
				{
					byte[] array;
					array = new byte[int_0];
					System.Buffer.BlockCopy(toSendBuff, 0, array, 0, int_0);
					clientSocket.BeginSend(array, 0, int_0, SocketFlags.None, OnSended2, this);
				}
			}
			catch (Exception)
			{
			}
		}

		public virtual void Send(byte[] toSendBuff, int offset, int int_0)
		{
			try
			{
				byte[] array;
				array = null;
				if (!disposed)
				{
					array = new byte[int_0];
					System.Buffer.BlockCopy(toSendBuff, offset, array, 0, int_0);
					if (!disposed)
					{
						clientSocket.BeginSend(array, 0, int_0, SocketFlags.None, OnSended2, this);
					}
				}
			}
			catch (Exception)
			{
			}
		}

		public void Start()
		{
			clientSocket.BeginReceive(dataReceive, 0, dataReceive.Length, SocketFlags.None, OnReceiveData, this);
		}
	}
}
