
namespace LakesideEscapes_A2
{
    partial class frmStockMenu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmStockMenu));
            this.mnu1 = new System.Windows.Forms.MenuStrip();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblOrders = new System.Windows.Forms.Label();
            this.lblSupplier = new System.Windows.Forms.Label();
            this.lblStock = new System.Windows.Forms.Label();
            this.pctStock = new System.Windows.Forms.PictureBox();
            this.pctSupplier = new System.Windows.Forms.PictureBox();
            this.pctOrders = new System.Windows.Forms.PictureBox();
            this.pctLogo = new System.Windows.Forms.PictureBox();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.homeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pctStock)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctSupplier)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctOrders)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // mnu1
            // 
            this.mnu1.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mnu1.ImageScalingSize = new System.Drawing.Size(50, 50);
            this.mnu1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.exitToolStripMenuItem,
            this.homeToolStripMenuItem});
            this.mnu1.Location = new System.Drawing.Point(0, 0);
            this.mnu1.Name = "mnu1";
            this.mnu1.Padding = new System.Windows.Forms.Padding(4, 2, 0, 2);
            this.mnu1.Size = new System.Drawing.Size(834, 58);
            this.mnu1.TabIndex = 1;
            this.mnu1.Text = "menuStrip1";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Bodoni MT", 36F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblTitle.Location = new System.Drawing.Point(294, 94);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(257, 56);
            this.lblTitle.TabIndex = 3;
            this.lblTitle.Text = "Stock Menu";
            // 
            // lblOrders
            // 
            this.lblOrders.AutoSize = true;
            this.lblOrders.Font = new System.Drawing.Font("Bodoni MT", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOrders.Location = new System.Drawing.Point(120, 472);
            this.lblOrders.Name = "lblOrders";
            this.lblOrders.Size = new System.Drawing.Size(80, 29);
            this.lblOrders.TabIndex = 20;
            this.lblOrders.Text = "Orders";
            // 
            // lblSupplier
            // 
            this.lblSupplier.AutoSize = true;
            this.lblSupplier.Font = new System.Drawing.Font("Bodoni MT", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSupplier.Location = new System.Drawing.Point(396, 472);
            this.lblSupplier.Name = "lblSupplier";
            this.lblSupplier.Size = new System.Drawing.Size(98, 29);
            this.lblSupplier.TabIndex = 21;
            this.lblSupplier.Text = "Supplier";
            // 
            // lblStock
            // 
            this.lblStock.AutoSize = true;
            this.lblStock.Font = new System.Drawing.Font("Bodoni MT", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStock.Location = new System.Drawing.Point(673, 472);
            this.lblStock.Name = "lblStock";
            this.lblStock.Size = new System.Drawing.Size(70, 29);
            this.lblStock.TabIndex = 22;
            this.lblStock.Text = "Stock";
            // 
            // pctStock
            // 
            this.pctStock.Image = global::LakesideEscapes_A2.Properties.Resources.Stock_Icon;
            this.pctStock.Location = new System.Drawing.Point(596, 264);
            this.pctStock.Name = "pctStock";
            this.pctStock.Size = new System.Drawing.Size(198, 177);
            this.pctStock.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pctStock.TabIndex = 6;
            this.pctStock.TabStop = false;
            this.pctStock.Click += new System.EventHandler(this.pctStock_Click);
            // 
            // pctSupplier
            // 
            this.pctSupplier.Image = global::LakesideEscapes_A2.Properties.Resources.Supplier;
            this.pctSupplier.Location = new System.Drawing.Point(329, 252);
            this.pctSupplier.Name = "pctSupplier";
            this.pctSupplier.Size = new System.Drawing.Size(209, 199);
            this.pctSupplier.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pctSupplier.TabIndex = 5;
            this.pctSupplier.TabStop = false;
            this.pctSupplier.Click += new System.EventHandler(this.pctSupplier_Click);
            // 
            // pctOrders
            // 
            this.pctOrders.Image = global::LakesideEscapes_A2.Properties.Resources.order_icon;
            this.pctOrders.Location = new System.Drawing.Point(54, 264);
            this.pctOrders.Name = "pctOrders";
            this.pctOrders.Size = new System.Drawing.Size(222, 177);
            this.pctOrders.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pctOrders.TabIndex = 4;
            this.pctOrders.TabStop = false;
            this.pctOrders.Click += new System.EventHandler(this.pctOrders_Click);
            // 
            // pctLogo
            // 
            this.pctLogo.Image = global::LakesideEscapes_A2.Properties.Resources.LEscapes_Icon_main;
            this.pctLogo.Location = new System.Drawing.Point(11, 73);
            this.pctLogo.Margin = new System.Windows.Forms.Padding(2);
            this.pctLogo.Name = "pctLogo";
            this.pctLogo.Size = new System.Drawing.Size(172, 149);
            this.pctLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pctLogo.TabIndex = 2;
            this.pctLogo.TabStop = false;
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
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // homeToolStripMenuItem
            // 
            this.homeToolStripMenuItem.Image = global::LakesideEscapes_A2.Properties.Resources.Home_Icon;
            this.homeToolStripMenuItem.Name = "homeToolStripMenuItem";
            this.homeToolStripMenuItem.Size = new System.Drawing.Size(62, 54);
            this.homeToolStripMenuItem.Click += new System.EventHandler(this.homeToolStripMenuItem_Click);
            // 
            // frmStockMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(834, 561);
            this.Controls.Add(this.lblStock);
            this.Controls.Add(this.lblSupplier);
            this.Controls.Add(this.lblOrders);
            this.Controls.Add(this.pctStock);
            this.Controls.Add(this.pctSupplier);
            this.Controls.Add(this.pctOrders);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.pctLogo);
            this.Controls.Add(this.mnu1);
            this.Name = "frmStockMenu";
            this.Text = "Stock Menu";
            this.Load += new System.EventHandler(this.frmStockMenu_Load);
            this.mnu1.ResumeLayout(false);
            this.mnu1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pctStock)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctSupplier)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctOrders)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctLogo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip mnu1;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.PictureBox pctLogo;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.PictureBox pctOrders;
        private System.Windows.Forms.PictureBox pctSupplier;
        private System.Windows.Forms.PictureBox pctStock;
        private System.Windows.Forms.Label lblOrders;
        private System.Windows.Forms.Label lblSupplier;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.ToolStripMenuItem homeToolStripMenuItem;
    }
}