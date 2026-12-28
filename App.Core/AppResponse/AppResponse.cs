using App.Core.Enums;
using Newtonsoft.Json;

namespace App.Core.AppResponse
{
    public class AppResponse<T>
    {
        public int StatusCode { get; set; }
        public bool IsSuccess { get; set; }
        public T? Content { get; set; }
        public string? Message { get; set; }
        public List<Error>? Errors { get; set; } = new List<Error>();
        public object? Metadata { get; set; }

        public AppResponse() { }

        public static AppResponse<T> Success(
           T content,
           string? message = null,
           object? metadata = null,
           StatusCode statusCode = App.Core.Enums.StatusCode.OK)
        {
            return new AppResponse<T>
            {
                Errors = default,
                IsSuccess = true,
                Content = content,
                Message = message,
                Metadata = JsonConvert.SerializeObject(metadata),
                StatusCode = (int)statusCode
            };
        }

        public static AppResponse<T> Failure(
            Error error,
            string? message = null,
            object? metadata = null,
            StatusCode statusCode = App.Core.Enums.StatusCode.BadRequest)
        {
            return new AppResponse<T>
            {
                IsSuccess = false,
                Errors = new List<Error> { error },
                Message = message,
                Metadata = JsonConvert.SerializeObject(metadata),
                Content = default,
                StatusCode = (int)statusCode
            };
        }
    }

    public class Error
    {
        public string? Message { get; set; }
        public string? Details { get; set; }
        public int? ErrorCode { get; set; }
    }
}
