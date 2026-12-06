using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonApplicationMigrationService.Core.ErrorResponse;
using AmazonApplicationMigrationService.Core.Models;
using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Errors;

public sealed class ListSourceServerActionsError : ApiError
{
    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private readonly Optional<UninitializedAccountException> _uninitializedAccountExceptionValue;

    private ListSourceServerActionsError(Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<UninitializedAccountException> uninitializedAccountExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
        _uninitializedAccountExceptionValue = uninitializedAccountExceptionValue;
    }

    private static ListSourceServerActionsError AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(Optional<ResourceNotFoundException>.Some(value), default, default);

    private static ListSourceServerActionsError AsUninitializedAccountException(UninitializedAccountException value) =>
        new(default, Optional<UninitializedAccountException>.Some(value), default);

    private static ListSourceServerActionsError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value) =>
        _resourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value) =>
        _uninitializedAccountExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<UninitializedAccountException, TResult> onUninitializedAccountException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetResourceNotFoundException(
                out var resourceNotFoundExceptionValue) => onResourceNotFoundException(resourceNotFoundExceptionValue),
            _ when TryGetUninitializedAccountException(
                out var uninitializedAccountExceptionValue) => onUninitializedAccountException(
                uninitializedAccountExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ListSourceServerActionsError)} holds no value.")
        };

    public void Match(Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<UninitializedAccountException> onUninitializedAccountException,
        Action<RawError> otherwise)
    {
        if (TryGetResourceNotFoundException(out var resourceNotFoundExceptionValue)) onResourceNotFoundException(
            resourceNotFoundExceptionValue);
        else if (TryGetUninitializedAccountException(
            out var uninitializedAccountExceptionValue)) onUninitializedAccountException(
            uninitializedAccountExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ListSourceServerActionsError)} holds no value.");
    }

    private static Task<ListSourceServerActionsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<UninitializedAccountException>().As(AsUninitializedAccountException),
            404 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ListSourceServerActionsError> Response { get; } = new(Create);
}
