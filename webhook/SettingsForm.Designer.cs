/*
 * Copyright (c) 2026 Aditya Sharma (giingerr01)
 * SPDX-License-Identifier: GPL-3.0-or-later
 */

using System;
using System.Windows.Forms;

namespace MusicBeePlugin
{
    partial class SettingsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox discordUrlTextBox;
        private System.Windows.Forms.TextBox slackUrlTextBox;
        private System.Windows.Forms.TextBox genericUrlTextBox;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SettingsForm));
            this.discordUrlTextBox = new System.Windows.Forms.TextBox();
            this.slackUrlTextBox = new System.Windows.Forms.TextBox();
            this.genericUrlTextBox = new System.Windows.Forms.TextBox();
            this.Save = new System.Windows.Forms.Button();
            this.discordUrlLabel = new System.Windows.Forms.Label();
            this.slackUrlLabel = new System.Windows.Forms.Label();
            this.genericUrlLabel = new System.Windows.Forms.Label();
            this.versionLabel = new System.Windows.Forms.Label();
            this.forumLinkLabel = new System.Windows.Forms.LinkLabel();
            this.discordEnabledCheckBox = new System.Windows.Forms.CheckBox();
            this.slackEnabledCheckBox = new System.Windows.Forms.CheckBox();
            this.genericEnabledCheckBox = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // discordUrlTextBox
            // 
            this.discordUrlTextBox.BackColor = System.Drawing.SystemColors.Info;
            this.discordUrlTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.discordUrlTextBox.ForeColor = System.Drawing.Color.Black;
            this.discordUrlTextBox.Location = new System.Drawing.Point(99, 38);
            this.discordUrlTextBox.Name = "discordUrlTextBox";
            this.discordUrlTextBox.Size = new System.Drawing.Size(307, 20);
            this.discordUrlTextBox.TabIndex = 0;
            this.discordUrlTextBox.TextChanged += new System.EventHandler(this.discordUrlTextBox_TextChanged);
            // 
            // slackUrlTextBox
            // 
            this.slackUrlTextBox.BackColor = System.Drawing.SystemColors.Info;
            this.slackUrlTextBox.Location = new System.Drawing.Point(100, 80);
            this.slackUrlTextBox.Name = "slackUrlTextBox";
            this.slackUrlTextBox.Size = new System.Drawing.Size(307, 20);
            this.slackUrlTextBox.TabIndex = 2;
            // 
            // genericUrlTextBox
            // 
            this.genericUrlTextBox.BackColor = System.Drawing.SystemColors.Info;
            this.genericUrlTextBox.Location = new System.Drawing.Point(99, 122);
            this.genericUrlTextBox.Name = "genericUrlTextBox";
            this.genericUrlTextBox.Size = new System.Drawing.Size(307, 20);
            this.genericUrlTextBox.TabIndex = 3;
            // 
            // Save
            // 
            this.Save.BackColor = System.Drawing.SystemColors.Info;
            this.Save.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Save.Location = new System.Drawing.Point(335, 152);
            this.Save.Name = "Save";
            this.Save.Size = new System.Drawing.Size(71, 23);
            this.Save.TabIndex = 5;
            this.Save.Text = "Save";
            this.Save.UseVisualStyleBackColor = false;
            this.Save.Click += new System.EventHandler(this.Save_Click);
            // 
            // discordUrlLabel
            // 
            this.discordUrlLabel.AutoSize = true;
            this.discordUrlLabel.Location = new System.Drawing.Point(13, 38);
            this.discordUrlLabel.Name = "discordUrlLabel";
            this.discordUrlLabel.Size = new System.Drawing.Size(68, 13);
            this.discordUrlLabel.TabIndex = 7;
            this.discordUrlLabel.Text = "Discord URL";
            // 
            // slackUrlLabel
            // 
            this.slackUrlLabel.AutoSize = true;
            this.slackUrlLabel.Location = new System.Drawing.Point(14, 83);
            this.slackUrlLabel.Name = "slackUrlLabel";
            this.slackUrlLabel.Size = new System.Drawing.Size(59, 13);
            this.slackUrlLabel.TabIndex = 8;
            this.slackUrlLabel.Text = "Slack URL";
            // 
            // genericUrlLabel
            // 
            this.genericUrlLabel.AutoSize = true;
            this.genericUrlLabel.Location = new System.Drawing.Point(14, 125);
            this.genericUrlLabel.Name = "genericUrlLabel";
            this.genericUrlLabel.Size = new System.Drawing.Size(67, 13);
            this.genericUrlLabel.TabIndex = 11;
            this.genericUrlLabel.Text = "Custom URL";
            this.genericUrlLabel.Click += new System.EventHandler(this.genericUrlLabel_Click);
            // 
            // versionLabel
            // 
            this.versionLabel.AutoSize = true;
            this.versionLabel.ForeColor = System.Drawing.SystemColors.ButtonShadow;
            this.versionLabel.Location = new System.Drawing.Point(372, 9);
            this.versionLabel.Name = "versionLabel";
            this.versionLabel.Size = new System.Drawing.Size(40, 13);
            this.versionLabel.TabIndex = 12;
            this.versionLabel.Text = "v.2.1.0";
            // 
            // forumLinkLabel
            // 
            this.forumLinkLabel.AutoSize = true;
            this.forumLinkLabel.Location = new System.Drawing.Point(12, 162);
            this.forumLinkLabel.Name = "forumLinkLabel";
            this.forumLinkLabel.Size = new System.Drawing.Size(42, 13);
            this.forumLinkLabel.TabIndex = 13;
            this.forumLinkLabel.TabStop = true;
            this.forumLinkLabel.Text = "Forum?";
            this.forumLinkLabel.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.forumLinkLabel_LinkClicked);
            // 
            // discordEnabledCheckBox
            // 
            this.discordEnabledCheckBox.AutoSize = true;
            this.discordEnabledCheckBox.Location = new System.Drawing.Point(17, 12);
            this.discordEnabledCheckBox.Name = "discordEnabledCheckBox";
            this.discordEnabledCheckBox.Size = new System.Drawing.Size(65, 17);
            this.discordEnabledCheckBox.TabIndex = 14;
            this.discordEnabledCheckBox.Text = "Enabled";
            this.discordEnabledCheckBox.UseVisualStyleBackColor = true;
            // 
            // slackEnabledCheckBox
            // 
            this.slackEnabledCheckBox.AutoSize = true;
            this.slackEnabledCheckBox.Location = new System.Drawing.Point(16, 63);
            this.slackEnabledCheckBox.Name = "slackEnabledCheckBox";
            this.slackEnabledCheckBox.Size = new System.Drawing.Size(65, 17);
            this.slackEnabledCheckBox.TabIndex = 15;
            this.slackEnabledCheckBox.Text = "Enabled";
            this.slackEnabledCheckBox.UseVisualStyleBackColor = true;
            // 
            // genericEnabledCheckBox
            // 
            this.genericEnabledCheckBox.AutoSize = true;
            this.genericEnabledCheckBox.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.genericEnabledCheckBox.Location = new System.Drawing.Point(16, 105);
            this.genericEnabledCheckBox.Name = "genericEnabledCheckBox";
            this.genericEnabledCheckBox.Size = new System.Drawing.Size(65, 17);
            this.genericEnabledCheckBox.TabIndex = 16;
            this.genericEnabledCheckBox.Text = "Enabled";
            this.genericEnabledCheckBox.UseVisualStyleBackColor = false;
            // 
            // SettingsForm
            // 
            this.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.ClientSize = new System.Drawing.Size(418, 187);
            this.Controls.Add(this.genericEnabledCheckBox);
            this.Controls.Add(this.slackEnabledCheckBox);
            this.Controls.Add(this.discordEnabledCheckBox);
            this.Controls.Add(this.forumLinkLabel);
            this.Controls.Add(this.versionLabel);
            this.Controls.Add(this.genericUrlLabel);
            this.Controls.Add(this.slackUrlLabel);
            this.Controls.Add(this.discordUrlLabel);
            this.Controls.Add(this.Save);
            this.Controls.Add(this.genericUrlTextBox);
            this.Controls.Add(this.slackUrlTextBox);
            this.Controls.Add(this.discordUrlTextBox);
            this.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SettingsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Settings";
            this.Load += new System.EventHandler(this.SettingsForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Button Save;
        private Label discordUrlLabel;
        private Label slackUrlLabel;
        private Label genericUrlLabel;
        private Label versionLabel;
        private LinkLabel forumLinkLabel;
        private CheckBox discordEnabledCheckBox;
        private CheckBox slackEnabledCheckBox;
        private CheckBox genericEnabledCheckBox;
    }
}
