using System;

namespace YulgangServer.RxjhServer.YGZodiac
{
    internal class RestRouteAttribute : Attribute
    {
        //public string PathInfo;

        public object HttpMethod { get; set; }
    }
}