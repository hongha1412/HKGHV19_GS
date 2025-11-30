using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading;

namespace RxjhServer.Network
{
	public class TcpServer
	{
		protected IntPtr _pServer = IntPtr.Zero;

		protected IntPtr pListener = IntPtr.Zero;

		protected bool IsCreate;

		private Sdk.OnPrepareListen onPrepareListen_0;

		private Sdk.OnAccept onAccept_0;

		private Sdk.OnReceive onReceive_0;

		private Sdk.OnSend onSend_0;

		private Sdk.OnClose onClose_0;

		private Sdk.OnShutdown onShutdown_0;

		[CompilerGenerated]
		private string string_0;

		[CompilerGenerated]
		private ushort ushort_0;

		[CompilerGenerated]
		private TcpServerEvent.OnAcceptEventHandler onAcceptEventHandler_0;

		[CompilerGenerated]
		private TcpServerEvent.OnSendEventHandler onSendEventHandler_0;

		[CompilerGenerated]
		private TcpServerEvent.OnPrepareListenEventHandler onPrepareListenEventHandler_0;

		[CompilerGenerated]
		private TcpServerEvent.OnReceiveEventHandler onReceiveEventHandler_0;

		[CompilerGenerated]
		private TcpServerEvent.OnCloseEventHandler onCloseEventHandler_0;

		[CompilerGenerated]
		private TcpServerEvent.OnShutdownEventHandler onShutdownEventHandler_0;

		[CompilerGenerated]
		private string _003CIpAddress_003Ek__BackingField;

		[CompilerGenerated]
		private ushort _003CPort_003Ek__BackingField;

		protected IntPtr pServer
		{
			get
			{
				return _pServer;
			}
			set
			{
				_pServer = value;
			}
		}

		public string IpAddress
		{
			get;
			set;
		}

		public ushort Port
		{
			get;
			set;
		}

		public bool IsStarted
		{
			get
			{
				if (!(pServer == IntPtr.Zero))
				{
					return Sdk.HP_Server_HasStarted(pServer);
				}
				return false;
			}
		}

		public ServiceState State => Sdk.HP_Server_GetState(pServer);

		public uint ConnectionCount => Sdk.HP_Server_GetConnectionCount(pServer);

		public uint WorkerThreadCount
		{
			get
			{
				return Sdk.HP_Server_GetWorkerThreadCount(pServer);
			}
			set
			{
				Sdk.HP_Server_SetWorkerThreadCount(pServer, value);
			}
		}

		public uint AcceptSocketCount
		{
			get
			{
				return Sdk.HP_TcpServer_GetAcceptSocketCount(pServer);
			}
			set
			{
				Sdk.HP_TcpServer_SetAcceptSocketCount(pServer, value);
			}
		}

		public uint SocketBufferSize
		{
			get
			{
				return Sdk.HP_TcpServer_GetSocketBufferSize(pServer);
			}
			set
			{
				Sdk.HP_TcpServer_SetSocketBufferSize(pServer, value);
			}
		}

		public uint SocketListenQueue
		{
			get
			{
				return Sdk.HP_TcpServer_GetSocketListenQueue(pServer);
			}
			set
			{
				Sdk.HP_TcpServer_SetSocketListenQueue(pServer, value);
			}
		}

		public uint FreeSocketObjLockTime
		{
			get
			{
				return Sdk.HP_Server_GetFreeSocketObjLockTime(pServer);
			}
			set
			{
				Sdk.HP_Server_SetFreeSocketObjLockTime(pServer, value);
			}
		}

		public uint FreeSocketObjPool
		{
			get
			{
				return Sdk.HP_Server_GetFreeSocketObjPool(pServer);
			}
			set
			{
				Sdk.HP_Server_SetFreeSocketObjPool(pServer, value);
			}
		}

		public uint FreeSocketObjHold
		{
			get
			{
				return Sdk.HP_Server_GetFreeSocketObjHold(pServer);
			}
			set
			{
				Sdk.HP_Server_SetFreeSocketObjHold(pServer, value);
			}
		}

		public uint FreeBufferObjPool
		{
			get
			{
				return Sdk.HP_Server_GetFreeBufferObjPool(pServer);
			}
			set
			{
				Sdk.HP_Server_SetFreeBufferObjPool(pServer, value);
			}
		}

		public uint FreeBufferObjHold
		{
			get
			{
				return Sdk.HP_Server_GetFreeBufferObjHold(pServer);
			}
			set
			{
				Sdk.HP_Server_SetFreeBufferObjHold(pServer, value);
			}
		}

		public uint KeepAliveTime
		{
			get
			{
				return Sdk.HP_TcpServer_GetKeepAliveTime(pServer);
			}
			set
			{
				Sdk.HP_TcpServer_SetKeepAliveTime(pServer, value);
			}
		}

		public uint KeepAliveInterval
		{
			get
			{
				return Sdk.HP_TcpServer_GetKeepAliveInterval(pServer);
			}
			set
			{
				Sdk.HP_TcpServer_SetKeepAliveInterval(pServer, value);
			}
		}

		public bool MarkSilence
		{
			get
			{
				return Sdk.HP_Server_IsMarkSilence(pServer);
			}
			set
			{
				Sdk.HP_Server_SetMarkSilence(pServer, value);
			}
		}

		public SendPolicy SendPolicy
		{
			get
			{
				return Sdk.HP_Server_GetSendPolicy(pServer);
			}
			set
			{
				Sdk.HP_Server_SetSendPolicy(pServer, value);
			}
		}

		public SocketError ErrorCode => Sdk.HP_Server_GetLastError(pServer);

		public string ErrorMessage => Marshal.PtrToStringUni(Sdk.HP_Server_GetLastErrorDesc(pServer));

		public event TcpServerEvent.OnAcceptEventHandler Event_0
		{
			[CompilerGenerated]
			add
			{
				TcpServerEvent.OnAcceptEventHandler onAcceptEventHandler;
				onAcceptEventHandler = null;
				TcpServerEvent.OnAcceptEventHandler onAcceptEventHandler2;
				onAcceptEventHandler2 = onAcceptEventHandler_0;
				do
				{
					onAcceptEventHandler = onAcceptEventHandler2;
					TcpServerEvent.OnAcceptEventHandler value2;
					value2 = (TcpServerEvent.OnAcceptEventHandler)Delegate.Combine(onAcceptEventHandler, value);
					onAcceptEventHandler2 = Interlocked.CompareExchange(ref onAcceptEventHandler_0, value2, onAcceptEventHandler);
				}
				while ((object)onAcceptEventHandler2 != onAcceptEventHandler);
			}
			[CompilerGenerated]
			remove
			{
				TcpServerEvent.OnAcceptEventHandler onAcceptEventHandler;
				onAcceptEventHandler = null;
				TcpServerEvent.OnAcceptEventHandler onAcceptEventHandler2;
				onAcceptEventHandler2 = onAcceptEventHandler_0;
				do
				{
					onAcceptEventHandler = onAcceptEventHandler2;
					TcpServerEvent.OnAcceptEventHandler value2;
					value2 = (TcpServerEvent.OnAcceptEventHandler)Delegate.Remove(onAcceptEventHandler, value);
					onAcceptEventHandler2 = Interlocked.CompareExchange(ref onAcceptEventHandler_0, value2, onAcceptEventHandler);
				}
				while ((object)onAcceptEventHandler2 != onAcceptEventHandler);
			}
		}

		public event TcpServerEvent.OnSendEventHandler Event_1
		{
			[CompilerGenerated]
			add
			{
				TcpServerEvent.OnSendEventHandler onSendEventHandler;
				onSendEventHandler = null;
				TcpServerEvent.OnSendEventHandler onSendEventHandler2;
				onSendEventHandler2 = onSendEventHandler_0;
				do
				{
					onSendEventHandler = onSendEventHandler2;
					TcpServerEvent.OnSendEventHandler value2;
					value2 = (TcpServerEvent.OnSendEventHandler)Delegate.Combine(onSendEventHandler, value);
					onSendEventHandler2 = Interlocked.CompareExchange(ref onSendEventHandler_0, value2, onSendEventHandler);
				}
				while ((object)onSendEventHandler2 != onSendEventHandler);
			}
			[CompilerGenerated]
			remove
			{
				TcpServerEvent.OnSendEventHandler onSendEventHandler;
				onSendEventHandler = null;
				TcpServerEvent.OnSendEventHandler onSendEventHandler2;
				onSendEventHandler2 = onSendEventHandler_0;
				do
				{
					onSendEventHandler = onSendEventHandler2;
					TcpServerEvent.OnSendEventHandler value2;
					value2 = (TcpServerEvent.OnSendEventHandler)Delegate.Remove(onSendEventHandler, value);
					onSendEventHandler2 = Interlocked.CompareExchange(ref onSendEventHandler_0, value2, onSendEventHandler);
				}
				while ((object)onSendEventHandler2 != onSendEventHandler);
			}
		}

		public event TcpServerEvent.OnPrepareListenEventHandler Event_2
		{
			[CompilerGenerated]
			add
			{
				TcpServerEvent.OnPrepareListenEventHandler onPrepareListenEventHandler;
				onPrepareListenEventHandler = null;
				TcpServerEvent.OnPrepareListenEventHandler onPrepareListenEventHandler2;
				onPrepareListenEventHandler2 = onPrepareListenEventHandler_0;
				do
				{
					onPrepareListenEventHandler = onPrepareListenEventHandler2;
					TcpServerEvent.OnPrepareListenEventHandler value2;
					value2 = (TcpServerEvent.OnPrepareListenEventHandler)Delegate.Combine(onPrepareListenEventHandler, value);
					onPrepareListenEventHandler2 = Interlocked.CompareExchange(ref onPrepareListenEventHandler_0, value2, onPrepareListenEventHandler);
				}
				while ((object)onPrepareListenEventHandler2 != onPrepareListenEventHandler);
			}
			[CompilerGenerated]
			remove
			{
				TcpServerEvent.OnPrepareListenEventHandler onPrepareListenEventHandler;
				onPrepareListenEventHandler = null;
				TcpServerEvent.OnPrepareListenEventHandler onPrepareListenEventHandler2;
				onPrepareListenEventHandler2 = onPrepareListenEventHandler_0;
				do
				{
					onPrepareListenEventHandler = onPrepareListenEventHandler2;
					TcpServerEvent.OnPrepareListenEventHandler value2;
					value2 = (TcpServerEvent.OnPrepareListenEventHandler)Delegate.Remove(onPrepareListenEventHandler, value);
					onPrepareListenEventHandler2 = Interlocked.CompareExchange(ref onPrepareListenEventHandler_0, value2, onPrepareListenEventHandler);
				}
				while ((object)onPrepareListenEventHandler2 != onPrepareListenEventHandler);
			}
		}

		public event TcpServerEvent.OnReceiveEventHandler Event_3
		{
			[CompilerGenerated]
			add
			{
				TcpServerEvent.OnReceiveEventHandler onReceiveEventHandler;
				onReceiveEventHandler = null;
				TcpServerEvent.OnReceiveEventHandler onReceiveEventHandler2;
				onReceiveEventHandler2 = onReceiveEventHandler_0;
				do
				{
					onReceiveEventHandler = onReceiveEventHandler2;
					TcpServerEvent.OnReceiveEventHandler value2;
					value2 = (TcpServerEvent.OnReceiveEventHandler)Delegate.Combine(onReceiveEventHandler, value);
					onReceiveEventHandler2 = Interlocked.CompareExchange(ref onReceiveEventHandler_0, value2, onReceiveEventHandler);
				}
				while ((object)onReceiveEventHandler2 != onReceiveEventHandler);
			}
			[CompilerGenerated]
			remove
			{
				TcpServerEvent.OnReceiveEventHandler onReceiveEventHandler;
				onReceiveEventHandler = null;
				TcpServerEvent.OnReceiveEventHandler onReceiveEventHandler2;
				onReceiveEventHandler2 = onReceiveEventHandler_0;
				do
				{
					onReceiveEventHandler = onReceiveEventHandler2;
					TcpServerEvent.OnReceiveEventHandler value2;
					value2 = (TcpServerEvent.OnReceiveEventHandler)Delegate.Remove(onReceiveEventHandler, value);
					onReceiveEventHandler2 = Interlocked.CompareExchange(ref onReceiveEventHandler_0, value2, onReceiveEventHandler);
				}
				while ((object)onReceiveEventHandler2 != onReceiveEventHandler);
			}
		}

		public event TcpServerEvent.OnCloseEventHandler Event_4
		{
			[CompilerGenerated]
			add
			{
				TcpServerEvent.OnCloseEventHandler onCloseEventHandler;
				onCloseEventHandler = null;
				TcpServerEvent.OnCloseEventHandler onCloseEventHandler2;
				onCloseEventHandler2 = onCloseEventHandler_0;
				do
				{
					onCloseEventHandler = onCloseEventHandler2;
					TcpServerEvent.OnCloseEventHandler value2;
					value2 = (TcpServerEvent.OnCloseEventHandler)Delegate.Combine(onCloseEventHandler, value);
					onCloseEventHandler2 = Interlocked.CompareExchange(ref onCloseEventHandler_0, value2, onCloseEventHandler);
				}
				while ((object)onCloseEventHandler2 != onCloseEventHandler);
			}
			[CompilerGenerated]
			remove
			{
				TcpServerEvent.OnCloseEventHandler onCloseEventHandler;
				onCloseEventHandler = null;
				TcpServerEvent.OnCloseEventHandler onCloseEventHandler2;
				onCloseEventHandler2 = onCloseEventHandler_0;
				do
				{
					onCloseEventHandler = onCloseEventHandler2;
					TcpServerEvent.OnCloseEventHandler value2;
					value2 = (TcpServerEvent.OnCloseEventHandler)Delegate.Remove(onCloseEventHandler, value);
					onCloseEventHandler2 = Interlocked.CompareExchange(ref onCloseEventHandler_0, value2, onCloseEventHandler);
				}
				while ((object)onCloseEventHandler2 != onCloseEventHandler);
			}
		}

		public event TcpServerEvent.OnShutdownEventHandler Event_5
		{
			[CompilerGenerated]
			add
			{
				TcpServerEvent.OnShutdownEventHandler onShutdownEventHandler;
				onShutdownEventHandler = null;
				TcpServerEvent.OnShutdownEventHandler onShutdownEventHandler2;
				onShutdownEventHandler2 = onShutdownEventHandler_0;
				do
				{
					onShutdownEventHandler = onShutdownEventHandler2;
					TcpServerEvent.OnShutdownEventHandler value2;
					value2 = (TcpServerEvent.OnShutdownEventHandler)Delegate.Combine(onShutdownEventHandler, value);
					onShutdownEventHandler2 = Interlocked.CompareExchange(ref onShutdownEventHandler_0, value2, onShutdownEventHandler);
				}
				while ((object)onShutdownEventHandler2 != onShutdownEventHandler);
			}
			[CompilerGenerated]
			remove
			{
				TcpServerEvent.OnShutdownEventHandler onShutdownEventHandler;
				onShutdownEventHandler = null;
				TcpServerEvent.OnShutdownEventHandler onShutdownEventHandler2;
				onShutdownEventHandler2 = onShutdownEventHandler_0;
				do
				{
					onShutdownEventHandler = onShutdownEventHandler2;
					TcpServerEvent.OnShutdownEventHandler value2;
					value2 = (TcpServerEvent.OnShutdownEventHandler)Delegate.Remove(onShutdownEventHandler, value);
					onShutdownEventHandler2 = Interlocked.CompareExchange(ref onShutdownEventHandler_0, value2, onShutdownEventHandler);
				}
				while ((object)onShutdownEventHandler2 != onShutdownEventHandler);
			}
		}

		public TcpServer()
		{
			CreateListener();
		}

		~TcpServer()
		{
			Destroy();
		}

		protected virtual bool CreateListener()
		{
			if (!IsCreate && !(pListener != IntPtr.Zero) && !(pServer != IntPtr.Zero))
			{
				pListener = Sdk.Create_HP_TcpServerListener();
				if (pListener == IntPtr.Zero)
				{
					return false;
				}
				pServer = Sdk.Create_HP_TcpServer(pListener);
				if (pServer == IntPtr.Zero)
				{
					return false;
				}
				IsCreate = true;
				return true;
			}
			return false;
		}

		public virtual void Destroy()
		{
			Destroying();
			if (pServer != IntPtr.Zero)
			{
				Sdk.Destroy_HP_TcpServer(pServer);
				pServer = IntPtr.Zero;
			}
			if (pListener != IntPtr.Zero)
			{
				Sdk.Destroy_HP_TcpServerListener(pListener);
				pListener = IntPtr.Zero;
			}
			IsCreate = false;
		}

		public bool Start(int int_0)
		{
			if (IsCreate && !IsStarted)
			{
				ushort ushort_;
				ushort_ = (ushort)int_0;
				SetCallback();
				World.ServerIDStart++;
				return Sdk.HP_Server_Start(pServer, IpAddress, Port, ushort_);
			}
			return false;
		}

		public bool Destroying()
		{
			if (IsStarted)
			{
				return Sdk.HP_Server_Destroying(pServer);
			}
			return false;
		}

		public bool Stop()
		{
			if (IsStarted)
			{
				return Sdk.HP_Server_Stop(pServer);
			}
			return false;
		}

		public bool Send(IntPtr intptr_0, byte[] byte_0, int int_0)
		{
			return Sdk.HP_Server_Send(pServer, intptr_0, byte_0, int_0);
		}

		public bool Send(IntPtr intptr_0, IntPtr intptr_1, int int_0)
		{
			return Sdk.HP_Server_Send(pServer, intptr_0, intptr_1, int_0);
		}

		public bool Send(IntPtr intptr_0, byte[] byte_0, int int_0, int int_1)
		{
			return Sdk.HP_Server_SendPart(pServer, intptr_0, byte_0, int_1, int_0);
		}

		public bool Send(IntPtr intptr_0, IntPtr intptr_1, int int_0, int int_1)
		{
			return Sdk.HP_Server_SendPart(pServer, intptr_0, intptr_1, int_1, int_0);
		}

		public bool Send<T>(IntPtr intptr_0, T gparam_0)
		{
			byte[] array;
			array = StructureToByte(gparam_0);
			return Send(intptr_0, array, array.Length);
		}

		public bool SendBySerializable(IntPtr intptr_0, object object_0)
		{
			byte[] array;
			array = ObjectToBytes(object_0);
			return Send(intptr_0, array, array.Length);
		}

		public bool SendPackets(IntPtr intptr_0, WSABUF[] wsabuf_0, int int_0)
		{
			return Sdk.HP_Server_SendPackets(pServer, intptr_0, wsabuf_0, int_0);
		}

		public bool SendPackets<T>(IntPtr intptr_0, T[] gparam_0)
		{
			int num;
			num = 0;
			WSABUF[] array;
			array = new WSABUF[gparam_0.Length];
			IntPtr[] array2;
			array2 = new IntPtr[array.Length];
			try
			{
				bool flag;
				flag = false;
				int num2;
				num2 = 0;
				num = 2;
				while (true)
				{
					num = 4;
					if (num2 >= gparam_0.Length)
					{
						break;
					}
					array[num2].Length = Marshal.SizeOf(typeof(T));
					array2[num2] = Marshal.AllocHGlobal(array[num2].Length);
					Marshal.StructureToPtr(gparam_0[num2], array2[num2], true);
					array[num2].Buffer = array2[num2];
					num2++;
					num = 0;
				}
				num = 3;
				flag = SendPackets(intptr_0, array, array.Length);
				num = 1;
				return flag;
			}
			catch (Exception ex)
			{
				throw ex;
			}
			finally
			{
				bool flag2;
				flag2 = true;
				bool flag4;
				flag4 = true;
				while (true)
				{
					IL_00c6:
					int num3;
					num3 = 0;
					num = 4;
					int num4;
					num4 = 4;
					bool flag3;
					flag3 = true;
					bool flag5;
					flag5 = true;
					while (true)
					{
						IL_00d8:
						num = 1;
						num4 = 1;
						while (true)
						{
							switch ((num3 >= array2.Length) ? 6 : 2)
							{
							case 6:
								break;
							default:
								goto IL_00c6;
							case 4:
							case 5:
								goto IL_00d8;
							case 2:
								if (array2[num3] != IntPtr.Zero)
								{
									num = 0;
									num4 = 0;
									goto case 0;
								}
								goto case 3;
							case 0:
								Marshal.FreeHGlobal(array2[num3]);
								num = 3;
								num4 = 3;
								goto case 3;
							case 3:
								num3++;
								num = 5;
								num4 = 5;
								goto IL_00d8;
							case 1:
								continue;
							}
							break;
						}
						break;
					}
					break;
				}
			}
		}

		public bool SendSmallFile(IntPtr intptr_0, string string_1, ref WSABUF wsabuf_0, ref WSABUF wsabuf_1)
		{
			return Sdk.HP_TcpServer_SendSmallFile(pServer, intptr_0, string_1, ref wsabuf_0, ref wsabuf_1);
		}

		public bool SendSmallFile(IntPtr intptr_0, string string_1, byte[] byte_0, byte[] byte_1)
		{
			IntPtr zero;
			zero = IntPtr.Zero;
			IntPtr zero2;
			zero2 = IntPtr.Zero;
			WSABUF wSABUF;
			wSABUF = default(WSABUF);
			wSABUF.Length = 0;
			wSABUF.Buffer = zero;
			WSABUF wsabuf_;
			wsabuf_ = wSABUF;
			wSABUF = default(WSABUF);
			wSABUF.Length = 0;
			wSABUF.Buffer = zero2;
			WSABUF wsabuf_2;
			wsabuf_2 = wSABUF;
			if (byte_0 != null)
			{
				wsabuf_.Length = byte_0.Length;
				wsabuf_.Buffer = Marshal.UnsafeAddrOfPinnedArrayElement(byte_0, 0);
			}
			if (byte_1 != null)
			{
				wsabuf_.Length = byte_1.Length;
				wsabuf_.Buffer = Marshal.UnsafeAddrOfPinnedArrayElement(byte_1, 0);
			}
			return SendSmallFile(intptr_0, string_1, ref wsabuf_, ref wsabuf_2);
		}

		public bool SendSmallFile<T1, T2>(IntPtr intptr_0, string string_1, T1 gparam_0, T2 gparam_1)
		{
			byte[] array;
			array = null;
			byte[] byte_;
			byte_ = null;
			if (gparam_0 != null)
			{
				byte_ = StructureToByte(gparam_0);
			}
			array = null;
			if (gparam_1 != null)
			{
				array = StructureToByte(gparam_1);
			}
			return SendSmallFile(intptr_0, string_1, byte_, array);
		}

		public bool Disconnect(IntPtr intptr_0, bool bool_0 = true)
		{
			return Sdk.HP_Server_Disconnect(pServer, intptr_0, bool_0);
		}

		public bool DisconnectLongConnections(uint uint_0, bool bool_0 = true)
		{
			return Sdk.HP_Server_DisconnectLongConnections(pServer, uint_0, bool_0);
		}

		public bool DisconnectSilenceConnections(uint uint_0, bool bool_0 = true)
		{
			return Sdk.HP_Server_DisconnectSilenceConnections(pServer, uint_0, bool_0);
		}

		public bool GetLocalAddress(IntPtr intptr_0, ref string string_1, ref ushort ushort_1)
		{
			int num;
			num = 0;
			int int_;
			int_ = 40;
			StringBuilder stringBuilder;
			stringBuilder = new StringBuilder(40);
			int num2;
			num2 = (Sdk.HP_Server_GetLocalAddress(pServer, intptr_0, stringBuilder, ref int_, ref ushort_1) ? ((int_ > 0) ? 1 : 0) : 0);
			num = num2;
			if (num == 0)
			{
				return num != 0;
			}
			string_1 = stringBuilder.ToString();
			return num != 0;
		}

		public bool GetRemoteAddress(IntPtr intptr_0, ref string string_1, ref ushort ushort_1)
		{
			int num;
			num = 0;
			int int_;
			int_ = 40;
			StringBuilder stringBuilder;
			stringBuilder = new StringBuilder(40);
			int num2;
			num2 = (Sdk.HP_Server_GetRemoteAddress(pServer, intptr_0, stringBuilder, ref int_, ref ushort_1) ? ((int_ > 0) ? 1 : 0) : 0);
			num = num2;
			if (num == 0)
			{
				return num != 0;
			}
			string_1 = stringBuilder.ToString();
			return num != 0;
		}

		public bool GetPendingDataLength(IntPtr intptr_0, ref int int_0)
		{
			return Sdk.HP_Server_GetPendingDataLength(pServer, intptr_0, ref int_0);
		}

		public bool SetConnectionExtra(IntPtr intptr_0, object object_0)
		{
			IntPtr intptr_;
			intptr_ = IntPtr.Zero;
			if (Sdk.HP_Server_GetConnectionExtra(pServer, intptr_0, ref intptr_) && intptr_ != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(intptr_);
				intptr_ = IntPtr.Zero;
			}
			if (object_0 != null)
			{
				intptr_ = Marshal.AllocHGlobal(Marshal.SizeOf(object_0));
				Marshal.StructureToPtr(object_0, intptr_, false);
			}
			return Sdk.HP_Server_SetConnectionExtra(pServer, intptr_0, intptr_);
		}

		public bool GetConnectionExtra(IntPtr intptr_0, ref IntPtr intptr_1)
		{
			if (Sdk.HP_Server_GetConnectionExtra(pServer, intptr_0, ref intptr_1))
			{
				return intptr_1 != IntPtr.Zero;
			}
			return false;
		}

		public bool GetListenAddress(ref string string_1, ref ushort ushort_1)
		{
			int num;
			num = 0;
			while (true)
			{
				int int_;
				int_ = 40;
				StringBuilder stringBuilder;
				stringBuilder = new StringBuilder(40);
				int num2;
				num2 = 1;
				int num3;
				num3 = 1;
				while (true)
				{
					int num4;
					switch ((!Sdk.HP_Server_GetListenAddress(pServer, stringBuilder, ref int_, ref ushort_1)) ? 4 : 3)
					{
					case 3:
						num4 = 1;
						goto IL_0098;
					case 4:
						num2 = 5;
						num3 = 5;
						goto case 5;
					case 5:
						num4 = 0;
						goto IL_0098;
					case 0:
						if (num == 0)
						{
							num2 = 2;
							num3 = 2;
							goto case 2;
						}
						string_1 = stringBuilder.ToString();
						return num != 0;
					case 2:
						return num != 0;
					case 1:
						continue;
						IL_0098:
						num = num4;
						num2 = 0;
						num3 = 0;
						goto case 0;
					}
					break;
				}
			}
		}

		public bool GetConnectPeriod(IntPtr intptr_0, ref uint uint_0)
		{
			return Sdk.HP_Server_GetConnectPeriod(pServer, intptr_0, ref uint_0);
		}

		public bool GetSilencePeriod(IntPtr intptr_0, ref uint uint_0)
		{
			return Sdk.HP_Server_GetSilencePeriod(pServer, intptr_0, ref uint_0);
		}

		public int SYSGetLastError()
		{
			return Sdk.SYS_GetLastError();
		}

		public int SYSWSAGetLastError()
		{
			return Sdk.SYS_WSAGetLastError();
		}

		protected virtual void SetCallback()
		{
			onPrepareListen_0 = method_0;
			onAccept_0 = method_1;
			onSend_0 = method_2;
			onReceive_0 = method_3;
			onClose_0 = method_4;
			onShutdown_0 = method_5;
			Sdk.HP_Set_FN_Server_OnPrepareListen(pListener, onPrepareListen_0);
			Sdk.HP_Set_FN_Server_OnAccept(pListener, onAccept_0);
			Sdk.HP_Set_FN_Server_OnSend(pListener, onSend_0);
			Sdk.HP_Set_FN_Server_OnReceive(pListener, onReceive_0);
			Sdk.HP_Set_FN_Server_OnClose(pListener, onClose_0);
			Sdk.HP_Set_FN_Server_OnShutdown(pListener, onShutdown_0);
		}

		protected HandleResult method_0(IntPtr intptr_0)
		{
			if (onPrepareListenEventHandler_0 != null)
			{
				return onPrepareListenEventHandler_0(intptr_0);
			}
			return HandleResult.Ignore;
		}

		protected HandleResult method_1(IntPtr intptr_0, IntPtr intptr_1)
		{
			if (onAcceptEventHandler_0 != null)
			{
				return onAcceptEventHandler_0(intptr_0, intptr_1);
			}
			return HandleResult.Ignore;
		}

		protected HandleResult method_2(IntPtr intptr_0, IntPtr intptr_1, int int_0)
		{
			if (onSendEventHandler_0 == null)
			{
				return HandleResult.Ignore;
			}
			byte[] array;
			array = new byte[int_0];
			Marshal.Copy(intptr_1, array, 0, int_0);
			return onSendEventHandler_0(intptr_0, array);
		}

		protected HandleResult method_3(IntPtr intptr_0, IntPtr intptr_1, int int_0)
		{
			if (onReceiveEventHandler_0 == null)
			{
				return HandleResult.Ignore;
			}
			byte[] array;
			array = new byte[int_0];
			Marshal.Copy(intptr_1, array, 0, int_0);
			return onReceiveEventHandler_0(intptr_0, array);
		}

		protected HandleResult method_4(IntPtr intptr_0, SocketOperation socketOperation_0, int int_0)
		{
			if (onCloseEventHandler_0 != null)
			{
				return onCloseEventHandler_0(intptr_0, socketOperation_0, int_0);
			}
			return HandleResult.Ignore;
		}

		protected HandleResult method_5()
		{
			if (onShutdownEventHandler_0 != null)
			{
				return onShutdownEventHandler_0();
			}
			return HandleResult.Ignore;
		}

		public string GetSocketErrorDesc(SocketError socketError_0)
		{
			return Marshal.PtrToStringUni(Sdk.HP_GetSocketErrorDesc(socketError_0));
		}

		public int SYS_SetSocketOption(IntPtr intptr_0, int int_0, int int_1, IntPtr intptr_1, int int_2)
		{
			return Sdk.SYS_SetSocketOption(intptr_0, int_0, int_1, intptr_1, int_2);
		}

		public int SYSGetSocketOption(IntPtr intptr_0, int int_0, int int_1, IntPtr intptr_1, ref int int_2)
		{
			return Sdk.SYS_GetSocketOption(intptr_0, int_0, int_1, intptr_1, ref int_2);
		}

		public int SYSIoctlSocket(IntPtr intptr_0, long long_0, IntPtr intptr_1)
		{
			return Sdk.SYS_IoctlSocket(intptr_0, long_0, intptr_1);
		}

		public int SYS_WSAIoctl(IntPtr intptr_0, uint uint_0, IntPtr intptr_1, uint uint_1, IntPtr intptr_2, uint uint_2, uint uint_3)
		{
			return Sdk.SYS_WSAIoctl(intptr_0, uint_0, intptr_1, uint_1, intptr_2, uint_2, uint_3);
		}

		public byte[] StructureToByte<T>(T gparam_0)
		{
			int num;
			num = Marshal.SizeOf(typeof(T));
			byte[] array;
			array = new byte[num];
			IntPtr intPtr;
			intPtr = Marshal.AllocHGlobal(num);
			try
			{
				Marshal.StructureToPtr(gparam_0, intPtr, true);
				Marshal.Copy(intPtr, array, 0, num);
				return array;
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
			}
		}

		public T ByteToStructure<T>(byte[] byte_0)
		{
			object obj;
			obj = null;
			int num;
			num = Marshal.SizeOf(typeof(T));
			IntPtr intPtr;
			intPtr = Marshal.AllocHGlobal(num);
			try
			{
				Marshal.Copy(byte_0, 0, intPtr, num);
				obj = Marshal.PtrToStructure(intPtr, typeof(T));
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
			}
			return (T)obj;
		}

		public byte[] ObjectToBytes(object object_0)
		{
			MemoryStream memoryStream;
			memoryStream = new MemoryStream();
			try
			{
				new BinaryFormatter().Serialize(memoryStream, object_0);
				return memoryStream.GetBuffer();
			}
			finally
			{
				int num;
				num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						break;
					default:
						if (memoryStream != null)
						{
							num = 1;
							continue;
						}
						break;
					case 1:
						((IDisposable)memoryStream).Dispose();
						num = 0;
						continue;
					}
					break;
				}
			}
		}

		public object BytesToObject(byte[] byte_0)
		{
			MemoryStream memoryStream;
			memoryStream = new MemoryStream(byte_0);
			try
			{
				return new BinaryFormatter().Deserialize(memoryStream);
			}
			finally
			{
				int num;
				num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						break;
					default:
						if (memoryStream != null)
						{
							num = 1;
							continue;
						}
						break;
					case 1:
						((IDisposable)memoryStream).Dispose();
						num = 0;
						continue;
					}
					break;
				}
			}
		}

		public T BytesToStruct<T>(byte[] byte_0)
		{
			Type typeFromHandle;
			typeFromHandle = typeof(T);
			int num;
			num = Marshal.SizeOf(typeFromHandle);
			IntPtr intPtr;
			intPtr = Marshal.AllocHGlobal(num);
			try
			{
				Marshal.Copy(byte_0, 0, intPtr, num);
				return (T)Marshal.PtrToStructure(intPtr, typeFromHandle);
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
			}
		}
	}
}
