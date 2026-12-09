/*
 * Copyright (c) 2026 Aditya Sharma (giingerr01)
 * SPDX-License-Identifier: GPL-3.0-or-later
 */

using System;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace MusicBeePlugin
{
    public static class ArtworkFetcher
    {
        private static readonly HttpClient HttpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(5)
        };

        public static async Task<string> GetArtworkUrlAsync(string artist, string title, string album)
        {
            string query = Uri.EscapeDataString(artist + " " + title + " " + album);
            string url = "https://itunes.apple.com/search"
                + "?term=" + query
                + "&entity=song&limit=1";

            using (HttpResponseMessage response = await HttpClient.GetAsync(url).ConfigureAwait(false))
            {
                response.EnsureSuccessStatusCode();
                string json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                return (string)JObject.Parse(json).SelectToken("results[0].artworkUrl100");
            }
        }
    }
}
