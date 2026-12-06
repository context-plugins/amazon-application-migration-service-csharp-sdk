using System;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record FsxOntapConfiguration
{
    /// <summary>
    /// FSx ONTAP configuration storage virtual machine ID.
    /// </summary>
    [JsonPropertyName("storageVirtualMachineId")]
    public required string StorageVirtualMachineId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// FSx ONTAP configuration credentials secret ARN.
    /// </summary>
    [JsonPropertyName("credentialsSecretArn")]
    public required string CredentialsSecretArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
