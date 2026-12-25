namespace DVLD_Project.License
{
    partial class fmShowLicenseHisotry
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fmShowLicenseHisotry));
            this.label1 = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.ctrDriverLicenseHistory1 = new DVLD_Project.License.ctrDriverLicenseHistory();
            this.ucPersonInfoCardWithFilter1 = new DVLD_Project.People.Controls.ucPersonInfoCardWithFilter();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label1.Location = new System.Drawing.Point(475, 33);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(192, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "License History";
            // 
            // btnClose
            // 
            this.btnClose.Image = ((System.Drawing.Image)(resources.GetObject("btnClose.Image")));
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(1059, 963);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 38);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "    Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(12, 142);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(160, 133);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // ctrDriverLicenseHistory1
            // 
            this.ctrDriverLicenseHistory1.AutoScroll = true;
            this.ctrDriverLicenseHistory1.Location = new System.Drawing.Point(12, 562);
            this.ctrDriverLicenseHistory1.Name = "ctrDriverLicenseHistory1";
            this.ctrDriverLicenseHistory1.Size = new System.Drawing.Size(1145, 395);
            this.ctrDriverLicenseHistory1.TabIndex = 5;
            // 
            // ucPersonInfoCardWithFilter1
            // 
            this.ucPersonInfoCardWithFilter1.FilterEnabled = true;
            this.ucPersonInfoCardWithFilter1.Location = new System.Drawing.Point(178, 65);
            this.ucPersonInfoCardWithFilter1.Name = "ucPersonInfoCardWithFilter1";
            this.ucPersonInfoCardWithFilter1.ShowAddPerson = true;
            this.ucPersonInfoCardWithFilter1.Size = new System.Drawing.Size(956, 505);
            this.ucPersonInfoCardWithFilter1.TabIndex = 2;
            this.ucPersonInfoCardWithFilter1.OnPersonSelected += new System.Action<int>(this.ucPersonInfoCardWithFilter1_OnPersonSelected);
            // 
            // fmShowLicenseHisotry
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1164, 1013);
            this.Controls.Add(this.ctrDriverLicenseHistory1);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.ucPersonInfoCardWithFilter1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label1);
            this.Name = "fmShowLicenseHisotry";
            this.Text = "fmShowLicenseHisotry";
            this.Load += new System.EventHandler(this.fmShowLicenseHisotry_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private People.Controls.ucPersonInfoCardWithFilter ucPersonInfoCardWithFilter1;
        private System.Windows.Forms.Button btnClose;
        private ctrDriverLicenseHistory ctrDriverLicenseHistory1;
    }
}