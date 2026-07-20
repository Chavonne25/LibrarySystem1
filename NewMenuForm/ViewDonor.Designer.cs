namespace ViewDonors
{
    partial class ViewDonorsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ViewDonorsForm));
            this.infoPanel = new System.Windows.Forms.Panel();
            this.btnDonor = new System.Windows.Forms.Button();
            this.txtDonor = new System.Windows.Forms.TextBox();
            this.lblDonor = new System.Windows.Forms.Label();
            this.viewData = new System.Windows.Forms.DataGridView();
            this.btnExit = new System.Windows.Forms.Button();
            this.donorIcon = new System.Windows.Forms.PictureBox();
            this.infoPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.viewData)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.donorIcon)).BeginInit();
            this.SuspendLayout();
            // 
            // infoPanel
            // 
            this.infoPanel.BackColor = System.Drawing.Color.Wheat;
            this.infoPanel.Controls.Add(this.btnDonor);
            this.infoPanel.Controls.Add(this.txtDonor);
            this.infoPanel.Controls.Add(this.lblDonor);
            this.infoPanel.Controls.Add(this.donorIcon);
            this.infoPanel.Location = new System.Drawing.Point(12, 12);
            this.infoPanel.Name = "infoPanel";
            this.infoPanel.Size = new System.Drawing.Size(776, 100);
            this.infoPanel.TabIndex = 0;
            // 
            // btnDonor
            // 
            this.btnDonor.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.btnDonor.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnDonor.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDonor.Location = new System.Drawing.Point(496, 53);
            this.btnDonor.Name = "btnDonor";
            this.btnDonor.Size = new System.Drawing.Size(75, 23);
            this.btnDonor.TabIndex = 3;
            this.btnDonor.Text = "Search";
            this.btnDonor.UseVisualStyleBackColor = false;
            this.btnDonor.Click += new System.EventHandler(this.button1_Click);
            // 
            // txtDonor
            // 
            this.txtDonor.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDonor.Location = new System.Drawing.Point(340, 53);
            this.txtDonor.Name = "txtDonor";
            this.txtDonor.Size = new System.Drawing.Size(150, 26);
            this.txtDonor.TabIndex = 2;
            // 
            // lblDonor
            // 
            this.lblDonor.AutoSize = true;
            this.lblDonor.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDonor.Location = new System.Drawing.Point(362, 32);
            this.lblDonor.Name = "lblDonor";
            this.lblDonor.Size = new System.Drawing.Size(105, 18);
            this.lblDonor.TabIndex = 1;
            this.lblDonor.Text = "Search Donor";
            // 
            // viewData
            // 
            this.viewData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.viewData.Location = new System.Drawing.Point(12, 118);
            this.viewData.Name = "viewData";
            this.viewData.Size = new System.Drawing.Size(776, 220);
            this.viewData.TabIndex = 1;
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.Orange;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnExit.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnExit.Location = new System.Drawing.Point(674, 356);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(114, 60);
            this.btnExit.TabIndex = 4;
            this.btnExit.Text = "Back To Menu";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // donorIcon
            // 
            this.donorIcon.Image = ((System.Drawing.Image)(resources.GetObject("donorIcon.Image")));
            this.donorIcon.Location = new System.Drawing.Point(268, 12);
            this.donorIcon.Name = "donorIcon";
            this.donorIcon.Size = new System.Drawing.Size(66, 68);
            this.donorIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.donorIcon.TabIndex = 0;
            this.donorIcon.TabStop = false;
            // 
            // ViewDonorsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Linen;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.viewData);
            this.Controls.Add(this.infoPanel);
            this.Name = "ViewDonorsForm";
            this.Text = "View Donors";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.infoPanel.ResumeLayout(false);
            this.infoPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.viewData)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.donorIcon)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel infoPanel;
        private System.Windows.Forms.DataGridView viewData;
        private System.Windows.Forms.Button btnDonor;
        private System.Windows.Forms.TextBox txtDonor;
        private System.Windows.Forms.Label lblDonor;
        private System.Windows.Forms.PictureBox donorIcon;
        private System.Windows.Forms.Button btnExit;
    }
}

