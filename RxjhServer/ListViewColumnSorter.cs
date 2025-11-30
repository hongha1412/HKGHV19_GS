using System.Collections;
using System.Windows.Forms;

namespace RxjhServer
{
	public class ListViewColumnSorter : IComparer
	{
		private int ColumnToSort;

		private SortOrder OrderOfSort;

		private CaseInsensitiveComparer ObjectCompare;

		public int SortColumn
		{
			get
			{
				return ColumnToSort;
			}
			set
			{
				ColumnToSort = value;
			}
		}

		public SortOrder Order
		{
			get
			{
				return OrderOfSort;
			}
			set
			{
				OrderOfSort = value;
			}
		}

		public ListViewColumnSorter()
		{
			ColumnToSort = 0;
			OrderOfSort = SortOrder.None;
			ObjectCompare = new CaseInsensitiveComparer();
		}

		public int Compare(object object_0, object object_1)
		{
			while (true)
			{
				int num;
				num = ObjectCompare.Compare(((ListViewItem)object_0).SubItems[ColumnToSort].Text, ((ListViewItem)object_1).SubItems[ColumnToSort].Text);
				int num2;
				num2 = 2;
				int num3;
				num3 = 2;
				while (true)
				{
					switch ((OrderOfSort != SortOrder.Ascending) ? 3 : 0)
					{
					case 0:
						return num;
					case 3:
						if (OrderOfSort == SortOrder.Descending)
						{
							num2 = 1;
							num3 = 1;
							goto case 1;
						}
						return 0;
					case 1:
						return -num;
					case 2:
						continue;
					}
					break;
				}
			}
		}
	}
}
