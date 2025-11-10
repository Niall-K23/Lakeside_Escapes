namespace LakesideEscapes_A2
{
    partial class frmMainMenu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMainMenu));
            this.mnu1 = new System.Windows.Forms.MenuStrip();
            this.lblTitle = new System.Windows.Forms.Label();
            this.ttpBooking = new System.Windows.Forms.ToolTip(this.components);
            this.pctBack = new System.Windows.Forms.PictureBox();
            this.pctWorkshops = new System.Windows.Forms.PictureBox();
            this.pctCourses = new System.Windows.Forms.PictureBox();
            this.pctPods = new System.Windows.Forms.PictureBox();
            this.pctBilling = new System.Windows.Forms.PictureBox();
            this.pctStock = new System.Windows.Forms.PictureBox();
            this.pctBooking = new System.Windows.Forms.PictureBox();
            this.pctLogo = new System.Windows.Forms.PictureBox();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pctBack)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctWorkshops)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctCourses)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctPods)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctBilling)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctStock)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctBooking)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctLogo)).BeginInit();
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
            this.mnu1.Size = new System.Drawing.Size(834, 58);
            this.mnu1.TabIndex = 0;
            this.mnu1.Text = "menuStrip1";
            this.mnu1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.menuStrip1_ItemClicked);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Bodoni MT", 36F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblTitle.Location = new System.Drawing.Point(306, 89);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(249, 56);
            this.lblTitle.TabIndex = 2;
            this.lblTitle.Text = "Main Menu";
            // 
            // pctBack
            // 
            this.pctBack.Image = global::LakesideEscapes_A2.Properties.Resources._return;
            this.pctBack.Location = new System.Drawing.Point(727, 71);
            this.pctBack.Name = "pctBack";
            this.pctBack.Size = new System.Drawing.Size(80, 76);
            this.pctBack.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pctBack.TabIndex = 14;
            this.pctBack.TabStop = false;
            this.pctBack.Visible = false;
            this.pctBack.Click += new System.EventHandler(this.pctBack_Click);
            // 
            // pctWorkshops
            // 
            this.pctWorkshops.Cursor = System.Windows.Forms.Cursors.No;
            this.pctWorkshops.Image = global::LakesideEscapes_A2.Properties.Resources.workshops_icon;
            this.pctWorkshops.Location = new System.Drawing.Point(561, 291);
            this.pctWorkshops.Name = "pctWorkshops";
            this.pctWorkshops.Size = new System.Drawing.Size(246, 176);
            this.pctWorkshops.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pctWorkshops.TabIndex = 13;
            this.pctWorkshops.TabStop = false;
            this.ttpBooking.SetToolTip(this.pctWorkshops, "Workshops");
            this.pctWorkshops.Visible = false;
            // 
            // pctCourses
            // 
            this.pctCourses.Cursor = System.Windows.Forms.Cursors.No;
            this.pctCourses.Image = global::LakesideEscapes_A2.Properties.Resources.Courses_icon;
            this.pctCourses.Location = new System.Drawing.Point(29, 291);
            this.pctCourses.Name = "pctCourses";
            this.pctCourses.Size = new System.Drawing.Size(242, 176);
            this.pctCourses.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pctCourses.TabIndex = 12;
            this.pctCourses.TabStop = false;
            this.ttpBooking.SetToolTip(this.pctCourses, "Course Registration");
            this.pctCourses.Visible = false;
            // 
            // pctPods
            // 
            this.pctPods.Cursor = System.Windows.Forms.Cursors.No;
            this.pctPods.Image = global::LakesideEscapes_A2.Properties.Resources.pods_icon;
            this.pctPods.Location = new System.Drawing.Point(303, 291);
            this.pctPods.Name = "pctPods";
            this.pctPods.Size = new System.Drawing.Size(252, 176);
            this.pctPods.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pctPods.TabIndex = 11;
            this.pctPods.TabStop = false;
            this.ttpBooking.SetToolTip(this.pctPods, "Pod Booking");
            this.pctPods.Visible = false;
            // 
            // pctBilling
            // 
            this.pctBilling.Cursor = System.Windows.Forms.Cursors.No;
            this.pctBilling.Image = global::LakesideEscapes_A2.Properties.Resources.Billing;
            this.pctBilling.Location = new System.Drawing.Point(571, 258);
            this.pctBilling.Name = "pctBilling";
            this.pctBilling.Size = new System.Drawing.Size(229, 174);
            this.pctBilling.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pctBilling.TabIndex = 10;
            this.pctBilling.TabStop = false;
            this.ttpBooking.SetToolTip(this.pctBilling, "Billing");
            this.pctBilling.MouseEnter += new System.EventHandler(this.pctBilling_MouseEnter);
            // 
            // pctStock
            // 
            this.pctStock.Image = global::LakesideEscapes_A2.Properties.Resources.Stock_Main_Icon;
            this.pctStock.Location = new System.Drawing.Point(315, 258);
            this.pctStock.Name = "pctStock";
            this.pctStock.Size = new System.Drawing.Size(231, 174);
            this.pctStock.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pctStock.TabIndex = 9;
            this.pctStock.TabStop = false;
            this.ttpBooking.SetToolTip(this.pctStock, "Stock");
            this.pctStock.Click += new System.EventHandler(this.pctStock_Click);
            // 
            // pctBooking
            // 
            this.pctBooking.Image = global::LakesideEscapes_A2.Properties.Resources.booking;
            this.pctBooking.Location = new System.Drawing.Point(39, 258);
            this.pctBooking.Name = "pctBooking";
            this.pctBooking.Size = new System.Drawing.Size(223, 174);
            this.pctBooking.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pctBooking.TabIndex = 8;
            this.pctBooking.TabStop = false;
            this.ttpBooking.SetToolTip(this.pctBooking, "Booking");
            this.pctBooking.Click += new System.EventHandler(this.pctBooking_Click);
            // 
            // pctLogo
            // 
            this.pctLogo.Image = global::LakesideEscapes_A2.Properties.Resources.LEscapes_Icon_main;
            this.pctLogo.Location = new System.Drawing.Point(11, 71);
            this.pctLogo.Margin = new System.Windows.Forms.Padding(2);
            this.pctLogo.Name = "pctLogo";
            this.pctLogo.Size = new System.Drawing.Size(176, 147);
            this.pctLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pctLogo.TabIndex = 1;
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
            // frmMainMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(834, 561);
            this.Controls.Add(this.pctBack);
            this.Controls.Add(this.pctWorkshops);
            this.Controls.Add(this.pctCourses);
            this.Controls.Add(this.pctPods);
            this.Controls.Add(this.pctBilling);
            this.Controls.Add(this.pctStock);
            this.Controls.Add(this.pctBooking);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.pctLogo);
            this.Controls.Add(this.mnu1);
            this.MainMenuStrip = this.mnu1;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "frmMainMenu";
            this.Text = "Main Menu";
            this.Load += new System.EventHandler(this.frmMainMenu_Load);
            this.mnu1.ResumeLayout(false);
            this.mnu1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pctBack)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctWorkshops)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctCourses)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctPods)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctBilling)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctStock)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctBooking)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctLogo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip mnu1;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.PictureBox pctLogo;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.PictureBox pctBooking;
        private System.Windows.Forms.PictureBox pctStock;
        private System.Windows.Forms.PictureBox pctBilling;
        private System.Windows.Forms.PictureBox pctPods;
        private System.Windows.Forms.PictureBox pctCourses;
        private System.Windows.Forms.PictureBox pctWorkshops;
        private System.Windows.Forms.PictureBox pctBack;
        private System.Windows.Forms.ToolTip ttpBooking;
    }
}