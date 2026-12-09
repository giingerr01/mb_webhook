/*
 * Copyright (c) 2026 Aditya Sharma (giingerr01)
 * SPDX-License-Identifier: GPL-3.0-or-later
 */

using System.Collections.Generic;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace MusicBeePlugin
{
    public static class SlackNotifier
    {
        public static async Task<WebhookDeliveryResult> SendAsync(
            string slackWebhookUrl,
            string artist,
            string title,
            string album,
            string bitrate,
            string art,
            bool isTest = false)
        {
            var message = new SlackMessage
            {
                attachments = new List<SlackAttachment>
                {
                    new SlackAttachment
                    {
                        color = "#0d56aa",
                        blocks = new List<SlackBlock>
                        {
                            new SlackBlock
                            {
                                type = "header",
                                text = new SlackText
                                {
                                    type = "plain_text",
                                    text = isTest ? "Webhook Test" : "🎶 Now Playing",
                                    emoji = true
                                }
                            },
                            new SlackBlock
                            {
                                type = "section",
                                text = new SlackText
                                {
                                    type = "mrkdwn",
                                    text =
                                        $"*{title}*\n" +
                                        $"_{artist}_\n\n" +
                                        $"*Album*\n{album}\n"
                                },
                                accessory = string.IsNullOrWhiteSpace(art)
                                    ? null
                                    : new SlackAccessory
                                    {
                                        type = "image",
                                        image_url = art,
                                        alt_text = $"Album artwork for {album}"
                                    }
                            },
                            new SlackBlock
                            {
                                type = "section",
                                fields = new List<SlackText>
                                {
                                    new SlackText
                                    {
                                        type = "mrkdwn",
                                        text = $"*Bitrate*\n{bitrate}"
                                    }
                                }
                            },
                            new SlackBlock
                            {
                                type = "context",
                                elements = new List<SlackText>
                                {
                                    new SlackText
                                    {
                                        type = "mrkdwn",
                                        text = "🎧 MusicBee"
                                    }
                                }
                            }
                        }
                    }
                }
            };

            var settings = new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            };
            string json = JsonConvert.SerializeObject(message, Formatting.None, settings);

            return await WebhookClient.Shared
                .SendJsonAsync(slackWebhookUrl, json)
                .ConfigureAwait(false);
        }
    }
}
