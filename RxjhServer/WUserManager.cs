#define TRACE
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;

namespace RxjhServer
{
	public class WUserManager<TUser> where TUser : IWUser<string>, new()
	{
		private static volatile bool _initialized;

		private static WUserManager<TUser> _userManager;

		private Dictionary<int, TUser> _users;

		private int _maxUsers;

		public static void Init(int maxUsers)
		{
			int num;
			num = 1;
			int num2;
			num2 = 0;
			if (_initialized)
			{
				throw new ApplicationException("alread inited");
			}
			_userManager = new WUserManager<TUser>();
			_userManager._maxUsers = maxUsers;
			_userManager._users = new Dictionary<int, TUser>(maxUsers);
			for (num2 = 0; num2 < maxUsers; num2++)
			{
				Dictionary<int, TUser> users;
				users = _userManager._users;
				int key;
				key = num2;
				TUser value;
				value = new TUser();
				value.Index = num2;
				users[key] = value;
			}
			Thread thread;
			thread = new Thread(threadProce);
			thread.Name = "user manager clearner";
			thread.IsBackground = true;
			thread.Priority = ThreadPriority.Highest;
			thread.Start();
			_initialized = true;
		}

		private static void threadProce(object State)
		{
			int num;
			num = 11;
			try
			{
				TUser val;
				val = default(TUser);
				IDisposable disposable;
				disposable = null;
				IDisposable disposable2;
				disposable2 = null;
				IDisposable disposable3;
				disposable3 = null;
				while (true)
				{
					int num2;
					num2 = 0;
					using (Dictionary<int, TUser>.ValueCollection.Enumerator enumerator = _userManager._users.Values.GetEnumerator())
					{
						num2 = 0;
						while (true)
						{
							num2 = 3;
							if (!enumerator.MoveNext())
							{
								break;
							}
							TUser current;
							current = enumerator.Current;
							val = current;
							disposable3 = val.ReadLock;
							num2 = 4;
							try
							{
								num2 = 3;
								if (!val.Invalid)
								{
									num2 = 2;
									disposable = val.UpdateLock;
									num2 = 1;
									try
									{
										num2 = 3;
										if (DateTime.Now - val.Timestamp > TimeSpan.FromMinutes(3.0))
										{
											num2 = 2;
											disposable2 = val.WriteLock;
											num2 = 1;
											try
											{
												val.Invalid = true;
											}
											finally
											{
												num2 = 2;
												while (true)
												{
													switch (num2)
													{
													case 0:
														break;
													default:
														if (disposable2 != null)
														{
															num2 = 1;
															continue;
														}
														break;
													case 1:
														disposable2.Dispose();
														num2 = 0;
														continue;
													}
													break;
												}
											}
										}
										num2 = 0;
									}
									finally
									{
										num2 = 1;
										while (true)
										{
											switch (num2)
											{
											case 0:
												break;
											default:
												if (disposable != null)
												{
													num2 = 2;
													continue;
												}
												break;
											case 2:
												disposable.Dispose();
												num2 = 0;
												continue;
											}
											break;
										}
									}
								}
								num2 = 0;
							}
							finally
							{
								num2 = 1;
								while (true)
								{
									switch (num2)
									{
									case 0:
										break;
									default:
										if (disposable3 != null)
										{
											num2 = 2;
											continue;
										}
										break;
									case 2:
										disposable3.Dispose();
										num2 = 0;
										continue;
									}
									break;
								}
							}
						}
						num2 = 2;
						num2 = 1;
					}
					Thread.Sleep(TimeSpan.FromMinutes(1.0));
				}
			}
			catch (Exception arg)
			{
				Trace.TraceError(string.Format("user manager clear error:", arg));
			}
		}

		public static WUserManager<TUser> GetInstance()
		{
			int num;
			num = 9;
			if (!_initialized)
			{
				throw new ApplicationException("no init");
			}
			return _userManager;
		}

		public TUser GetUser(int index, string credentials)
		{
			int num;
			num = 19;
			int num2;
			num2 = 0;
			num2 = 3;
			TUser val;
			val = default(TUser);
			IDisposable disposable;
			disposable = null;
			IDisposable disposable2;
			disposable2 = null;
			if (index >= 0)
			{
				num2 = 1;
				num2 = 6;
				if (index < _maxUsers)
				{
					num2 = 2;
					num2 = 5;
					if (string.IsNullOrEmpty(credentials))
					{
						num2 = 0;
						return default(TUser);
					}
					val = _users[index];
					disposable = val.UpdateLock;
					num2 = 4;
					try
					{
						num2 = 2;
						if (!val.Authentication(credentials))
						{
							num2 = 4;
							throw new ApplicationException("Authentication failed");
						}
						num2 = 0;
						if (!val.Invalid)
						{
							num2 = 5;
							disposable2 = val.WriteLock;
							num2 = 1;
							try
							{
								val.Timestamp = DateTime.Now;
								return val;
							}
							finally
							{
								num2 = 1;
								while (true)
								{
									switch (num2)
									{
									case 0:
										break;
									default:
										if (disposable2 != null)
										{
											num2 = 2;
											continue;
										}
										break;
									case 2:
										disposable2.Dispose();
										num2 = 0;
										continue;
									}
									break;
								}
							}
						}
						num2 = 3;
					}
					finally
					{
						num2 = 1;
						while (true)
						{
							switch (num2)
							{
							case 0:
								break;
							default:
								if (disposable != null)
								{
									num2 = 2;
									continue;
								}
								break;
							case 2:
								disposable.Dispose();
								num2 = 0;
								continue;
							}
							break;
						}
					}
					return default(TUser);
				}
			}
			return default(TUser);
		}

		public TUser AddUser()
		{
			int num;
			num = 0;
			TUser val;
			val = default(TUser);
			IDisposable disposable;
			disposable = null;
			IDisposable disposable2;
			disposable2 = null;
			int num2;
			num2 = 0;
			num = 1;
			while (true)
			{
				num = 2;
				if (num2 >= _maxUsers)
				{
					break;
				}
				val = _users[num2];
				disposable = val.UpdateLock;
				num = 0;
				try
				{
					num = 1;
					int num3;
					num3 = 1;
					while (true)
					{
						switch (val.Invalid ? 3 : 0)
						{
						case 0:
							goto end_IL_0053;
						case 3:
							disposable2 = val.WriteLock;
							num = 2;
							num3 = 2;
							break;
						case 2:
							break;
						default:
							continue;
						}
						try
						{
							val.Reset();
							val.Invalid = false;
							val.Timestamp = DateTime.Now;
							return val;
						}
						finally
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 1:
									break;
								default:
									if (disposable2 != null)
									{
										num = 2;
										continue;
									}
									break;
								case 2:
									disposable2.Dispose();
									num = 1;
									continue;
								}
								break;
							}
						}
					}
					end_IL_0053:;
				}
				finally
				{
					num = 0;
					while (true)
					{
						switch (num)
						{
						case 1:
							break;
						default:
							if (disposable != null)
							{
								num = 2;
								continue;
							}
							break;
						case 2:
							disposable.Dispose();
							num = 1;
							continue;
						}
						break;
					}
				}
				num2++;
				num = 3;
			}
			num = 4;
			return default(TUser);
		}

		public bool RemoveUser(int index, string credentials)
		{
			int num;
			num = 0;
			TUser val;
			val = default(TUser);
			IDisposable disposable;
			disposable = null;
			if (index >= 0)
			{
				num = 2;
				num = 7;
				if (index < _maxUsers)
				{
					num = 3;
					num = 8;
					if (!string.IsNullOrEmpty(credentials))
					{
						num = 1;
						val = _users[index];
						num = 4;
						if (val == null)
						{
							num = 6;
							return false;
						}
						disposable = val.WriteLock;
						num = 5;
						try
						{
							val.Invalid = true;
						}
						finally
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 1:
									break;
								default:
									if (disposable != null)
									{
										num = 2;
										continue;
									}
									break;
								case 2:
									disposable.Dispose();
									num = 1;
									continue;
								}
								break;
							}
						}
						return true;
					}
				}
			}
			return false;
		}
	}
}
