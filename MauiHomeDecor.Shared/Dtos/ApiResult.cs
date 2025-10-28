namespace MauiHomeDecor.Shared.Dtos
{
    public record ApiResult(bool IsSuccess, string? Error)
    {
        public static ApiResult Success() => new(true, null);
        public static ApiResult Fail(string ErrorMsg) => new(false, ErrorMsg);
    }
    public record ApiResult<TData>(bool IsSuccess, TData data, string? Error)
    {
        public static ApiResult<TData> Success(TData data) => new(true,data, null);
        public static ApiResult<TData> Fail(string ErrorMsg) => new(false,default!, ErrorMsg);
    }
}
