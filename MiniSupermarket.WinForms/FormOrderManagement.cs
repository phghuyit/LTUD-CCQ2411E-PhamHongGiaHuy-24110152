using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormOrderManagement : Form
    {
        public FormOrderManagement()
        {
            InitializeComponent();
        }

        private async void FormOrderManagement_Load(object sender, EventArgs e)
        {
            if (SessionManager.CurrentRole != "Admin")
            {
                btnDeleteOrder.Enabled = false;
                btnDeleteOrder.Text = "Xóa HĐ (Admin)";
                btnDeleteDetail.Enabled = false;
                btnDeleteDetail.Text = "Xóa món (Admin)";
            }

            this.Text = $"Quản lý Hóa đơn & Chi tiết (Orders / OrderDetails) - Quyền hiện tại: {SessionManager.CurrentRole}";
            await LoadReferenceDataAsync();
            await LoadOrdersAsync();
        }

        private async Task LoadReferenceDataAsync()
        {
            try
            {
                using var client = SessionManager.CreateAuthenticatedClient();
                var customers = await client.GetFromJsonAsync<List<CustomerOptionDto>>("customers") ?? new List<CustomerOptionDto>();
                cboCustomer.DisplayMember = "DisplayText";
                cboCustomer.ValueMember = "CustomerId";
                cboCustomer.DataSource = customers;

                var products = await client.GetFromJsonAsync<List<ProductOptionDto>>("products/with-category") ?? new List<ProductOptionDto>();
                cboNewOrderProduct.DisplayMember = "DisplayText";
                cboNewOrderProduct.ValueMember = "ProductId";
                cboNewOrderProduct.DataSource = products.ToList();

                cboDetailProduct.DisplayMember = "DisplayText";
                cboDetailProduct.ValueMember = "ProductId";
                cboDetailProduct.DataSource = products.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu tham chiếu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadOrdersAsync()
        {
            try
            {
                using var client = SessionManager.CreateAuthenticatedClient();
                var orders = await client.GetFromJsonAsync<List<OrderGridDto>>("orders");
                dgvOrders.DataSource = orders;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadOrderDetailsAsync(int orderId)
        {
            try
            {
                using var client = SessionManager.CreateAuthenticatedClient();
                var details = await client.GetFromJsonAsync<List<OrderDetailGridDto>>($"orderdetails/by-order/{orderId}");
                dgvOrderDetails.DataSource = details;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải chi tiết hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnLoad_Click(object sender, EventArgs e)
        {
            await LoadOrdersAsync();
            if (int.TryParse(txtOrderId.Text, out int orderId))
            {
                await LoadOrderDetailsAsync(orderId);
            }
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtKeyword.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                await LoadOrdersAsync();
                return;
            }

            try
            {
                using var client = SessionManager.CreateAuthenticatedClient();
                var orders = await client.GetFromJsonAsync<List<OrderGridDto>>($"orders/search?keyword={Uri.EscapeDataString(keyword)}");
                dgvOrders.DataSource = orders;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm hóa đơn: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async void dgvOrders_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvOrders.Rows[e.RowIndex];
                txtOrderId.Text = row.Cells["OrderId"].Value?.ToString() ?? string.Empty;
                txtOrderCode.Text = row.Cells["OrderCode"].Value?.ToString() ?? string.Empty;
                if (int.TryParse(row.Cells["CustomerId"].Value?.ToString(), out int customerId))
                {
                    cboCustomer.SelectedValue = customerId;
                }

                txtOrderDetailId.Text = string.Empty;
                if (int.TryParse(txtOrderId.Text, out int orderId))
                {
                    await LoadOrderDetailsAsync(orderId);
                }
            }
        }

        private void dgvOrderDetails_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvOrderDetails.Rows[e.RowIndex];
                txtOrderDetailId.Text = row.Cells["OrderDetailId"].Value?.ToString() ?? string.Empty;
                if (int.TryParse(row.Cells["ProductId"].Value?.ToString(), out int productId))
                {
                    cboDetailProduct.SelectedValue = productId;
                }
                if (decimal.TryParse(row.Cells["Quantity"].Value?.ToString(), out decimal qty))
                {
                    nudDetailQty.Value = Math.Clamp(qty, nudDetailQty.Minimum, nudDetailQty.Maximum);
                }
            }
        }

        private async void btnCreateOrder_Click(object sender, EventArgs e)
        {
            if (cboCustomer.SelectedValue is not int customerId || cboNewOrderProduct.SelectedValue is not int productId)
            {
                MessageBox.Show("Vui lòng chọn khách hàng và món đầu tiên!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var payload = new
            {
                OrderCode = string.IsNullOrWhiteSpace(txtOrderCode.Text) ? null : txtOrderCode.Text.Trim(),
                CustomerId = customerId,
                Items = new[] { new { ProductId = productId, Quantity = (int)nudNewOrderQty.Value } }
            };

            try
            {
                using var client = SessionManager.CreateAuthenticatedClient();
                var response = await client.PostAsJsonAsync("orders", payload);
                if (response.IsSuccessStatusCode)
                {
                    var created = await response.Content.ReadFromJsonAsync<OrderGridDto>();
                    MessageBox.Show("Tạo hóa đơn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadOrdersAsync();
                    if (created != null)
                    {
                        txtOrderId.Text = created.OrderId.ToString();
                        txtOrderCode.Text = created.OrderCode;
                        await LoadOrderDetailsAsync(created.OrderId);
                    }
                }
                else
                {
                    var err = await response.Content.ReadAsStringAsync();
                    MessageBox.Show("Tạo hóa đơn thất bại: " + err, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnUpdateOrder_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtOrderId.Text, out int orderId))
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboCustomer.SelectedValue is not int customerId)
            {
                MessageBox.Show("Vui lòng chọn khách hàng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var payload = new
            {
                OrderCode = string.IsNullOrWhiteSpace(txtOrderCode.Text) ? null : txtOrderCode.Text.Trim(),
                CustomerId = customerId
            };

            try
            {
                using var client = SessionManager.CreateAuthenticatedClient();
                var response = await client.PutAsJsonAsync($"orders/{orderId}", payload);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Cập nhật hóa đơn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadOrdersAsync();
                    await LoadOrderDetailsAsync(orderId);
                }
                else
                {
                    var err = await response.Content.ReadAsStringAsync();
                    MessageBox.Show("Cập nhật thất bại: " + err, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDeleteOrder_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtOrderId.Text, out int orderId))
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show($"Bạn có chắc muốn xóa hóa đơn ID = {orderId}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    using var client = SessionManager.CreateAuthenticatedClient();
                    var response = await client.DeleteAsync($"orders/{orderId}");
                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Xóa hóa đơn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtOrderId.Text = string.Empty;
                        txtOrderCode.Text = string.Empty;
                        txtOrderDetailId.Text = string.Empty;
                        dgvOrderDetails.DataSource = null;
                        await LoadOrdersAsync();
                    }
                    else
                    {
                        MessageBox.Show("Xóa thất bại (chỉ Admin mới có quyền xóa)!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private async void btnAddDetail_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtOrderId.Text, out int orderId))
            {
                MessageBox.Show("Vui lòng chọn hóa đơn ở bảng trên trước!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboDetailProduct.SelectedValue is not int productId)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var payload = new
            {
                OrderId = orderId,
                ProductId = productId,
                Quantity = (int)nudDetailQty.Value
            };

            try
            {
                using var client = SessionManager.CreateAuthenticatedClient();
                var response = await client.PostAsJsonAsync("orderdetails", payload);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Đã thêm món vào hóa đơn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadOrdersAsync();
                    await LoadOrderDetailsAsync(orderId);
                }
                else
                {
                    var err = await response.Content.ReadAsStringAsync();
                    MessageBox.Show("Thêm món thất bại: " + err, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnUpdateDetail_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtOrderDetailId.Text, out int detailId) || !int.TryParse(txtOrderId.Text, out int orderId))
            {
                MessageBox.Show("Vui lòng chọn dòng chi tiết cần sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboDetailProduct.SelectedValue is not int productId)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var payload = new
            {
                ProductId = productId,
                Quantity = (int)nudDetailQty.Value
            };

            try
            {
                using var client = SessionManager.CreateAuthenticatedClient();
                var response = await client.PutAsJsonAsync($"orderdetails/{detailId}", payload);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Cập nhật chi tiết thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadOrdersAsync();
                    await LoadOrderDetailsAsync(orderId);
                }
                else
                {
                    var err = await response.Content.ReadAsStringAsync();
                    MessageBox.Show("Cập nhật chi tiết thất bại: " + err, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDeleteDetail_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtOrderDetailId.Text, out int detailId) || !int.TryParse(txtOrderId.Text, out int orderId))
            {
                MessageBox.Show("Vui lòng chọn dòng chi tiết cần xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show($"Bạn có chắc muốn xóa dòng chi tiết ID = {detailId}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    using var client = SessionManager.CreateAuthenticatedClient();
                    var response = await client.DeleteAsync($"orderdetails/{detailId}");
                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Xóa dòng chi tiết thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtOrderDetailId.Text = string.Empty;
                        await LoadOrdersAsync();
                        await LoadOrderDetailsAsync(orderId);
                    }
                    else
                    {
                        MessageBox.Show("Xóa thất bại (chỉ Admin mới có quyền xóa)!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Bạn có chắc muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                SessionManager.Clear();
                this.DialogResult = DialogResult.Retry;
                this.Close();
            }
        }
    }

    public class OrderGridDto
    {
        public int OrderId { get; set; }
        public string OrderCode { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string CashierUsername { get; set; } = string.Empty;
        public int TotalItems { get; set; }
        public decimal FinalAmount { get; set; }
        public int RewardPoints { get; set; }
    }

    public class OrderDetailGridDto
    {
        public int OrderDetailId { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }
    }

    public class CustomerOptionDto
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string DisplayText => $"{CustomerName} ({PhoneNumber})";
    }

    public class ProductOptionDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public string DisplayText => $"{ProductName} - {Price:N0}đ (Tồn: {StockQuantity})";
    }
}
