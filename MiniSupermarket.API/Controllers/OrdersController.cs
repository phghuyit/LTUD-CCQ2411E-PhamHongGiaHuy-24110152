using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Model;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")]
    public class OrdersController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public OrdersController(SupermarketDbContext context)
        {
            _context = context;
        }

        // 1. READ: Lấy toàn bộ danh sách hóa đơn kèm khách hàng và chi tiết món (GET /api/orders)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var orders = await QueryProjectedOrders()
                .OrderByDescending(o => o.OrderId)
                .ToListAsync();

            return Ok(orders);
        }

        // 2. READ: Lấy chi tiết 1 hóa đơn theo ID (GET /api/orders/{id})
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var order = await QueryProjectedOrders()
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null)
            {
                return NotFound(new { message = "Không tìm thấy hóa đơn trong CSDL!" });
            }

            return Ok(order);
        }

        // 3. SEARCH: Tìm kiếm theo mã hóa đơn, thu ngân, tên hoặc SĐT khách hàng
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return BadRequest(new { message = "Vui lòng nhập từ khóa tìm kiếm!" });
            }

            var orders = await QueryProjectedOrders()
                .Where(o => o.OrderCode.Contains(keyword)
                         || o.CashierUsername.Contains(keyword)
                         || o.CustomerName.Contains(keyword)
                         || o.PhoneNumber.Contains(keyword))
                .OrderByDescending(o => o.OrderId)
                .ToListAsync();

            return Ok(orders);
        }

        // 4. CREATE: Tạo mới hóa đơn bán lẻ tại quầy, tự động tính tiền & trừ tồn kho (POST /api/orders)
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateOrderRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var customer = await _context.Customers.FindAsync(request.CustomerId);
            if (customer == null)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng!" });
            }

            var orderCode = string.IsNullOrWhiteSpace(request.OrderCode)
                ? $"CS{DateTime.Now:yyyyMMdd-HHmmss}"
                : request.OrderCode.Trim();

            if (await _context.Orders.AnyAsync(o => o.OrderCode == orderCode))
            {
                return Conflict(new { message = "Mã hóa đơn này đã tồn tại trong CSDL!" });
            }

            var (details, totalItems, finalAmount, errorResult) = await BuildOrderDetailsAsync(request.Items);
            if (errorResult != null)
            {
                return errorResult;
            }

            var rewardPoints = (int)(finalAmount / 10000m);
            var cashierUsername = string.IsNullOrWhiteSpace(request.CashierUsername)
                ? (User.Identity?.Name ?? "cashier")
                : request.CashierUsername.Trim();

            var order = new Order
            {
                OrderCode = orderCode,
                CreatedDate = DateTime.Now,
                CustomerId = customer.CustomerId,
                CashierUsername = cashierUsername,
                TotalItems = totalItems,
                FinalAmount = finalAmount,
                RewardPoints = rewardPoints,
                OrderDetails = details
            };

            customer.RewardPoints += rewardPoints;
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            var createdOrder = await QueryProjectedOrders()
                .FirstAsync(o => o.OrderId == order.OrderId);

            return CreatedAtAction(nameof(GetById), new { id = order.OrderId }, createdOrder);
        }

        // 5. UPDATE: Cập nhật thông tin hóa đơn và tùy chọn cập nhật lại danh sách món (PUT /api/orders/{id})
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateOrderRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var order = await _context.Orders
                .Include(o => o.OrderDetails)
                .Include(o => o.Customer)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null)
            {
                return NotFound(new { message = "Không tìm thấy hóa đơn cần sửa!" });
            }

            var targetCustomer = order.CustomerId == request.CustomerId
                ? order.Customer
                : await _context.Customers.FindAsync(request.CustomerId);

            if (targetCustomer == null)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng!" });
            }

            if (!string.IsNullOrWhiteSpace(request.OrderCode))
            {
                var normalizedCode = request.OrderCode.Trim();
                if (await _context.Orders.AnyAsync(o => o.OrderId != id && o.OrderCode == normalizedCode))
                {
                    return Conflict(new { message = "Mã hóa đơn này đã tồn tại trong CSDL!" });
                }
                order.OrderCode = normalizedCode;
            }

            if (!string.IsNullOrWhiteSpace(request.CashierUsername))
            {
                order.CashierUsername = request.CashierUsername.Trim();
            }

            var oldCustomer = order.Customer;
            var oldPoints = order.RewardPoints;

            if (request.Items != null && request.Items.Count > 0)
            {
                // Hoàn trả tồn kho của các dòng chi tiết cũ trước khi áp dụng danh sách món mới
                await RestoreStockAsync(order.OrderDetails);

                var (newDetails, totalItems, finalAmount, errorResult) = await BuildOrderDetailsAsync(request.Items);
                if (errorResult != null)
                {
                    return errorResult;
                }

                _context.OrderDetails.RemoveRange(order.OrderDetails);
                order.OrderDetails = newDetails;
                order.TotalItems = totalItems;
                order.FinalAmount = finalAmount;
                order.RewardPoints = (int)(finalAmount / 10000m);
            }

            if (oldCustomer != null && oldCustomer.CustomerId != targetCustomer.CustomerId)
            {
                oldCustomer.RewardPoints = Math.Max(0, oldCustomer.RewardPoints - oldPoints);
                targetCustomer.RewardPoints += order.RewardPoints;
            }
            else if (request.Items != null && request.Items.Count > 0)
            {
                targetCustomer.RewardPoints = Math.Max(0, targetCustomer.RewardPoints - oldPoints) + order.RewardPoints;
            }

            order.CustomerId = targetCustomer.CustomerId;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // 6. DELETE: Chỉ Admin mới được phép xóa hóa đơn và hoàn trả tồn kho / điểm thưởng (DELETE /api/orders/{id})
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderDetails)
                .Include(o => o.Customer)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null)
            {
                return NotFound(new { message = "Không tìm thấy hóa đơn cần xóa!" });
            }

            await RestoreStockAsync(order.OrderDetails);

            if (order.Customer != null)
            {
                order.Customer.RewardPoints = Math.Max(0, order.Customer.RewardPoints - order.RewardPoints);
            }

            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private IQueryable<OrderResponseDto> QueryProjectedOrders()
        {
            return _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                .AsNoTracking()
                .Select(o => new OrderResponseDto
                {
                    OrderId = o.OrderId,
                    OrderCode = o.OrderCode,
                    CreatedDate = o.CreatedDate,
                    CustomerId = o.CustomerId,
                    CustomerName = o.Customer != null ? o.Customer.CustomerName : string.Empty,
                    PhoneNumber = o.Customer != null ? o.Customer.PhoneNumber : string.Empty,
                    CashierUsername = o.CashierUsername,
                    TotalItems = o.TotalItems,
                    FinalAmount = o.FinalAmount,
                    RewardPoints = o.RewardPoints,
                    OrderDetails = o.OrderDetails.Select(od => new OrderDetailResponseDto
                    {
                        OrderDetailId = od.OrderDetailId,
                        ProductId = od.ProductId,
                        ProductName = od.Product != null ? od.Product.ProductName : string.Empty,
                        Quantity = od.Quantity,
                        UnitPrice = od.UnitPrice,
                        LineTotal = od.LineTotal
                    }).ToList()
                });
        }

        private async Task<(List<OrderDetail> Details, int TotalItems, decimal FinalAmount, IActionResult? Error)> BuildOrderDetailsAsync(List<OrderItemRequest> items)
        {
            var productIds = items.Select(i => i.ProductId).Distinct().ToList();
            var products = await _context.Products
                .Where(p => productIds.Contains(p.ProductId))
                .ToDictionaryAsync(p => p.ProductId);

            var details = new List<OrderDetail>();
            int totalItems = 0;
            decimal finalAmount = 0m;

            foreach (var item in items)
            {
                if (!products.TryGetValue(item.ProductId, out var product))
                {
                    return (details, 0, 0m, BadRequest(new { message = $"Không tìm thấy sản phẩm với ProductId = {item.ProductId}!" }));
                }

                if (product.StockQuantity < item.Quantity)
                {
                    return (details, 0, 0m, BadRequest(new { message = $"Sản phẩm '{product.ProductName}' chỉ còn {product.StockQuantity} trong kho!" }));
                }

                product.StockQuantity -= item.Quantity;
                var lineTotal = product.Price * item.Quantity;

                details.Add(new OrderDetail
                {
                    ProductId = product.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price,
                    LineTotal = lineTotal
                });

                totalItems += item.Quantity;
                finalAmount += lineTotal;
            }

            return (details, totalItems, finalAmount, null);
        }

        private async Task RestoreStockAsync(IEnumerable<OrderDetail> orderDetails)
        {
            var detailList = orderDetails.ToList();
            if (detailList.Count == 0)
            {
                return;
            }

            var productIds = detailList.Select(od => od.ProductId).Distinct().ToList();
            var products = await _context.Products
                .Where(p => productIds.Contains(p.ProductId))
                .ToDictionaryAsync(p => p.ProductId);

            foreach (var detail in detailList)
            {
                if (products.TryGetValue(detail.ProductId, out var product))
                {
                    product.StockQuantity += detail.Quantity;
                }
            }
        }
    }

    public class CreateOrderRequest
    {
        [StringLength(50)]
        public string? OrderCode { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [StringLength(50)]
        public string? CashierUsername { get; set; }

        [Required(ErrorMessage = "Hóa đơn phải có ít nhất 1 sản phẩm!")]
        [MinLength(1, ErrorMessage = "Hóa đơn phải có ít nhất 1 sản phẩm!")]
        public List<OrderItemRequest> Items { get; set; } = new();
    }

    public class UpdateOrderRequest
    {
        [StringLength(50)]
        public string? OrderCode { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [StringLength(50)]
        public string? CashierUsername { get; set; }

        public List<OrderItemRequest>? Items { get; set; }
    }

    public class OrderItemRequest
    {
        [Required]
        public int ProductId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Số lượng mua tối thiểu là 1!")]
        public int Quantity { get; set; }
    }

    public class OrderResponseDto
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
        public List<OrderDetailResponseDto> OrderDetails { get; set; } = new();
    }

    public class OrderDetailResponseDto
    {
        public int OrderDetailId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }
    }
}
