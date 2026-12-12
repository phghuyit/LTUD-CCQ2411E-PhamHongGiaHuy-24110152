namespace MiniSupermarket.WinForms
{
    partial class FormOrderManagement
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
            lblOrdersTitle = new Label();
            dgvOrders = new DataGridView();
            lblKeyword = new Label();
            txtKeyword = new TextBox();
            btnSearch = new Button();
            btnLoad = new Button();
            lblOrderId = new Label();
            txtOrderId = new TextBox();
            lblOrderCode = new Label();
            txtOrderCode = new TextBox();
            lblCustomer = new Label();
            cboCustomer = new ComboBox();
            lblNewProd = new Label();
            cboNewOrderProduct = new ComboBox();
            lblNewQty = new Label();
            nudNewOrderQty = new NumericUpDown();
            btnCreateOrder = new Button();
            btnUpdateOrder = new Button();
            btnDeleteOrder = new Button();
            lblDetailsTitle = new Label();
            dgvOrderDetails = new DataGridView();
            lblDetailId = new Label();
            txtOrderDetailId = new TextBox();
            lblDetailProd = new Label();
            cboDetailProduct = new ComboBox();
            lblDetailQty = new Label();
            nudDetailQty = new NumericUpDown();
            btnAddDetail = new Button();
            btnUpdateDetail = new Button();
            btnDeleteDetail = new Button();
            btnBack = new Button();
            btnLogout = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudNewOrderQty).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvOrderDetails).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudDetailQty).BeginInit();
            SuspendLayout();

            // Top section: Orders
            lblOrdersTitle.AutoSize = true;
            lblOrdersTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblOrdersTitle.Location = new Point(12, 9);
            lblOrdersTitle.Text = "DANH SÁCH HÓA ĐƠN (ORDERS)";

            lblKeyword.AutoSize = true;
            lblKeyword.Location = new Point(420, 10);
            lblKeyword.Text = "Tìm HĐ:";

            txtKeyword.Location = new Point(475, 7);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.PlaceholderText = "Mã HĐ, thu ngân, tên/SĐT khách...";
            txtKeyword.Size = new Size(235, 23);
            txtKeyword.TabIndex = 0;

            btnSearch.Location = new Point(718, 5);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(90, 27);
            btnSearch.TabIndex = 1;
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;

            btnLoad.Location = new Point(816, 5);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(92, 27);
            btnLoad.TabIndex = 2;
            btnLoad.Text = "Tải lại";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;

            dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrders.Location = new Point(12, 36);
            dgvOrders.Name = "dgvOrders";
            dgvOrders.ReadOnly = true;
            dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrders.Size = new Size(896, 175);
            dgvOrders.TabIndex = 3;
            dgvOrders.CellClick += dgvOrders_CellClick;

            // Order Inputs Row 1
            lblOrderId.AutoSize = true;
            lblOrderId.Location = new Point(12, 224);
            lblOrderId.Text = "ID HĐ:";

            txtOrderId.Location = new Point(80, 221);
            txtOrderId.Name = "txtOrderId";
            txtOrderId.ReadOnly = true;
            txtOrderId.Size = new Size(70, 23);
            txtOrderId.TabIndex = 4;

            lblOrderCode.AutoSize = true;
            lblOrderCode.Location = new Point(165, 224);
            lblOrderCode.Text = "Mã HĐ:";

            txtOrderCode.Location = new Point(220, 221);
            txtOrderCode.Name = "txtOrderCode";
            txtOrderCode.PlaceholderText = "Để trống tự sinh";
            txtOrderCode.Size = new Size(165, 23);
            txtOrderCode.TabIndex = 5;

            lblCustomer.AutoSize = true;
            lblCustomer.Location = new Point(400, 224);
            lblCustomer.Text = "Khách hàng:";

            cboCustomer.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCustomer.FormattingEnabled = true;
            cboCustomer.Location = new Point(485, 221);
            cboCustomer.Name = "cboCustomer";
            cboCustomer.Size = new Size(423, 23);
            cboCustomer.TabIndex = 6;

            // Order Inputs Row 2 (Initial item for new Order + Order buttons)
            lblNewProd.AutoSize = true;
            lblNewProd.Location = new Point(12, 258);
            lblNewProd.Text = "Món đầu:";

            cboNewOrderProduct.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNewOrderProduct.FormattingEnabled = true;
            cboNewOrderProduct.Location = new Point(80, 255);
            cboNewOrderProduct.Name = "cboNewOrderProduct";
            cboNewOrderProduct.Size = new Size(305, 23);
            cboNewOrderProduct.TabIndex = 7;

            lblNewQty.AutoSize = true;
            lblNewQty.Location = new Point(400, 258);
            lblNewQty.Text = "SL:";

            nudNewOrderQty.Location = new Point(430, 255);
            nudNewOrderQty.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudNewOrderQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudNewOrderQty.Name = "nudNewOrderQty";
            nudNewOrderQty.Size = new Size(65, 23);
            nudNewOrderQty.TabIndex = 8;
            nudNewOrderQty.Value = new decimal(new int[] { 1, 0, 0, 0 });

            btnCreateOrder.Location = new Point(515, 252);
            btnCreateOrder.Name = "btnCreateOrder";
            btnCreateOrder.Size = new Size(125, 29);
            btnCreateOrder.TabIndex = 9;
            btnCreateOrder.Text = "Tạo Hóa đơn";
            btnCreateOrder.UseVisualStyleBackColor = true;
            btnCreateOrder.Click += btnCreateOrder_Click;

            btnUpdateOrder.Location = new Point(648, 252);
            btnUpdateOrder.Name = "btnUpdateOrder";
            btnUpdateOrder.Size = new Size(120, 29);
            btnUpdateOrder.TabIndex = 10;
            btnUpdateOrder.Text = "Sửa Hóa đơn";
            btnUpdateOrder.UseVisualStyleBackColor = true;
            btnUpdateOrder.Click += btnUpdateOrder_Click;

            btnDeleteOrder.Location = new Point(776, 252);
            btnDeleteOrder.Name = "btnDeleteOrder";
            btnDeleteOrder.Size = new Size(132, 29);
            btnDeleteOrder.TabIndex = 11;
            btnDeleteOrder.Text = "Xóa Hóa đơn";
            btnDeleteOrder.UseVisualStyleBackColor = true;
            btnDeleteOrder.Click += btnDeleteOrder_Click;

            // Bottom section: OrderDetails
            lblDetailsTitle.AutoSize = true;
            lblDetailsTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblDetailsTitle.Location = new Point(12, 300);
            lblDetailsTitle.Text = "CHI TIẾT MẶT HÀNG TRONG HÓA ĐƠN (ORDER DETAILS)";

            dgvOrderDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrderDetails.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrderDetails.Location = new Point(12, 325);
            dgvOrderDetails.Name = "dgvOrderDetails";
            dgvOrderDetails.ReadOnly = true;
            dgvOrderDetails.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrderDetails.Size = new Size(896, 175);
            dgvOrderDetails.TabIndex = 12;
            dgvOrderDetails.CellClick += dgvOrderDetails_CellClick;

            lblDetailId.AutoSize = true;
            lblDetailId.Location = new Point(12, 515);
            lblDetailId.Text = "ID dòng:";

            txtOrderDetailId.Location = new Point(80, 512);
            txtOrderDetailId.Name = "txtOrderDetailId";
            txtOrderDetailId.ReadOnly = true;
            txtOrderDetailId.Size = new Size(70, 23);
            txtOrderDetailId.TabIndex = 13;

            lblDetailProd.AutoSize = true;
            lblDetailProd.Location = new Point(165, 515);
            lblDetailProd.Text = "Sản phẩm:";

            cboDetailProduct.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDetailProduct.FormattingEnabled = true;
            cboDetailProduct.Location = new Point(238, 512);
            cboDetailProduct.Name = "cboDetailProduct";
            cboDetailProduct.Size = new Size(340, 23);
            cboDetailProduct.TabIndex = 14;

            lblDetailQty.AutoSize = true;
            lblDetailQty.Location = new Point(595, 515);
            lblDetailQty.Text = "Số lượng:";

            nudDetailQty.Location = new Point(665, 512);
            nudDetailQty.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudDetailQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudDetailQty.Name = "nudDetailQty";
            nudDetailQty.Size = new Size(75, 23);
            nudDetailQty.TabIndex = 15;
            nudDetailQty.Value = new decimal(new int[] { 1, 0, 0, 0 });

            // Bottom buttons
            btnAddDetail.Location = new Point(12, 558);
            btnAddDetail.Name = "btnAddDetail";
            btnAddDetail.Size = new Size(125, 32);
            btnAddDetail.TabIndex = 16;
            btnAddDetail.Text = "Thêm món vào HĐ";
            btnAddDetail.UseVisualStyleBackColor = true;
            btnAddDetail.Click += btnAddDetail_Click;

            btnUpdateDetail.Location = new Point(149, 558);
            btnUpdateDetail.Name = "btnUpdateDetail";
            btnUpdateDetail.Size = new Size(115, 32);
            btnUpdateDetail.TabIndex = 17;
            btnUpdateDetail.Text = "Cập nhật món";
            btnUpdateDetail.UseVisualStyleBackColor = true;
            btnUpdateDetail.Click += btnUpdateDetail_Click;

            btnDeleteDetail.Location = new Point(276, 558);
            btnDeleteDetail.Name = "btnDeleteDetail";
            btnDeleteDetail.Size = new Size(135, 32);
            btnDeleteDetail.TabIndex = 18;
            btnDeleteDetail.Text = "Xóa món";
            btnDeleteDetail.UseVisualStyleBackColor = true;
            btnDeleteDetail.Click += btnDeleteDetail_Click;

            btnBack.Location = new Point(681, 558);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(105, 32);
            btnBack.TabIndex = 19;
            btnBack.Text = "Quay lại";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;

            btnLogout.Location = new Point(798, 558);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(110, 32);
            btnLogout.TabIndex = 20;
            btnLogout.Text = "Đăng xuất";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(920, 610);
            Controls.Add(btnLogout);
            Controls.Add(btnBack);
            Controls.Add(btnDeleteDetail);
            Controls.Add(btnUpdateDetail);
            Controls.Add(btnAddDetail);
            Controls.Add(nudDetailQty);
            Controls.Add(lblDetailQty);
            Controls.Add(cboDetailProduct);
            Controls.Add(lblDetailProd);
            Controls.Add(txtOrderDetailId);
            Controls.Add(lblDetailId);
            Controls.Add(dgvOrderDetails);
            Controls.Add(lblDetailsTitle);
            Controls.Add(btnDeleteOrder);
            Controls.Add(btnUpdateOrder);
            Controls.Add(btnCreateOrder);
            Controls.Add(nudNewOrderQty);
            Controls.Add(lblNewQty);
            Controls.Add(cboNewOrderProduct);
            Controls.Add(lblNewProd);
            Controls.Add(cboCustomer);
            Controls.Add(lblCustomer);
            Controls.Add(txtOrderCode);
            Controls.Add(lblOrderCode);
            Controls.Add(txtOrderId);
            Controls.Add(lblOrderId);
            Controls.Add(dgvOrders);
            Controls.Add(btnLoad);
            Controls.Add(btnSearch);
            Controls.Add(txtKeyword);
            Controls.Add(lblKeyword);
            Controls.Add(lblOrdersTitle);
            Name = "FormOrderManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý Hóa đơn & Chi tiết (Orders / OrderDetails)";
            Load += FormOrderManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudNewOrderQty).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvOrderDetails).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudDetailQty).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblOrdersTitle;
        private DataGridView dgvOrders;
        private Label lblKeyword;
        private TextBox txtKeyword;
        private Button btnSearch;
        private Button btnLoad;
        private Label lblOrderId;
        private TextBox txtOrderId;
        private Label lblOrderCode;
        private TextBox txtOrderCode;
        private Label lblCustomer;
        private ComboBox cboCustomer;
        private Label lblNewProd;
        private ComboBox cboNewOrderProduct;
        private Label lblNewQty;
        private NumericUpDown nudNewOrderQty;
        private Button btnCreateOrder;
        private Button btnUpdateOrder;
        private Button btnDeleteOrder;
        private Label lblDetailsTitle;
        private DataGridView dgvOrderDetails;
        private Label lblDetailId;
        private TextBox txtOrderDetailId;
        private Label lblDetailProd;
        private ComboBox cboDetailProduct;
        private Label lblDetailQty;
        private NumericUpDown nudDetailQty;
        private Button btnAddDetail;
        private Button btnUpdateDetail;
        private Button btnDeleteDetail;
        private Button btnBack;
        private Button btnLogout;
    }
}
