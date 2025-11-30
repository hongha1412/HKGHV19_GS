using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace RxjhServer
{
	public class SymmetricMethod
	{
		public string Key;

		private SymmetricAlgorithm symmetricAlgorithm_0;

		public SymmetricMethod()
		{
			symmetricAlgorithm_0 = new RijndaelManaged();
			Key = method_0() + Hasher.GetIP();
		}

		internal string method_0()
		{
			return "123kj1l23kj1lkuji12123O5$k2F89TEEg&9QoRKa7imTCue2gMMHGRwGm9S2iWR&eQsduuKJ60qX33J@yw*#LeQT#i&eU%z7kD!lixj123123f123asdx7SLy&I%as$DUnp6fAAUOdrW3kzS$AafLLCpxN#7T$hl!FgO*&Ffdemsx^kCeVRANs1ygFQMLF#c%1UnmeaApX#ry9uVBjRXnNN$#72pOBchm^peWQrsUYWiPc8g";
		}

		public string Decrypto(string string_0)
		{
			try
			{
				char c;
				c = '\0';
				int num;
				num = 0;
				string text;
				text = null;
				byte[] array;
				array = Convert.FromBase64String(string_0);
				MemoryStream stream;
				stream = new MemoryStream(array, 0, array.Length);
				string text2;
				text2 = "";
				int length;
				length = string_0.Length;
				text2 = "";
				int num2;
				num2 = Convert.ToInt32(string_0.ToCharArray(0, 1)[0]) % 10;
				for (int i = 2; i < length; i += 2)
				{
					num = Convert.ToInt32(string_0.ToCharArray(i, 1)[0]);
					string text3;
					text3 = ((Convert.ToInt32(string_0.ToCharArray(i - 1, 1)[0]) % 2 != 0) ? ((char)(num - (i - 1) / 2 - num2)).ToString() : ((char)(num + (i - 1) / 2 + num2)).ToString());
					string str;
					str = text3;
					text2 += str;
				}
				symmetricAlgorithm_0.Key = method_3();
				symmetricAlgorithm_0.IV = method_2();
				ICryptoTransform transform;
				transform = symmetricAlgorithm_0.CreateDecryptor();
				return new StreamReader(new CryptoStream(stream, transform, CryptoStreamMode.Read)).ReadToEnd();
			}
			catch
			{
				return "";
			}
		}

		public string Encrypto(string string_0)
		{
			byte[] bytes;
			bytes = Encoding.UTF8.GetBytes(string_0);
			MemoryStream memoryStream;
			memoryStream = new MemoryStream();
			symmetricAlgorithm_0.Key = method_3();
			symmetricAlgorithm_0.IV = method_2();
			ICryptoTransform transform;
			transform = symmetricAlgorithm_0.CreateEncryptor();
			CryptoStream cryptoStream;
			cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write);
			cryptoStream.Write(bytes, 0, bytes.Length);
			cryptoStream.FlushFinalBlock();
			memoryStream.Close();
			return Convert.ToBase64String(memoryStream.ToArray());
		}

		internal string method_1()
		{
			return "123123123f123123zqz5zPLRwQA!I%8GyL#Mn58Ds^s#%aRC3u#8B%nb1Z^jVmbBicXSReT1Pon6bd8spx34211dfcgMoo9qM%&kUUTEfgE5ulmKqw%hlQCpoG0YDfP5fF$s9K8%dzeFhICB2j9*FoWLx1hR^NpXMVN5sQFEowaUB8#tuGuN@ctREM9st$CPlMi!K7dPg$ChSvJbHh@eAj^$8x*Pwsj";
		}

		private byte[] method_2()
		{
			while (true)
			{
				string text;
				text = method_1();
				symmetricAlgorithm_0.GenerateIV();
				int num;
				num = symmetricAlgorithm_0.IV.Length;
				int num2;
				num2 = 5;
				int num3;
				num3 = 5;
				while (true)
				{
					switch ((text.Length > num) ? 4 : 3)
					{
					case 3:
						if (text.Length < num)
						{
							num2 = 1;
							num3 = 1;
							goto case 1;
						}
						goto case 0;
					case 1:
						text = text.PadRight(num, ' ');
						num2 = 2;
						num3 = 2;
						goto case 0;
					case 4:
						text = text.Substring(text.Length - num, num);
						num2 = 0;
						num3 = 0;
						goto case 0;
					case 0:
					case 2:
						return Encoding.ASCII.GetBytes(text);
					case 5:
						continue;
					}
					break;
				}
			}
		}

		private byte[] method_3()
		{
			while (true)
			{
				string text;
				text = Key;
				symmetricAlgorithm_0.GenerateKey();
				int num;
				num = symmetricAlgorithm_0.Key.Length;
				int num2;
				num2 = 5;
				int num3;
				num3 = 5;
				while (true)
				{
					switch ((text.Length > num) ? 4 : 3)
					{
					case 3:
						if (text.Length < num)
						{
							num2 = 1;
							num3 = 1;
							goto case 1;
						}
						goto case 0;
					case 1:
						text = text.PadRight(num, ' ');
						num2 = 2;
						num3 = 2;
						goto case 0;
					case 4:
						text = text.Substring(text.Length - num, num);
						num2 = 0;
						num3 = 0;
						goto case 0;
					case 0:
					case 2:
						return Encoding.ASCII.GetBytes(text);
					case 5:
						continue;
					}
					break;
				}
			}
		}
	}
}
