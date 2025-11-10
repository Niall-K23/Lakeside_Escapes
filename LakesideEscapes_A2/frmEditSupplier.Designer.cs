
namespace LakesideEscapes_A2
{
    partial class frmEditSupplier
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmEditSupplier));
            this.mnu1 = new System.Windows.Forms.MenuStrip();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lblTitle = new System.Windows.Forms.Label();
            this.dgvSupplier = new System.Windows.Forms.DataGridView();
            this.txtSupplierID = new System.Windows.Forms.TextBox();
            this.txtSupplierName = new System.Windows.Forms.TextBox();
            this.txtSupplierAddress1 = new System.Windows.Forms.TextBox();
            this.txtSupplierAddress2 = new System.Windows.Forms.TextBox();
            this.txtSupplierEmail = new System.Windows.Forms.TextBox();
            this.txtSupplierPostcode = new System.Windows.Forms.TextBox();
            this.txtSupplierTelephoneNo = new System.Windows.Forms.TextBox();
            this.lblSupplierID = new System.Windows.Forms.Label();
            this.lblSupplierName = new System.Windows.Forms.Label();
            this.lblSupplierAddress1 = new System.Windows.Forms.Label();
            this.lblSupplierAddress2 = new System.Windows.Forms.Label();
            this.lblSupplierPostcode = new System.Windows.Forms.Label();
            this.lblSupplierEmail = new System.Windows.Forms.Label();
            this.lblSupplierTelephoneNo = new System.Windows.Forms.Label();
            this.btnDelete = new System.Windows.Forms.Button();
            this.mnu1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSupplier)).BeginInit();
            this.SuspendLayout();
            // 
            // mnu1
            // 
            this.mnu1.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mnu1.ImageScalingSize = new System.Drawing.Size(50, 50);
            this.mnu1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.exitToolStripMenuItem});
            this.mnu1.Location = new System.Drawing.Point(0, 0);
            this.mnu1.Name = "mnu1";
            this.mnu1.Padding = new System.Windows.Forms.Padding(4, 2, 0, 2);
            this.mnu1.Size = new System.Drawing.Size(1115, 58);
            this.mnu1.TabIndex = 3;
            this.mnu1.Text = "menuStrip1";
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.exitToolStripMenuItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.exitToolStripMenuItem.Font = new System.Drawing.Font("Bodoni MT", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.exitToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("exitToolStripMenuItem.Image")));
            this.exitToolStripMenuItem.ImageAlign = System.Drawing.ContentAlignment.BottomRight;
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(62, 54);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Bodoni MT", 24F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblTitle.Location = new System.Drawing.Point(46, 79);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(253, 38);
            this.lblTitle.TabIndex = 4;
            this.lblTitle.Text = "Add/Edit Supplier";
            // 
            // dgvSupplier
            // 
            this.dgvSupplier.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSupplier.Location = new System.Drawing.Point(638, 134);
            this.dgvSupplier.Name = "dgvSupplier";
            this.dgvSupplier.Size = new System.Drawing.Size(465, 443);
            this.dgvSupplier.TabIndex = 5;
            // 
            // txtSupplierID
            // 
            this.txtSupplierID.Font = new System.Drawing.Font("Bodoni MT", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSupplierID.Location = new System.Drawing.Point(294, 160);
            this.txtSupplierID.Name = "txtSupplierID";
            this.txtSupplierID.Size = new System.Drawing.Size(281, 40);
            this.txtSupplierID.TabIndex = 6;
            // 
            // txtSupplierName
            // 
            this.txtSupplierName.Font = new System.Drawing.Font("Bodoni MT", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSupplierName.Location = new System.Drawing.Point(294, 226);
            this.txtSupplierName.Name = "txtSupplierName";
            this.txtSupplierName.Size = new System.Drawing.Size(281, 40);
            this.txtSupplierName.TabIndex = 8;
            // 
            // txtSupplierAddress1
            // 
            this.txtSupplierAddress1.Font = new System.Drawing.Font("Bodoni MT", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSupplierAddress1.Location = new System.Drawing.Point(294, 295);
            this.txtSupplierAddress1.Name = "txtSupplierAddress1";
            this.txtSupplierAddress1.Size = new System.Drawing.Size(281, 40);
            this.txtSupplierAddress1.TabIndex = 9;
            // 
            // txtSupplierAddress2
            // 
            this.txtSupplierAddress2.Font = new System.Drawing.Font("Bodoni MT", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSupplierAddress2.Location = new System.Drawing.Point(294, 364);
            this.txtSupplierAddress2.Name = "txtSupplierAddress2";
            this.txtSupplierAddress2.Size = new System.Drawing.Size(281, 40);
            this.txtSupplierAddress2.TabIndex = 10;
            // 
            // txtSupplierEmail
            // 
            this.txtSupplierEmail.Font = new System.Drawing.Font("Bodoni MT", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSupplierEmail.Location = new System.Drawing.Point(294, 513);
            this.txtSupplierEmail.Name = "txtSupplierEmail";
            this.txtSupplierEmail.Size = new System.Drawing.Size(281, 40);
            this.txtSupplierEmail.TabIndex = 11;
            // 
            // txtSupplierPostcode
            // 
            this.txtSupplierPostcode.Font = new System.Drawing.Font("Bodoni MT", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSupplierPostcode.Location = new System.Drawing.Point(294, 442);
            this.txtSupplierPostcode.Name = "txtSupplierPostcode";
            this.txtSupplierPostcode.Size = new System.Drawing.Size(281, 40);
            this.txtSupplierPostcode.TabIndex = 12;
            // 
            // txtSupplierTelephoneNo
            // 
            this.txtSupplierTelephoneNo.Font = new System.Drawing.Font("Bodoni MT", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSupplierTelephoneNo.Location = new System.Drawing.Point(294, 581);
            this.txtSupplierTelephoneNo.Name = "txtSupplierTelephoneNo";
            this.txtSupplierTelephoneNo.Size = new System.Drawing.Size(281, 40);
            this.txtSupplierTelephoneNo.TabIndex = 13;
            // 
            // lblSupplierID
            // 
            this.lblSupplierID.AutoSize = true;
            this.lblSupplierID.Font = new System.Drawing.Font("Bodoni MT", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSupplierID.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblSupplierID.Location = new System.Drawing.Point(134, 163);
            this.lblSupplierID.Name = "lblSupplierID";
            this.lblSupplierID.Size = new System.Drawing.Size(160, 32);
            this.lblSupplierID.TabIndex = 14;
            this.lblSupplierID.Text = "Supplier ID:";
            // 
            // lblSupplierName
            // 
            this.lblSupplierName.AutoSize = true;
            this.lblSupplierName.Font = new System.Drawing.Font("Bodoni MT", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSupplierName.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblSupplierName.Location = new System.Drawing.Point(99, 229);
            this.lblSupplierName.Name = "lblSupplierName";
            this.lblSupplierName.Size = new System.Drawing.Size(195, 32);
            this.lblSupplierName.TabIndex = 15;
            this.lblSupplierName.Text = "Supplier Name:";
            // 
            // lblSupplierAddress1
            // 
            this.lblSupplierAddress1.AutoSize = true;
            this.lblSupplierAddress1.Font = new System.Drawing.Font("Bodoni MT", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSupplierAddress1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblSupplierAddress1.Location = new System.Drawing.Point(58, 298);
            this.lblSupplierAddress1.Name = "lblSupplierAddress1";
            this.lblSupplierAddress1.Size = new System.Drawing.Size(236, 32);
            this.lblSupplierAddress1.TabIndex = 16;
            this.lblSupplierAddress1.Text = "Supplier Address 1:";
            // 
            // lblSupplierAddress2
            // 
            this.lblSupplierAddress2.AutoSize = true;
            this.lblSupplierAddress2.Font = new System.Drawing.Font("Bodoni MT", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSupplierAddress2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblSupplierAddress2.Location = new System.Drawing.Point(58, 367);
            this.lblSupplierAddress2.Name = "lblSupplierAddress2";
            this.lblSupplierAddress2.Size = new System.Drawing.Size(236, 32);
            this.lblSupplierAddress2.TabIndex = 17;
            this.lblSupplierAddress2.Text = "Supplier Address 2:";
            // 
            // lblSupplierPostcode
            // 
            this.lblSupplierPostcode.AutoSize = true;
            this.lblSupplierPostcode.Font = new System.Drawing.Font("Bodoni MT", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSupplierPostcode.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblSupplierPostcode.Location = new System.Drawing.Point(65, 445);
            this.lblSupplierPostcode.Name = "lblSupplierPostcode";
            this.lblSupplierPostcode.Size = new System.Drawing.Size(229, 32);
            this.lblSupplierPostcode.TabIndex = 18;
            this.lblSupplierPostcode.Text = "Supplier Postcode:";
            // 
            // lblSupplierEmail
            // 
            this.lblSupplierEmail.AutoSize = true;
            this.lblSupplierEmail.Font = new System.Drawing.Font("Bodoni MT", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSupplierEmail.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblSupplierEmail.Location = new System.Drawing.Point(97, 516);
            this.lblSupplierEmail.Name = "lblSupplierEmail";
            this.lblSupplierEmail.Size = new System.Drawing.Size(197, 32);
            this.lblSupplierEmail.TabIndex = 19;
            this.lblSupplierEmail.Text = "Supplier Email:";
            // 
            // lblSupplierTelephoneNo
            // 
            this.lblSupplierTelephoneNo.AutoSize = true;
            this.lblSupplierTelephoneNo.Font = new System.Drawing.Font("Bodoni MT", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSupplierTelephoneNo.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblSupplierTelephoneNo.Location = new System.Drawing.Point(7, 584);
            this.lblSupplierTelephoneNo.Name = "lblSupplierTelephoneNo";
            this.lblSupplierTelephoneNo.Size = new System.Drawing.Size(287, 32);
            this.lblSupplierTelephoneNo.TabIndex = 20;
            this.lblSupplierTelephoneNo.Text = "Supplier Telephone No:";
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.Firebrick;
            this.btnDelete.Font = new System.Drawing.Font("Bodoni MT", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.btnDelete.Location = new System.Drawing.Point(839, 584);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(263, 73);
            this.btnDelete.TabIndex = 21;
            this.btnDelete.Text = "Delete a Supplier";
            this.btnDelete.UseVisualStyleBackColor = false;
            // 
            // frmEditSupplier
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1115, 669);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.lblSupplierTelephoneNo);
            this.Controls.Add(this.lblSupplierEmail);
            this.Controls.Add(this.lblSupplierPostcode);
            this.Controls.Add(this.lblSupplierAddress2);
            this.Controls.Add(this.lblSupplierAddress1);
            this.Controls.Add(this.lblSupplierName);
            this.Controls.Add(this.lblSupplierID);
            this.Controls.Add(this.txtSupplierTelephoneNo);
            this.Controls.Add(this.txtSupplierPostcode);
            this.Controls.Add(this.txtSupplierEmail);
            this.Controls.Add(this.txtSupplierAddress2);
            this.Controls.Add(this.txtSupplierAddress1);
            this.Controls.Add(this.txtSupplierName);
            this.Controls.Add(this.txtSupplierID);
            this.Controls.Add(this.dgvSupplier);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.mnu1);
            this.Name = "frmEditSupplier";
            this.Text = "frmEditSupplier";
            this.Load += new System.EventHandler(this.frmEditSupplier_Load);
            this.mnu1.ResumeLayout(false);
            this.mnu1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSupplier)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip mnu1;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridView dgvSupplier;
        private System.Windows.Forms.TextBox txtSupplierID;
        private System.Windows.Forms.TextBox txtSupplierName;
        private System.Windows.Forms.TextBox txtSupplierAddress1;
        private System.Windows.Forms.TextBox txtSupplierAddress2;
        private System.Windows.Forms.TextBox txtSupplierEmail;
        private System.Windows.Forms.TextBox txtSupplierPostcode;
        private System.Windows.Forms.TextBox txtSupplierTelephoneNo;
        private System.Windows.Forms.Label lblSupplierID;
        private System.Windows.Forms.Label lblSupplierName;
        private System.Windows.Forms.Label lblSupplierAddress1;
        private System.Windows.Forms.Label lblSupplierAddress2;
        private System.Windows.Forms.Label lblSupplierPostcode;
        private System.Windows.Forms.Label lblSupplierEmail;
        private System.Windows.Forms.Label lblSupplierTelephoneNo;
        private System.Windows.Forms.Button btnDelete;
    }
}