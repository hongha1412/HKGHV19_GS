using System.Reflection.Emit;

namespace loader
{
	public class GClass5 : GClass1
	{
		private int[] m_deltas;

		private int[] m_targetOffsets;

		public int[] Deltas => (int[])m_deltas.Clone();

		public int[] TargetOffsets
		{
			get
			{
				int num;
				num = 0;
				int num2;
				num2 = 0;
				int num3;
				num3 = 0;
				if (m_targetOffsets == null)
				{
					num = m_deltas.Length;
					num2 = 5 + 4 * num;
					m_targetOffsets = new int[num];
					for (num3 = 0; num3 < num; num3++)
					{
						m_targetOffsets[num3] = int_0 + m_deltas[num3] + num2;
					}
				}
				return m_targetOffsets;
			}
		}

		internal GClass5(int int_1, OpCode opCode_1, int[] int_2)
			: base(int_1, opCode_1)
		{
			m_deltas = int_2;
		}

		public override void Accept(GClass0 gclass0_0)
		{
			gclass0_0.VisitInlineSwitchInstruction(this);
		}
	}
}
