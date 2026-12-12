namespace MiniSupermarket.WinForms
{
    partial class FormCategoryManagement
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
            dgvCategories = new DataGridView();
            lblId = new Label();
            txtId = new TextBox();
            lblCategoryName = new Label();
            txtCategoryName = new TextBox();
            lblDescription = new Label();
            txtDescription = new TextBox();
            lblKeyword = new Label();
            txtKeyword = new TextBox();
            btnSearch = new Button();
            btnLoad = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnOpenCustomers = new Button();
            btnOpenProducts = new Button();
            btnOpenOrders = new Button();
            btnOpenUsers = new Button();
            btnLogout = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
            SuspendLayout();
            // 
            // dgvCategories
            // 
            dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategories.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCategories.Location = new Point(12, 12);
            dgvCategories.Name = "dgvCategories";
            dgvCategories.ReadOnly = true;
            dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategories.Size = new Size(796, 220);
            dgvCategories.TabIndex = 0;
            dgvCategories.CellClick += dgvCategories_CellClick;
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Location = new Point(12, 248);
            lblId.Name = "lblId";
            lblId.Size = new Size(21, 15);
            lblId.Text = "ID:";
            // 
            // txtId
            // 
            txtId.Location = new Point(110, 245);
            txtId.Name = "txtId";
            txtId.PlaceholderText = "ID";
            txtId.ReadOnly = true;
            txtId.Size = new Size(100, 23);
            txtId.TabIndex = 1;
            // 
            // lblCategoryName
            // 
            lblCategoryName.AutoSize = true;
            lblCategoryName.Location = new Point(230, 248);
            lblCategoryName.Name = "lblCategoryName";
            lblCategoryName.Size = new Size(95, 15);
            lblCategoryName.Text = "Tên nhóm hàng:";
            // 
            // txtCategoryName
            // 
            txtCategoryName.Location = new Point(335, 245);
            txtCategoryName.Name = "txtCategoryName";
            txtCategoryName.PlaceholderText = "Nhập tên nhóm hàng...";
            txtCategoryName.Size = new Size(220, 23);
            txtCategoryName.TabIndex = 2;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(12, 283);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(42, 15);
            lblDescription.Text = "Mô tả:";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(110, 280);
            txtDescription.Name = "txtDescription";
            txtDescription.PlaceholderText = "Nhập mô tả nhóm hàng...";
            txtDescription.Size = new Size(445, 23);
            txtDescription.TabIndex = 3;
            // 
            // lblKeyword
            // 
            lblKeyword.AutoSize = true;
            lblKeyword.Location = new Point(12, 322);
            lblKeyword.Name = "lblKeyword";
            lblKeyword.Size = new Size(58, 15);
            lblKeyword.Text = "Tìm kiếm:";
            // 
            // txtKeyword
            // 
            txtKeyword.Location = new Point(110, 319);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.PlaceholderText = "Nhập từ khóa tìm kiếm...";
            txtKeyword.Size = new Size(220, 23);
            txtKeyword.TabIndex = 4;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(345, 317);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(95, 27);
            btnSearch.TabIndex = 5;
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(12, 365);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(95, 30);
            btnLoad.TabIndex = 6;
            btnLoad.Text = "Tải lại";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(120, 365);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(95, 30);
            btnAdd.TabIndex = 7;
            btnAdd.Text = "Thêm mới";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(228, 365);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(95, 30);
            btnUpdate.TabIndex = 8;
            btnUpdate.Text = "Cập nhật";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(336, 365);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(125, 30);
            btnDelete.TabIndex = 9;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnOpenCustomers
            // 
            btnOpenCustomers.Location = new Point(12, 408);
            btnOpenCustomers.Name = "btnOpenCustomers";
            btnOpenCustomers.Size = new Size(145, 32);
            btnOpenCustomers.TabIndex = 10;
            btnOpenCustomers.Text = "Khách hàng";
            btnOpenCustomers.UseVisualStyleBackColor = true;
            btnOpenCustomers.Click += btnOpenCustomers_Click;
            // 
            // btnOpenProducts
            // 
            btnOpenProducts.Location = new Point(169, 408);
            btnOpenProducts.Name = "btnOpenProducts";
            btnOpenProducts.Size = new Size(145, 32);
            btnOpenProducts.TabIndex = 11;
            btnOpenProducts.Text = "Sản phẩm";
            btnOpenProducts.UseVisualStyleBackColor = true;
            btnOpenProducts.Click += btnOpenProducts_Click;
            // 
            // btnOpenOrders
            // 
            btnOpenOrders.Location = new Point(326, 408);
            btnOpenOrders.Name = "btnOpenOrders";
            btnOpenOrders.Size = new Size(165, 32);
            btnOpenOrders.TabIndex = 12;
            btnOpenOrders.Text = "Hóa đơn & Chi tiết";
            btnOpenOrders.UseVisualStyleBackColor = true;
            btnOpenOrders.Click += btnOpenOrders_Click;
            // 
            // btnOpenUsers
            // 
            btnOpenUsers.Location = new Point(503, 408);
            btnOpenUsers.Name = "btnOpenUsers";
            btnOpenUsers.Size = new Size(165, 32);
            btnOpenUsers.TabIndex = 13;
            btnOpenUsers.Text = "Nhân viên (Admin)";
            btnOpenUsers.UseVisualStyleBackColor = true;
            btnOpenUsers.Click += btnOpenUsers_Click;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(698, 408);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(110, 32);
            btnLogout.TabIndex = 14;
            btnLogout.Text = "Đăng xuất";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // FormCategoryManagement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(820, 455);
            Controls.Add(btnLogout);
            Controls.Add(btnOpenUsers);
            Controls.Add(btnOpenOrders);
            Controls.Add(btnOpenProducts);
            Controls.Add(btnOpenCustomers);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(btnLoad);
            Controls.Add(btnSearch);
            Controls.Add(txtKeyword);
            Controls.Add(lblKeyword);
            Controls.Add(txtDescription);
            Controls.Add(lblDescription);
            Controls.Add(txtCategoryName);
            Controls.Add(lblCategoryName);
            Controls.Add(txtId);
            Controls.Add(lblId);
            Controls.Add(dgvCategories);
            Name = "FormCategoryManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý Nhóm hàng (Categories)";
            Load += FormCategoryManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvCategories;
        private Label lblId;
        private TextBox txtId;
        private Label lblCategoryName;
        private TextBox txtCategoryName;
        private Label lblDescription;
        private TextBox txtDescription;
        private Label lblKeyword;
        private TextBox txtKeyword;
        private Button btnSearch;
        private Button btnLoad;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnOpenCustomers;
        private Button btnOpenProducts;
        private Button btnOpenOrders;
        private Button btnOpenUsers;
        private Button btnLogout;
    }
}
