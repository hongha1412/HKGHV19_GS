using System;
using System.Collections.Generic;

namespace RxjhServer
{
	public class MapClass
	{
		public Dictionary<int, NpcClass> npcTemplate = new Dictionary<int, NpcClass>();

		private int int_0;

		public int MapID
		{
			get
			{
				return int_0;
			}
			set
			{
				int_0 = value;
			}
		}

		public static int GetNpcConn()
		{
			int num;
			num = 0;
			foreach (MapClass value in World.Map.Values)
			{
				num += value.npcTemplate.Count;
			}
			return num;
		}

		public static Dictionary<int, NpcClass> GetnpcTemplate(int int_1)
		{
			MapClass value;
			if (World.Map.TryGetValue(int_1, out value))
			{
				return value.npcTemplate;
			}
			return new Dictionary<int, NpcClass>();
		}

		public static NpcClass GetNpc(int int_1, int int_2)
		{
			int num;
			num = 2;
			MapClass value;
			value = null;
			NpcClass value2;
			value2 = null;
			int num2;
			num2 = 2;
			while (true)
			{
				switch ((!World.Map.TryGetValue(int_1, out value)) ? 1 : 3)
				{
				case 1:
					return null;
				case 3:
					if (value.npcTemplate.TryGetValue(int_2, out value2))
					{
						num = 0;
						num2 = 0;
						break;
					}
					return null;
				default:
					continue;
				case 0:
					break;
				}
				break;
			}
			return value2;
		}

		public static void delnpc(int int_1, int int_2)
		{
			int num;
			num = 1;
			MapClass value;
			value = null;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					value.method_0(int_2);
					num = 0;
					continue;
				}
				if (World.Map.TryGetValue(int_1, out value))
				{
					num = 2;
					continue;
				}
				return;
			}
		}

		public void method_0(int int_1)
		{
			Lock @lock;
			@lock = new Lock(npcTemplate, "MapClass-del");
			try
			{
				npcTemplate.Remove(int_1);
			}
			finally
			{
				int num;
				num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						break;
					default:
						if (@lock != null)
						{
							num = 2;
							continue;
						}
						break;
					case 2:
						((IDisposable)@lock).Dispose();
						num = 0;
						continue;
					}
					break;
				}
			}
		}

		public void method_1(NpcClass npcClass_0)
		{
			for (int i = 10000; i < 30000; i++)
			{
				if (!npcTemplate.ContainsKey(i))
				{
					npcClass_0.FLD_INDEX = i;
					if (!npcTemplate.ContainsKey(npcClass_0.FLD_INDEX))
					{
						npcTemplate.Add(npcClass_0.FLD_INDEX, npcClass_0);
					}
					break;
				}
			}
		}
	}
}
