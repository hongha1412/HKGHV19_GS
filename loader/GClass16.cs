using System.Reflection.Emit;

namespace loader
{
	public class GClass16 : GClass1
	{
		private GInterface2 ginterface2_0;

		private int int_1;

		private string string_0;

		public string String
		{
			get
			{
				int num;
				num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						string_0 = ginterface2_0.AsString(Token);
						num = 2;
						continue;
					default:
						if (string_0 == null)
						{
							num = 1;
							continue;
						}
						break;
					case 2:
						break;
					}
					break;
				}
				return string_0;
			}
		}

		public int Token => int_1;

		internal GClass16(int int_2, OpCode opCode_1, int int_3, GInterface2 ginterface2_1)
			: base(int_2, opCode_1)
		{
			ginterface2_0 = ginterface2_1;
			int_1 = int_3;
		}

		public override void Accept(GClass0 gclass0_0)
		{
			gclass0_0.VisitInlineStringInstruction(this);
		}
	}
}
