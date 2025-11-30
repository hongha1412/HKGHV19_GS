using System;
using System.Threading;

namespace RxjhServer
{
	public class Lock : IDisposable
	{
		public static int DefaultMillisecondsTimeout = 1000;

		private object _obj;

		public bool IsTimeout => _obj == null;

		public Lock(object object_0)
		{
			TryGet(object_0, 1000, true, string.Empty);
		}

		public Lock(object object_0, string string_0)
		{
			TryGet(object_0, 1000, true, string_0);
		}

		public Lock(object object_0, int millisecondsTimeout, bool throwTimeoutException, string string_0)
		{
			TryGet(object_0, millisecondsTimeout, throwTimeoutException, string_0);
		}

		private void TryGet(object object_0, int millisecondsTimeout, bool throwTimeoutException, string string_0)
		{
			int num;
			num = 7;
			int num2;
			num2 = 4;
			int num3;
			num3 = 4;
			while (true)
			{
				switch (Monitor.TryEnter(object_0, millisecondsTimeout) ? 3 : 2)
				{
				case 1:
					return;
				case 2:
					if (throwTimeoutException)
					{
						num2 = 0;
						num3 = 0;
						goto case 0;
					}
					return;
				case 0:
					num2 = 5;
					num3 = 5;
					break;
				case 3:
					_obj = object_0;
					return;
				default:
					continue;
				case 5:
					break;
				}
				break;
			}
			string str;
			str = "锁定对象超时:";
			string str2;
			str2 = " ";
			Form1.WriteLine(100, str + string_0 + str2 + object_0.GetType());
			num2 = 1;
			num3 = 1;
		}

		public void Dispose()
		{
			int num;
			num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					Monitor.Exit(_obj);
					_obj = null;
					num = 2;
					continue;
				}
				if (_obj != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}
	}
}
