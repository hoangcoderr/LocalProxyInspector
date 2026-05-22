using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using LocalProxyInspector.Models;
using Newtonsoft.Json;

namespace LocalProxyInspector.Forms
{
    public class AutoResponseRuleForm : Form
    {
        private RequestInfo _reqInfo;
        private MapLocalRule? _existingRule;
        public MapLocalRule CreatedRule { get; private set; } = null!;
        
        private TextBox txtMethodAndUrl = null!;
        private TextBox txtStatusCode = null!;
        private TextBox txtHeaders = null!;
        private FastColoredTextBoxNS.FastColoredTextBox txtBody = null!;
        
        private Button btnSave = null!;
        private Button btnCancel = null!;

        public AutoResponseRuleForm(RequestInfo reqInfo, MapLocalRule? existingRule = null)
        {
            _reqInfo = reqInfo;
            _existingRule = existingRule;
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = "Configure Auto-Response (Map Local)";
            this.Size = new Size(980, 690);
            this.StartPosition = FormStartPosition.CenterParent;
            this.MinimumSize = new Size(860, 580);
            this.BackColor = Color.FromArgb(245, 249, 253);
            this.Font = new Font("Bahnschrift", 10F, FontStyle.Regular, GraphicsUnit.Point);

            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 7,
                ColumnCount = 2,
                Padding = new Padding(16, 14, 16, 14)
            };
            
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34)); // Match Method + URL
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34)); // Response Status Code
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30)); // Hint
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 34));  // Response Headers
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 66));  // Response Body
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46)); // Buttons
            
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
                Text = "Build mock response for matched request",
                ForeColor = Color.FromArgb(19, 60, 102),
                Font = new Font("Bahnschrift SemiBold", 11F, FontStyle.Regular, GraphicsUnit.Point),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 0, 0)
            };
            banner.Controls.Add(lblTitle);

            txtMethodAndUrl = new TextBox { Dock = DockStyle.Fill, ReadOnly = true };
            txtStatusCode = new TextBox { Dock = DockStyle.Fill };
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
            
            btnSave = new Button
            {
                Text = "Save Rule (Ctrl+S)",
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(0, 122, 204),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSave.FlatAppearance.BorderSize = 0;

            btnCancel = new Button
            {
                Text = "Cancel (Esc)",
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(236, 246, 255),
                ForeColor = Color.FromArgb(27, 83, 131),
                FlatStyle = FlatStyle.Flat
            };
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(196, 217, 236);
            
            btnSave.Click += BtnSave_Click;
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };

            layout.Controls.Add(banner, 0, 0);
            layout.SetColumnSpan(banner, 2);

            layout.Controls.Add(new Label { Text = "Target Request", TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.FromArgb(94, 109, 128), Dock = DockStyle.Fill }, 0, 1);
            layout.Controls.Add(txtMethodAndUrl, 1, 1);

            layout.Controls.Add(new Label { Text = "Status Code", TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.FromArgb(94, 109, 128), Dock = DockStyle.Fill }, 0, 2);
            layout.Controls.Add(txtStatusCode, 1, 2);

            Label lblHint = new Label
            {
                Text = "TIP: Use {{request.headers.Name}} or {{request.url}} as placeholders in headers/body.",
                Dock = DockStyle.Fill,
                ForeColor = Color.FromArgb(27, 83, 131),
                Font = new Font("Bahnschrift", 9.5F, FontStyle.Italic, GraphicsUnit.Point)
            };
            layout.Controls.Add(lblHint, 0, 3);
            layout.SetColumnSpan(lblHint, 2);
            
            layout.Controls.Add(txtHeaders, 0, 4);
            layout.SetColumnSpan(txtHeaders, 2);
            
            layout.Controls.Add(txtBody, 0, 5);
            layout.SetColumnSpan(txtBody, 2);
            
            layout.Controls.Add(btnCancel, 0, 6);
            layout.Controls.Add(btnSave, 1, 6);

            this.Controls.Add(layout);
            this.AcceptButton = btnSave;
            this.CancelButton = btnCancel;
            this.KeyPreview = true;
            this.KeyDown += AutoResponseRuleForm_KeyDown;
        }

        private void AutoResponseRuleForm_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
                e.Handled = true;
                e.SuppressKeyPress = true;
                return;
            }

            if (e.Control && e.KeyCode == Keys.S)
            {
                BtnSave_Click(sender, EventArgs.Empty);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void LoadData()
        {
            txtMethodAndUrl.Text = $"{_reqInfo.Method} {_reqInfo.Url}";

            // If an existing rule was passed in, load from it (user already customized it before)
            if (_existingRule != null)
            {
                txtStatusCode.Text = _existingRule.ResponseStatusCode.ToString();

                StringBuilder sbRule = new StringBuilder();
                foreach (var kv in _existingRule.ResponseHeaders)
                    sbRule.AppendLine($"{kv.Key}: {kv.Value}");
                txtHeaders.Text = sbRule.ToString();

                if (_existingRule.ResponseBody != null && _existingRule.ResponseBody.Length > 0)
                {
                    string bodyText = Encoding.UTF8.GetString(_existingRule.ResponseBody);
                    txtBody.Text = TryPrettyJson(bodyText);
                    SetSyntaxHighlighting(_existingRule.ResponseContentType);
                }
                else
                {
                    txtBody.Text = "";
                }
                return;
            }

            // Load from original captured response
            txtStatusCode.Text = _reqInfo.StatusCode > 0 ? _reqInfo.StatusCode.ToString() : "200";

            StringBuilder sb = new StringBuilder();
            if (_reqInfo.ResponseHeaders != null)
            {
                foreach (var h in _reqInfo.ResponseHeaders)
                    sb.AppendLine($"{h.Name}: {h.Value}");
            }
            else
            {
                sb.AppendLine("Content-Type: application/json");
            }
            txtHeaders.Text = sb.ToString();

            if (_reqInfo.ResponseBody != null && _reqInfo.ResponseBody.Length > 0)
            {
                string bodyText = Encoding.UTF8.GetString(_reqInfo.ResponseBody);
                txtBody.Text = TryPrettyJson(bodyText);
                SetSyntaxHighlighting(_reqInfo.ContentType);
            }
            else
            {
                txtBody.Text = "{\n  \"status\": \"success\"\n}";
                txtBody.Language = FastColoredTextBoxNS.Language.JSON;
            }
        }

        private string TryPrettyJson(string text)
        {
            try
            {
                var obj = JsonConvert.DeserializeObject(text);
                return JsonConvert.SerializeObject(obj, Formatting.Indented);
            }
            catch
            {
                return text; // not JSON, return as-is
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

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            int statusCode = 200;
            int.TryParse(txtStatusCode.Text, out statusCode);

            CreatedRule = new MapLocalRule
            {
                Method = _reqInfo.Method,
                Url = _reqInfo.Url,
                IsActive = true,
                ResponseStatusCode = statusCode,
                ResponseBody = string.IsNullOrEmpty(txtBody.Text) ? null : Encoding.UTF8.GetBytes(txtBody.Text)
            };

            var lines = txtHeaders.Text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var line in lines)
            {
                var parts = line.Split(new[] { ':' }, 2);
                if (parts.Length == 2)
                {
                    string key = parts[0].Trim();
                    string value = parts[1].Trim();
                    CreatedRule.ResponseHeaders.Add(new KeyValuePair<string, string>(key, value));
                    if (key.Equals("Content-Type", StringComparison.OrdinalIgnoreCase))
                    {
                        CreatedRule.ResponseContentType = value;
                    }
                }
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
