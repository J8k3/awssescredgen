using System;
using System.Windows.Forms;

namespace AWS.SMTP.CredentialGenerator
{
    public partial class KeyGenForm : Form
    {
        private const string DocumentationUrl = "https://docs.aws.amazon.com/ses/latest/dg/smtp-credentials.html";

        // Regions with an SES SMTP endpoint, as listed in the SES Developer Guide. The box
        // is editable, so a Region missing from this list can still be typed in.
        private static readonly string[] SmtpRegions =
        {
            "us-east-1", "us-east-2", "us-west-1", "us-west-2",
            "ap-south-1", "ap-northeast-1", "ap-northeast-2", "ap-northeast-3",
            "ap-southeast-1", "ap-southeast-2", "ca-central-1",
            "eu-central-1", "eu-west-1", "eu-west-2", "eu-west-3", "eu-north-1",
            "sa-east-1", "us-gov-west-1", "us-gov-east-1",
        };

        private readonly Timer m_ClipboardTimer;

        public KeyGenForm()
        {
            InitializeComponent();
            this.m_ClipboardTimer = new Timer()
            {
                Interval = 1000
            };
            this.m_ClipboardTimer.Tick += ClipboardTimer_Tick;
            this.linkLabel1.Links.Add(0, this.linkLabel1.Text.Length, DocumentationUrl);
            this.cboRegion.Items.AddRange(SmtpRegions);
            this.cboRegion.Text = "us-east-1";
        }

        void ClipboardTimer_Tick(object? sender, EventArgs e)
        {
            int count = Convert.ToInt32(this.lblClipboardCountdown.Text);

            if (count == 1)
            {
                this.lblClipboardCountdown.Text = string.Empty;
                this.m_ClipboardTimer.Stop();
                Clipboard.Clear();
            }
            else
            {
                this.lblClipboardCountdown.Text = (count - 1).ToString();
            }
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(this.txtSecretKey.Text))
            {
                MessageBox.Show("Please enter a valid AWS Secret Key.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(this.cboRegion.Text))
            {
                MessageBox.Show("Please enter the AWS Region you will send email from.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            this.txtPassword.Text = SmtpPassword.Derive(this.txtSecretKey.Text, this.cboRegion.Text);
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(this.txtPassword.Text))
            {
                MessageBox.Show("Please generate a password first.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Clipboard.SetText(this.txtPassword.Text);
            this.m_ClipboardTimer.Start();
            this.lblClipboardCountdown.Text = "30";
        }

        private void KeyGenForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.m_ClipboardTimer?.Dispose();
            Clipboard.Clear();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // On .NET Core and later, opening a URL needs the shell; Process.Start(url) alone throws.
            string url = e.Link?.LinkData?.ToString() ?? DocumentationUrl;
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(url) { UseShellExecute = true });
        }
    }
}
