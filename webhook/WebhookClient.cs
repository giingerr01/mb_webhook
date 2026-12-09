/*
 * Copyright (c) 2026 Aditya Sharma (giingerr01)
 * SPDX-License-Identifier: GPL-3.0-or-later
 */

using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace MusicBeePlugin
{
    public sealed class WebhookDeliveryResult
    {
        private WebhookDeliveryResult(
            bool succeeded,
            int? statusCode,
            string message,
            string responseBody,
            string messageId)
        {
            Succeeded = succeeded;
            StatusCode = statusCode;
            Message = message;
            ResponseBody = responseBody;
            MessageId = messageId;
        }

        public bool Succeeded { get; private set; }
        public int? StatusCode { get; private set; }
        public string Message { get; private set; }
        public string ResponseBody { get; private set; }
        public string MessageId { get; private set; }

        public static WebhookDeliveryResult Success(int statusCode, string reason, string responseBody)
        {
            return new WebhookDeliveryResult(
                true,
                statusCode,
                "HTTP " + statusCode + " " + reason,
                responseBody,
                null);
        }

        public static WebhookDeliveryResult Failure(int? statusCode, string message)
        {
            return new WebhookDeliveryResult(false, statusCode, message, null, null);
        }

        public WebhookDeliveryResult WithMessageId(string messageId)
        {
            return new WebhookDeliveryResult(
                Succeeded,
                StatusCode,
                Message,
                ResponseBody,
                messageId);
        }
    }

    public sealed class WebhookClient
    {
        private static readonly HttpClient HttpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(5)
        };

        public static readonly WebhookClient Shared = new WebhookClient();

        private WebhookClient()
        {
        }

        public async Task<WebhookDeliveryResult> SendJsonAsync(string url, string json)
        {
            return await SendJsonAsync(url, json, HttpMethod.Post).ConfigureAwait(false);
        }

        public async Task<WebhookDeliveryResult> SendJsonAsync(
            string url,
            string json,
            HttpMethod method)
        {
            Uri uri;
            if (!Uri.TryCreate(url, UriKind.Absolute, out uri)
                || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            {
                return WebhookDeliveryResult.Failure(null, "Enter a valid HTTP or HTTPS URL.");
            }

            for (int attempt = 0; attempt < 2; attempt++)
            {
                TimeSpan? retryDelay = null;
                using (var request = new HttpRequestMessage(method, uri))
                {
                    request.Content = new StringContent(json, Encoding.UTF8, "application/json");
                    HttpResponseMessage response;
                    try
                    {
                        response = await HttpClient.SendAsync(request).ConfigureAwait(false);
                    }
                    catch (OperationCanceledException)
                    {
                        Logger.Log("Webhook request timed out.");
                        return WebhookDeliveryResult.Failure(null, "Request timed out. Check the endpoint and network.");
                    }
                    catch (HttpRequestException ex)
                    {
                        Logger.Log("Webhook request failed: " + ex.GetType().Name);
                        return WebhookDeliveryResult.Failure(null, "Network request failed. Check the endpoint and network.");
                    }

                    using (response)
                    {
                        if ((int)response.StatusCode == 429 && attempt == 0)
                        {
                            TimeSpan delay = GetRetryDelay(response);
                            if (delay <= TimeSpan.FromSeconds(2))
                            {
                                retryDelay = delay;
                            }
                            else
                            {
                                return WebhookDeliveryResult.Failure(
                                    (int)response.StatusCode,
                                    "HTTP 429 rate limited; retry after " + Math.Ceiling(delay.TotalSeconds) + " seconds.");
                            }
                        }
                        else if (response.IsSuccessStatusCode)
                        {
                            string responseBody = response.Content == null
                                ? string.Empty
                                : await response.Content.ReadAsStringAsync().ConfigureAwait(false);

                            return WebhookDeliveryResult.Success(
                                (int)response.StatusCode,
                                response.ReasonPhrase,
                                responseBody);
                        }
                        else if (retryDelay == null)
                        {
                            return WebhookDeliveryResult.Failure(
                                (int)response.StatusCode,
                                "HTTP " + (int)response.StatusCode + " " + response.ReasonPhrase);
                        }
                    }
                }

                if (retryDelay.HasValue)
                {
                    await Task.Delay(retryDelay.Value).ConfigureAwait(false);
                }
            }

            return WebhookDeliveryResult.Failure(429, "HTTP 429 rate limited after one retry.");
        }

        private static TimeSpan GetRetryDelay(HttpResponseMessage response)
        {
            if (response.Headers.RetryAfter == null)
            {
                return TimeSpan.FromSeconds(1);
            }

            if (response.Headers.RetryAfter.Delta.HasValue)
            {
                TimeSpan delay = response.Headers.RetryAfter.Delta.Value;
                return delay < TimeSpan.Zero ? TimeSpan.Zero : delay;
            }

            if (response.Headers.RetryAfter.Date.HasValue)
            {
                TimeSpan delay = response.Headers.RetryAfter.Date.Value - DateTimeOffset.UtcNow;
                return delay < TimeSpan.Zero ? TimeSpan.Zero : delay;
            }

            return TimeSpan.FromSeconds(1);
        }
    }
}
