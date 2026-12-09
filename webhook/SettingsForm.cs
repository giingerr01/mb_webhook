/*
 * Copyright (c) 2026 Aditya Sharma (giingerr01)
 * SPDX-License-Identifier: GPL-3.0-or-later
 */

using System;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MusicBeePlugin
{
    public partial class SettingsForm : Form
    {
        private static readonly ComponentResourceManager Resources =
            new ComponentResourceManager(typeof(SettingsForm));

        public SettingsForm(
            string discordWebhookUrl,
            string slackWebhookUrl,
            string genericWebhookUrl,
            bool discordEnabled,
            bool slackEnabled,
            bool genericEnabled,
            bool artworkLookupEnabled)
        {
            InitializeComponent();
            discordUrlTextBox.Text = discordWebhookUrl;
            slackUrlTextBox.Text = slackWebhookUrl;
            genericUrlTextBox.Text = genericWebhookUrl;
            discordEnabledCheckBox.Checked = discordEnabled;
            slackEnabledCheckBox.Checked = slackEnabled;
            genericEnabledCheckBox.Checked = genericEnabled;
            includeArtworkCheckBox.Checked = artworkLookupEnabled;
            SetUrlVisibility(showUrlsCheckBox.Checked);

            Version version = GetType().Assembly.GetName().Version;
            versionLabel.Text = "v" + version.Major + "." + version.Minor + "." + version.Build;
        }

        public string DiscordWebhookUrl => discordUrlTextBox.Text;
        public string SlackWebhookUrl => slackUrlTextBox.Text;
        public string GenericWebhookUrl => genericUrlTextBox.Text;
        public bool DiscordEnabled => discordEnabledCheckBox.Checked;
        public bool SlackEnabled => slackEnabledCheckBox.Checked;
        public bool GenericEnabled => genericEnabledCheckBox.Checked;
        public bool ArtworkLookupEnabled => includeArtworkCheckBox.Checked;

        private bool IsValidUrl(string url)
        {
            return Uri.TryCreate(url, UriKind.Absolute, out Uri uri)
                && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
        }

        private void showUrlsCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            SetUrlVisibility(showUrlsCheckBox.Checked);
        }

        private void SetUrlVisibility(bool visible)
        {
            discordUrlTextBox.UseSystemPasswordChar = !visible;
            slackUrlTextBox.UseSystemPasswordChar = !visible;
            genericUrlTextBox.UseSystemPasswordChar = !visible;
        }

        private async void discordTestButton_Click(object sender, EventArgs e)
        {
            string url = discordUrlTextBox.Text.Trim();
            await RunTestAsync(
                discordTestButton,
                "Discord",
                url,
                () => DiscordNotifier.SendMessageAsync(
                    url,
                    "Webhook Test Artist",
                    "Webhook Test Track",
                    "Webhook Test Album",
                    "320 kbps",
                    null,
                    null,
                    true));
        }

        private async void slackTestButton_Click(object sender, EventArgs e)
        {
            string url = slackUrlTextBox.Text.Trim();
            await RunTestAsync(
                slackTestButton,
                "Slack",
                url,
                () => SlackNotifier.SendAsync(
                    url,
                    "Webhook Test Artist",
                    "Webhook Test Track",
                    "Webhook Test Album",
                    "320 kbps",
                    null,
                    true));
        }

        private async void genericTestButton_Click(object sender, EventArgs e)
        {
            string url = genericUrlTextBox.Text.Trim();
            await RunTestAsync(
                genericTestButton,
                "Custom",
                url,
                () => GenericWebhook.SendAsync(
                    url,
                    0,
                    180000,
                    "Webhook Test Artist",
                    "Webhook Test Track",
                    "Webhook Test Artist",
                    2026,
                    "Test",
                    "320",
                    "MP3",
                    "44100",
                    16,
                    "2",
                    "Webhook Test Album",
                    null,
                    true));
        }

        private async Task RunTestAsync(
            Button button,
            string destination,
            string url,
            Func<Task<WebhookDeliveryResult>> send)
        {
            if (!IsValidUrl(url))
            {
                string invalidUrlMessage = string.Format(
                    GetResource("InvalidTestUrlMessage"),
                    destination);
                MessageBox.Show(
                    this,
                    invalidUrlMessage,
                    GetResource("TestDialogTitle"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string originalText = button.Text;
            button.Enabled = false;
            button.Text = GetResource("TestButtonSendingText");

            try
            {
                WebhookDeliveryResult result = await send();
                string message = string.Format(
                    GetResource(result.Succeeded ? "TestSuccessMessage" : "TestFailureMessage"),
                    destination,
                    result.Message);
                MessageBox.Show(
                    this,
                    message,
                    GetResource("TestDialogTitle"),
                    MessageBoxButtons.OK,
                    result.Succeeded ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                Logger.Log("Test send failed for " + destination + ": " + ex.GetType().Name);
                MessageBox.Show(
                    this,
                    string.Format(GetResource("TestUnexpectedErrorMessage"), destination),
                    GetResource("TestDialogTitle"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                button.Enabled = true;
                button.Text = originalText;
            }
        }

        private static string GetResource(string name)
        {
            return Resources.GetString(name) ?? name;
        }

        private void forumLinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start("https://getmusicbee.com/forum/index.php?topic=44914.0");
        }

        private void Save_Click(object sender, EventArgs e)
        {
            if (discordEnabledCheckBox.Checked && !IsValidUrl(discordUrlTextBox.Text.Trim()))
            {
                ShowInvalidUrl("Enter a valid Discord webhook URL.", discordUrlTextBox);
                return;
            }

            if (slackEnabledCheckBox.Checked && !IsValidUrl(slackUrlTextBox.Text.Trim()))
            {
                ShowInvalidUrl("Enter a valid Slack webhook URL.", slackUrlTextBox);
                return;
            }

            if (genericEnabledCheckBox.Checked && !IsValidUrl(genericUrlTextBox.Text.Trim()))
            {
                ShowInvalidUrl("Enter a valid URL.", genericUrlTextBox);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void ShowInvalidUrl(string message, TextBox textBox)
        {
            MessageBox.Show(
                message,
                "Invalid URL",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            textBox.Focus();
        }
    }
}
