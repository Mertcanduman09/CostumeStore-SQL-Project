namespace CustomDB
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TableLayoutPanel rootLayout;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label subtitleLabel;
        private System.Windows.Forms.Label headerIconLabel;
        private System.Windows.Forms.Button btnOpenStore;
        private System.Windows.Forms.Button btnRefreshConnection;
        private System.Windows.Forms.FlowLayoutPanel tablesFlowPanel;
        private System.Windows.Forms.Panel footerPanel;
        private System.Windows.Forms.Label footerLabel;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.rootLayout = new System.Windows.Forms.TableLayoutPanel();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.btnRefreshConnection = new System.Windows.Forms.Button();
            this.btnOpenStore = new System.Windows.Forms.Button();
            this.subtitleLabel = new System.Windows.Forms.Label();
            this.titleLabel = new System.Windows.Forms.Label();
            this.headerIconLabel = new System.Windows.Forms.Label();
            this.tablesFlowPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.footerPanel = new System.Windows.Forms.Panel();
            this.footerLabel = new System.Windows.Forms.Label();
            this.rootLayout.SuspendLayout();
            this.headerPanel.SuspendLayout();
            this.footerPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // rootLayout
            // 
            this.rootLayout.BackColor = System.Drawing.Color.FromArgb(244, 246, 250);
            this.rootLayout.ColumnCount = 1;
            this.rootLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rootLayout.Controls.Add(this.headerPanel, 0, 0);
            this.rootLayout.Controls.Add(this.tablesFlowPanel, 0, 1);
            this.rootLayout.Controls.Add(this.footerPanel, 0, 2);
            this.rootLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rootLayout.Location = new System.Drawing.Point(0, 0);
            this.rootLayout.Margin = new System.Windows.Forms.Padding(0);
            this.rootLayout.Name = "rootLayout";
            this.rootLayout.RowCount = 3;
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 96F));
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.rootLayout.Size = new System.Drawing.Size(1260, 800);
            this.rootLayout.TabIndex = 0;
            // 
            // headerPanel
            // 
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(24, 48, 88);
            this.headerPanel.Controls.Add(this.btnRefreshConnection);
            this.headerPanel.Controls.Add(this.btnOpenStore);
            this.headerPanel.Controls.Add(this.subtitleLabel);
            this.headerPanel.Controls.Add(this.titleLabel);
            this.headerPanel.Controls.Add(this.headerIconLabel);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Margin = new System.Windows.Forms.Padding(0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(1260, 96);
            this.headerPanel.TabIndex = 0;
            // 
            // headerIconLabel
            // 
            this.headerIconLabel.AutoSize = true;
            this.headerIconLabel.BackColor = System.Drawing.Color.Transparent;
            this.headerIconLabel.Font = new System.Drawing.Font("Segoe UI Emoji", 31F);
            this.headerIconLabel.ForeColor = System.Drawing.Color.White;
            this.headerIconLabel.Location = new System.Drawing.Point(18, 17);
            this.headerIconLabel.Name = "headerIconLabel";
            this.headerIconLabel.Size = new System.Drawing.Size(60, 55);
            this.headerIconLabel.TabIndex = 3;
            this.headerIconLabel.Text = "🎭";
            // 
            // titleLabel
            // 
            this.titleLabel.AutoSize = true;
            this.titleLabel.BackColor = System.Drawing.Color.Transparent;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.White;
            this.titleLabel.Location = new System.Drawing.Point(88, 13);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "CostumeStoreDB Yönetim Paneli";
            // 
            // subtitleLabel
            // 
            this.subtitleLabel.AutoSize = true;
            this.subtitleLabel.BackColor = System.Drawing.Color.Transparent;
            this.subtitleLabel.Font = new System.Drawing.Font("Segoe UI Emoji", 9F);
            this.subtitleLabel.ForeColor = System.Drawing.Color.FromArgb(191, 219, 254);
            this.subtitleLabel.Location = new System.Drawing.Point(91, 59);
            this.subtitleLabel.Name = "subtitleLabel";
            this.subtitleLabel.TabIndex = 1;
            this.subtitleLabel.Text = "🎭 Her tablo için bir CRUD formu   •   🛠️ Tüm CRUD işlemleri Stored Procedure   •   ⚡ Trigger & log desteği   •   🛍️ Mağaza ile satış";
            // 
            // btnOpenStore
            // 
            this.btnOpenStore.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOpenStore.BackColor = System.Drawing.Color.FromArgb(251, 191, 36);
            this.btnOpenStore.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOpenStore.FlatAppearance.BorderSize = 0;
            this.btnOpenStore.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.btnOpenStore.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(252, 211, 77);
            this.btnOpenStore.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpenStore.Font = new System.Drawing.Font("Segoe UI Emoji", 11F, System.Drawing.FontStyle.Bold);
            this.btnOpenStore.ForeColor = System.Drawing.Color.FromArgb(69, 26, 3);
            this.btnOpenStore.Location = new System.Drawing.Point(1006, 22);
            this.btnOpenStore.Name = "btnOpenStore";
            this.btnOpenStore.Size = new System.Drawing.Size(232, 50);
            this.btnOpenStore.TabIndex = 2;
            this.btnOpenStore.Text = "🛍️ Mağazayı Aç";
            this.btnOpenStore.UseVisualStyleBackColor = false;
            this.btnOpenStore.Click += new System.EventHandler(this.btnOpenStore_Click);
            // 
            // btnRefreshConnection
            // 
            this.btnRefreshConnection.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefreshConnection.BackColor = System.Drawing.Color.FromArgb(51, 82, 130);
            this.btnRefreshConnection.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefreshConnection.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(147, 197, 253);
            this.btnRefreshConnection.FlatAppearance.BorderSize = 1;
            this.btnRefreshConnection.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(71, 105, 160);
            this.btnRefreshConnection.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshConnection.Font = new System.Drawing.Font("Segoe UI Emoji", 9F, System.Drawing.FontStyle.Bold);
            this.btnRefreshConnection.ForeColor = System.Drawing.Color.White;
            this.btnRefreshConnection.Location = new System.Drawing.Point(868, 28);
            this.btnRefreshConnection.Name = "btnRefreshConnection";
            this.btnRefreshConnection.Size = new System.Drawing.Size(126, 38);
            this.btnRefreshConnection.TabIndex = 1;
            this.btnRefreshConnection.Text = "🔄 Bağlantı";
            this.btnRefreshConnection.UseVisualStyleBackColor = false;
            this.btnRefreshConnection.Click += new System.EventHandler(this.btnRefreshConnection_Click);
            // 
            // tablesFlowPanel
            // 
            this.tablesFlowPanel.AutoScroll = true;
            this.tablesFlowPanel.BackColor = System.Drawing.Color.FromArgb(244, 246, 250);
            this.tablesFlowPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tablesFlowPanel.Location = new System.Drawing.Point(0, 96);
            this.tablesFlowPanel.Margin = new System.Windows.Forms.Padding(0);
            this.tablesFlowPanel.Name = "tablesFlowPanel";
            this.tablesFlowPanel.Padding = new System.Windows.Forms.Padding(22, 16, 16, 12);
            this.tablesFlowPanel.Size = new System.Drawing.Size(1260, 656);
            this.tablesFlowPanel.TabIndex = 1;
            this.tablesFlowPanel.WrapContents = true;
            // 
            // footerPanel
            // 
            this.footerPanel.BackColor = System.Drawing.Color.White;
            this.footerPanel.Controls.Add(this.footerLabel);
            this.footerPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.footerPanel.Location = new System.Drawing.Point(0, 752);
            this.footerPanel.Margin = new System.Windows.Forms.Padding(0);
            this.footerPanel.Name = "footerPanel";
            this.footerPanel.Padding = new System.Windows.Forms.Padding(22, 0, 22, 0);
            this.footerPanel.Size = new System.Drawing.Size(1260, 48);
            this.footerPanel.TabIndex = 2;
            // 
            // footerLabel
            // 
            this.footerLabel.AutoEllipsis = true;
            this.footerLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.footerLabel.Font = new System.Drawing.Font("Segoe UI Emoji", 9F);
            this.footerLabel.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.footerLabel.Location = new System.Drawing.Point(22, 0);
            this.footerLabel.Name = "footerLabel";
            this.footerLabel.Size = new System.Drawing.Size(1216, 48);
            this.footerLabel.TabIndex = 0;
            this.footerLabel.Text = "Bağlantı kontrol ediliyor...";
            this.footerLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 246, 250);
            this.ClientSize = new System.Drawing.Size(1260, 800);
            this.Controls.Add(this.rootLayout);
            this.Font = new System.Drawing.Font("Segoe UI Emoji", 9F);
            this.MinimumSize = new System.Drawing.Size(1000, 650);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CostumeStoreDB Yönetim Paneli - CustomDB";
            this.rootLayout.ResumeLayout(false);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.footerPanel.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion
    }
}
