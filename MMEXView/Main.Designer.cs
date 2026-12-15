namespace MMEXView
{
    partial class Main
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            kryptonNavigator1 = new Krypton.Navigator.KryptonNavigator();
            kryptonPage1 = new Krypton.Navigator.KryptonPage();
            transactionsGrid1 = new MMEXView.Data.Transactions.TransactionsGrid();
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            openDatabaseToolStripMenuItem = new ToolStripMenuItem();
            statusStrip1 = new StatusStrip();
            toolStrip1 = new ToolStrip();
            toolStripButton1 = new ToolStripButton();
            viewToolStripMenuItem = new ToolStripMenuItem();
            iNFOTABLEV1ToolStripMenuItem = new ToolStripMenuItem();
            aCCOUNTLISTV1ToolStripMenuItem = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)kryptonNavigator1).BeginInit();
            kryptonNavigator1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)kryptonPage1).BeginInit();
            kryptonPage1.SuspendLayout();
            menuStrip1.SuspendLayout();
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // kryptonNavigator1
            // 
            kryptonNavigator1.Button.CloseButtonDisplay = Krypton.Navigator.ButtonDisplay.ShowDisabled;
            kryptonNavigator1.Dock = DockStyle.Fill;
            kryptonNavigator1.Location = new Point(0, 49);
            kryptonNavigator1.Pages.AddRange(new Krypton.Navigator.KryptonPage[] { kryptonPage1 });
            kryptonNavigator1.SelectedIndex = 0;
            kryptonNavigator1.Size = new Size(1884, 724);
            kryptonNavigator1.TabIndex = 7;
            kryptonNavigator1.Text = "kryptonNavigator1";
            // 
            // kryptonPage1
            // 
            kryptonPage1.AutoHiddenSlideSize = new Size(200, 200);
            kryptonPage1.Controls.Add(transactionsGrid1);
            kryptonPage1.Flags = 65534;
            kryptonPage1.LastVisibleSet = true;
            kryptonPage1.MinimumSize = new Size(150, 50);
            kryptonPage1.Name = "kryptonPage1";
            kryptonPage1.Size = new Size(1882, 697);
            kryptonPage1.Text = "kryptonPage1";
            kryptonPage1.ToolTipTitle = "Page ToolTip";
            kryptonPage1.UniqueName = "4a5328823aeb42f9b24d72ab6338b4c8";
            // 
            // transactionsGrid1
            // 
            transactionsGrid1.Dock = DockStyle.Fill;
            transactionsGrid1.Location = new Point(0, 0);
            transactionsGrid1.Name = "transactionsGrid1";
            transactionsGrid1.Size = new Size(1882, 697);
            transactionsGrid1.TabIndex = 0;
            // 
            // menuStrip1
            // 
            menuStrip1.Font = new Font("Segoe UI", 9F);
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, viewToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1884, 24);
            menuStrip1.TabIndex = 9;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { openDatabaseToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(37, 20);
            fileToolStripMenuItem.Text = "&File";
            // 
            // openDatabaseToolStripMenuItem
            // 
            openDatabaseToolStripMenuItem.Name = "openDatabaseToolStripMenuItem";
            openDatabaseToolStripMenuItem.Size = new Size(163, 22);
            openDatabaseToolStripMenuItem.Text = "&Open Database...";
            openDatabaseToolStripMenuItem.Click += openToolStripMenuItem_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.Location = new Point(0, 773);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1884, 22);
            statusStrip1.TabIndex = 11;
            statusStrip1.Text = "statusStrip1";
            // 
            // toolStrip1
            // 
            toolStrip1.Items.AddRange(new ToolStripItem[] { toolStripButton1 });
            toolStrip1.Location = new Point(0, 24);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(1884, 25);
            toolStrip1.TabIndex = 12;
            toolStrip1.Text = "toolStrip1";
            // 
            // toolStripButton1
            // 
            toolStripButton1.Image = Properties.Resources.Refresh_16x;
            toolStripButton1.ImageTransparentColor = Color.Magenta;
            toolStripButton1.Name = "toolStripButton1";
            toolStripButton1.Size = new Size(66, 22);
            toolStripButton1.Text = "Refresh";
            toolStripButton1.Click += toolRefresh_Click;
            // 
            // viewToolStripMenuItem
            // 
            viewToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { iNFOTABLEV1ToolStripMenuItem, aCCOUNTLISTV1ToolStripMenuItem });
            viewToolStripMenuItem.Name = "viewToolStripMenuItem";
            viewToolStripMenuItem.Size = new Size(44, 20);
            viewToolStripMenuItem.Text = "View";
            // 
            // iNFOTABLEV1ToolStripMenuItem
            // 
            iNFOTABLEV1ToolStripMenuItem.Name = "iNFOTABLEV1ToolStripMenuItem";
            iNFOTABLEV1ToolStripMenuItem.Size = new Size(180, 22);
            iNFOTABLEV1ToolStripMenuItem.Text = "INFOTABLE_V1";
            iNFOTABLEV1ToolStripMenuItem.Click += menuSelectTableINFOTABLE_V1_Click;
            // 
            // aCCOUNTLISTV1ToolStripMenuItem
            // 
            aCCOUNTLISTV1ToolStripMenuItem.Name = "aCCOUNTLISTV1ToolStripMenuItem";
            aCCOUNTLISTV1ToolStripMenuItem.Size = new Size(180, 22);
            aCCOUNTLISTV1ToolStripMenuItem.Text = "ACCOUNTLIST_V1";
            aCCOUNTLISTV1ToolStripMenuItem.Click += menuSelectTableACCOUNTLIST_V1_Click;
            // 
            // Main
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1884, 795);
            Controls.Add(kryptonNavigator1);
            Controls.Add(toolStrip1);
            Controls.Add(menuStrip1);
            Controls.Add(statusStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Main";
            Text = "MMEX Viewer";
            TransparencyKey = Color.Empty;
            Load += Main_Load;
            ((System.ComponentModel.ISupportInitialize)kryptonNavigator1).EndInit();
            kryptonNavigator1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)kryptonPage1).EndInit();
            kryptonPage1.ResumeLayout(false);
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Krypton.Navigator.KryptonNavigator kryptonNavigator1;
        private Krypton.Navigator.KryptonPage kryptonPage1;
        private Data.Transactions.TransactionsGrid transactionsGrid1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem openDatabaseToolStripMenuItem;
        private StatusStrip statusStrip1;
        private ToolStrip toolStrip1;
        private ToolStripMenuItem viewToolStripMenuItem;
        private ToolStripButton toolStripButton1;
        private ToolStripMenuItem iNFOTABLEV1ToolStripMenuItem;
        private ToolStripMenuItem aCCOUNTLISTV1ToolStripMenuItem;
    }
}
