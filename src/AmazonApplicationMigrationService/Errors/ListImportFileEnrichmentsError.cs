using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonApplicationMigrationService.Core.ErrorResponse;
using AmazonApplicationMigrationService.Core.Models;
using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Errors;

public sealed class ListImportFileEnrichmentsError : ApiError
{
    private readonly Optional<ValidationExceptionModel> _validationExceptionModelValue;

    private ListImportFileEnrichmentsError(Optional<ValidationExceptionModel> validationExceptionModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _validationExceptionModelValue = validationExceptionModelValue;
    }

    private static ListImportFileEnrichmentsError AsValidationExceptionModel(ValidationExceptionModel value) =>
        new(Optional<ValidationExceptionModel>.Some(value), default);

    private static ListImportFileEnrichmentsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value) =>
        _validationExceptionModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ValidationExceptionModel, TResult> onValidationExceptionModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetValidationExceptionModel(out var validationExceptionModelValue) => onValidationExceptionModel(
                validationExceptionModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ListImportFileEnrichmentsError)} holds no value.")
        };

    public void Match(Action<ValidationExceptionModel> onValidationExceptionModel, Action<RawError> otherwise)
    {
        if (TryGetValidationExceptionModel(out var validationExceptionModelValue)) onValidationExceptionModel(
            validationExceptionModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ListImportFileEnrichmentsError)} holds no value.");
    }

    private static Task<ListImportFileEnrichmentsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ValidationExceptionModel>().As(AsValidationExceptionModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ListImportFileEnrichmentsError> Response { get; } = new(Create);
}
