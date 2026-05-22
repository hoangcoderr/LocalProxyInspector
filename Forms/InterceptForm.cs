using System;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using LocalProxyInspector.Models;

namespace LocalProxyInspector.Forms
{
    public partial class InterceptForm : Form
    {
        private RequestInfo _reqInfo;
        private bool _isRequest;
        
        private TextBox txtMethodOrStatus = null!;
        private TextBox txtUrl = null!;
        private TextBox txtHeaders = null!;
        private FastColoredTextBoxNS.FastColoredTextBox txtBody = null!;
        
        private Button btnForward = null!;
        private Button btnDrop = null!;

        public InterceptForm(RequestInfo reqInfo, bool isRequest)
        {
            _reqInfo = reqInfo;
            _isRequest = isRequest;
            
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = _isRequest ? "Intercept Request" : "Intercept Response";
            this.Size = new Size(980, 680);
            this.StartPosition = FormStartPosition.CenterParent;
            this.MinimumSize = new Size(840, 560);
            this.BackColor = Color.FromArgb(245, 249, 253);
            this.Font = new Font("Bahnschrift", 10F, FontStyle.Regular, GraphicsUnit.Point);

            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 6,
                ColumnCount = 2,
                Padding = new Padding(16, 14, 16, 14)
            };
            
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 34));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 66));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
            
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 132));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            Panel banner = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(235, 245, 255),
                Margin = new Padding(0, 0, 0, 10)
            };
            Label lblTitle = new Label
            {
                Dock = DockStyle.Fill,
                Text = _isRequest
                    ? "Inspect and edit request before forwarding"
                    : "Inspect and edit response before forwarding",
                ForeColor = Color.FromArgb(19, 60, 102),
                Font = new Font("Bahnschrift SemiBold", 11F, FontStyle.Regular, GraphicsUnit.Point),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 0, 0)
            };
            banner.Controls.Add(lblTitle);

            txtMethodOrStatus = new TextBox { Dock = DockStyle.Fill };
            txtUrl = new TextBox { Dock = DockStyle.Fill, ReadOnly = !_isRequest };
            
            txtHeaders = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Font = new Font("Consolas", 10F),
                BackColor = Color.White
            };
            txtBody = new FastColoredTextBoxNS.FastColoredTextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 10F),
                BackColor = Color.White
            };
            
            btnForward = new Button
            {
                Text = "Forward (Ctrl+Enter)",
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(0, 122, 204),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnForward.FlatAppearance.BorderSize = 0;
            btnDrop = new Button
            {
                Text = "Drop (Esc)",
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(236, 246, 255),
                ForeColor = Color.FromArgb(27, 83, 131),
                FlatStyle = FlatStyle.Flat
            };
            btnDrop.FlatAppearance.BorderColor = Color.FromArgb(196, 217, 236);
            
            btnForward.Click += BtnForward_Click;
            btnDrop.Click += BtnDrop_Click;

            layout.Controls.Add(banner, 0, 0);
            layout.SetColumnSpan(banner, 2);
            
            layout.Controls.Add(new Label { Text = _isRequest ? "Method" : "Status Code", TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.FromArgb(94, 109, 128), Dock = DockStyle.Fill }, 0, 1);
            layout.Controls.Add(txtMethodOrStatus, 1, 1);
            
            layout.Controls.Add(new Label { Text = "URL", TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.FromArgb(94, 109, 128), Dock = DockStyle.Fill }, 0, 2);
            layout.Controls.Add(txtUrl, 1, 2);
            
            layout.Controls.Add(txtHeaders, 0, 3);
            layout.SetColumnSpan(txtHeaders, 2);
            
            layout.Controls.Add(txtBody, 0, 4);
            layout.SetColumnSpan(txtBody, 2);
            
            layout.Controls.Add(btnDrop, 0, 5);
            layout.Controls.Add(btnForward, 1, 5);

            this.Controls.Add(layout);
            this.AcceptButton = btnForward;
            this.CancelButton = btnDrop;
            this.KeyPreview = true;
            this.KeyDown += InterceptForm_KeyDown;
        }

        private void InterceptForm_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                BtnDrop_Click(sender, EventArgs.Empty);
                e.Handled = true;
                e.SuppressKeyPress = true;
                return;
            }

            if (e.Control && e.KeyCode == Keys.Enter)
            {
                BtnForward_Click(sender, EventArgs.Empty);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void LoadData()
        {
            if (_isRequest)
            {
                var req = _reqInfo.Session.HttpClient.Request;
                txtMethodOrStatus.Text = req.Method;
                txtUrl.Text = req.Url;
                
                StringBuilder sb = new StringBuilder();
                foreach (var h in req.Headers)
                {
                    sb.AppendLine($"{h.Name}: {h.Value}");
                }
                txtHeaders.Text = sb.ToString();

                if (_reqInfo.RequestBody != null)
                {
                    txtBody.Text = Encoding.UTF8.GetString(_reqInfo.RequestBody);
                    SetSyntaxHighlighting(_reqInfo.ContentType);
                }
            }
            else
            {
                var res = _reqInfo.Session.HttpClient.Response;
                txtMethodOrStatus.Text = res.StatusCode.ToString();
                txtUrl.Text = _reqInfo.Url; // URL doesn't usually change, but show it for reference

                StringBuilder sb = new StringBuilder();
                foreach (var h in res.Headers)
                {
                    sb.AppendLine($"{h.Name}: {h.Value}");
                }
                txtHeaders.Text = sb.ToString();

                if (_reqInfo.ResponseBody != null)
                {
                    txtBody.Text = Encoding.UTF8.GetString(_reqInfo.ResponseBody);
                    SetSyntaxHighlighting(_reqInfo.ContentType);
                }
            }
        }

        private void SetSyntaxHighlighting(string? contentType)
        {
            if (contentType != null && contentType.Contains("json"))
                txtBody.Language = FastColoredTextBoxNS.Language.JSON;
            else if (contentType != null && (contentType.Contains("xml") || contentType.Contains("html")))
                txtBody.Language = FastColoredTextBoxNS.Language.HTML;
            else
                txtBody.Language = FastColoredTextBoxNS.Language.Custom;
        }

        private void BtnForward_Click(object? sender, EventArgs e)
        {
            // Apply modifications
            if (_isRequest)
            {
                var req = _reqInfo.Session.HttpClient.Request;
                req.Method = txtMethodOrStatus.Text;
                req.Url = txtUrl.Text;
                
                req.Headers.Clear();
                var lines = txtHeaders.Text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var line in lines)
                {
                    var parts = line.Split(new[] { ':' }, 2);
                    if (parts.Length == 2)
                    {
                        req.Headers.AddHeader(parts[0].Trim(), parts[1].Trim());
                    }
                }
                
                var requestBody = Encoding.UTF8.GetBytes(txtBody.Text ?? string.Empty);
                _reqInfo.Session.SetRequestBody(requestBody);
            }
            else
            {
                var res = _reqInfo.Session.HttpClient.Response;
                if (int.TryParse(txtMethodOrStatus.Text, out int statusCode))
                {
                    res.StatusCode = statusCode;
                }
                
                res.Headers.Clear();
                var lines = txtHeaders.Text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var line in lines)
                {
                    var parts = line.Split(new[] { ':' }, 2);
                    if (parts.Length == 2)
                    {
                        res.Headers.AddHeader(parts[0].Trim(), parts[1].Trim());
                    }
                }

                var responseBody = Encoding.UTF8.GetBytes(txtBody.Text ?? string.Empty);
                _reqInfo.Session.SetResponseBody(responseBody);
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void BtnDrop_Click(object? sender, EventArgs e)
        {
            // Just let Titanium know to terminate the session
            _reqInfo.Session.TerminateSession();
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
