using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using LocalProxyInspector.Application.Contracts;
using LocalProxyInspector.Features.Capture;
using LocalProxyInspector.Features.Export;
using LocalProxyInspector.Features.Formatting;
using LocalProxyInspector.Models;
using LocalProxyInspector.Services;
using Titanium.Web.Proxy.EventArguments;
using System.Threading.Tasks;

namespace LocalProxyInspector.Forms
{
    public partial class MainForm : Form
    {
        private IProxyRuntime proxyManager = null!;
        private readonly RequestCollection requestCollection = new();
        private readonly RequestExportService requestExportService = new();
        private readonly BodyFormatter bodyFormatter = new();
        private BindingList<RequestInfo> requestList => requestCollection.Items;
        private BindingSource bindingSource = null!;
        private bool isRunning = false;
        private bool isClosing = false;
        private readonly Color pageBg = Color.FromArgb(246, 249, 252);
        private readonly Color cardBg = Color.White;
        private readonly Color primary = Color.FromArgb(0, 122, 204);
        private readonly Color border = Color.FromArgb(220, 228, 236);
        private readonly Color textMain = Color.FromArgb(34, 43, 56);
        private readonly Color textMuted = Color.FromArgb(94, 109, 128);
        private Font? statusBoldFont;

        public MainForm() : this(new ProxyManager())
        {
        }

        internal MainForm(IProxyRuntime proxyRuntime)
        {
            InitializeComponent();
            SetupDataBinding();
            
            proxyManager = proxyRuntime;
            proxyManager.OnBeforeRequestEvent += ProxyManager_OnBeforeRequestEvent;
            proxyManager.OnBeforeResponseEvent += ProxyManager_OnBeforeResponseEvent;
            proxyManager.OnMapLocalMatchedEvent += ProxyManager_OnMapLocalMatchedEvent;

            ApplyModernTheme();
            ConfigureRequestGridFormatting();
            SetupTrayIcon();
        }

        private System.Windows.Forms.NotifyIcon trayIcon = null!;

        private void SetupTrayIcon()
        {
            trayIcon = new System.Windows.Forms.NotifyIcon();
            trayIcon.Icon = SystemIcons.Application;
            trayIcon.Text = "LocalProxyInspector";
            trayIcon.Visible = true;
            
            trayIcon.DoubleClick += (s, e) =>
            {
                this.Show();
                this.WindowState = FormWindowState.Normal;
                this.ShowInTaskbar = true;
            };

            var contextMenu = new System.Windows.Forms.ContextMenuStrip();
            contextMenu.Items.Add("Show", null, (s, e) => {
                this.Show();
                this.WindowState = FormWindowState.Normal;
                this.ShowInTaskbar = true;
            });
            contextMenu.Items.Add("Exit", null, (s, e) => {
                trayIcon.Visible = false;
                if (!IsDisposed)
                {
                    BeginInvoke(new Action(Close));
                }
            });
            trayIcon.ContextMenuStrip = contextMenu;

            this.Resize += (s, e) => 
            {
                if (this.WindowState == FormWindowState.Minimized)
                {
                    this.Hide();
                    this.ShowInTaskbar = false;
                }
            };
        }

        private void ApplyModernTheme()
        {
            Font uiFont = new Font("Bahnschrift", 10F, FontStyle.Regular, GraphicsUnit.Point);
            Font uiSemibold = new Font("Bahnschrift SemiBold", 10F, FontStyle.Regular, GraphicsUnit.Point);
            Font mono = new Font("Consolas", 10F, FontStyle.Regular, GraphicsUnit.Point);

            this.Font = uiFont;
            this.BackColor = pageBg;
            this.ForeColor = textMain;
            this.DoubleBuffered = true;
            this.Text = "LocalProxyInspector - HTTP Inspector";

            panelFilter.BackColor = cardBg;
            panelFilter.ForeColor = textMain;
            panelFilter.Padding = new Padding(8, 3, 8, 3);
            panelFilter.Height = 42;

            lblSearch.ForeColor = textMuted;
            lblMethod.ForeColor = textMuted;
            lblSearch.Top = 13;
            lblMethod.Top = 13;
            txtSearch.PlaceholderText = "Search host, path, or URL...";
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = uiFont;
            txtSearch.Top = 9;
            cmbMethod.Font = uiFont;
            cmbMethod.Top = 9;

            toolStrip1.GripStyle = ToolStripGripStyle.Hidden;
            toolStrip1.Renderer = new ToolStripProfessionalRenderer(new ModernColorTable(cardBg, primary));
            toolStrip1.BackColor = cardBg;
            toolStrip1.ForeColor = textMain;
            toolStrip1.Padding = new Padding(8, 5, 8, 5);
            toolStrip1.AutoSize = false;
            toolStrip1.Height = 40;
            txtPort.BackColor = Color.FromArgb(251, 253, 255);
            txtPort.ForeColor = textMain;
            txtPort.BorderStyle = BorderStyle.FixedSingle;
            txtPort.Font = uiSemibold;
            txtPort.ToolTipText = "Listening port (1-65535)";
            lblPort.ForeColor = textMuted;

            StyleToolStripButton(btnStartStop, uiSemibold);
            StyleToolStripButton(btnClear, uiSemibold);
            StyleToolStripButton(btnExport, uiSemibold);
            StyleToolStripButton(btnCertGuide, uiSemibold);
            StyleToolStripButton(chkInterceptAll, uiSemibold);

            dataGridViewRequests.BackgroundColor = cardBg;
            dataGridViewRequests.BorderStyle = BorderStyle.FixedSingle;
            dataGridViewRequests.DefaultCellStyle.BackColor = cardBg;
            dataGridViewRequests.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 252, 255);
            dataGridViewRequests.DefaultCellStyle.ForeColor = textMain;
            dataGridViewRequests.DefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 239, 255);
            dataGridViewRequests.DefaultCellStyle.SelectionForeColor = textMain;
            dataGridViewRequests.DefaultCellStyle.Font = uiFont;
            dataGridViewRequests.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 246, 252);
            dataGridViewRequests.ColumnHeadersDefaultCellStyle.ForeColor = textMuted;
            dataGridViewRequests.ColumnHeadersDefaultCellStyle.Font = uiSemibold;
            dataGridViewRequests.ColumnHeadersHeight = 36;
            dataGridViewRequests.EnableHeadersVisualStyles = false;
            dataGridViewRequests.GridColor = border;
            dataGridViewRequests.RowTemplate.Height = 28;
            statusBoldFont?.Dispose();
            statusBoldFont = new Font(uiSemibold, FontStyle.Bold);

            tabControlDetails.Appearance = TabAppearance.Normal;
            tabControlDetails.Font = uiSemibold;
            tabControlDetails.Padding = new Point(14, 6);
            tabRequest.BackColor = cardBg;
            tabResponse.BackColor = cardBg;

            txtReqHeaders.BackColor = Color.FromArgb(253, 254, 255);
            txtReqHeaders.ForeColor = textMain;
            txtReqHeaders.Font = mono;
            txtResHeaders.BackColor = Color.FromArgb(253, 254, 255);
            txtResHeaders.ForeColor = textMain;
            txtResHeaders.Font = mono;

            txtReqBody.BackColor = Color.White;
            txtReqBody.ForeColor = textMain;
            txtReqBody.Font = mono;
            txtResBody.BackColor = Color.White;
            txtResBody.ForeColor = textMain;
            txtResBody.Font = mono;

            statusStrip1.BackColor = cardBg;
            statusStrip1.ForeColor = textMain;
            lblStatus.ForeColor = textMain;
            lblStatus.Spring = true;
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;

            splitContainerMain.SplitterWidth = 6;
            splitReq.SplitterWidth = 6;
            splitRes.SplitterWidth = 6;
            splitContainerMain.BackColor = border;
            splitReq.BackColor = border;
            splitRes.BackColor = border;

            this.Paint += (_, e) =>
            {
                using var brush = new LinearGradientBrush(
                    ClientRectangle,
                    Color.FromArgb(250, 252, 255),
                    Color.FromArgb(242, 247, 252),
                    LinearGradientMode.Vertical);
                e.Graphics.FillRectangle(brush, ClientRectangle);
            };
        }

        private void StyleToolStripButton(ToolStripButton button, Font font)
        {
            button.Font = font;
            button.ForeColor = textMain;
            button.AutoSize = false;
            button.Height = 26;
            button.Padding = new Padding(8, 3, 8, 3);
            button.Margin = new Padding(2, 0, 2, 0);
        }

        private void ConfigureRequestGridFormatting()
        {
            dataGridViewRequests.CellFormatting += DataGridViewRequests_CellFormatting;
        }

        private void DataGridViewRequests_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            var column = dataGridViewRequests.Columns[e.ColumnIndex];

            if (column == colStatus && e.Value is int statusCode)
            {
                var cellStyle = e.CellStyle;
                if (cellStyle == null)
                {
                    return;
                }

                if (statusCode >= 500)
                {
                    cellStyle.ForeColor = Color.FromArgb(189, 43, 35);
                }
                else if (statusCode >= 400)
                {
                    cellStyle.ForeColor = Color.FromArgb(180, 104, 0);
                }
                else if (statusCode >= 200)
                {
                    cellStyle.ForeColor = Color.FromArgb(21, 128, 61);
                }
                else
                {
                    cellStyle.ForeColor = textMuted;
                }
                if (statusBoldFont != null)
                {
                    cellStyle.Font = statusBoldFont;
                }
            }

            if (column == colSize && e.Value is long sizeBytes)
            {
                e.Value = FormatSize(sizeBytes);
                e.FormattingApplied = true;
            }

            if (column == colTime && e.Value is int ms)
            {
                e.Value = ms <= 0 ? "-" : $"{ms} ms";
                e.FormattingApplied = true;
            }
        }

        private static string FormatSize(long bytes)
        {
            if (bytes < 1024) return $"{bytes} B";
            if (bytes < 1024 * 1024) return $"{bytes / 1024d:0.0} KB";
            return $"{bytes / (1024d * 1024d):0.00} MB";
        }

        private sealed class ModernColorTable : ProfessionalColorTable
        {
            private readonly Color baseColor;
            private readonly Color accent;

            public ModernColorTable(Color baseColor, Color accent)
            {
                this.baseColor = baseColor;
                this.accent = accent;
            }

            public override Color ToolStripGradientBegin => baseColor;
            public override Color ToolStripGradientMiddle => baseColor;
            public override Color ToolStripGradientEnd => baseColor;
            public override Color MenuStripGradientBegin => baseColor;
            public override Color MenuStripGradientEnd => baseColor;
            public override Color ButtonSelectedHighlight => Color.FromArgb(230, 241, 252);
            public override Color ButtonSelectedBorder => accent;
            public override Color ButtonPressedGradientBegin => Color.FromArgb(213, 234, 252);
            public override Color ButtonPressedGradientMiddle => Color.FromArgb(213, 234, 252);
            public override Color ButtonPressedGradientEnd => Color.FromArgb(213, 234, 252);
            public override Color SeparatorDark => Color.FromArgb(216, 225, 235);
            public override Color SeparatorLight => Color.FromArgb(235, 241, 248);
        }

        private void SetupDataBinding()
        {
            bindingSource = new BindingSource();
            bindingSource.DataSource = requestList;
            
            dataGridViewRequests.AutoGenerateColumns = false;
            dataGridViewRequests.DataSource = bindingSource;
        }

        private void btnStartStop_Click(object sender, EventArgs e)
        {
            if (isRunning)
            {
                proxyManager.StopProxy();
                isRunning = false;
                btnStartStop.Text = "Start Proxy";
                lblStatus.Text = "Proxy stopped.";
            }
            else
            {
                if (int.TryParse(txtPort.Text, out int port))
                {
                    try
                    {
                        proxyManager.StartProxy(port);
                        isRunning = true;
                        btnStartStop.Text = "Stop Proxy";
                        lblStatus.Text = $"Proxy running on port {port}...";
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Error Starting Proxy", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Invalid port number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            requestCollection.Reset();
            ClearDetails();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*";
                sfd.FileName = "requests.json";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        requestExportService.ExportAsJson(sfd.FileName, requestList);
                        MessageBox.Show("Exported successfuly!", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error exporting: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void chkInterceptAll_CheckedChanged(object sender, EventArgs e)
        {
            proxyManager.IsInterceptEnabled = chkInterceptAll.Checked;
            if (proxyManager.IsInterceptEnabled)
            {
                lblStatus.Text = "Intercepting ALL requests! Popups will appear.";
            }
            else
            {
                lblStatus.Text = "Interception disabled.";
            }
        }

        private void btnCertGuide_Click(object sender, EventArgs e)
        {
            CertGuideForm guide = new CertGuideForm(proxyManager);
            guide.ShowDialog(this);
        }

        private void ApplyFilter(object sender, EventArgs e)
        {
            if (bindingSource == null)
            {
                return;
            }

            string search = txtSearch.Text?.ToLower() ?? "";
            string method = cmbMethod.SelectedItem?.ToString() ?? "All";

            // If no filters are applied, show the original binding list
            if (string.IsNullOrEmpty(search) && method == "All")
            {
                if (bindingSource.DataSource != requestList)
                {
                    bindingSource.DataSource = requestList;
                }
                return;
            }

            // Apply filter - build snapshot
            bindingSource.DataSource = requestCollection.CreateFilteredSnapshot(search, method);
        }

        private async Task ProxyManager_OnBeforeRequestEvent(object? sender, SessionEventArgs e)
        {
            if (isClosing)
            {
                return;
            }

            var req = e.HttpClient.Request;
            var reqInfo = new RequestInfo
            {
                Session = e,
                Id = requestCollection.NextId(),
                Method = req.Method,
                Host = req.RequestUri.Host,
                PathAndQuery = req.RequestUri.PathAndQuery,
                Url = req.Url,
                Timestamp = DateTime.Now,
                RequestHeaders = req.Headers
            };

            // Read the body into memory explicitly early if needed
            if (req.HasBody)
            {
                try {
                    reqInfo.RequestBody = await e.GetRequestBody();
                    reqInfo.BodySize = reqInfo.RequestBody?.Length ?? 0;
                } catch { }
            }

            // Sync with UI thread and WAIT for it to be added to ensure stability
            await InvokeOnUiThreadAsync(() =>
            {
                requestCollection.Add(reqInfo);

                // Update filtered list if active
                if (bindingSource.DataSource is BindingList<RequestInfo> filteredList && bindingSource.DataSource != requestList)
                {
                    string search = txtSearch.Text?.ToLower() ?? "";
                    string method = cmbMethod.SelectedItem?.ToString() ?? "All";
                    if (RequestFilterService.Matches(reqInfo, search, method))
                    {
                        filteredList.Add(reqInfo);
                    }
                }
            });

            if (proxyManager.IsInterceptEnabled && !isClosing)
            {
                await InvokeOnUiThreadAsync(() =>
                {
                    if (isClosing)
                    {
                        return;
                    }

                    var form = new InterceptForm(reqInfo, true);
                    form.ShowDialog();
                });
            }
        }

        private async Task ProxyManager_OnBeforeResponseEvent(object? sender, SessionEventArgs e)
        {
            if (isClosing)
            {
                return;
            }

            var res = e.HttpClient.Response;
            
            // Read response body 
            byte[]? responseBody = null;
            if (res.HasBody)
            {
                try {
                    responseBody = await e.GetResponseBody();
                } catch { }
            }

            await InvokeOnUiThreadAsync(() =>
            {
                var reqInfo = requestCollection.FindBySession(e);
                if (reqInfo != null)
                {
                    reqInfo.StatusCode = res.StatusCode;
                    reqInfo.ContentType = res.ContentType ?? "Unknown";
                    reqInfo.ResponseHeaders = res.Headers;
                    reqInfo.ResponseBody = responseBody;
                    reqInfo.BodySize = responseBody?.Length ?? 0;
                    reqInfo.ResponseTime = (int)(DateTime.Now - reqInfo.Timestamp).TotalMilliseconds;
                }
            });
            
            if (proxyManager.IsInterceptEnabled && !isClosing)
            {
                await InvokeOnUiThreadAsync(() =>
                {
                    if (isClosing)
                    {
                        return;
                    }

                    var reqInfo = requestCollection.FindBySession(e);
                    if (reqInfo != null)
                    {
                        var form = new InterceptForm(reqInfo, false);
                        form.ShowDialog();
                    }
                });
            }
        }

        private async Task ProxyManager_OnMapLocalMatchedEvent(object? sender, (SessionEventArgs Session, LocalProxyInspector.Models.MapLocalRule Rule, byte[] ResolvedBody) args)
        {
            if (isClosing)
            {
                return;
            }

            await InvokeOnUiThreadAsync(() =>
            {
                var reqInfo = requestCollection.FindBySession(args.Session);
                if (reqInfo != null)
                {
                    reqInfo.StatusCode = args.Rule.ResponseStatusCode;
                    reqInfo.ContentType = args.Rule.ResponseContentType ?? "application/json";
                    reqInfo.ResponseBody = args.ResolvedBody;
                    reqInfo.BodySize = args.ResolvedBody.LongLength;
                    reqInfo.ResponseTime = (int)(DateTime.Now - reqInfo.Timestamp).TotalMilliseconds;
                    reqInfo.IsMocked = true;
                    // Sync headers
                    reqInfo.ResponseHeaders = args.Session.HttpClient.Response?.Headers;
                    
                    if (!reqInfo.PathAndQuery.StartsWith("[MOCKED]"))
                    {
                        reqInfo.PathAndQuery = "[MOCKED] " + reqInfo.PathAndQuery;
                    }

                    // If this row is currently selected, refresh the detail panels (Headers/Body)
                    if (dataGridViewRequests.SelectedRows.Count > 0 && 
                        dataGridViewRequests.SelectedRows[0].DataBoundItem == reqInfo)
                    {
                        DisplayRequestDetails(reqInfo);
                    }
                }
            });
        }

        private void dataGridViewRequests_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewRequests.SelectedRows.Count > 0)
            {
                var row = dataGridViewRequests.SelectedRows[0];
                var reqInfo = row.DataBoundItem as RequestInfo;
                if (reqInfo != null)
                {
                    DisplayRequestDetails(reqInfo);
                }
            }
            else
            {
                ClearDetails();
            }
        }

        private void DisplayRequestDetails(RequestInfo info)
        {
            // Display Request Headers
            StringBuilder reqHeadersStr = new StringBuilder();
            reqHeadersStr.AppendLine($"{info.Method} {info.PathAndQuery} HTTP/{info.Session.HttpClient.Request.HttpVersion}");
            if (info.RequestHeaders != null)
            {
                foreach (var header in info.RequestHeaders)
                {
                    reqHeadersStr.AppendLine($"{header.Name}: {header.Value}");
                }
            }
            txtReqHeaders.Text = reqHeadersStr.ToString();

            // Display Request Body
            if (info.RequestBody != null && info.RequestBody.Length > 0)
            {
                try {
                    string str = Encoding.UTF8.GetString(info.RequestBody);
                    string? requestContentType = info.RequestHeaders?.GetFirstHeader("Content-Type")?.Value;
                    SetFastColoredTextBoxText(txtReqBody, str, requestContentType ?? info.ContentType);
                } 
                catch { txtReqBody.Text = "[Binary Content]"; }
            }
            else
            {
                txtReqBody.Text = string.Empty;
            }

            // Display Response Headers
            StringBuilder resHeadersStr = new StringBuilder();
            if (info.ResponseHeaders != null)
            {
                resHeadersStr.AppendLine($"HTTP/{info.Session.HttpClient.Response.HttpVersion} {info.StatusCode} {info.Session.HttpClient.Response.StatusDescription}");
                foreach (var header in info.ResponseHeaders)
                {
                    resHeadersStr.AppendLine($"{header.Name}: {header.Value}");
                }
            }
            txtResHeaders.Text = resHeadersStr.ToString();

            // Display Response Body
            if (info.ResponseBody != null && info.ResponseBody.Length > 0)
            {
                try {
                    string str = Encoding.UTF8.GetString(info.ResponseBody);
                    SetFastColoredTextBoxText(txtResBody, str, info.ContentType);
                }
                catch { txtResBody.Text = "[Binary Content]"; }
            }
            else
            {
                txtResBody.Text = string.Empty;
            }
        }
        
        private void SetFastColoredTextBoxText(FastColoredTextBoxNS.FastColoredTextBox box, string text, string? contentType)
        {
            var formatted = bodyFormatter.Format(text, contentType);
            box.Language = formatted.Syntax switch
            {
                BodySyntax.Json => FastColoredTextBoxNS.Language.JSON,
                BodySyntax.Html => FastColoredTextBoxNS.Language.HTML,
                _ => FastColoredTextBoxNS.Language.Custom
            };
            box.Text = formatted.Text;
        }

        private void ClearDetails()
        {
            txtReqHeaders.Text = string.Empty;
            txtReqBody.Text = string.Empty;
            txtResHeaders.Text = string.Empty;
            txtResBody.Text = string.Empty;
        }

        private void DataGridViewRequests_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                var hitTest = dataGridViewRequests.HitTest(e.X, e.Y);
                if (hitTest.RowIndex >= 0)
                {
                    // Select the row that was right-clicked
                    dataGridViewRequests.ClearSelection();
                    dataGridViewRequests.Rows[hitTest.RowIndex].Selected = true;
                    dataGridViewRequests.CurrentCell = dataGridViewRequests.Rows[hitTest.RowIndex].Cells[0];
                }
            }
        }

        private void ContextMenu_MapLocal_Click(object? sender, EventArgs e)
        {
            if (dataGridViewRequests.SelectedRows.Count > 0)
            {
                var row = dataGridViewRequests.SelectedRows[0];
                if (row.DataBoundItem is RequestInfo reqInfo)
                {
                    if (reqInfo.StatusCode == 0 || string.IsNullOrEmpty(reqInfo.Method))
                    {
                        MessageBox.Show("This request hasn't received a response yet.", "Map Local", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Check if a rule already exists for this request
                    var existingRule = proxyManager.MapLocalRules.FirstOrDefault(r =>
                        r.Method.Equals(reqInfo.Method, StringComparison.OrdinalIgnoreCase) &&
                        r.Url.Equals(reqInfo.Url, StringComparison.OrdinalIgnoreCase));

                    // Pass existing rule so form loads the custom data (not original response)
                    var editForm = new AutoResponseRuleForm(reqInfo, existingRule);
                    if (editForm.ShowDialog() == DialogResult.OK)
                    {
                        var rule = editForm.CreatedRule;

                        if (existingRule != null)
                        {
                            // Update the existing rule in-place
                            existingRule.ResponseStatusCode = rule.ResponseStatusCode;
                            existingRule.ResponseBody = rule.ResponseBody;
                            existingRule.ResponseHeaders = rule.ResponseHeaders;
                            existingRule.ResponseContentType = rule.ResponseContentType;
                            existingRule.IsActive = true;
                        }
                        else
                        {
                            proxyManager.MapLocalRules.Add(rule);
                        }

                        lblStatus.Text = $"Map Local Active: Auto-responding to {reqInfo.Method} {reqInfo.PathAndQuery}";
                        MessageBox.Show($"Rule {(existingRule != null ? "Updated" : "Added")}!\nAll future {reqInfo.Method} requests to {reqInfo.Url} will now automatically receive your custom response.",
                            "Auto Responder Enabled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            isClosing = true;
            statusBoldFont?.Dispose();
            statusBoldFont = null;
            trayIcon?.Dispose();
            proxyManager?.Dispose();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.F))
            {
                txtSearch.Focus();
                txtSearch.SelectAll();
                return true;
            }

            if (keyData == (Keys.Control | Keys.L))
            {
                txtSearch.Clear();
                cmbMethod.SelectedIndex = 0;
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private Task InvokeOnUiThreadAsync(Action action)
        {
            if (isClosing || IsDisposed || Disposing || !IsHandleCreated)
            {
                return Task.CompletedTask;
            }

            var tcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            try
            {
                BeginInvoke(new Action(() =>
                {
                    try
                    {
                        if (!isClosing && !IsDisposed && !Disposing)
                        {
                            action();
                        }
                        tcs.TrySetResult(true);
                    }
                    catch (Exception ex)
                    {
                        tcs.TrySetException(ex);
                    }
                }));
            }
            catch (ObjectDisposedException)
            {
                tcs.TrySetResult(true);
            }
            catch (InvalidOperationException)
            {
                tcs.TrySetResult(true);
            }

            return tcs.Task;
        }
    }
}
