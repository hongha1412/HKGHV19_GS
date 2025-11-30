using System.Text;

namespace loader
{
	public class DefaultFormatProvider : GInterface0
	{
		public static DefaultFormatProvider Instance = new DefaultFormatProvider();

		private DefaultFormatProvider()
		{
		}

		public virtual string Int32ToHex(int int32)
		{
			return int32.ToString("X8");
		}

		public virtual string Int16ToHex(int int16)
		{
			return int16.ToString("X4");
		}

		public virtual string Int8ToHex(int int8)
		{
			return int8.ToString("X2");
		}

		public virtual string Argument(int ordinal)
		{
			return $"V_{ordinal}";
		}

		public virtual string Label(int offset)
		{
			return $"IL_{offset:x4}";
		}

		public virtual string MultipleLabels(int[] offsets)
		{
			int num;
			num = 10;
			bool flag;
			flag = true;
			while (true)
			{
				IL_010f:
				StringBuilder stringBuilder;
				stringBuilder = new StringBuilder();
				int num2;
				num2 = offsets.Length;
				int num3;
				num3 = 0;
				int num4;
				num4 = 5;
				int num5;
				num5 = 5;
				bool flag2;
				flag2 = true;
				while (true)
				{
					num4 = 6;
					num5 = 6;
					while (true)
					{
						switch ((num3 >= num2) ? 1 : 2)
						{
						case 4:
						case 5:
							break;
						case 2:
							if (num3 == 0)
							{
								num4 = 0;
								num5 = 0;
								goto case 0;
							}
							stringBuilder.AppendFormat(", ");
							num4 = 7;
							num5 = 7;
							goto case 3;
						case 0:
							stringBuilder.AppendFormat("(");
							num4 = 3;
							num5 = 3;
							goto case 3;
						case 3:
						case 7:
							stringBuilder.Append(Label(offsets[num3]));
							num3++;
							num4 = 4;
							num5 = 4;
							break;
						case 1:
							stringBuilder.AppendFormat(")");
							return stringBuilder.ToString();
						case 6:
							continue;
						default:
							goto IL_010f;
						}
						break;
					}
				}
			}
		}

		public virtual string EscapedString(string string_0)
		{
			int num;
			num = 3;
			char c;
			c = '\0';
			int length;
			length = string_0.Length;
			StringBuilder stringBuilder;
			stringBuilder = new StringBuilder(length * 2);
			for (int i = 0; i < length; i++)
			{
				c = string_0[i];
				switch (c)
				{
				case '\t':
					stringBuilder.Append("\\t");
					break;
				case '\n':
					stringBuilder.Append("\\n");
					break;
				case '\r':
					stringBuilder.Append("\\r");
					break;
				case '"':
					stringBuilder.Append("\\\"");
					break;
				case '\\':
					stringBuilder.Append("\\");
					break;
				case ' ':
				case '!':
				case '#':
				case '$':
				case '%':
				case '&':
				case '\'':
				case '(':
				case ')':
				case '*':
				case '+':
				case ',':
				case '-':
				case '.':
				case '/':
				case '0':
				case '1':
				case '2':
				case '3':
				case '4':
				case '5':
				case '6':
				case '7':
				case '8':
				case '9':
				case ':':
				case ';':
				case '<':
				case '=':
				case '>':
				case '?':
				case '@':
				case 'A':
				case 'B':
				case 'C':
				case 'D':
				case 'E':
				case 'F':
				case 'G':
				case 'H':
				case 'I':
				case 'J':
				case 'K':
				case 'L':
				case 'M':
				case 'N':
				case 'O':
				case 'P':
				case 'Q':
				case 'R':
				case 'S':
				case 'T':
				case 'U':
				case 'V':
				case 'W':
				case 'X':
				case 'Y':
				case 'Z':
				case '[':
				case ']':
				case '^':
				case '_':
				case '`':
				case 'a':
				case 'b':
				case 'c':
				case 'd':
				case 'e':
				case 'f':
				case 'g':
				case 'h':
				case 'i':
				case 'j':
				case 'k':
				case 'l':
				case 'm':
				case 'n':
				case 'o':
				case 'p':
				case 'q':
				case 'r':
				case 's':
				case 't':
				case 'u':
				case 'v':
				case 'w':
				case 'x':
				case 'y':
				case 'z':
				case '{':
				case '|':
				case '}':
				case '~':
					stringBuilder.Append(c);
					break;
				default:
					stringBuilder.AppendFormat("\\u{0:x4}", (int)c);
					break;
				}
			}
			return "\"" + stringBuilder.ToString() + "\"";
		}

		public virtual string SigByteArrayToString(byte[] byte_0)
		{
			int num;
			num = 5;
			bool flag;
			flag = true;
			while (true)
			{
				IL_010e:
				StringBuilder stringBuilder;
				stringBuilder = new StringBuilder();
				int num2;
				num2 = byte_0.Length;
				int num3;
				num3 = 0;
				int num4;
				num4 = 1;
				int num5;
				num5 = 1;
				bool flag2;
				flag2 = true;
				while (true)
				{
					num4 = 0;
					num5 = 0;
					while (true)
					{
						switch ((num3 >= num2) ? 4 : 6)
						{
						case 1:
						case 5:
							break;
						case 6:
							if (num3 == 0)
							{
								num4 = 7;
								num5 = 7;
								goto case 7;
							}
							stringBuilder.AppendFormat(" ");
							num4 = 2;
							num5 = 2;
							goto case 2;
						case 7:
							stringBuilder.AppendFormat("SIG [");
							num4 = 3;
							num5 = 3;
							goto case 2;
						case 2:
						case 3:
							stringBuilder.Append(Int8ToHex(byte_0[num3]));
							num3++;
							num4 = 5;
							num5 = 5;
							break;
						case 4:
							stringBuilder.AppendFormat("]");
							return stringBuilder.ToString();
						case 0:
							continue;
						default:
							goto IL_010e;
						}
						break;
					}
				}
			}
		}
	}
}
