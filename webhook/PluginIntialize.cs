/*
 * Copyright (c) 2026 Aditya Sharma (giingerr01)
 * SPDX-License-Identifier: GPL-3.0-or-later
 */

using System;
using System.IO;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace MusicBeePlugin
{
    public partial class Plugin
    {
        private const int SettingsStorageVersion = 2;
        private static readonly byte[] SettingsEntropy =
            Encoding.UTF8.GetBytes("MusicBeeWebhookSettingsV2");
        private static readonly object SettingsFileLock = new object();

        // Dictionary to store service names and their given  Urls

        public WebhookSettings Settings { get; set; }
        = new WebhookSettings();

        public PluginInfo Initialise(IntPtr apiInterfacePtr)
        {
            mbApiInterface = new MusicBeeApiInterface();
            mbApiInterface.Initialise(apiInterfacePtr);

            string dataPath = mbApiInterface.Setting_GetPersistentStoragePath();
            string webhookFolder = Path.Combine(dataPath, "webhook");
            Directory.CreateDirectory(webhookFolder);
            Logger.FilePath = Path.Combine(webhookFolder, "webhook_plugin_log.log");

            // Path for the single JSON configuration file
            SettingsFilePath = Path.Combine(webhookFolder, "webhooks.json");

            if (File.Exists(SettingsFilePath))
            {
                try
                {
                    string jsonContent = File.ReadAllText(SettingsFilePath);
                    JObject settingsJson = JObject.Parse(jsonContent);
                    int? storageVersion = settingsJson.Value<int?>("StorageVersion");
                    if (storageVersion.HasValue)
                    {
                        if (storageVersion.Value != SettingsStorageVersion)
                        {
                            throw new InvalidDataException(
                                "Unsupported webhook settings storage version: " + storageVersion.Value);
                        }

                        Settings = settingsJson.ToObject<WebhookSettings>();
                        if (Settings == null)
                        {
                            throw new InvalidDataException("Webhook settings were empty.");
                        }

                        Settings.DiscordUrl = UnprotectUrl(Settings.DiscordUrl);
                        Settings.SlackUrl = UnprotectUrl(Settings.SlackUrl);
                        Settings.GenericUrl = UnprotectUrl(Settings.GenericUrl);
                    }
                    else if (settingsJson.Property("DiscordUrl") != null
                        || settingsJson.Property("SlackUrl") != null
                        || settingsJson.Property("GenericUrl") != null)
                    {
                        Settings = settingsJson.ToObject<WebhookSettings>()
                            ?? new WebhookSettings();
                    }
                    else
                    {
                        Dictionary<string, string> legacyUrls =
                            settingsJson.ToObject<Dictionary<string, string>>();
                        Settings = new WebhookSettings
                        {
                            DiscordUrl = GetLegacyUrl(legacyUrls, "discord"),
                            SlackUrl = GetLegacyUrl(legacyUrls, "slack"),
                            GenericUrl = GetLegacyUrl(legacyUrls, "Generic")
                        };
                    }
                    Logger.Log("Webhook settings loaded successfully from JSON.");
                }
                catch (Exception ex)
                {
                    Logger.Log("Failed to parse webhooks.json: " + ex.Message);
                    Settings = new WebhookSettings();
                }
            }
            else
            {
                Logger.Log("webhooks.json not found; initializing with empty settings.");
                // Fallback: migrate old text files if they exist
            }

            // Assign individual variables or access directly from the dictionary as needed
            DiscordWebhookUrl = Settings.DiscordUrl;
            SlackWebhookUrl = Settings.SlackUrl;
            GenericWebhookUrl = Settings.GenericUrl;

            DiscordEnabled = Settings.DiscordEnabled;
            SlackEnabled = Settings.SlackEnabled;
            GenericEnabled = Settings.GenericEnabled;
            ArtworkLookupEnabled = Settings.ArtworkLookupEnabled;
            firstMessageId = Settings.DiscordMessageId;

            Logger.Log("Plugin initialised");

            // Webhook plugin metadata
            about.PluginInfoVersion = PluginInfoVersion;
            about.Name = "Webhook Plugin";
            about.Description = "A Plugin for MusicBee, Sends now playing status in as json Payload";
            about.Author = "Aditya Sharma (giingerr01)";
            about.TargetApplication = "MusicBee";
            about.Type = PluginType.General;
            about.VersionMajor = 3;
            about.VersionMinor = 5;
            about.Revision = 1;
            about.MinInterfaceVersion = MinInterfaceVersion;
            about.MinApiRevision = MinApiRevision;
            about.ReceiveNotifications = (ReceiveNotificationFlags.PlayerEvents | ReceiveNotificationFlags.TagEvents);
            about.ConfigurationPanelHeight = 0;
            return about;
        }

        // Called by MusicBee when the user clicks Apply or Save.
        public void SaveSettings()
        {
            lock (SettingsFileLock)
            {
                Settings.DiscordUrl = DiscordWebhookUrl;
                Settings.SlackUrl = SlackWebhookUrl;
                Settings.GenericUrl = GenericWebhookUrl;
                Settings.DiscordEnabled = DiscordEnabled;
                Settings.SlackEnabled = SlackEnabled;
                Settings.GenericEnabled = GenericEnabled;
                Settings.ArtworkLookupEnabled = ArtworkLookupEnabled;

                JObject settingsJson = JObject.FromObject(Settings);
                settingsJson["StorageVersion"] = SettingsStorageVersion;
                settingsJson["DiscordUrl"] = ProtectUrl(Settings.DiscordUrl);
                settingsJson["SlackUrl"] = ProtectUrl(Settings.SlackUrl);
                settingsJson["GenericUrl"] = ProtectUrl(Settings.GenericUrl);

                File.WriteAllText(SettingsFilePath, settingsJson.ToString(Formatting.Indented));
                Logger.Log("Webhook settings saved to webhooks.json.");
            }
        }

        private void PersistDiscordMessageId(string messageId)
        {
            lock (SettingsFileLock)
            {
                Settings.DiscordMessageId = messageId;
                SaveSettings();
            }
        }

        private static string ProtectUrl(string url)
        {
            byte[] protectedBytes = ProtectedData.Protect(
                Encoding.UTF8.GetBytes(url ?? string.Empty),
                SettingsEntropy,
                DataProtectionScope.CurrentUser);
            return Convert.ToBase64String(protectedBytes);
        }

        private static string UnprotectUrl(string protectedUrl)
        {
            byte[] protectedBytes = Convert.FromBase64String(protectedUrl ?? string.Empty);
            byte[] plainBytes = ProtectedData.Unprotect(
                protectedBytes,
                SettingsEntropy,
                DataProtectionScope.CurrentUser);
            return Encoding.UTF8.GetString(plainBytes);
        }

        private static string GetLegacyUrl(
            Dictionary<string, string> legacyUrls,
            string key)
        {
            return legacyUrls != null
                && legacyUrls.TryGetValue(key, out string url)
                ? url
                : string.Empty;
        }
    }
}
