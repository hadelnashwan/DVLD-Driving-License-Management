namespace DVLD_Project.Application_Types
{
    partial class fmListApplicationType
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fmListApplicationType));
            this.picboxApplicationType = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGVApplicationType = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.lbNumberOfRecords = new System.Windows.Forms.Label();
            this.contaextMenuApplicationType = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.editApplicationTypeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.picboxApplicationType)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGVApplicationType)).BeginInit();
            this.contaextMenuApplicationType.SuspendLayout();
            this.SuspendLayout();
            // 
            // picboxApplicationType
            // 
            this.picboxApplicationType.Image = ((System.Drawing.Image)(resources.GetObject("picboxApplicationType.Image")));
            this.picboxApplicationType.Location = new System.Drawing.Point(317, 12);
            this.picboxApplicationType.Name = "picboxApplicationType";
            this.picboxApplicationType.Size = new System.Drawing.Size(162, 140);
            this.picboxApplicationType.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picboxApplicationType.TabIndex = 0;
            this.picboxApplicationType.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label1.Location = new System.Drawing.Point(265, 165);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(258, 25);
            this.label1.TabIndex = 1;
            this.label1.Text = "Manage Application Type";
            // 
            // dataGVApplicationType
            // 
            this.dataGVApplicationType.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dataGVApplicationType.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGVApplicationType.Location = new System.Drawing.Point(25, 202);
            this.dataGVApplicationType.Name = "dataGVApplicationType";
            this.dataGVApplicationType.RowHeadersWidth = 51;
            this.dataGVApplicationType.RowTemplate.Height = 24;
            this.dataGVApplicationType.Size = new System.Drawing.Size(747, 280);
            this.dataGVApplicationType.TabIndex = 2;
            this.dataGVApplicationType.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGVApplicationType_CellContentClick);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(22, 508);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(77, 18);
            this.label2.TabIndex = 3;
            this.label2.Text = "#Record:";
            // 
            // btnClose
            // 
            this.btnClose.Image = ((System.Drawing.Image)(resources.GetObject("btnClose.Image")));
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(697, 501);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 30);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "   Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lbNumberOfRecords
            // 
            this.lbNumberOfRecords.AutoSize = true;
            this.lbNumberOfRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbNumberOfRecords.Location = new System.Drawing.Point(115, 510);
            this.lbNumberOfRecords.Name = "lbNumberOfRecords";
            this.lbNumberOfRecords.Size = new System.Drawing.Size(17, 18);
            this.lbNumberOfRecords.TabIndex = 5;
            this.lbNumberOfRecords.Text = "?";
            // 
            // contaextMenuApplicationType
            // 
            this.contaextMenuApplicationType.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contaextMenuApplicationType.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.editApplicationTypeToolStripMenuItem});
            this.contaextMenuApplicationType.Name = "contaextMenuApplicationType";
            this.contaextMenuApplicationType.Size = new System.Drawing.Size(225, 30);
            // 
            // editApplicationTypeToolStripMenuItem
            // 
            this.editApplicationTypeToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("editApplicationTypeToolStripMenuItem.Image")));
            this.editApplicationTypeToolStripMenuItem.Name = "editApplicationTypeToolStripMenuItem";
            this.editApplicationTypeToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.editApplicationTypeToolStripMenuItem.Text = "Edit Application Type";
            this.editApplicationTypeToolStripMenuItem.Click += new System.EventHandler(this.editApplicationTypeToolStripMenuItem_Click);
            // 
            // fmListApplicationType
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 543);
            this.ContextMenuStrip = this.contaextMenuApplicationType;
            this.Controls.Add(this.lbNumberOfRecords);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dataGVApplicationType);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.picboxApplicationType);
            this.Name = "fmListApplicationType";
            this.Text = "fmListApplicationType";
            this.Load += new System.EventHandler(this.fmListApplicationType_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picboxApplicationType)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGVApplicationType)).EndInit();
            this.contaextMenuApplicationType.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox picboxApplicationType;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataGVApplicationType;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lbNumberOfRecords;
        private System.Windows.Forms.ContextMenuStrip contaextMenuApplicationType;
        private System.Windows.Forms.ToolStripMenuItem editApplicationTypeToolStripMenuItem;
    }
}