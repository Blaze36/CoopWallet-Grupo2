using System.Net;
using System.Net.Http.Json;
using CoopWallet.Application.Abstractions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CoopWallet.Infrastructure.Notifications;

/// <summary>
/// HTTP FCM v1 hook. Requires an externally provisioned, short-lived OAuth access token.
/// A 2xx response means FCM accepted the request, not that the device displayed it.
/// </summary>
public sealed class FcmHttpSender(IOptions<FcmOptions> options, IHttpClientFactory clientFactory, ILogger<FcmHttpSender> logger) : IFcmSender
{
    public async Task<bool> SendAsync(string deviceToken, string title, string message, CancellationToken cancellationToken = default)
    {
        var settings = options.Value;
        if (!settings.Enabled)
        {
            logger.LogDebug("FCM deshabilitado: notificación push NO enviada.");
            return false;
        }

        if (string.IsNullOrWhiteSpace(settings.ProjectId) || string.IsNullOrWhiteSpace(settings.AccessToken) || string.IsNullOrWhiteSpace(deviceToken))
        {
            logger.LogWarning("FCM habilitado pero falta ProjectId, AccessToken o token de dispositivo. Push NO enviado.");
            return false;
        }

        var endpoint = string.IsNullOrWhiteSpace(settings.Endpoint)
            ? "https://fcm.googleapis.com/v1/projects/{projectId}/messages:send"
            : settings.Endpoint;
        endpoint = endpoint.Replace("{projectId}", Uri.EscapeDataString(settings.ProjectId), StringComparison.Ordinal);
        var client = clientFactory.CreateClient("fcm");
        using var request = new HttpRequestMessage(HttpMethod.Post, endpoint);
        request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", settings.AccessToken);
        request.Content = JsonContent.Create(new
        {
            message = new
            {
                token = deviceToken,
                notification = new { title, body = message }
            }
        });
        using var response = await client.SendAsync(request, cancellationToken);
        if (response.StatusCode is HttpStatusCode.OK or HttpStatusCode.Created)
        {
            logger.LogInformation("FCM aceptó la solicitud de push. No se afirma visualización en el dispositivo.");
            return true;
        }

        logger.LogWarning("FCM rechazó la solicitud de push con HTTP {StatusCode}.", (int)response.StatusCode);
        return false;
    }
}
