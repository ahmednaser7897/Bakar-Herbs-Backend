using Domain.Exceptions;

namespace Application.DTOs.Response;

public static class CustomResponses
{
    // 400 - Bad Request
    public static BaseApiResponse BadRequestResponse(
        string message = BadRequestException.CustomMessage)
    {
        return new BaseApiResponse(
            statusCode: BadRequestException.CustomStatusCode,
            message: message,
            status: false);
    }

    // 401 - Unauthorized
    public static BaseApiResponse UnauthorizedResponse(
        string message = UnauthorizedException.CustomMessage)
    {
        return new BaseApiResponse(
            statusCode: UnauthorizedException.CustomStatusCode,
            message: message,
            status: false);
    }

    // 403 - Forbidden
    public static BaseApiResponse ForbiddenResponse(
        string message = ForbiddenException.CustomMessage)
    {
        return new BaseApiResponse(
            statusCode: ForbiddenException.CustomStatusCode,
            message: message,
            status: false);
    }

    // 404 - Not Found
    public static BaseApiResponse NotFoundResponse(
        string? resourceName = null,
        object? id = null,
        string? message = null)
    {
        return new BaseApiResponse(
            statusCode: NotFoundException.CustomStatusCode,
            message: message ?? $"The resource {resourceName ?? ""} with id {id ?? ""} was not found.",
            status: false);
    }

    // 408 - Request Timeout
    public static BaseApiResponse RequestTimeoutResponse(
        string message = RequestTimeoutException.CustomMessage)
    {
        return new BaseApiResponse(
            statusCode: RequestTimeoutException.CustomStatusCode,
            message: message,
            status: false);
    }

    // 409 - Conflict
    public static BaseApiResponse ConflictResponse(
        string message = ConflictException.CustomMessage)
    {
        return new BaseApiResponse(
            statusCode: ConflictException.CustomStatusCode,
            message: message,
            status: false);
    }

    // 415 - Unsupported Media Type
    public static BaseApiResponse UnsupportedMediaTypeResponse(
        string message = UnsupportedMediaTypeException.CustomMessage)
    {
        return new BaseApiResponse(
            statusCode: UnsupportedMediaTypeException.CustomStatusCode,
            message: message,
            status: false);
    }

    // 422 - Unprocessable Entity
    public static BaseApiResponse UnprocessableEntityResponse(
        string message = UnprocessableEntityException.CustomMessage)
    {
        return new BaseApiResponse(
            statusCode: UnprocessableEntityException.CustomStatusCode,
            message: message,
            status: false);
    }

    // 429 - Too Many Requests
    public static BaseApiResponse RateLimiterResponse(
        string message = RateLimiterException.CustomMessage)
    {
        return new BaseApiResponse(
            statusCode: RateLimiterException.CustomStatusCode,
            message: message,
            status: false);
    }

    // 500 - Internal Server Error
    public static BaseApiResponse InternalServerErrorResponse(
        string message = InternalServerErrorException.CustomMessage)
    {
        return new BaseApiResponse(
            statusCode: InternalServerErrorException.CustomStatusCode,
            message: message,
            status: false);
    }

    // 503 - Service Unavailable
    public static BaseApiResponse ServiceUnavailableResponse(
        string message = ServiceUnavailableException.CustomMessage)
    {
        return new BaseApiResponse(
            statusCode: ServiceUnavailableException.CustomStatusCode,
            message: message,
            status: false);
    }
}
