namespace MiniSupermarket.WinForms
{
    partial class FormProductManagement
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvProducts = new DataGridView();
            lblProductId = new Label();
            txtProductId = new TextBox();
            lblBarcode = new Label();
            txtBarcode = new TextBox();
            lblProductName = new Label();
            txtProductName = new TextBox();
            lblPrice = new Label();
            txtPrice = new TextBox();
            lblStock = new Label();
            txtStockQuantity = new TextBox();
            lblCategory = new Label();
            cboCategory = new ComboBox();
            lblKeyword = new Label();
            txtKeyword = new TextBox();
            btnSearch = new Button();
            btnLoad = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnBack = new Button();
            btnLogout = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            SuspendLayout();

            // dgvProducts
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducts.Location = new Point(12, 12);
            dgvProducts.Name = "dgvProducts";
            dgvProducts.ReadOnly = true;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.Size = new Size(836, 235);
            dgvProducts.TabIndex = 0;
            dgvProducts.CellClick += dgvProducts_CellClick;

            // Row 1: ID, Barcode, ProductName
            lblProductId.AutoSize = true;
            lblProductId.Location = new Point(12, 265);
            lblProductId.Text = "ID:";

            txtProductId.Location = new Point(100, 262);
            txtProductId.Name = "txtProductId";
            txtProductId.ReadOnly = true;
            txtProductId.Size = new Size(80, 23);
            txtProductId.TabIndex = 1;

            lblBarcode.AutoSize = true;
            lblBarcode.Location = new Point(195, 265);
            lblBarcode.Text = "Mã vạch:";

            txtBarcode.Location = new Point(265, 262);
            txtBarcode.Name = "txtBarcode";
            txtBarcode.PlaceholderText = "893850000...";
            txtBarcode.Size = new Size(160, 23);
            txtBarcode.TabIndex = 2;

            lblProductName.AutoSize = true;
            lblProductName.Location = new Point(445, 265);
            lblProductName.Text = "Tên sản phẩm:";

            txtProductName.Location = new Point(545, 262);
            txtProductName.Name = "txtProductName";
            txtProductName.PlaceholderText = "Nhập tên sản phẩm...";
            txtProductName.Size = new Size(303, 23);
            txtProductName.TabIndex = 3;

            // Row 2: Price, StockQuantity, Category
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(12, 302);
            lblPrice.Text = "Giá bán:";

            txtPrice.Location = new Point(100, 299);
            txtPrice.Name = "txtPrice";
            txtPrice.PlaceholderText = "VD: 22000";
            txtPrice.Size = new Size(120, 23);
            txtPrice.TabIndex = 4;

            lblStock.AutoSize = true;
            lblStock.Location = new Point(240, 302);
            lblStock.Text = "Tồn kho:";

            txtStockQuantity.Location = new Point(305, 299);
            txtStockQuantity.Name = "txtStockQuantity";
            txtStockQuantity.PlaceholderText = "VD: 50";
            txtStockQuantity.Size = new Size(120, 23);
            txtStockQuantity.TabIndex = 5;

            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(445, 302);
            lblCategory.Text = "Nhóm hàng:";

            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.FormattingEnabled = true;
            cboCategory.Location = new Point(545, 299);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new Size(303, 23);
            cboCategory.TabIndex = 6;

            // Row 3: Search
            lblKeyword.AutoSize = true;
            lblKeyword.Location = new Point(12, 342);
            lblKeyword.Text = "Tìm kiếm:";

            txtKeyword.Location = new Point(100, 339);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.PlaceholderText = "Tìm theo tên, mã vạch hoặc nhóm hàng...";
            txtKeyword.Size = new Size(325, 23);
            txtKeyword.TabIndex = 7;

            btnSearch.Location = new Point(445, 337);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(100, 27);
            btnSearch.TabIndex = 8;
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;

            // Row 4: CRUD + Back + Logout
            btnLoad.Location = new Point(12, 395);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(95, 32);
            btnLoad.TabIndex = 9;
            btnLoad.Text = "Tải lại";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;

            btnAdd.Location = new Point(119, 395);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(95, 32);
            btnAdd.TabIndex = 10;
            btnAdd.Text = "Thêm mới";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;

            btnUpdate.Location = new Point(226, 395);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(95, 32);
            btnUpdate.TabIndex = 11;
            btnUpdate.Text = "Cập nhật";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;

            btnDelete.Location = new Point(333, 395);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(135, 32);
            btnDelete.TabIndex = 12;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;

            btnBack.Location = new Point(621, 395);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(105, 32);
            btnBack.TabIndex = 13;
            btnBack.Text = "Quay lại";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;

            btnLogout.Location = new Point(738, 395);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(110, 32);
            btnLogout.TabIndex = 14;
            btnLogout.Text = "Đăng xuất";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(860, 460);
            Controls.Add(btnLogout);
            Controls.Add(btnBack);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(btnLoad);
            Controls.Add(btnSearch);
            Controls.Add(txtKeyword);
            Controls.Add(lblKeyword);
            Controls.Add(cboCategory);
            Controls.Add(lblCategory);
            Controls.Add(txtStockQuantity);
            Controls.Add(lblStock);
            Controls.Add(txtPrice);
            Controls.Add(lblPrice);
            Controls.Add(txtProductName);
            Controls.Add(lblProductName);
            Controls.Add(txtBarcode);
            Controls.Add(lblBarcode);
            Controls.Add(txtProductId);
            Controls.Add(lblProductId);
            Controls.Add(dgvProducts);
            Name = "FormProductManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý Sản phẩm (Products)";
            Load += FormProductManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private DataGridView dgvProducts;
        private Label lblProductId;
        private TextBox txtProductId;
        private Label lblBarcode;
        private TextBox txtBarcode;
        private Label lblProductName;
        private TextBox txtProductName;
        private Label lblPrice;
        private TextBox txtPrice;
        private Label lblStock;
        private TextBox txtStockQuantity;
        private Label lblCategory;
        private ComboBox cboCategory;
        private Label lblKeyword;
        private TextBox txtKeyword;
        private Button btnSearch;
        private Button btnLoad;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnBack;
        private Button btnLogout;
    }
}
