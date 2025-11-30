using System.Reflection;
using System.Reflection.Emit;

namespace loader
{
	public class GClass12 : GClass1
	{
		private GInterface2 ginterface2_0;

		private int int_1;

		private MethodBase methodBase_0;

		public MethodBase Method
		{
			get
			{
				int num;
				num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (methodBase_0 == null)
						{
							num = 2;
							continue;
						}
						break;
					case 2:
						methodBase_0 = ginterface2_0.AsMethod(int_1);
						num = 1;
						continue;
					case 1:
						break;
					}
					break;
				}
				return methodBase_0;
			}
		}

		public int Token => int_1;

		internal GClass12(int int_2, OpCode opCode_1, int int_3, GInterface2 ginterface2_1)
			: base(int_2, opCode_1)
		{
			ginterface2_0 = ginterface2_1;
			int_1 = int_3;
		}

		public override void Accept(GClass0 gclass0_0)
		{
			gclass0_0.VisitInlineMethodInstruction(this);
		}
	}
}
