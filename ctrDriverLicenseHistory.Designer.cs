namespace DVLD_Project.License
{
    partial class ctrDriverLicenseHistory
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ctrDriverLicenseHistory));
            this.dbDriverLicense = new System.Windows.Forms.GroupBox();
            this.tabCDriverLicense = new System.Windows.Forms.TabControl();
            this.CMSInernatonalDrivingLicense = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.internatonalDrivingLicenseToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.tabPLocal = new System.Windows.Forms.TabPage();
            this.CMSLocalDrivingLicense = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.LocalDrivingLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.label1 = new System.Windows.Forms.Label();
            this.lbNumberOfRecords = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dgvLocal = new System.Windows.Forms.DataGridView();
            this.tabPInternational = new System.Windows.Forms.TabPage();
            this.label3 = new System.Windows.Forms.Label();
            this.lbNumberOdRecords = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.dgvInternatonalLicense = new System.Windows.Forms.DataGridView();
            this.dbDriverLicense.SuspendLayout();
            this.tabCDriverLicense.SuspendLayout();
            this.CMSInernatonalDrivingLicense.SuspendLayout();
            this.tabPLocal.SuspendLayout();
            this.CMSLocalDrivingLicense.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLocal)).BeginInit();
            this.tabPInternational.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInternatonalLicense)).BeginInit();
            this.SuspendLayout();
            // 
            // dbDriverLicense
            // 
            this.dbDriverLicense.Controls.Add(this.tabCDriverLicense);
            this.dbDriverLicense.Location = new System.Drawing.Point(15, 15);
            this.dbDriverLicense.Name = "dbDriverLicense";
            this.dbDriverLicense.Size = new System.Drawing.Size(1108, 351);
            this.dbDriverLicense.TabIndex = 4;
            this.dbDriverLicense.TabStop = false;
            this.dbDriverLicense.Text = "Driver License";
            // 
            // tabCDriverLicense
            // 
            this.tabCDriverLicense.ContextMenuStrip = this.CMSInernatonalDrivingLicense;
            this.tabCDriverLicense.Controls.Add(this.tabPLocal);
            this.tabCDriverLicense.Controls.Add(this.tabPInternational);
            this.tabCDriverLicense.Location = new System.Drawing.Point(22, 40);
            this.tabCDriverLicense.Name = "tabCDriverLicense";
            this.tabCDriverLicense.SelectedIndex = 0;
            this.tabCDriverLicense.Size = new System.Drawing.Size(1080, 285);
            this.tabCDriverLicense.TabIndex = 0;
            // 
            // CMSInernatonalDrivingLicense
            // 
            this.CMSInernatonalDrivingLicense.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.CMSInernatonalDrivingLicense.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.internatonalDrivingLicenseToolStripMenuItem1});
            this.CMSInernatonalDrivingLicense.Name = "CMSInernatonalDrivingLicense";
            this.CMSInernatonalDrivingLicense.Size = new System.Drawing.Size(201, 30);
            // 
            // internatonalDrivingLicenseToolStripMenuItem1
            // 
            this.internatonalDrivingLicenseToolStripMenuItem1.Image = ((System.Drawing.Image)(resources.GetObject("internatonalDrivingLicenseToolStripMenuItem1.Image")));
            this.internatonalDrivingLicenseToolStripMenuItem1.Name = "internatonalDrivingLicenseToolStripMenuItem1";
            this.internatonalDrivingLicenseToolStripMenuItem1.Size = new System.Drawing.Size(200, 26);
            this.internatonalDrivingLicenseToolStripMenuItem1.Text = "Show License Info";
            this.internatonalDrivingLicenseToolStripMenuItem1.Click += new System.EventHandler(this.internatonalDrivingLicenseToolStripMenuItem1_Click);
            // 
            // tabPLocal
            // 
            this.tabPLocal.ContextMenuStrip = this.CMSLocalDrivingLicense;
            this.tabPLocal.Controls.Add(this.label1);
            this.tabPLocal.Controls.Add(this.lbNumberOfRecords);
            this.tabPLocal.Controls.Add(this.label2);
            this.tabPLocal.Controls.Add(this.dgvLocal);
            this.tabPLocal.Location = new System.Drawing.Point(4, 25);
            this.tabPLocal.Name = "tabPLocal";
            this.tabPLocal.Padding = new System.Windows.Forms.Padding(3);
            this.tabPLocal.Size = new System.Drawing.Size(1072, 256);
            this.tabPLocal.TabIndex = 0;
            this.tabPLocal.Text = "Local";
            this.tabPLocal.UseVisualStyleBackColor = true;
            // 
            // CMSLocalDrivingLicense
            // 
            this.CMSLocalDrivingLicense.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.CMSLocalDrivingLicense.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.LocalDrivingLicenseToolStripMenuItem});
            this.CMSLocalDrivingLicense.Name = "CMSLocalDrivingLicense";
            this.CMSLocalDrivingLicense.Size = new System.Drawing.Size(215, 58);
            // 
            // LocalDrivingLicenseToolStripMenuItem
            // 
            this.LocalDrivingLicenseToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("LocalDrivingLicenseToolStripMenuItem.Image")));
            this.LocalDrivingLicenseToolStripMenuItem.Name = "LocalDrivingLicenseToolStripMenuItem";
            this.LocalDrivingLicenseToolStripMenuItem.Size = new System.Drawing.Size(214, 26);
            this.LocalDrivingLicenseToolStripMenuItem.Text = "Show License Info";
            this.LocalDrivingLicenseToolStripMenuItem.Click += new System.EventHandler(this.LocalDrivingLicenseToolStripMenuItem_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(20, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(167, 18);
            this.label1.TabIndex = 3;
            this.label1.Text = "Local driving History:";
            // 
            // lbNumberOfRecords
            // 
            this.lbNumberOfRecords.AutoSize = true;
            this.lbNumberOfRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbNumberOfRecords.Location = new System.Drawing.Point(112, 224);
            this.lbNumberOfRecords.Name = "lbNumberOfRecords";
            this.lbNumberOfRecords.Size = new System.Drawing.Size(17, 18);
            this.lbNumberOfRecords.TabIndex = 2;
            this.lbNumberOfRecords.Text = "?";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(20, 224);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(86, 18);
            this.label2.TabIndex = 1;
            this.label2.Text = "#Records:";
            // 
            // dgvLocal
            // 
            this.dgvLocal.AllowUserToAddRows = false;
            this.dgvLocal.AllowUserToDeleteRows = false;
            this.dgvLocal.AllowUserToOrderColumns = true;
            this.dgvLocal.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvLocal.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLocal.Location = new System.Drawing.Point(23, 50);
            this.dgvLocal.Name = "dgvLocal";
            this.dgvLocal.ReadOnly = true;
            this.dgvLocal.RowHeadersWidth = 51;
            this.dgvLocal.RowTemplate.Height = 24;
            this.dgvLocal.Size = new System.Drawing.Size(1021, 146);
            this.dgvLocal.TabIndex = 0;
            // 
            // tabPInternational
            // 
            this.tabPInternational.Controls.Add(this.label3);
            this.tabPInternational.Controls.Add(this.lbNumberOdRecords);
            this.tabPInternational.Controls.Add(this.label5);
            this.tabPInternational.Controls.Add(this.dgvInternatonalLicense);
            this.tabPInternational.Location = new System.Drawing.Point(4, 25);
            this.tabPInternational.Name = "tabPInternational";
            this.tabPInternational.Padding = new System.Windows.Forms.Padding(3);
            this.tabPInternational.Size = new System.Drawing.Size(1072, 256);
            this.tabPInternational.TabIndex = 1;
            this.tabPInternational.Text = "International";
            this.tabPInternational.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(24, 15);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(277, 18);
            this.label3.TabIndex = 7;
            this.label3.Text = "Internatonal driving License History:";
            // 
            // lbNumberOdRecords
            // 
            this.lbNumberOdRecords.AutoSize = true;
            this.lbNumberOdRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbNumberOdRecords.Location = new System.Drawing.Point(116, 223);
            this.lbNumberOdRecords.Name = "lbNumberOdRecords";
            this.lbNumberOdRecords.Size = new System.Drawing.Size(17, 18);
            this.lbNumberOdRecords.TabIndex = 6;
            this.lbNumberOdRecords.Text = "?";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(24, 223);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(86, 18);
            this.label5.TabIndex = 5;
            this.label5.Text = "#Records:";
            // 
            // dgvInternatonalLicense
            // 
            this.dgvInternatonalLicense.AllowUserToAddRows = false;
            this.dgvInternatonalLicense.AllowUserToDeleteRows = false;
            this.dgvInternatonalLicense.AllowUserToOrderColumns = true;
            this.dgvInternatonalLicense.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvInternatonalLicense.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInternatonalLicense.Location = new System.Drawing.Point(27, 49);
            this.dgvInternatonalLicense.Name = "dgvInternatonalLicense";
            this.dgvInternatonalLicense.ReadOnly = true;
            this.dgvInternatonalLicense.RowHeadersWidth = 51;
            this.dgvInternatonalLicense.RowTemplate.Height = 24;
            this.dgvInternatonalLicense.Size = new System.Drawing.Size(1021, 146);
            this.dgvInternatonalLicense.TabIndex = 4;
            // 
            // ctrDriverLicenseHistory
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.dbDriverLicense);
            this.Name = "ctrDriverLicenseHistory";
            this.Size = new System.Drawing.Size(1145, 395);
            this.Load += new System.EventHandler(this.ctrDriverLicenseHistory_Load);
            this.dbDriverLicense.ResumeLayout(false);
            this.tabCDriverLicense.ResumeLayout(false);
            this.CMSInernatonalDrivingLicense.ResumeLayout(false);
            this.tabPLocal.ResumeLayout(false);
            this.tabPLocal.PerformLayout();
            this.CMSLocalDrivingLicense.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLocal)).EndInit();
            this.tabPInternational.ResumeLayout(false);
            this.tabPInternational.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInternatonalLicense)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox dbDriverLicense;
        private System.Windows.Forms.TabControl tabCDriverLicense;
        private System.Windows.Forms.TabPage tabPLocal;
        private System.Windows.Forms.Label lbNumberOfRecords;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dgvLocal;
        private System.Windows.Forms.TabPage tabPInternational;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lbNumberOdRecords;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DataGridView dgvInternatonalLicense;
        private System.Windows.Forms.ContextMenuStrip CMSLocalDrivingLicense;
        private System.Windows.Forms.ContextMenuStrip CMSInernatonalDrivingLicense;
        private System.Windows.Forms.ToolStripMenuItem internatonalDrivingLicenseToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem LocalDrivingLicenseToolStripMenuItem;
    }
}
