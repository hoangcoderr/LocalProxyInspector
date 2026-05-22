using System;
using System.Drawing;
using System.Windows.Forms;
using LocalProxyInspector.Application.Contracts;

namespace LocalProxyInspector.Forms
{
    public partial class CertGuideForm : Form
    {
        private IProxyRuntime _proxy;

        public CertGuideForm(IProxyRuntime proxy)
        {
            _proxy = proxy;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Certificate Trust Guide";
            this.Size = new Size(620, 360);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(245, 249, 253);
            this.Font = new Font("Bahnschrift", 10F, FontStyle.Regular, GraphicsUnit.Point);

            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 4,
                ColumnCount = 1,
                Padding = new Padding(18)
            };

            Panel banner = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(235, 245, 255),
                Margin = new Padding(0, 0, 0, 10)
            };
            Label lblTitle = new Label
            {
                Dock = DockStyle.Fill,
                Text = "Enable HTTPS inspection",
                ForeColor = Color.FromArgb(19, 60, 102),
                Font = new Font("Bahnschrift SemiBold", 12F, FontStyle.Regular, GraphicsUnit.Point),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 0, 0)
            };
            banner.Controls.Add(lblTitle);

            Label lblInfo = new Label
            {
                Text = "To inspect HTTPS traffic, LocalProxyInspector acts as a Man-In-The-Middle. " +
                       "You must trust its generated Root Certificate.\n\n" +
                       "Click the button below to attempt automatic installation (requires Admin/UAC prompt).",
                Dock = DockStyle.Fill,
                AutoSize = false,
                Font = new Font("Bahnschrift", 10F, FontStyle.Regular, GraphicsUnit.Point),
                ForeColor = Color.FromArgb(34, 43, 56)
            };

            Button btnInstall = new Button
            {
                Text = "Install/Trust Root Certificate",
                Dock = DockStyle.Fill,
                Font = new Font("Bahnschrift SemiBold", 11F, FontStyle.Regular, GraphicsUnit.Point),
                BackColor = Color.FromArgb(0, 122, 204),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnInstall.FlatAppearance.BorderSize = 0;

            Label lblStatus = new Label
            {
                Text = $"Current Cert Thumbprint: {_proxy.GetRootCertificatePath()}",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.FromArgb(94, 109, 128)
            };

            btnInstall.Click += (s, e) =>
            {
                try
                {
                    if (_proxy.InstallRootCertificate())
                    {
                        MessageBox.Show("Certificate Trusted Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Failed or cancelled.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 60));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 40));

            layout.Controls.Add(banner, 0, 0);
            layout.Controls.Add(lblInfo, 0, 0);
            layout.Controls.Add(btnInstall, 0, 2);
            layout.Controls.Add(lblStatus, 0, 3);
            layout.SetRow(lblInfo, 1);

            this.Controls.Add(layout);
        }
    }
}
