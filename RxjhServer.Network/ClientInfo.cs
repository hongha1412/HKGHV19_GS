using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace RxjhServer.Network
{
	[StructLayout(LayoutKind.Sequential)]
	public class ClientInfo
	{
		[CompilerGenerated]
		private IntPtr intptr_0;

		[CompilerGenerated]
		private string string_0;

		[CompilerGenerated]
		private ushort ushort_0;

		[CompilerGenerated]
		private TcpServer tcpServer_0;

		[CompilerGenerated]
		private int int_0;

		[CompilerGenerated]
		private NetState netState_0;

		[CompilerGenerated]
		private IntPtr _003CConnId_003Ek__BackingField;

		[CompilerGenerated]
		private string _003CIpAddress_003Ek__BackingField;

		[CompilerGenerated]
		private ushort _003CPort_003Ek__BackingField;

		[CompilerGenerated]
		private TcpServer _003CServer_003Ek__BackingField;

		[CompilerGenerated]
		private int _003CWorldId_003Ek__BackingField;

		[CompilerGenerated]
		private NetState _003CClient_003Ek__BackingField;

		public IntPtr ConnId
		{
			get;
			set;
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

		public TcpServer Server
		{
			get;
			set;
		}

		public int WorldId
		{
			get;
			set;
		}

		public NetState Client
		{
			get;
			set;
		}
	}
}
