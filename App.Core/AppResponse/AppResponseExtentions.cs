using App.Core.Enums;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace App.Core.AppResponse;

public static class AppResponseExtentions
{
    public static IActionResult ToActionResult<T>(this AppResponse<T> appResponse)
    {
        if (appResponse == null || appResponse.StatusCode == 204) return new NoContentResult();

        return new ObjectResult(appResponse)
        {
            StatusCode = appResponse.StatusCode,
        };
    }

    public static AppResponse<T> Success<T>(
        this AppResponse<T> appResponse,
           T content,
           string? message = null,
           object? metadata = null,
           StatusCode statusCode = StatusCode.OK)
    {
        appResponse.Errors = default;
        appResponse.IsSuccess = true;
        appResponse.Content = content;
        appResponse.Message = message;
        appResponse.Metadata = JsonConvert.SerializeObject(metadata);
        appResponse.StatusCode = (int)statusCode;

        return appResponse;
    }

    public static AppResponse<T> Failure<T>(
        this AppResponse<T> appResponse,
        Error error,
        string? message = null,
        object? metadata = null,
        StatusCode statusCode = StatusCode.BadRequest)
    {
        appResponse.IsSuccess = false;
        appResponse.Errors = new List<Error> { error };
        appResponse.Message = message;
        appResponse.Metadata = JsonConvert.SerializeObject(metadata);
        appResponse.Content = default;
        appResponse.StatusCode = (int)statusCode;

        return appResponse;
    }

    public static void AddError(this List<Error> erros, string message, string details)
    {
        erros.Add(new Error { Message = message, Details = details });
    }
}
