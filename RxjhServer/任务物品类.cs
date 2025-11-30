using System;

namespace RxjhServer
{
	public class 任务物品类
	{
		public byte[] Byte_Item;

		public int 物品ID
		{
			get
			{
				byte[] array;
				array = new byte[4];
				System.Buffer.BlockCopy(Byte_Item, 0, array, 0, 4);
				return Buffer.ToInt32(array, 0);
			}
			set
			{
				System.Buffer.BlockCopy(Buffer.GetBytes(value), 0, Byte_Item, 0, 4);
			}
		}

		public int 物品数量
		{
			get
			{
				byte[] array;
				array = new byte[4];
				System.Buffer.BlockCopy(Byte_Item, 4, array, 0, 4);
				return Buffer.ToInt32(array, 0);
			}
			set
			{
				System.Buffer.BlockCopy(Buffer.GetBytes(value), 0, Byte_Item, 4, 4);
			}
		}

		public 任务物品类(byte[] byte_0)
		{
			Byte_Item = byte_0;
		}
	}
}
