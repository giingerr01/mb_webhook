/*
 * Copyright (c) 2026 Aditya Sharma (giingerr01)
 * SPDX-License-Identifier: GPL-3.0-or-later
 */

using System;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace MusicBeePlugin
{
    public static class GenericWebhook
    {
        public static async Task<WebhookDeliveryResult> SendAsync(
            string localWebhookUrl,
            long positionMs,
            long durationMs,
            string artist,
            string title,
            string albumArtist,
            int year,
            string genre,
            string bitrate,
            string format,
            string sampleRateHz,
            int bitDepth,
            string channels,
            string album,
            string art,
            bool isTest = false)
        {
            var payload = new GenericPayload
            {
                SchemaVersion = 1,
                Event = isTest ? "webhook_test" : "track_changed",
                TimeStamp = DateTimeOffset.UtcNow.ToString("o"),
                Player = new PlayerPayload
                {
                    Name = "MusicBee"
                },
                Track = new TrackPayload
                {
                    Title = title,
                    Artist = artist,
                    Album = album,
                    AlbumArtist = albumArtist,
                    Genre = genre,
                    Year = year,
                    DurationMs = durationMs
                },
                Audio = new AudioPayload
                {
                    BitrateKbps = bitrate,
                    SampleRateHz = sampleRateHz,
                    BitDepth = bitDepth,
                    Channels = channels,
                    Codec = format
                },
                Artwork = string.IsNullOrWhiteSpace(art)
                    ? null
                    : new ArtworkPayload { Url = art }
            };

            string json = JsonConvert.SerializeObject(
                payload,
                Formatting.None,
                new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });
            return await WebhookClient.Shared
                .SendJsonAsync(localWebhookUrl, json)
                .ConfigureAwait(false);
        }
    }
}
