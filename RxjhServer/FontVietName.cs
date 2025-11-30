using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace YulgangServer.RxjhServer
{
    class FontVietName
    {
        string _startChars = "đ|á|à|ả|ã|ạ|ă|ắ|ằ|ẳ|ẵ|ặ|â|ấ|ầ|ẩ|ẫ|ậ|é|è|ẻ|ẽ|ẹ|ê|ế|ề|ể|ễ|ệ|í|ì|ỉ|ĩ|ị|ó|ò|ỏ|õ|ọ|ô|ố|ồ|ổ|ỗ|ộ|ơ|ớ|ờ|ở|ỡ|ợ|ý|ỳ|ỷ|ỹ|ỵ|ú|ù|ủ|ũ|ụ|ư|ứ|ừ|ử|ữ|ự";
        string _endChars = "ð|aì|aÌ|aÒ|aÞ|aò|ã|ãì|ãÌ|ãÒ|ãÞ|ãò|â|âì|âÌ|âÒ|âÞ|âò|eì|eÌ|eÒ|eÞ|eò|ê|êì|êÌ|êÒ|êÞ|êò|iì|iÌ|iÒ|iÞ|iò|oì|oÌ|oÒ|oÞ|oò|ô|ôì|ôÌ|ôÒ|ôÞ|ôò|õ|õì|õÌ|õÒ|õÞ|õò|yì|yÌ|yÒ|yÞ|yò|uì|uÌ|uÒ|uÞ|uò|ý|ýì|ýÌ|ýÒ|ýÞ|ýò";

        static string[] startKeys;
        static string[] endKeys;

        public FontVietName()
        {
            startKeys = _startChars.Split('|');
            endKeys = _endChars.Split('|');
        }

        public static string Convert(string input)
        {
            int Length = input.Length; //Độ dài của chuỗi cần mã hóa
            string[] inputText = new string[Length]; //Chuỗi cần mã hóa    

            for (int i = 0; i < Length; i++)
            {
                inputText[i] = input[i].ToString(); //Chuyển sang dạng mảng 
            }
            for (int i = 0; i <= Length - 1; i++)
            {
                try
                {
                    int index = Array.IndexOf(startKeys, inputText[i]); //Lấy vị trí của kí tự trong thư viện
                    inputText[i] = inputText[i].Replace(startKeys[index], endKeys[index]); //Mã hóa văn bản
                }
                catch
                {

                }
            }
            string outputText = string.Join("", inputText);
            return outputText;
        }
    }
}
