namespace PKE_Labor03
{
    partial class Form1
    {
        private System.Windows.Forms.WebBrowser webBrowser1;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton btnNavigate;
        private System.Windows.Forms.ToolStripButton btnBack;
        private System.Windows.Forms.ToolStripButton btnForward;
        private System.Windows.Forms.ToolStripButton btnHome;
        private System.Windows.Forms.ToolStripTextBox txtUrl;
        private System.Windows.Forms.ToolStripComboBox cmbBlockedWords;
        private System.Windows.Forms.ToolStripTextBox txtAddKeyword;
        private System.Windows.Forms.ToolStripButton btnAddKeyword;

        private System.ComponentModel.IContainer components = null;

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
            this.webBrowser1 = new System.Windows.Forms.WebBrowser();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.btnBack = new System.Windows.Forms.ToolStripButton();
            this.btnForward = new System.Windows.Forms.ToolStripButton();
            this.btnHome = new System.Windows.Forms.ToolStripButton();
            this.btnNavigate = new System.Windows.Forms.ToolStripButton();
            this.txtUrl = new System.Windows.Forms.ToolStripTextBox();
            this.cmbBlockedWords = new System.Windows.Forms.ToolStripComboBox();
            this.txtAddKeyword = new System.Windows.Forms.ToolStripTextBox();
            this.btnAddKeyword = new System.Windows.Forms.ToolStripButton();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // webBrowser1
            // 
            this.webBrowser1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.webBrowser1.Location = new System.Drawing.Point(0, 28);
            this.webBrowser1.MinimumSize = new System.Drawing.Size(20, 20);
            this.webBrowser1.Name = "webBrowser1";
            this.webBrowser1.Size = new System.Drawing.Size(986, 422);
            this.webBrowser1.TabIndex = 0;
            this.webBrowser1.DocumentCompleted += new System.Windows.Forms.WebBrowserDocumentCompletedEventHandler(this.webBrowser1_DocumentCompleted);
            // 
            // toolStrip1
            // 
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnBack,
            this.btnForward,
            this.btnHome,
            this.btnNavigate,
            this.txtUrl,
            this.cmbBlockedWords,
            this.txtAddKeyword,
            this.btnAddKeyword});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(986, 28);
            this.toolStrip1.TabIndex = 1;
            // 
            // btnBack
            // 
            this.btnBack.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(29, 25);
            this.btnBack.Text = "←";
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // btnForward
            // 
            this.btnForward.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnForward.Name = "btnForward";
            this.btnForward.Size = new System.Drawing.Size(29, 25);
            this.btnForward.Text = "→";
            this.btnForward.Click += new System.EventHandler(this.btnForward_Click);
            // 
            // btnHome
            // 
            this.btnHome.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(29, 25);
            this.btnHome.Text = "⌂";
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            // 
            // btnNavigate
            // 
            this.btnNavigate.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnNavigate.Name = "btnNavigate";
            this.btnNavigate.Size = new System.Drawing.Size(106, 25);
            this.btnNavigate.Text = "Navigate (Go)";
            this.btnNavigate.Click += new System.EventHandler(this.btnNavigate_Click);
            // 
            // txtUrl
            // 
            this.txtUrl.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtUrl.Name = "txtUrl";
            this.txtUrl.Size = new System.Drawing.Size(300, 28);
            // 
            // cmbBlockedWords
            // 
            this.cmbBlockedWords.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBlockedWords.Name = "cmbBlockedWords";
            this.cmbBlockedWords.Size = new System.Drawing.Size(150, 28);
            // 
            // txtAddKeyword
            // 
            this.txtAddKeyword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtAddKeyword.Name = "txtAddKeyword";
            this.txtAddKeyword.Size = new System.Drawing.Size(100, 28);
            this.txtAddKeyword.ToolTipText = "Új kulcsszó hozzáadása";
            // 
            // btnAddKeyword
            // 
            this.btnAddKeyword.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnAddKeyword.Name = "btnAddKeyword";
            this.btnAddKeyword.Size = new System.Drawing.Size(282, 25);
            this.btnAddKeyword.Text = "Add a keyword to block it in the browser";
            this.btnAddKeyword.Click += new System.EventHandler(this.btnAddKeyword_Click);
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(986, 450);
            this.Controls.Add(this.webBrowser1);
            this.Controls.Add(this.toolStrip1);
            this.Name = "Form1";
            this.Text = "Web Browser";
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion
    }
}