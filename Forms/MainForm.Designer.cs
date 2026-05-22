namespace LocalProxyInspector.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            if (disposing && (proxyManager != null))
            {
                proxyManager.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.btnStartStop = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.lblPort = new System.Windows.Forms.ToolStripLabel();
            this.txtPort = new System.Windows.Forms.ToolStripTextBox();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.btnClear = new System.Windows.Forms.ToolStripButton();
            this.btnExport = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.btnCertGuide = new System.Windows.Forms.ToolStripButton();
            this.chkInterceptAll = new System.Windows.Forms.ToolStripButton();
            
            this.panelFilter = new System.Windows.Forms.Panel();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblMethod = new System.Windows.Forms.Label();
            this.cmbMethod = new System.Windows.Forms.ComboBox();
            
            this.splitContainerMain = new System.Windows.Forms.SplitContainer();
            this.dataGridViewRequests = new System.Windows.Forms.DataGridView();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMethod = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUrl = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSize = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            
            this.tabControlDetails = new System.Windows.Forms.TabControl();
            this.tabRequest = new System.Windows.Forms.TabPage();
            this.splitReq = new System.Windows.Forms.SplitContainer();
            this.txtReqHeaders = new System.Windows.Forms.TextBox();
            this.txtReqBody = new FastColoredTextBoxNS.FastColoredTextBox();
            
            this.tabResponse = new System.Windows.Forms.TabPage();
            this.splitRes = new System.Windows.Forms.SplitContainer();
            this.txtResHeaders = new System.Windows.Forms.TextBox();
            this.txtResBody = new FastColoredTextBoxNS.FastColoredTextBox();
            
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();

            this.toolStrip1.SuspendLayout();
            this.panelFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerMain)).BeginInit();
            this.splitContainerMain.Panel1.SuspendLayout();
            this.splitContainerMain.Panel2.SuspendLayout();
            this.splitContainerMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewRequests)).BeginInit();
            this.tabControlDetails.SuspendLayout();
            this.tabRequest.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitReq)).BeginInit();
            this.splitReq.Panel1.SuspendLayout();
            this.splitReq.Panel2.SuspendLayout();
            this.splitReq.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtReqBody)).BeginInit();
            this.tabResponse.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitRes)).BeginInit();
            this.splitRes.Panel1.SuspendLayout();
            this.splitRes.Panel2.SuspendLayout();
            this.splitRes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtResBody)).BeginInit();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            
            // 
            // toolStrip1
            // 
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnStartStop,
            this.toolStripSeparator1,
            this.lblPort,
            this.txtPort,
            this.toolStripSeparator2,
            this.btnClear,
            this.btnExport,
            this.toolStripSeparator3,
            this.btnCertGuide,
            this.chkInterceptAll});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(1008, 25);
            this.toolStrip1.TabIndex = 0;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // btnStartStop
            // 
            this.btnStartStop.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnStartStop.Name = "btnStartStop";
            this.btnStartStop.Size = new System.Drawing.Size(68, 22);
            this.btnStartStop.Text = "Start Proxy";
            this.btnStartStop.Click += new System.EventHandler(this.btnStartStop_Click);
            // 
            // lblPort
            // 
            this.lblPort.Name = "lblPort";
            this.lblPort.Size = new System.Drawing.Size(32, 22);
            this.lblPort.Text = "Port:";
            // 
            // txtPort
            // 
            this.txtPort.Name = "txtPort";
            this.txtPort.Size = new System.Drawing.Size(50, 25);
            this.txtPort.Text = "49152";
            // 
            // btnClear
            // 
            this.btnClear.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(38, 22);
            this.btnClear.Text = "Clear";
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnExport
            // 
            this.btnExport.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(44, 22);
            this.btnExport.Text = "Export (JSON)";
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // btnCertGuide
            // 
            this.btnCertGuide.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnCertGuide.Name = "btnCertGuide";
            this.btnCertGuide.Size = new System.Drawing.Size(65, 22);
            this.btnCertGuide.Text = "Trust Cert";
            this.btnCertGuide.Click += new System.EventHandler(this.btnCertGuide_Click);
            // 
            // chkInterceptAll
            // 
            this.chkInterceptAll.CheckOnClick = true;
            this.chkInterceptAll.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.chkInterceptAll.Name = "chkInterceptAll";
            this.chkInterceptAll.Size = new System.Drawing.Size(74, 22);
            this.chkInterceptAll.Text = "Intercept All";
            this.chkInterceptAll.CheckedChanged += new System.EventHandler(this.chkInterceptAll_CheckedChanged);
            // 
            // panelFilter
            // 
            this.panelFilter.Controls.Add(this.cmbMethod);
            this.panelFilter.Controls.Add(this.lblMethod);
            this.panelFilter.Controls.Add(this.txtSearch);
            this.panelFilter.Controls.Add(this.lblSearch);
            this.panelFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFilter.Location = new System.Drawing.Point(0, 25);
            this.panelFilter.Name = "panelFilter";
            this.panelFilter.Size = new System.Drawing.Size(1008, 42);
            this.panelFilter.TabIndex = 1;
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(12, 13);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(43, 15);
            this.lblSearch.Text = "Search:";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(61, 9);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(220, 23);
            this.txtSearch.TextChanged += new System.EventHandler(this.ApplyFilter);
            // 
            // lblMethod
            // 
            this.lblMethod.AutoSize = true;
            this.lblMethod.Location = new System.Drawing.Point(300, 13);
            this.lblMethod.Name = "lblMethod";
            this.lblMethod.Size = new System.Drawing.Size(52, 15);
            this.lblMethod.Text = "Method:";
            // 
            // cmbMethod
            // 
            this.cmbMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMethod.FormattingEnabled = true;
            this.cmbMethod.Items.AddRange(new object[] {
            "All",
            "GET",
            "POST",
            "PUT",
            "DELETE",
            "OPTIONS",
            "HEAD"});
            this.cmbMethod.Location = new System.Drawing.Point(358, 9);
            this.cmbMethod.Name = "cmbMethod";
            this.cmbMethod.Size = new System.Drawing.Size(100, 23);
            this.cmbMethod.SelectedIndexChanged += new System.EventHandler(this.ApplyFilter);
            this.cmbMethod.SelectedIndex = 0;
            // 
            // splitContainerMain
            // 
            this.splitContainerMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerMain.Location = new System.Drawing.Point(0, 67);
            this.splitContainerMain.Name = "splitContainerMain";
            this.splitContainerMain.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainerMain.Panel1
            // 
            this.splitContainerMain.Panel1.Controls.Add(this.dataGridViewRequests);
            // 
            // splitContainerMain.Panel2
            // 
            this.splitContainerMain.Panel2.Controls.Add(this.tabControlDetails);
            this.splitContainerMain.Size = new System.Drawing.Size(1008, 638);
            this.splitContainerMain.SplitterDistance = 350;
            this.splitContainerMain.TabIndex = 2;
            // 
            // dataGridViewRequests
            // 
            this.dataGridViewRequests.AllowUserToAddRows = false;
            this.dataGridViewRequests.AllowUserToDeleteRows = false;
            this.dataGridViewRequests.AllowUserToResizeRows = false;
            this.dataGridViewRequests.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewRequests.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewRequests.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colId,
            this.colMethod,
            this.colHost,
            this.colUrl,
            this.colStatus,
            this.colType,
            this.colSize,
            this.colTime});
            this.dataGridViewRequests.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewRequests.Location = new System.Drawing.Point(0, 0);
            this.dataGridViewRequests.MultiSelect = false;
            // right click handling - select row on right-click before context menu opens
            this.dataGridViewRequests.MouseDown += DataGridViewRequests_MouseDown;
            this.dataGridViewRequests.ContextMenuStrip = new System.Windows.Forms.ContextMenuStrip();
            this.dataGridViewRequests.ContextMenuStrip.Items.Add("Map Local (Auto Respond with this Response)").Click += ContextMenu_MapLocal_Click;
            
            this.dataGridViewRequests.Name = "dataGridViewRequests";
            this.dataGridViewRequests.ReadOnly = true;
            this.dataGridViewRequests.RowHeadersVisible = false;
            this.dataGridViewRequests.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewRequests.Size = new System.Drawing.Size(1008, 350);
            this.dataGridViewRequests.TabIndex = 0;
            this.dataGridViewRequests.SelectionChanged += new System.EventHandler(this.dataGridViewRequests_SelectionChanged);
            // 
            // Columns
            // 
            this.colId.DataPropertyName = "Id";
            this.colId.HeaderText = "#";
            this.colId.Name = "colId";
            this.colId.ReadOnly = true;
            this.colId.FillWeight = 30F;
            
            this.colMethod.DataPropertyName = "Method";
            this.colMethod.HeaderText = "Method";
            this.colMethod.Name = "colMethod";
            this.colMethod.ReadOnly = true;
            this.colMethod.FillWeight = 50F;

            this.colHost.DataPropertyName = "Host";
            this.colHost.HeaderText = "Host";
            this.colHost.Name = "colHost";
            this.colHost.ReadOnly = true;
            
            this.colUrl.DataPropertyName = "PathAndQuery";
            this.colUrl.HeaderText = "URL";
            this.colUrl.Name = "colUrl";
            this.colUrl.ReadOnly = true;
            this.colUrl.FillWeight = 150F;
            
            this.colStatus.DataPropertyName = "StatusCode";
            this.colStatus.HeaderText = "Status";
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            this.colStatus.FillWeight = 50F;
            
            this.colType.DataPropertyName = "ContentType";
            this.colType.HeaderText = "Type";
            this.colType.Name = "colType";
            this.colType.ReadOnly = true;

            this.colSize.DataPropertyName = "BodySize";
            this.colSize.HeaderText = "Size";
            this.colSize.Name = "colSize";
            this.colSize.ReadOnly = true;
            this.colSize.FillWeight = 50F;
            
            this.colTime.DataPropertyName = "ResponseTime";
            this.colTime.HeaderText = "Time (ms)";
            this.colTime.Name = "colTime";
            this.colTime.ReadOnly = true;
            this.colTime.FillWeight = 50F;

            // 
            // tabControlDetails
            // 
            this.tabControlDetails.Controls.Add(this.tabRequest);
            this.tabControlDetails.Controls.Add(this.tabResponse);
            this.tabControlDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlDetails.Location = new System.Drawing.Point(0, 0);
            this.tabControlDetails.Name = "tabControlDetails";
            this.tabControlDetails.SelectedIndex = 0;
            this.tabControlDetails.Size = new System.Drawing.Size(1008, 296);
            this.tabControlDetails.TabIndex = 0;
            // 
            // tabRequest
            // 
            this.tabRequest.Controls.Add(this.splitReq);
            this.tabRequest.Location = new System.Drawing.Point(4, 24);
            this.tabRequest.Name = "tabRequest";
            this.tabRequest.Padding = new System.Windows.Forms.Padding(3);
            this.tabRequest.Size = new System.Drawing.Size(1000, 268);
            this.tabRequest.Text = "Request";
            this.tabRequest.UseVisualStyleBackColor = true;
            // 
            // splitReq
            // 
            this.splitReq.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitReq.Location = new System.Drawing.Point(3, 3);
            this.splitReq.Name = "splitReq";
            this.splitReq.Orientation = System.Windows.Forms.Orientation.Vertical;
            this.splitReq.Panel1.Controls.Add(this.txtReqHeaders);
            this.splitReq.Panel2.Controls.Add(this.txtReqBody);
            this.splitReq.SplitterDistance = 300;
            this.splitReq.TabIndex = 0;
            // 
            // txtReqHeaders
            // 
            this.txtReqHeaders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtReqHeaders.Multiline = true;
            this.txtReqHeaders.ReadOnly = true;
            this.txtReqHeaders.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            // 
            // txtReqBody
            // 
            this.txtReqBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtReqBody.ReadOnly = true;
            this.txtReqBody.Language = FastColoredTextBoxNS.Language.JSON;
            // 
            // tabResponse
            // 
            this.tabResponse.Controls.Add(this.splitRes);
            this.tabResponse.Location = new System.Drawing.Point(4, 24);
            this.tabResponse.Name = "tabResponse";
            this.tabResponse.Padding = new System.Windows.Forms.Padding(3);
            this.tabResponse.Size = new System.Drawing.Size(1000, 268);
            this.tabResponse.Text = "Response";
            this.tabResponse.UseVisualStyleBackColor = true;
            // 
            // splitRes
            // 
            this.splitRes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitRes.Location = new System.Drawing.Point(3, 3);
            this.splitRes.Name = "splitRes";
            this.splitRes.Orientation = System.Windows.Forms.Orientation.Vertical;
            this.splitRes.Panel1.Controls.Add(this.txtResHeaders);
            this.splitRes.Panel2.Controls.Add(this.txtResBody);
            this.splitRes.SplitterDistance = 300;
            this.splitRes.TabIndex = 0;
            // 
            // txtResHeaders
            // 
            this.txtResHeaders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtResHeaders.Multiline = true;
            this.txtResHeaders.ReadOnly = true;
            this.txtResHeaders.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            // 
            // txtResBody
            // 
            this.txtResBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtResBody.ReadOnly = true;
            this.txtResBody.Language = FastColoredTextBoxNS.Language.JSON;
            
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatus});
            this.statusStrip1.Location = new System.Drawing.Point(0, 705);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1008, 22);
            this.statusStrip1.TabIndex = 3;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // lblStatus
            // 
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(39, 17);
            this.lblStatus.Text = "Ready";

            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1008, 727);
            this.Controls.Add(this.splitContainerMain);
            this.Controls.Add(this.panelFilter);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.statusStrip1);
            this.Name = "MainForm";
            this.Text = "LocalProxyInspector";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.panelFilter.ResumeLayout(false);
            this.panelFilter.PerformLayout();
            this.splitContainerMain.Panel1.ResumeLayout(false);
            this.splitContainerMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerMain)).EndInit();
            this.splitContainerMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewRequests)).EndInit();
            this.tabControlDetails.ResumeLayout(false);
            this.tabRequest.ResumeLayout(false);
            this.splitReq.Panel1.ResumeLayout(false);
            this.splitReq.Panel1.PerformLayout();
            this.splitReq.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitReq)).EndInit();
            this.splitReq.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtReqBody)).EndInit();
            this.tabResponse.ResumeLayout(false);
            this.splitRes.Panel1.ResumeLayout(false);
            this.splitRes.Panel1.PerformLayout();
            this.splitRes.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitRes)).EndInit();
            this.splitRes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtResBody)).EndInit();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton btnStartStop;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripLabel lblPort;
        private System.Windows.Forms.ToolStripTextBox txtPort;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton btnClear;
        private System.Windows.Forms.ToolStripButton btnExport;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripButton chkInterceptAll;
        private System.Windows.Forms.Panel panelFilter;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.ComboBox cmbMethod;
        private System.Windows.Forms.Label lblMethod;
        private System.Windows.Forms.SplitContainer splitContainerMain;
        private System.Windows.Forms.DataGridView dataGridViewRequests;
        private System.Windows.Forms.TabControl tabControlDetails;
        private System.Windows.Forms.TabPage tabRequest;
        private System.Windows.Forms.SplitContainer splitReq;
        private System.Windows.Forms.TextBox txtReqHeaders;
        private FastColoredTextBoxNS.FastColoredTextBox txtReqBody;
        private System.Windows.Forms.TabPage tabResponse;
        private System.Windows.Forms.SplitContainer splitRes;
        private System.Windows.Forms.TextBox txtResHeaders;
        private FastColoredTextBoxNS.FastColoredTextBox txtResBody;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
        private System.Windows.Forms.ToolStripButton btnCertGuide;

        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMethod;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHost;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUrl;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSize;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTime;
    }
}
