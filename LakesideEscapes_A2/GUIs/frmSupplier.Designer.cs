
namespace LakesideEscapes_A2
{
    partial class frmSupplier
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSupplier));
            this.mnu1 = new System.Windows.Forms.MenuStrip();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.homeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.orderToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.stockToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.supplierToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lblTitle = new System.Windows.Forms.Label();
            this.dgvSupplier = new System.Windows.Forms.DataGridView();
            this.txtSupplierName = new System.Windows.Forms.TextBox();
            this.txtSupplierAddress1 = new System.Windows.Forms.TextBox();
            this.txtSupplierAddress2 = new System.Windows.Forms.TextBox();
            this.txtSupplierEmail = new System.Windows.Forms.TextBox();
            this.txtSupplierPostcode = new System.Windows.Forms.TextBox();
            this.txtSupplierTelephoneNo = new System.Windows.Forms.TextBox();
            this.lblSupplierName = new System.Windows.Forms.Label();
            this.lblSupplierAddress1 = new System.Windows.Forms.Label();
            this.lblSupplierAddress2 = new System.Windows.Forms.Label();
            this.lblSupplierPostcode = new System.Windows.Forms.Label();
            this.lblSupplierEmail = new System.Windows.Forms.Label();
            this.lblSupplierTelephoneNo = new System.Windows.Forms.Label();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.grpSearch = new System.Windows.Forms.GroupBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.btnClearFilter = new System.Windows.Forms.Button();
            this.txtName = new System.Windows.Forms.TextBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblName = new System.Windows.Forms.Label();
            this.grpSupplierDetails = new System.Windows.Forms.GroupBox();
            this.lblAddCategory = new System.Windows.Forms.Label();
            this.cmbAddCategory = new System.Windows.Forms.ComboBox();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnSupplierDetails = new System.Windows.Forms.Button();
            this.tblCategoryBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.pctLogo = new System.Windows.Forms.PictureBox();
            this.mnu1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSupplier)).BeginInit();
            this.grpSearch.SuspendLayout();
            this.grpSupplierDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tblCategoryBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // mnu1
            // 
            this.mnu1.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mnu1.ImageScalingSize = new System.Drawing.Size(50, 50);
            this.mnu1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.exitToolStripMenuItem,
            this.homeToolStripMenuItem,
            this.orderToolStripMenuItem,
            this.stockToolStripMenuItem,
            this.supplierToolStripMenuItem});
            this.mnu1.Location = new System.Drawing.Point(0, 0);
            this.mnu1.Name = "mnu1";
            this.mnu1.Padding = new System.Windows.Forms.Padding(4, 2, 0, 2);
            this.mnu1.Size = new System.Drawing.Size(1119, 58);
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
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // homeToolStripMenuItem
            // 
            this.homeToolStripMenuItem.Image = global::LakesideEscapes_A2.Properties.Resources.Home_Icon;
            this.homeToolStripMenuItem.Name = "homeToolStripMenuItem";
            this.homeToolStripMenuItem.Size = new System.Drawing.Size(62, 54);
            this.homeToolStripMenuItem.Click += new System.EventHandler(this.homeToolStripMenuItem_Click);
            // 
            // orderToolStripMenuItem
            // 
            this.orderToolStripMenuItem.Image = global::LakesideEscapes_A2.Properties.Resources.order_icon;
            this.orderToolStripMenuItem.Name = "orderToolStripMenuItem";
            this.orderToolStripMenuItem.Size = new System.Drawing.Size(62, 54);
            this.orderToolStripMenuItem.Click += new System.EventHandler(this.orderToolStripMenuItem_Click);
            // 
            // stockToolStripMenuItem
            // 
            this.stockToolStripMenuItem.Image = global::LakesideEscapes_A2.Properties.Resources.Stock_Icon;
            this.stockToolStripMenuItem.Name = "stockToolStripMenuItem";
            this.stockToolStripMenuItem.Size = new System.Drawing.Size(62, 54);
            this.stockToolStripMenuItem.Click += new System.EventHandler(this.stockToolStripMenuItem_Click);
            // 
            // supplierToolStripMenuItem
            // 
            this.supplierToolStripMenuItem.Image = global::LakesideEscapes_A2.Properties.Resources.Supplier;
            this.supplierToolStripMenuItem.Name = "supplierToolStripMenuItem";
            this.supplierToolStripMenuItem.Size = new System.Drawing.Size(62, 54);
            this.supplierToolStripMenuItem.Click += new System.EventHandler(this.supplierToolStripMenuItem_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Bodoni MT", 24F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblTitle.Location = new System.Drawing.Point(530, 62);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(126, 38);
            this.lblTitle.TabIndex = 4;
            this.lblTitle.Text = "Supplier";
            // 
            // dgvSupplier
            // 
            this.dgvSupplier.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSupplier.Location = new System.Drawing.Point(30, 387);
            this.dgvSupplier.Name = "dgvSupplier";
            this.dgvSupplier.RowHeadersWidth = 51;
            this.dgvSupplier.Size = new System.Drawing.Size(1064, 225);
            this.dgvSupplier.TabIndex = 5;
            this.dgvSupplier.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSupplier_CellClick);
            // 
            // txtSupplierName
            // 
            this.txtSupplierName.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSupplierName.Location = new System.Drawing.Point(106, 37);
            this.txtSupplierName.Name = "txtSupplierName";
            this.txtSupplierName.Size = new System.Drawing.Size(158, 27);
            this.txtSupplierName.TabIndex = 8;
            // 
            // txtSupplierAddress1
            // 
            this.txtSupplierAddress1.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSupplierAddress1.Location = new System.Drawing.Point(106, 80);
            this.txtSupplierAddress1.Name = "txtSupplierAddress1";
            this.txtSupplierAddress1.Size = new System.Drawing.Size(158, 27);
            this.txtSupplierAddress1.TabIndex = 9;
            // 
            // txtSupplierAddress2
            // 
            this.txtSupplierAddress2.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSupplierAddress2.Location = new System.Drawing.Point(106, 121);
            this.txtSupplierAddress2.Name = "txtSupplierAddress2";
            this.txtSupplierAddress2.Size = new System.Drawing.Size(158, 27);
            this.txtSupplierAddress2.TabIndex = 10;
            // 
            // txtSupplierEmail
            // 
            this.txtSupplierEmail.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSupplierEmail.Location = new System.Drawing.Point(423, 42);
            this.txtSupplierEmail.Name = "txtSupplierEmail";
            this.txtSupplierEmail.Size = new System.Drawing.Size(201, 27);
            this.txtSupplierEmail.TabIndex = 11;
            // 
            // txtSupplierPostcode
            // 
            this.txtSupplierPostcode.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSupplierPostcode.Location = new System.Drawing.Point(106, 159);
            this.txtSupplierPostcode.Name = "txtSupplierPostcode";
            this.txtSupplierPostcode.Size = new System.Drawing.Size(120, 27);
            this.txtSupplierPostcode.TabIndex = 12;
            // 
            // txtSupplierTelephoneNo
            // 
            this.txtSupplierTelephoneNo.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSupplierTelephoneNo.Location = new System.Drawing.Point(423, 80);
            this.txtSupplierTelephoneNo.Name = "txtSupplierTelephoneNo";
            this.txtSupplierTelephoneNo.Size = new System.Drawing.Size(201, 27);
            this.txtSupplierTelephoneNo.TabIndex = 13;
            // 
            // lblSupplierName
            // 
            this.lblSupplierName.AutoSize = true;
            this.lblSupplierName.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSupplierName.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblSupplierName.Location = new System.Drawing.Point(14, 42);
            this.lblSupplierName.Name = "lblSupplierName";
            this.lblSupplierName.Size = new System.Drawing.Size(53, 19);
            this.lblSupplierName.TabIndex = 15;
            this.lblSupplierName.Text = "Name:";
            // 
            // lblSupplierAddress1
            // 
            this.lblSupplierAddress1.AutoSize = true;
            this.lblSupplierAddress1.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSupplierAddress1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblSupplierAddress1.Location = new System.Drawing.Point(14, 80);
            this.lblSupplierAddress1.Name = "lblSupplierAddress1";
            this.lblSupplierAddress1.Size = new System.Drawing.Size(79, 19);
            this.lblSupplierAddress1.TabIndex = 16;
            this.lblSupplierAddress1.Text = "Address 1:";
            // 
            // lblSupplierAddress2
            // 
            this.lblSupplierAddress2.AutoSize = true;
            this.lblSupplierAddress2.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSupplierAddress2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblSupplierAddress2.Location = new System.Drawing.Point(14, 129);
            this.lblSupplierAddress2.Name = "lblSupplierAddress2";
            this.lblSupplierAddress2.Size = new System.Drawing.Size(79, 19);
            this.lblSupplierAddress2.TabIndex = 17;
            this.lblSupplierAddress2.Text = "Address 2:";
            // 
            // lblSupplierPostcode
            // 
            this.lblSupplierPostcode.AutoSize = true;
            this.lblSupplierPostcode.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSupplierPostcode.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblSupplierPostcode.Location = new System.Drawing.Point(18, 167);
            this.lblSupplierPostcode.Name = "lblSupplierPostcode";
            this.lblSupplierPostcode.Size = new System.Drawing.Size(75, 19);
            this.lblSupplierPostcode.TabIndex = 18;
            this.lblSupplierPostcode.Text = "Postcode:";
            // 
            // lblSupplierEmail
            // 
            this.lblSupplierEmail.AutoSize = true;
            this.lblSupplierEmail.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSupplierEmail.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblSupplierEmail.Location = new System.Drawing.Point(362, 45);
            this.lblSupplierEmail.Name = "lblSupplierEmail";
            this.lblSupplierEmail.Size = new System.Drawing.Size(55, 19);
            this.lblSupplierEmail.TabIndex = 19;
            this.lblSupplierEmail.Text = "Email:";
            // 
            // lblSupplierTelephoneNo
            // 
            this.lblSupplierTelephoneNo.AutoSize = true;
            this.lblSupplierTelephoneNo.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSupplierTelephoneNo.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblSupplierTelephoneNo.Location = new System.Drawing.Point(358, 83);
            this.lblSupplierTelephoneNo.Name = "lblSupplierTelephoneNo";
            this.lblSupplierTelephoneNo.Size = new System.Drawing.Size(59, 19);
            this.lblSupplierTelephoneNo.TabIndex = 20;
            this.lblSupplierTelephoneNo.Text = "Tel No:";
            // 
            // btnAdd
            // 
            this.btnAdd.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.Location = new System.Drawing.Point(366, 160);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(2);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(75, 32);
            this.btnAdd.TabIndex = 21;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnClear
            // 
            this.btnClear.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.Location = new System.Drawing.Point(555, 160);
            this.btnClear.Margin = new System.Windows.Forms.Padding(2);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(75, 32);
            this.btnClear.TabIndex = 22;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // grpSearch
            // 
            this.grpSearch.Controls.Add(this.lblCategory);
            this.grpSearch.Controls.Add(this.cmbCategory);
            this.grpSearch.Controls.Add(this.btnClearFilter);
            this.grpSearch.Controls.Add(this.txtName);
            this.grpSearch.Controls.Add(this.btnRefresh);
            this.grpSearch.Controls.Add(this.lblName);
            this.grpSearch.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpSearch.Location = new System.Drawing.Point(30, 147);
            this.grpSearch.Margin = new System.Windows.Forms.Padding(2);
            this.grpSearch.Name = "grpSearch";
            this.grpSearch.Padding = new System.Windows.Forms.Padding(2);
            this.grpSearch.Size = new System.Drawing.Size(314, 211);
            this.grpSearch.TabIndex = 23;
            this.grpSearch.TabStop = false;
            this.grpSearch.Text = "Search";
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Location = new System.Drawing.Point(5, 95);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(70, 19);
            this.lblCategory.TabIndex = 7;
            this.lblCategory.Text = "Category";
            // 
            // cmbCategory
            // 
            this.cmbCategory.FormattingEnabled = true;
            this.cmbCategory.Location = new System.Drawing.Point(89, 92);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(182, 27);
            this.cmbCategory.TabIndex = 6;
            // 
            // btnClearFilter
            // 
            this.btnClearFilter.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearFilter.Location = new System.Drawing.Point(167, 154);
            this.btnClearFilter.Margin = new System.Windows.Forms.Padding(2);
            this.btnClearFilter.Name = "btnClearFilter";
            this.btnClearFilter.Size = new System.Drawing.Size(116, 32);
            this.btnClearFilter.TabIndex = 5;
            this.btnClearFilter.Text = "Clear Search";
            this.btnClearFilter.UseVisualStyleBackColor = true;
            this.btnClearFilter.Click += new System.EventHandler(this.btnClearFilter_Click);
            // 
            // txtName
            // 
            this.txtName.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtName.Location = new System.Drawing.Point(89, 42);
            this.txtName.Margin = new System.Windows.Forms.Padding(2);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(182, 27);
            this.txtName.TabIndex = 3;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.Location = new System.Drawing.Point(59, 154);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(2);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(82, 32);
            this.btnRefresh.TabIndex = 4;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.Location = new System.Drawing.Point(21, 45);
            this.lblName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(49, 19);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "Name";
            // 
            // grpSupplierDetails
            // 
            this.grpSupplierDetails.Controls.Add(this.lblAddCategory);
            this.grpSupplierDetails.Controls.Add(this.cmbAddCategory);
            this.grpSupplierDetails.Controls.Add(this.btnEdit);
            this.grpSupplierDetails.Controls.Add(this.btnClear);
            this.grpSupplierDetails.Controls.Add(this.btnAdd);
            this.grpSupplierDetails.Controls.Add(this.lblSupplierTelephoneNo);
            this.grpSupplierDetails.Controls.Add(this.lblSupplierEmail);
            this.grpSupplierDetails.Controls.Add(this.lblSupplierPostcode);
            this.grpSupplierDetails.Controls.Add(this.lblSupplierAddress2);
            this.grpSupplierDetails.Controls.Add(this.lblSupplierAddress1);
            this.grpSupplierDetails.Controls.Add(this.lblSupplierName);
            this.grpSupplierDetails.Controls.Add(this.txtSupplierTelephoneNo);
            this.grpSupplierDetails.Controls.Add(this.txtSupplierPostcode);
            this.grpSupplierDetails.Controls.Add(this.txtSupplierEmail);
            this.grpSupplierDetails.Controls.Add(this.txtSupplierAddress2);
            this.grpSupplierDetails.Controls.Add(this.txtSupplierAddress1);
            this.grpSupplierDetails.Controls.Add(this.txtSupplierName);
            this.grpSupplierDetails.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpSupplierDetails.Location = new System.Drawing.Point(361, 147);
            this.grpSupplierDetails.Margin = new System.Windows.Forms.Padding(2);
            this.grpSupplierDetails.Name = "grpSupplierDetails";
            this.grpSupplierDetails.Padding = new System.Windows.Forms.Padding(2);
            this.grpSupplierDetails.Size = new System.Drawing.Size(718, 211);
            this.grpSupplierDetails.TabIndex = 24;
            this.grpSupplierDetails.TabStop = false;
            this.grpSupplierDetails.Text = "Supplier Details";
            this.grpSupplierDetails.Visible = false;
            // 
            // lblAddCategory
            // 
            this.lblAddCategory.AutoSize = true;
            this.lblAddCategory.Location = new System.Drawing.Point(343, 124);
            this.lblAddCategory.Name = "lblAddCategory";
            this.lblAddCategory.Size = new System.Drawing.Size(74, 19);
            this.lblAddCategory.TabIndex = 28;
            this.lblAddCategory.Text = "Category:";
            // 
            // cmbAddCategory
            // 
            this.cmbAddCategory.FormattingEnabled = true;
            this.cmbAddCategory.Location = new System.Drawing.Point(423, 121);
            this.cmbAddCategory.Name = "cmbAddCategory";
            this.cmbAddCategory.Size = new System.Drawing.Size(79, 27);
            this.cmbAddCategory.TabIndex = 27;
            // 
            // btnEdit
            // 
            this.btnEdit.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEdit.Location = new System.Drawing.Point(456, 160);
            this.btnEdit.Margin = new System.Windows.Forms.Padding(2);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(75, 32);
            this.btnEdit.TabIndex = 26;
            this.btnEdit.Text = "Edit";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnSupplierDetails
            // 
            this.btnSupplierDetails.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSupplierDetails.Location = new System.Drawing.Point(626, 225);
            this.btnSupplierDetails.Name = "btnSupplierDetails";
            this.btnSupplierDetails.Size = new System.Drawing.Size(176, 46);
            this.btnSupplierDetails.TabIndex = 26;
            this.btnSupplierDetails.Text = "Add / Edit Supplier";
            this.btnSupplierDetails.UseVisualStyleBackColor = true;
            this.btnSupplierDetails.Click += new System.EventHandler(this.btnSupplierDetails_Click);
            // 
            // tblCategoryBindingSource
            // 
            this.tblCategoryBindingSource.DataMember = "tblCategory";
            // 
            // pctLogo
            // 
            this.pctLogo.Image = global::LakesideEscapes_A2.Properties.Resources.LEscapes_Icon_sm;
            this.pctLogo.Location = new System.Drawing.Point(13, 62);
            this.pctLogo.Name = "pctLogo";
            this.pctLogo.Size = new System.Drawing.Size(130, 80);
            this.pctLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pctLogo.TabIndex = 25;
            this.pctLogo.TabStop = false;
            // 
            // frmSupplier
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1119, 627);
            this.Controls.Add(this.btnSupplierDetails);
            this.Controls.Add(this.pctLogo);
            this.Controls.Add(this.grpSupplierDetails);
            this.Controls.Add(this.grpSearch);
            this.Controls.Add(this.dgvSupplier);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.mnu1);
            this.Name = "frmSupplier";
            this.Text = "Supplier";
            this.Load += new System.EventHandler(this.frmEditSupplier_Load);
            this.mnu1.ResumeLayout(false);
            this.mnu1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSupplier)).EndInit();
            this.grpSearch.ResumeLayout(false);
            this.grpSearch.PerformLayout();
            this.grpSupplierDetails.ResumeLayout(false);
            this.grpSupplierDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tblCategoryBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctLogo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip mnu1;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridView dgvSupplier;
        private System.Windows.Forms.TextBox txtSupplierName;
        private System.Windows.Forms.TextBox txtSupplierAddress1;
        private System.Windows.Forms.TextBox txtSupplierAddress2;
        private System.Windows.Forms.TextBox txtSupplierEmail;
        private System.Windows.Forms.TextBox txtSupplierPostcode;
        private System.Windows.Forms.TextBox txtSupplierTelephoneNo;
        private System.Windows.Forms.Label lblSupplierName;
        private System.Windows.Forms.Label lblSupplierAddress1;
        private System.Windows.Forms.Label lblSupplierAddress2;
        private System.Windows.Forms.Label lblSupplierPostcode;
        private System.Windows.Forms.Label lblSupplierEmail;
        private System.Windows.Forms.Label lblSupplierTelephoneNo;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.GroupBox grpSearch;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.GroupBox grpSupplierDetails;
        private System.Windows.Forms.PictureBox pctLogo;
        private System.Windows.Forms.Button btnClearFilter;
    
        private System.Windows.Forms.BindingSource tblCategoryBindingSource;

        private System.Windows.Forms.Button btnShowSupplierDetails;
        private System.Windows.Forms.ToolStripMenuItem homeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem orderToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem stockToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem supplierToolStripMenuItem;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnSupplierDetails;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Label lblAddCategory;
        private System.Windows.Forms.ComboBox cmbAddCategory;
    }
}