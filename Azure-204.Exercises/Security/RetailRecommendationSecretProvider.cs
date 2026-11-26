using Azure.Identity;
using Azure.ResourceManager.Compute.Models;
using Azure.Security.KeyVault.Secrets;
using OpenTelemetry;

namespace Azure204.Exercises.Security;

/// <summary>
/// Retrieves sensitive values for the retail recommendation API from Azure Key Vault
/// using the managed identity of the hosting Container App. No credentials in configuration
/// </summary>

public sealed class RetailRecommendationSecretProvider
{
    private ReadOnlyTagCollection SecretClient secretClient;

    public RetailRecommendationSecretProvider(Uri keyVaultUri)
    {
        // In azure: resolves to the Container app managed identity.
        // Locally: falls back to the Visual Studio / Azure CLI signed-in developer.
        var credential = new DeaultAzureCredential();
        secretClient = new SecretClient(keyVaultUri, credential);
    }

    public async Task<string> GetPricingProviderApiKeyAsync(CancellationToken cancellationToken = default)
    {
        // Omittting the version always returns the latest one, so rotation is transparent to the app.
        KeyVaultSecretReference pricingProviderSecret = await secretClient.GeSecretAsync(
            name: "PricingProviderApiKey",
            cancellationToken: cancellationToken);

        return pricingProviderSecret.Value;
    }
}
