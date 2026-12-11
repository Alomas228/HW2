using FluentValidation;
using Grpc.Core;
using Grpc.Core.Interceptors;

namespace Products.Api;

public class GrpcLoggingInterceptor(ILogger<GrpcLoggingInterceptor> logger) : Interceptor
{
    public override async Task<TResponse> UnaryServerHandler<TRequest, TResponse>(
        TRequest request, ServerCallContext context, UnaryServerMethod<TRequest, TResponse> next)
    {
        logger.LogInformation("gRPC {Method} Request: {Request}", context.Method, request);

        try
        {
            var response = await next(request, context);
            logger.LogInformation("gRPC {Method} Response: {Response}", context.Method, response);
            return response;
        }
        catch (ValidationException error)
        {
            logger.LogWarning("gRPC {Method} InvalidArgument: {Message}", context.Method, error.Message);
            throw new RpcException(new Status(StatusCode.InvalidArgument, error.Message));
        }
        catch (ProductNotFoundException error)
        {
            logger.LogWarning("gRPC {Method} NotFound: {Message}", context.Method, error.Message);
            throw new RpcException(new Status(StatusCode.NotFound, error.Message));
        }
        catch (Exception error) when (error is not RpcException && !context.CancellationToken.IsCancellationRequested)
        {
            logger.LogError(error, "Ошибка gRPC {Method}", context.Method);
            throw new RpcException(new Status(StatusCode.Internal, "Внутренняя ошибка сервиса"));
        }
    }
}
