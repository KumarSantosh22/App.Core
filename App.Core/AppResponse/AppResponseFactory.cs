using System.Net;

namespace App.Core.AppResponse
{
    public static class AppResponseFactory
    {
        public static AppResponse<T> Success<T>(T content, object? metadata = null)
        {
            return new AppResponse<T>
            {
                StatusCode = (int)HttpStatusCode.OK,
                Content = content,
                Metadata = metadata
            };
        }

        public static AppResponse<T> Failure<T>(string message, Exception? ex = null, int? errorCode = null, HttpStatusCode statusCode = HttpStatusCode.InternalServerError)
        {
            return new AppResponse<T>
            {
                StatusCode = (int)statusCode,
                Errors = new List<Error>
                    {
                        new Error
                        {
                            Message = message,
                            Details = ex?.Message,
                            ErrorCode = errorCode
                        }
                },
                Content = default
            };
        }
    }
}
