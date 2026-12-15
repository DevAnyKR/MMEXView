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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Main));
            kryptonToolStrip1 = new Krypton.Toolkit.KryptonToolStrip();
            menuFile = new Krypton.Toolkit.Utilities.KryptonToolStripMenuItemUACShield();
            openToolStripMenuItem = new ToolStripMenuItem();
            toolRefresh = new ToolStripButton();
            toolStripDropDownButton1 = new ToolStripDropDownButton();
            menuSelectTableACCOUNTLIST_V1 = new ToolStripMenuItem();
            kryptonStatusStrip1 = new Krypton.Toolkit.KryptonStatusStrip();
            kryptonNavigator1 = new Krypton.Navigator.KryptonNavigator();
            kryptonPage1 = new Krypton.Navigator.KryptonPage();
            transactionsGrid1 = new MMEXView.Data.Transactions.TransactionsGrid();
            iNFOTABLEV1ToolStripMenuItem = new ToolStripMenuItem();
            aSSETSV1ToolStripMenuItem = new ToolStripMenuItem();
            kryptonToolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)kryptonNavigator1).BeginInit();
            kryptonNavigator1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)kryptonPage1).BeginInit();
            kryptonPage1.SuspendLayout();
            SuspendLayout();
            // 
            // kryptonToolStrip1
            // 
            kryptonToolStrip1.Font = new Font("Segoe UI", 9F);
            kryptonToolStrip1.Items.AddRange(new ToolStripItem[] { menuFile, toolRefresh, toolStripDropDownButton1 });
            kryptonToolStrip1.Location = new Point(0, 0);
            kryptonToolStrip1.Name = "kryptonToolStrip1";
            kryptonToolStrip1.Size = new Size(1884, 25);
            kryptonToolStrip1.TabIndex = 1;
            kryptonToolStrip1.Text = "kryptonToolStrip1";
            // 
            // menuFile
            // 
            menuFile.DisplayStyle = ToolStripItemDisplayStyle.Text;
            menuFile.DropDownItems.AddRange(new ToolStripItem[] { openToolStripMenuItem });
            menuFile.Image = (Image)resources.GetObject("menuFile.Image");
            menuFile.Name = "menuFile";
            menuFile.Size = new Size(37, 25);
            menuFile.Text = "&File";
            // 
            // openToolStripMenuItem
            // 
            openToolStripMenuItem.Name = "openToolStripMenuItem";
            openToolStripMenuItem.Size = new Size(103, 22);
            openToolStripMenuItem.Text = "&Open";
            openToolStripMenuItem.Click += openToolStripMenuItem_Click;
            // 
            // toolRefresh
            // 
            toolRefresh.Image = Properties.Resources.Refresh_16x;
            toolRefresh.ImageTransparentColor = Color.Magenta;
            toolRefresh.Name = "toolRefresh";
            toolRefresh.Size = new Size(66, 22);
            toolRefresh.Text = "Refresh";
            toolRefresh.Click += toolRefresh_Click;
            // 
            // toolStripDropDownButton1
            // 
            toolStripDropDownButton1.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripDropDownButton1.DropDownItems.AddRange(new ToolStripItem[] { iNFOTABLEV1ToolStripMenuItem, menuSelectTableACCOUNTLIST_V1, aSSETSV1ToolStripMenuItem });
            toolStripDropDownButton1.Image = (Image)resources.GetObject("toolStripDropDownButton1.Image");
            toolStripDropDownButton1.ImageTransparentColor = Color.Magenta;
            toolStripDropDownButton1.Name = "toolStripDropDownButton1";
            toolStripDropDownButton1.Size = new Size(48, 22);
            toolStripDropDownButton1.Text = "Table";
            // 
            // menuSelectTableACCOUNTLIST_V1
            // 
            menuSelectTableACCOUNTLIST_V1.Name = "menuSelectTableACCOUNTLIST_V1";
            menuSelectTableACCOUNTLIST_V1.Size = new Size(180, 22);
            menuSelectTableACCOUNTLIST_V1.Text = "ACCOUNTLIST_V1";
            menuSelectTableACCOUNTLIST_V1.Click += menuSelectTableACCOUNTLIST_V1_Click;
            // 
            // kryptonStatusStrip1
            // 
            kryptonStatusStrip1.Font = new Font("Segoe UI", 9F);
            kryptonStatusStrip1.Location = new Point(0, 773);
            kryptonStatusStrip1.Name = "kryptonStatusStrip1";
            kryptonStatusStrip1.RenderMode = ToolStripRenderMode.ManagerRenderMode;
            kryptonStatusStrip1.Size = new Size(1884, 22);
            kryptonStatusStrip1.TabIndex = 4;
            kryptonStatusStrip1.Text = "kryptonStatusStrip1";
            // 
            // kryptonNavigator1
            // 
            kryptonNavigator1.Button.CloseButtonDisplay = Krypton.Navigator.ButtonDisplay.ShowDisabled;
            kryptonNavigator1.Dock = DockStyle.Fill;
            kryptonNavigator1.Location = new Point(0, 25);
            kryptonNavigator1.Pages.AddRange(new Krypton.Navigator.KryptonPage[] { kryptonPage1 });
            kryptonNavigator1.SelectedIndex = 0;
            kryptonNavigator1.Size = new Size(1884, 748);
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
            kryptonPage1.Size = new Size(1882, 721);
            kryptonPage1.Text = "kryptonPage1";
            kryptonPage1.ToolTipTitle = "Page ToolTip";
            kryptonPage1.UniqueName = "4a5328823aeb42f9b24d72ab6338b4c8";
            // 
            // transactionsGrid1
            // 
            transactionsGrid1.Dock = DockStyle.Fill;
            transactionsGrid1.Location = new Point(0, 0);
            transactionsGrid1.Name = "transactionsGrid1";
            transactionsGrid1.Size = new Size(1882, 721);
            transactionsGrid1.TabIndex = 0;
            // 
            // iNFOTABLEV1ToolStripMenuItem
            // 
            iNFOTABLEV1ToolStripMenuItem.Name = "iNFOTABLEV1ToolStripMenuItem";
            iNFOTABLEV1ToolStripMenuItem.Size = new Size(180, 22);
            iNFOTABLEV1ToolStripMenuItem.Text = "INFOTABLE_V1";
            iNFOTABLEV1ToolStripMenuItem.Click += menuSelectTableINFOTABLE_V1_Click;
            // 
            // aSSETSV1ToolStripMenuItem
            // 
            aSSETSV1ToolStripMenuItem.Enabled = false;
            aSSETSV1ToolStripMenuItem.Name = "aSSETSV1ToolStripMenuItem";
            aSSETSV1ToolStripMenuItem.Size = new Size(180, 22);
            aSSETSV1ToolStripMenuItem.Text = "ASSETS_V1";
            // 
            // Main
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1884, 795);
            Controls.Add(kryptonNavigator1);
            Controls.Add(kryptonStatusStrip1);
            Controls.Add(kryptonToolStrip1);
            Name = "Main";
            Text = "MMEX Viewer";
            TransparencyKey = Color.Empty;
            Load += Main_Load;
            kryptonToolStrip1.ResumeLayout(false);
            kryptonToolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)kryptonNavigator1).EndInit();
            kryptonNavigator1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)kryptonPage1).EndInit();
            kryptonPage1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Krypton.Toolkit.KryptonToolStrip kryptonToolStrip1;
        private Krypton.Toolkit.Utilities.KryptonToolStripMenuItemUACShield menuFile;
        private ToolStripMenuItem openToolStripMenuItem;
        private Krypton.Toolkit.KryptonStatusStrip kryptonStatusStrip1;
        private Krypton.Navigator.KryptonNavigator kryptonNavigator1;
        private Krypton.Navigator.KryptonPage kryptonPage1;
        private Data.Transactions.TransactionsGrid transactionsGrid1;
        private ToolStripButton toolRefresh;
        private ToolStripDropDownButton toolStripDropDownButton1;
        private ToolStripMenuItem menuSelectTableACCOUNTLIST_V1;
        private ToolStripMenuItem iNFOTABLEV1ToolStripMenuItem;
        private ToolStripMenuItem aSSETSV1ToolStripMenuItem;
    }
}
