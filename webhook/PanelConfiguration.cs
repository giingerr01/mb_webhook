/*
 * Copyright (c) 2026 Aditya Sharma (giingerr01)
 * SPDX-License-Identifier: GPL-3.0-or-later
 */

using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Diagnostics;

namespace MusicBeePlugin
{
    public partial class Plugin
    {
        public bool Configure(IntPtr panleHandle)
        {
            using (SettingsForm configForm = new SettingsForm(
                DiscordWebhookUrl,
                SlackWebhookUrl,
                GenericWebhookUrl,
                DiscordEnabled,
                SlackEnabled,
                GenericEnabled,
                ArtworkLookupEnabled
                ))
            {
                if (configForm.ShowDialog() == DialogResult.OK)
                {
                    string updatedDiscordWebhookUrl = configForm.DiscordWebhookUrl.Trim();
                    if (!string.Equals(
                        DiscordWebhookUrl,
                        updatedDiscordWebhookUrl,
                        StringComparison.Ordinal))
                    {
                        firstMessageId = null;
                        Settings.DiscordMessageId = null;
                    }

                    DiscordWebhookUrl = updatedDiscordWebhookUrl;
                    SlackWebhookUrl = configForm.SlackWebhookUrl.Trim();
                    GenericWebhookUrl = configForm.GenericWebhookUrl.Trim();

                    DiscordEnabled = configForm.DiscordEnabled;
                    SlackEnabled = configForm.SlackEnabled;
                    GenericEnabled = configForm.GenericEnabled;
                    ArtworkLookupEnabled = configForm.ArtworkLookupEnabled;

                    SaveSettings();
                }
            }
            return true;
        }
    }
}
