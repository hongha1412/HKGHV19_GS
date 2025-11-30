namespace YulgangServer.RxjhServer.YGZodiac
{
    public interface IHttpContext
    {
        object Request { get; set; }
        object Response { get; set; }
    }
}