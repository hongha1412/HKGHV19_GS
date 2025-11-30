using RxjhServer;
using System;
using System.Net.Sockets;
using System.Text;

namespace ns0
{
	public class ClientConnection : SockClienT
	{
		public ClientConnection(Socket socket_0, RemoveClientDelegateE removeClientDelegateE_1)
			: base(socket_0, removeClientDelegateE_1)
		{
		}

		public override void ProcessDataReceived(byte[] byte_0, int int_0)
		{
			int num;
			num = 13;
			int num2;
			num2 = 0;
			byte[] array;
			array = null;
			int num3;
			num3 = 0;
			if (170 == byte_0[0] && 102 == byte_0[1])
			{
				array = new byte[4];
				System.Buffer.BlockCopy(byte_0, 2, array, 0, 4);
				num2 = BitConverter.ToInt32(array, 0);
				if (int_0 < num2 + 6)
				{
					return;
				}
				while (true)
				{
					if (World.jlMsg == 1)
					{
						Form1.WriteLine(0, "ProcessDataReceived");
					}
					byte[] array2;
					array2 = new byte[num2];
					System.Buffer.BlockCopy(byte_0, num3 + 6, array2, 0, num2);
					num3 += num2 + 6;
					DataReceived(array2, num2);
					if (num3 < int_0 && byte_0[num3] == 170 && byte_0[num3 + 1] == 102)
					{
						System.Buffer.BlockCopy(byte_0, num3 + 2, array, 0, 4);
						num2 = BitConverter.ToInt16(array, 0);
						continue;
					}
					break;
				}
			}
			else
			{
				Form1.WriteLine(1, "错包：" + byte_0[0] + " " + byte_0[1]);
			}
		}

		public void DataReceived(byte[] byte_1, int int_0)
		{
			if (World.jlMsg == 1)
			{
				Form1.WriteLine(0, "ProcessDataReceived()");
			}
			try
			{
				byte[] array;
				array = new byte[int_0];
				for (int i = 0; i < int_0; i++)
				{
					array[i] = byte_1[i];
				}
				string @string;
				@string = Encoding.Default.GetString(array);
				string string_;
				string_ = "-1";
				string[] array2;
				array2 = @string.Split(',');
				string text;
				text = array2[0];
				if (text == null)
				{
					goto IL_0291;
				}
				if (text == "用户登陆超变态jc")
				{
					string_ = ((World.检查玩家(array2[1]) != null) ? "登陆成功" : "登陆失败");
				}
				else if (text != "查询超变百宝")
				{
					if (!(text == "购买超变百宝"))
					{
						goto IL_0291;
					}
					Players players;
					players = World.检查玩家(array2[1]);
					if (long.Parse(array2[4]) >= 0 && int.Parse(array2[3]) >= 1)
					{
						百宝阁类 value;
						if (players == null)
						{
							string_ = "-1";
						}
						else if (World.百宝阁属性物品类list.TryGetValue(int.Parse(array2[2]), out value))
						{
							string_ = players.百宝阁买卖东西(int.Parse(array2[2]), int.Parse(array2[3]), int.Parse(array2[4]), int.Parse(array2[5]), value.MAGIC0, value.MAGIC1, value.MAGIC2, value.MAGIC3, value.MAGIC4, value.中级魂, value.觉醒, value.进化, value.绑定, value.使用天数);
						}
					}
					else
					{
						string_ = "-1";
						players.Dispose();
					}
				}
				else
				{
					Players players2;
					players2 = World.检查玩家(array2[1]);
					if (players2 == null)
					{
						string_ = "-1";
					}
					else if (array2[2] == "热血元宝")
					{
						players2.查百宝阁元宝数();
						string_ = players2.FLD_RXPIONT.ToString();
					}
					else if (array2[2] == "赠品元宝")
					{
						players2.查百宝阁元宝数();
						string_ = players2.FLD_RXPIONTX.ToString();
					}
					else if (array2[2] == "空位")
					{
						string_ = players2.得到包裹空位数().ToString();
					}
				}
				goto IL_0286;
				IL_0286:
				Sendd(string_);
				goto end_IL_001c;
				IL_0291:
				string_ = "-1";
				goto IL_0286;
				end_IL_001c:;
			}
			catch (Exception)
			{
				Dispose();
			}
		}
	}
}
