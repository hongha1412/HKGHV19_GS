using System.Collections.Generic;

namespace RxjhServer
{
	public class 制作物品类
	{
		public List<制作需要物品类> 需要物品 = new List<制作需要物品类>();

		public int 物品ID;

		public string 物品名;

		public int 物品数量;

		public int 制作类型;

		public int 制作等级;

		public static List<int> Get制作物品类列表(int int_0, int int_1)
		{
			List<int> list;
			list = new List<int>();
			using (Dictionary<int, 制作物品类>.ValueCollection.Enumerator enumerator = World.制作物品列表.Values.GetEnumerator())
			{
				制作物品类 制作物品类;
				制作物品类 = null;
				while (enumerator.MoveNext())
				{
					制作物品类 = enumerator.Current;
					if (制作物品类.制作类型 == int_0 && int_1 >= 制作物品类.制作等级)
					{
						list.Add(制作物品类.物品ID);
					}
				}
				return list;
			}
		}
	}
}
