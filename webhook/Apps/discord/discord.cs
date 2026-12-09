/*
 * Copyright (c) 2026 Aditya Sharma (giingerr01)
 * SPDX-License-Identifier: GPL-3.0-or-later
 */

using System.Collections.Generic;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace MusicBeePlugin
{
    public static class DiscordNotifier
    {
        public static async Task<WebhookDeliveryResult> SendMessageAsync(
            string discordWebhookUrl,
            string artist,
            string title,
            string album,
            string bitrate,
            string art,
            string existingMessageId = null,
            bool isTest = false)
        {
            var embed = new DiscordEmbeded
            {
                username = "giingerr01",
                content = isTest ? "Webhook Test" : "Now Playing 🎶",
                avatar_url = "https://i.imgur.com/AfFp7pu.png",
                embeds = new List<DiscordEmbed>
                {
                    new DiscordEmbed
                    {
                        title = title,
                        description = "by " + artist,
                        color = 3447003,
                        fields = new List<DiscordField>
                        {
                            new DiscordField
                            {
                                name = "Album",
                                value = string.IsNullOrWhiteSpace(album) ? "Unknown" : album,
                                inline = false
                            },
                            new DiscordField
                            {
                                name = "Bitrate",
                                value = bitrate,
                                inline = true
                            }
                        },
                        footer = new EmbedFooter
                        {
                            text = "Source: MusicBee"
                        },
                        thumbnail = string.IsNullOrWhiteSpace(art)
                            ? null
                            : new EmbedThumbnail { url = art }
                    }
                }
            };

            string json = JsonConvert.SerializeObject(
                embed,
                Formatting.None,
                new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });
            string createUrl = string.IsNullOrWhiteSpace(discordWebhookUrl)
                ? discordWebhookUrl
                : discordWebhookUrl.Contains("?")
                    ? discordWebhookUrl + "&wait=true"
                    : discordWebhookUrl + "?wait=true";
            string requestUrl = createUrl;
            HttpMethod method = HttpMethod.Post;

            if (!isTest && !string.IsNullOrWhiteSpace(existingMessageId))
            {
                string editUrl = BuildMessageEditUrl(discordWebhookUrl, existingMessageId);
                if (editUrl != null)
                {
                    requestUrl = editUrl;
                    method = new HttpMethod("PATCH");
                }
            }

            WebhookDeliveryResult result = await WebhookClient.Shared
                .SendJsonAsync(requestUrl, json, method)
                .ConfigureAwait(false);

            if (!result.Succeeded
                && result.StatusCode == 404
                && method.Method == "PATCH")
            {
                result = await WebhookClient.Shared
                    .SendJsonAsync(createUrl, json, HttpMethod.Post)
                    .ConfigureAwait(false);
            }

            if (!result.Succeeded || string.IsNullOrWhiteSpace(result.ResponseBody))
            {
                return result;
            }

            try
            {
                JToken id = JObject.Parse(result.ResponseBody)["id"];
                if (id == null)
                {
                    Logger.Log("Discord response did not contain a message ID.");
                    return result;
                }

                return result.WithMessageId(id.Value<string>());
            }
            catch (JsonException)
            {
                Logger.Log("Discord returned a non-JSON success response.");
                return result;
            }
        }

        private static string BuildMessageEditUrl(string webhookUrl, string messageId)
        {
            Uri uri;
            if (!Uri.TryCreate(webhookUrl, UriKind.Absolute, out uri)
                || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            {
                return null;
            }

            return uri.GetLeftPart(UriPartial.Path).TrimEnd('/')
                + "/messages/" + Uri.EscapeDataString(messageId)
                + uri.Query;
        }
    }
}
