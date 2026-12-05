/*
 * Copyright (c) 2026 Aditya Sharma (giingerr01)
 * SPDX-License-Identifier: GPL-3.0-or-later
 */

using System;
using System.Net.Http;
using System.Text;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace MusicBeePlugin
{
    public class WebhookClient
    {
        private readonly HttpClient _httpClient;
        public WebhookClient()
        {
            _httpClient = new HttpClient();
        }

        public async Task SendAsync(string url, string json)
        {
            try
            {
                var content = new StringContent(
                    json,
                    Encoding.UTF8,
                    "application/json"
                );
                await _httpClient.PostAsync(url, content);

            }
            catch (Exception ex)
            {
                Logger.Log("Send FAILED: " + ex.Message);
            }
        }
    }
}