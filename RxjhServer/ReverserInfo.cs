namespace RxjhServer
{
	public struct ReverserInfo
	{
		public enum Direction
		{
			ASC = 0,
			DESC = 1
		}

		public enum Target
		{
			CUSTOMER = 0,
			FORM = 1,
			FIELD = 2,
			SERVER = 3
		}

		public string name;

		public Direction direction;

		public Target target;
	}
}
