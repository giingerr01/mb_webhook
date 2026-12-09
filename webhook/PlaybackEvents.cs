/*
 * Copyright (c) 2026 Aditya Sharma (giingerr01)
 * SPDX-License-Identifier: GPL-3.0-or-later
 */

using System;
using System.Threading.Tasks;

namespace MusicBeePlugin
{
    public partial class Plugin
    {
        public static string firstMessageId;
        public static PlayState state;

        public async Task ReceiveNotification(string sourceFileUrl, NotificationType type)
        {
            switch (type)
            {
                case NotificationType.PluginStartup:
                    switch (mbApiInterface.Player_GetPlayState())
                    {
                        case PlayState.Playing:
                            // PlayState state = mbApiInterface.Player_GetPlayState();

                            break;

                        case PlayState.Paused:
                            break;
                    }
                    break;

                case NotificationType.TrackChanged:
                    long positionMs = mbApiInterface.Player_GetPosition();
                    long durationMs = mbApiInterface.NowPlaying_GetDuration();

                    string album = mbApiInterface.NowPlaying_GetFileTag(
                        MetaDataType.Album
                        );
                    string genre = mbApiInterface.NowPlaying_GetFileTag(
                        MetaDataType.Genre
                        );
                    string artist = mbApiInterface.NowPlaying_GetFileTag(
                        MetaDataType.Artist
                        );
                    string title = mbApiInterface.NowPlaying_GetFileTag(
                        MetaDataType.TrackTitle
                        );
                    string format = mbApiInterface.NowPlaying_GetFileProperty(
                        FilePropertyType.Kind
                        );
                    string albumArtist = mbApiInterface.NowPlaying_GetFileTag(
                        MetaDataType.AlbumArtist
                        );
                    string bitrate = mbApiInterface.NowPlaying_GetFileProperty(
                        FilePropertyType.Bitrate
                        );
                    string sampleRateHz = mbApiInterface.NowPlaying_GetFileProperty(
                        FilePropertyType.SampleRate
                        );

                    string channels = mbApiInterface.NowPlaying_GetFileProperty(
                        FilePropertyType.Channels
                        );

                    // int channels = 0;
                    // if (int.TryParse(channel, out var parsedChannels))
                    // {
                    //     channels = parsedChannels;
                    // }

                    string bitdepth = mbApiInterface.NowPlaying_GetFileProperty(
                        FilePropertyType.Bitdepth
                    );

                    int bitDepth = 0;
                    if (int.TryParse(bitdepth, out var parsedDepth))
                    {
                        bitDepth = parsedDepth;
                    }

                    // fetching raw date first 
                    string rawYear = mbApiInterface.NowPlaying_GetFileTag(MetaDataType.Year);

                    // parse it into year 
                    int year = 0;
                    if (DateTime.TryParse(rawYear, out var parsedDate))
                    {
                        year = parsedDate.Year;
                    }

                    string art = null;
                    if (ArtworkLookupEnabled && (DiscordEnabled || SlackEnabled || GenericEnabled))
                    {
                        try
                        {
                            art = await ArtworkFetcher.GetArtworkUrlAsync(artist, title, album);
                        }
                        catch (Exception ex)
                        {
                            Logger.Log("Artwork lookup failed: " + ex.GetType().Name);
                        }
                    }

                    Task genericTask = Task.CompletedTask;
                    Task<WebhookDeliveryResult> discordTask =
                        Task.FromResult<WebhookDeliveryResult>(null);
                    Task slackTask = Task.CompletedTask;

                    if (GenericEnabled)
                    {
                        genericTask = SafeSendAsync(
                            "Generic",
                            () => GenericWebhook.SendAsync(
                                GenericWebhookUrl,
                                positionMs,
                                durationMs,
                                artist,
                                title,
                                albumArtist,
                                year,
                                genre,
                                bitrate,
                                format,
                                sampleRateHz,
                                bitDepth,
                                channels,
                                album,
                                art));
                    }

                    if (DiscordEnabled)
                    {
                        discordTask = SafeSendAsync(
                            "Discord",
                            () => DiscordNotifier.SendMessageAsync(
                                DiscordWebhookUrl,
                                artist,
                                title,
                                album,
                                bitrate,
                                art));
                    }

                    if (SlackEnabled)
                    {
                        slackTask = SafeSendAsync(
                            "Slack",
                            () => SlackNotifier.SendAsync(
                                SlackWebhookUrl,
                                artist,
                                title,
                                album,
                                bitrate,
                                art));
                    }

                    await Task.WhenAll(genericTask, discordTask, slackTask);
                    WebhookDeliveryResult discordResult = await discordTask;
                    string id = discordResult == null ? null : discordResult.MessageId;
                    if (id != null)
                    {
                        Logger.Log("Discord Message Id: " + id);

                        if (firstMessageId == null)
                        {
                            firstMessageId = id;
                        }
                    }
                    break;
            }
        }

        private async Task<WebhookDeliveryResult> SafeSendAsync(
            string name,
            Func<Task<WebhookDeliveryResult>> send)
        {
            try
            {
                WebhookDeliveryResult result = await send();
                if (!result.Succeeded)
                {
                    Logger.Log(name + " webhook failed: " + result.Message);
                }

                return result;
            }
            catch (Exception ex)
            {
                Logger.Log(name + " webhook exception: " + ex.GetType().Name);
                return WebhookDeliveryResult.Failure(null, "Unexpected send error.");
            }
        }
    }
}
