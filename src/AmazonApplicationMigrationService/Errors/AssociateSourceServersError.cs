using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonApplicationMigrationService.Core.ErrorResponse;
using AmazonApplicationMigrationService.Core.Models;
using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Errors;

public sealed class AssociateSourceServersError : ApiError
{
    private readonly Optional<ConflictException> _conflictExceptionValue;

    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private readonly Optional<ServiceQuotaExceededException> _serviceQuotaExceededExceptionValue;

    private readonly Optional<UninitializedAccountException> _uninitializedAccountExceptionValue;

    private AssociateSourceServersError(Optional<ConflictException> conflictExceptionValue,
        Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<ServiceQuotaExceededException> serviceQuotaExceededExceptionValue,
        Optional<UninitializedAccountException> uninitializedAccountExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _conflictExceptionValue = conflictExceptionValue;
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
        _serviceQuotaExceededExceptionValue = serviceQuotaExceededExceptionValue;
        _uninitializedAccountExceptionValue = uninitializedAccountExceptionValue;
    }

    private static AssociateSourceServersError AsConflictException(ConflictException value) =>
        new(Optional<ConflictException>.Some(value), default, default, default, default);

    private static AssociateSourceServersError AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(default, Optional<ResourceNotFoundException>.Some(value), default, default, default);

    private static AssociateSourceServersError AsServiceQuotaExceededException(ServiceQuotaExceededException value) =>
        new(default, default, Optional<ServiceQuotaExceededException>.Some(value), default, default);

    private static AssociateSourceServersError AsUninitializedAccountException(UninitializedAccountException value) =>
        new(default, default, default, Optional<UninitializedAccountException>.Some(value), default);

    private static AssociateSourceServersError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetConflictException([NotNullWhen(true)] out ConflictException? value) =>
        _conflictExceptionValue.TryGetValue(out value);

    public bool TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value) =>
        _resourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value) =>
        _serviceQuotaExceededExceptionValue.TryGetValue(out value);

    public bool TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value) =>
        _uninitializedAccountExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ConflictException, TResult> onConflictException,
        Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<ServiceQuotaExceededException, TResult> onServiceQuotaExceededException,
        Func<UninitializedAccountException, TResult> onUninitializedAccountException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetConflictException(out var conflictExceptionValue) => onConflictException(
                conflictExceptionValue),
            _ when TryGetResourceNotFoundException(
                out var resourceNotFoundExceptionValue) => onResourceNotFoundException(resourceNotFoundExceptionValue),
            _ when TryGetServiceQuotaExceededException(
                out var serviceQuotaExceededExceptionValue) => onServiceQuotaExceededException(
                serviceQuotaExceededExceptionValue),
            _ when TryGetUninitializedAccountException(
                out var uninitializedAccountExceptionValue) => onUninitializedAccountException(
                uninitializedAccountExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(AssociateSourceServersError)} holds no value.")
        };

    public void Match(Action<ConflictException> onConflictException,
        Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<ServiceQuotaExceededException> onServiceQuotaExceededException,
        Action<UninitializedAccountException> onUninitializedAccountException,
        Action<RawError> otherwise)
    {
        if (TryGetConflictException(out var conflictExceptionValue)) onConflictException(conflictExceptionValue);
        else if (TryGetResourceNotFoundException(out var resourceNotFoundExceptionValue)) onResourceNotFoundException(
            resourceNotFoundExceptionValue);
        else if (TryGetServiceQuotaExceededException(
            out var serviceQuotaExceededExceptionValue)) onServiceQuotaExceededException(
            serviceQuotaExceededExceptionValue);
        else if (TryGetUninitializedAccountException(
            out var uninitializedAccountExceptionValue)) onUninitializedAccountException(
            uninitializedAccountExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(AssociateSourceServersError)} holds no value.");
    }

    private static Task<AssociateSourceServersError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<UninitializedAccountException>().As(AsUninitializedAccountException),
            402 => response.Json<ServiceQuotaExceededException>().As(AsServiceQuotaExceededException),
            404 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            409 => response.Json<ConflictException>().As(AsConflictException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<AssociateSourceServersError> Response { get; } = new(Create);
}
