namespace DFS;

public partial interface IWebhooksClient
{
    /// <summary>
    /// Updates the HMAC secret for a webhook endpoint.
    ///
    ///
    /// The HMAC secret is a key used to create an encrypted hash of the webhook payload, ensuring the integrity and authenticity of messages sent to your webhook URL.
    ///
    ///
    /// Ensure your server can decrypt messages with the new HMAC key before
    /// updating. Discard the old HMAC secret after the update is completed.
    ///
    ///
    /// Visit our [Message Security](https://developer.fastspring.com/reference/message-security) section for more details on how to use this HMAC secret.
    /// </summary>
    WithRawResponseTask<UpdateKeySecretWebhooksResponse> UpdateKeySecretAsync(
        UpdateKeySecretWebhooksRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
