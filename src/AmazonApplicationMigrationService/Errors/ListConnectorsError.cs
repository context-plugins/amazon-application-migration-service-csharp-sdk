using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonApplicationMigrationService.Core.ErrorResponse;
using AmazonApplicationMigrationService.Core.Models;
using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Errors;

public sealed class ListConnectorsError : ApiError
{
    private readonly Optional<UninitializedAccountException> _uninitializedAccountExceptionValue;

    private ListConnectorsError(Optional<UninitializedAccountException> uninitializedAccountExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _uninitializedAccountExceptionValue = uninitializedAccountExceptionValue;
    }

    private static ListConnectorsError AsUninitializedAccountException(UninitializedAccountException value) =>
        new(Optional<UninitializedAccountException>.Some(value), default);

    private static ListConnectorsError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value) =>
        _uninitializedAccountExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<UninitializedAccountException, TResult> onUninitializedAccountException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetUninitializedAccountException(
                out var uninitializedAccountExceptionValue) => onUninitializedAccountException(
                uninitializedAccountExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ListConnectorsError)} holds no value.")
        };

    public void Match(Action<UninitializedAccountException> onUninitializedAccountException, Action<RawError> otherwise)
    {
        if (TryGetUninitializedAccountException(
            out var uninitializedAccountExceptionValue)) onUninitializedAccountException(
            uninitializedAccountExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ListConnectorsError)} holds no value.");
    }

    private static Task<ListConnectorsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<UninitializedAccountException>().As(AsUninitializedAccountException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ListConnectorsError> Response { get; } = new(Create);
}
