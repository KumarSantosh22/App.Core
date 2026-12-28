namespace App.Core.Constants
{
    public static class ResponseMessages
    {
        // Success messages
        public const string Success = "Request completed successfully.";
        public const string Created = "Resource created successfully.";
        public const string Updated = "Resource updated successfully.";
        public const string Deleted = "Resource deleted successfully.";

        // Client error messages
        public const string BadRequest = "The request is invalid or malformed.";
        public const string NotFound = "The requested resource was not found.";
        public const string Conflict = "A conflict occurred with the current state of the resource.";
        public const string Unauthorized = "Authentication is required or has failed.";
        public const string Forbidden = "You do not have permission to perform this action.";

        // Server error messages
        public const string InternalServerError = "An unexpected error occurred on the server.";
        public const string ServiceUnavailable = "The service is temporarily unavailable. Please try again later.";

        // Validation messages
        public const string ValidationFailed = "One or more validation errors occurred.";
        public const string IdMismatch = "The route ID does not match the resource ID in the body.";

        // Common
        public const string NoChangesDetected = "No changes were made.";
        public const string OperationFailed = "Operation failed!";
        public const string OperationNotCompleted = "The operation could not be completed.";
        public const string OperationNotPermitted = "The operation is not permitted.";
    }
}
