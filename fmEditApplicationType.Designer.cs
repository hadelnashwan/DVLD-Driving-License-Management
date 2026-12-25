namespace DVLD_Project.Application_Types
{
    partial class fmEditApplicationType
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fmEditApplicationType));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lbIDNumber = new System.Windows.Forms.Label();
            this.pictureBTitle = new System.Windows.Forms.PictureBox();
            this.pictureBFees = new System.Windows.Forms.PictureBox();
            this.textbTitle = new System.Windows.Forms.TextBox();
            this.textbFees = new System.Windows.Forms.TextBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBTitle)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBFees)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label1.Location = new System.Drawing.Point(141, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(220, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Update Applicat Type";
            this.label1.UseMnemonic = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(15, 91);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(40, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "ID :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(15, 163);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(58, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "Title :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(11, 237);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(62, 20);
            this.label4.TabIndex = 3;
            this.label4.Text = "Fees :";
            // 
            // lbIDNumber
            // 
            this.lbIDNumber.AutoSize = true;
            this.lbIDNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbIDNumber.Location = new System.Drawing.Point(106, 91);
            this.lbIDNumber.Name = "lbIDNumber";
            this.lbIDNumber.Size = new System.Drawing.Size(19, 20);
            this.lbIDNumber.TabIndex = 4;
            this.lbIDNumber.Text = "?";
            // 
            // pictureBTitle
            // 
            this.pictureBTitle.Image = ((System.Drawing.Image)(resources.GetObject("pictureBTitle.Image")));
            this.pictureBTitle.Location = new System.Drawing.Point(97, 154);
            this.pictureBTitle.Name = "pictureBTitle";
            this.pictureBTitle.Size = new System.Drawing.Size(28, 29);
            this.pictureBTitle.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBTitle.TabIndex = 5;
            this.pictureBTitle.TabStop = false;
            // 
            // pictureBFees
            // 
            this.pictureBFees.Image = ((System.Drawing.Image)(resources.GetObject("pictureBFees.Image")));
            this.pictureBFees.Location = new System.Drawing.Point(97, 228);
            this.pictureBFees.Name = "pictureBFees";
            this.pictureBFees.Size = new System.Drawing.Size(28, 29);
            this.pictureBFees.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBFees.TabIndex = 6;
            this.pictureBFees.TabStop = false;
            // 
            // textbTitle
            // 
            this.textbTitle.Location = new System.Drawing.Point(166, 154);
            this.textbTitle.Multiline = true;
            this.textbTitle.Name = "textbTitle";
            this.textbTitle.Size = new System.Drawing.Size(341, 29);
            this.textbTitle.TabIndex = 7;
            this.textbTitle.Validating += new System.ComponentModel.CancelEventHandler(this.textbTitle_Validating);
            // 
            // textbFees
            // 
            this.textbFees.Location = new System.Drawing.Point(166, 228);
            this.textbFees.Multiline = true;
            this.textbFees.Name = "textbFees";
            this.textbFees.Size = new System.Drawing.Size(340, 29);
            this.textbFees.TabIndex = 8;
            this.textbFees.Validating += new System.ComponentModel.CancelEventHandler(this.textbFees_Validating);
            // 
            // btnClose
            // 
            this.btnClose.Image = ((System.Drawing.Image)(resources.GetObject("btnClose.Image")));
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(205, 284);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(78, 32);
            this.btnClose.TabIndex = 9;
            this.btnClose.Text = "    Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnSave
            // 
            this.btnSave.Image = ((System.Drawing.Image)(resources.GetObject("btnSave.Image")));
            this.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSave.Location = new System.Drawing.Point(365, 284);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(78, 32);
            this.btnSave.TabIndex = 10;
            this.btnSave.Text = "   Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // fmEditApplicationType
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(517, 354);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.textbFees);
            this.Controls.Add(this.textbTitle);
            this.Controls.Add(this.pictureBFees);
            this.Controls.Add(this.pictureBTitle);
            this.Controls.Add(this.lbIDNumber);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "fmEditApplicationType";
            this.Text = "fmEditApplicationType";
            this.Load += new System.EventHandler(this.fmEditApplicationType_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBTitle)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBFees)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lbIDNumber;
        private System.Windows.Forms.PictureBox pictureBTitle;
        private System.Windows.Forms.PictureBox pictureBFees;
        private System.Windows.Forms.TextBox textbTitle;
        private System.Windows.Forms.TextBox textbFees;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}