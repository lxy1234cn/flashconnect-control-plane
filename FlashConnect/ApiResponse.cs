namespace FlashConnect
{
    public class ApiResponse
    {
        public int Code { get; set; }
        public string Msg { get; set; } = string.Empty;
        public static ApiResponse Ok(string msg = "success")
            => new() { Code = 200, Msg = msg };
        public static ApiResponse Fail(string msg, int code = 400)
            => new() { Code = code, Msg = msg };
    }

    public class ApiResponse<T> : ApiResponse
    {
        public T? Data { get; set; }
        public static ApiResponse<T> Ok(T? data = default, string msg = "success")
            => new() { Code = 200, Msg = msg, Data = data };
        public static ApiResponse<T> Fail(string msg, int code = 400)
            => new() { Code = code, Msg = msg };
    }
}
