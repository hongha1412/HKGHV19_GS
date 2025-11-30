using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace RxjhServer
{
	public class ClassRSA
	{
		private string string_0 = "<RSAKeyValue><Modulus>kvycp4oTqsSqG+7fAqRdG4gCmZD5KJ2ESGyQDLj+4TGnPWq+m9ZPm4Hbk0/hMTA2XWoItP0/SB30Kc37AdY7w/hkHu4oTtrdOtXElMTNN+VQMkaucX366m+v6yKhK0CABVIsvYeVBjKAU/Wk+HJd821um0tlfkMEBCNAApLBJdk=</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>";

		public string EncryptByPublicKey(string string_1)
		{
			RSACryptoServiceProvider rSACryptoServiceProvider;
			rSACryptoServiceProvider = new RSACryptoServiceProvider(1024);
			rSACryptoServiceProvider.FromXmlString(string_0);
			RSAParameters rSAParameters;
			rSAParameters = rSACryptoServiceProvider.ExportParameters(false);
			byte[] modulus;
			modulus = rSAParameters.Modulus;
			byte[] exponent;
			exponent = rSAParameters.Exponent;
			BigInteger bigInteger_;
			bigInteger_ = new BigInteger(modulus);
			BigInteger bigInteger_2;
			bigInteger_2 = new BigInteger(exponent);
			byte[] bytes;
			bytes = Encoding.UTF8.GetBytes(string_1);
			int num;
			num = 86;
			int num2;
			num2 = bytes.Length;
			int num3;
			num3 = num2 / 86;
			StringBuilder stringBuilder;
			stringBuilder = new StringBuilder();
			for (int i = 0; i <= num3; i++)
			{
				int num4;
				num4 = ((num2 - num * i > num) ? num : (num2 - num * i));
				byte[] array;
				array = new byte[num4];
				System.Buffer.BlockCopy(bytes, num * i, array, 0, array.Length);
				byte[] array2;
				array2 = method_0(array, bigInteger_2, bigInteger_);
				Array.Reverse(array2);
				stringBuilder.Append(Convert.ToBase64String(array2));
			}
			return stringBuilder.ToString();
		}

		public string DecryptByPublicKey(string string_1)
		{
			int num;
			num = 15;
			RSACryptoServiceProvider rSACryptoServiceProvider;
			rSACryptoServiceProvider = new RSACryptoServiceProvider(1024);
			rSACryptoServiceProvider.FromXmlString(string_0);
			RSAParameters rSAParameters;
			rSAParameters = rSACryptoServiceProvider.ExportParameters(false);
			byte[] modulus;
			modulus = rSAParameters.Modulus;
			byte[] exponent;
			exponent = rSAParameters.Exponent;
			BigInteger bigInteger_;
			bigInteger_ = new BigInteger(modulus);
			BigInteger bigInteger_2;
			bigInteger_2 = new BigInteger(exponent);
			int num2;
			num2 = 172;
			int num3;
			num3 = string_1.Length / 172;
			ArrayList arrayList;
			arrayList = new ArrayList();
			for (int i = 0; i < num3; i++)
			{
				byte[] array;
				array = Convert.FromBase64String(string_1.Substring(num2 * i, num2));
				Array.Reverse(array);
				arrayList.AddRange(method_1(array, bigInteger_2, bigInteger_));
			}
			return Encoding.UTF8.GetString(arrayList.ToArray(Type.GetType("System.Byte")) as byte[]);
		}

		private byte[] method_0(byte[] byte_0, BigInteger bigInteger_0, BigInteger bigInteger_1)
		{
			int num;
			num = 19;
			int num2;
			num2 = 0;
			int num3;
			num3 = 0;
			byte[] array;
			array = null;
			int num4;
			num4 = 0;
			string text;
			text = null;
			List<byte> list;
			list = null;
			int num5;
			num5 = 0;
			int num6;
			num6 = byte_0.Length;
			int num7;
			num7 = ((num6 % 120 != 0) ? (num6 / 120 + 1) : (num6 / 120));
			num3 = num7;
			list = new List<byte>();
			for (num2 = 0; num2 < num3; num2++)
			{
				int num8;
				num8 = ((num6 < 120) ? num6 : 120);
				num5 = num8;
				byte[] array2;
				array2 = new byte[num5];
				Array.Copy(byte_0, num2 * 120, array2, 0, num5);
				Encoding.UTF8.GetString(array2);
				text = new BigInteger(array2).modPow(bigInteger_0, bigInteger_1).ToHexString();
				if (text.Length < 256)
				{
					while (text.Length != 256)
					{
						text = "0" + text;
					}
				}
				array = new byte[128];
				for (num4 = 0; num4 < array.Length; num4++)
				{
					array[num4] = Convert.ToByte(text.Substring(num4 * 2, 2), 16);
				}
				list.AddRange(array);
				num6 -= num5;
			}
			return list.ToArray();
		}

		private byte[] method_1(byte[] byte_0, BigInteger bigInteger_0, BigInteger bigInteger_1)
		{
			int num;
			num = 0;
			int num2;
			num2 = 0;
			List<byte> list;
			list = null;
			int num3;
			num3 = byte_0.Length;
			int num4;
			num4 = ((num3 % 128 != 0) ? (num3 / 128 + 1) : (num3 / 128));
			num2 = num4;
			list = new List<byte>();
			for (num = 0; num < num2; num++)
			{
				int num5;
				num5 = ((num3 < 128) ? num3 : 128);
				int num6;
				num6 = num5;
				byte[] array;
				array = new byte[num6];
				Array.Copy(byte_0, num * 128, array, 0, num6);
				byte[] bytes;
				bytes = new BigInteger(array).modPow(bigInteger_0, bigInteger_1).getBytes();
				Encoding.UTF8.GetString(bytes);
				list.AddRange(bytes);
				num3 -= num6;
			}
			return list.ToArray();
		}
	}
}
