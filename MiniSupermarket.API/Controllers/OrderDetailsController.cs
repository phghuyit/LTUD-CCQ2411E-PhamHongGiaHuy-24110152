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
    public class OrderDetailsController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public OrderDetailsController(SupermarketDbContext context)
        {
            _context = context;
        }

        // 1. GET /api/orderdetails: Lấy toàn bộ chi tiết hóa đơn
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var items = await QueryProjectedOrderDetails()
                .OrderByDescending(od => od.OrderDetailId)
                .ToListAsync();

            return Ok(items);
        }

        // 2. GET /api/orderdetails/{id}: Lấy chi tiết 1 dòng mặt hàng theo ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await QueryProjectedOrderDetails()
                .FirstOrDefaultAsync(od => od.OrderDetailId == id);

            if (item == null)
            {
                return NotFound(new { message = "Không tìm thấy chi tiết hóa đơn trong CSDL!" });
            }

            return Ok(item);
        }

        // 3. GET /api/orderdetails/by-order/{orderId}: Lấy các dòng mặt hàng thuộc 1 hóa đơn
        [HttpGet("by-order/{orderId}")]
        public async Task<IActionResult> GetByOrderId(int orderId)
        {
            var items = await QueryProjectedOrderDetails()
                .Where(od => od.OrderId == orderId)
                .ToListAsync();

            return Ok(items);
        }

        // 4. POST /api/orderdetails: Thêm 1 dòng mặt hàng vào hóa đơn và đồng bộ tồn kho / tổng tiền
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateOrderDetailRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var order = await _context.Orders
                .Include(o => o.OrderDetails)
                .Include(o => o.Customer)
                .FirstOrDefaultAsync(o => o.OrderId == request.OrderId);

            if (order == null)
            {
                return NotFound(new { message = "Không tìm thấy hóa đơn!" });
            }

            var product = await _context.Products.FindAsync(request.ProductId);
            if (product == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm!" });
            }

            if (product.StockQuantity < request.Quantity)
            {
                return BadRequest(new { message = $"Sản phẩm '{product.ProductName}' chỉ còn {product.StockQuantity} trong kho!" });
            }

            product.StockQuantity -= request.Quantity;

            var detail = new OrderDetail
            {
                OrderId = order.OrderId,
                ProductId = product.ProductId,
                Quantity = request.Quantity,
                UnitPrice = product.Price,
                LineTotal = product.Price * request.Quantity
            };

            order.OrderDetails.Add(detail);
            RecalculateOrderTotals(order);

            await _context.SaveChangesAsync();

            var created = await QueryProjectedOrderDetails()
                .FirstAsync(od => od.OrderDetailId == detail.OrderDetailId);

            return CreatedAtAction(nameof(GetById), new { id = detail.OrderDetailId }, created);
        }

        // 5. PUT /api/orderdetails/{id}: Cập nhật sản phẩm hoặc số lượng của dòng hóa đơn
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateOrderDetailRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var detail = await _context.OrderDetails
                .Include(od => od.Product)
                .Include(od => od.Order)
                    .ThenInclude(o => o!.OrderDetails)
                .Include(od => od.Order)
                    .ThenInclude(o => o!.Customer)
                .FirstOrDefaultAsync(od => od.OrderDetailId == id);

            if (detail == null || detail.Order == null)
            {
                return NotFound(new { message = "Không tìm thấy chi tiết hóa đơn cần sửa!" });
            }

            if (detail.Product != null)
            {
                detail.Product.StockQuantity += detail.Quantity;
            }

            var targetProduct = detail.ProductId == request.ProductId
                ? detail.Product
                : await _context.Products.FindAsync(request.ProductId);

            if (targetProduct == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm!" });
            }

            if (targetProduct.StockQuantity < request.Quantity)
            {
                return BadRequest(new { message = $"Sản phẩm '{targetProduct.ProductName}' chỉ còn {targetProduct.StockQuantity} trong kho!" });
            }

            targetProduct.StockQuantity -= request.Quantity;

            detail.ProductId = targetProduct.ProductId;
            detail.Quantity = request.Quantity;
            detail.UnitPrice = targetProduct.Price;
            detail.LineTotal = targetProduct.Price * request.Quantity;

            RecalculateOrderTotals(detail.Order);

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // 6. DELETE /api/orderdetails/{id}: Chỉ Admin mới được xóa dòng chi tiết hóa đơn
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var detail = await _context.OrderDetails
                .Include(od => od.Product)
                .Include(od => od.Order)
                    .ThenInclude(o => o!.OrderDetails)
                .Include(od => od.Order)
                    .ThenInclude(o => o!.Customer)
                .FirstOrDefaultAsync(od => od.OrderDetailId == id);

            if (detail == null || detail.Order == null)
            {
                return NotFound(new { message = "Không tìm thấy chi tiết hóa đơn cần xóa!" });
            }

            if (detail.Product != null)
            {
                detail.Product.StockQuantity += detail.Quantity;
            }

            var parentOrder = detail.Order;
            parentOrder.OrderDetails.Remove(detail);
            _context.OrderDetails.Remove(detail);
            RecalculateOrderTotals(parentOrder);

            await _context.SaveChangesAsync();
            return NoContent();
        }

        private IQueryable<OrderDetailItemDto> QueryProjectedOrderDetails()
        {
            return _context.OrderDetails
                .Include(od => od.Order)
                .Include(od => od.Product)
                .AsNoTracking()
                .Select(od => new OrderDetailItemDto
                {
                    OrderDetailId = od.OrderDetailId,
                    OrderId = od.OrderId,
                    OrderCode = od.Order != null ? od.Order.OrderCode : string.Empty,
                    ProductId = od.ProductId,
                    ProductName = od.Product != null ? od.Product.ProductName : string.Empty,
                    Quantity = od.Quantity,
                    UnitPrice = od.UnitPrice,
                    LineTotal = od.LineTotal
                });
        }

        private static void RecalculateOrderTotals(Order order)
        {
            var oldPoints = order.RewardPoints;
            order.TotalItems = order.OrderDetails.Sum(od => od.Quantity);
            order.FinalAmount = order.OrderDetails.Sum(od => od.LineTotal);
            order.RewardPoints = (int)(order.FinalAmount / 10000m);

            if (order.Customer != null)
            {
                order.Customer.RewardPoints = Math.Max(0, order.Customer.RewardPoints - oldPoints) + order.RewardPoints;
            }
        }
    }

    public class CreateOrderDetailRequest
    {
        [Required]
        public int OrderId { get; set; }

        [Required]
        public int ProductId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Số lượng mua tối thiểu là 1!")]
        public int Quantity { get; set; }
    }

    public class UpdateOrderDetailRequest
    {
        [Required]
        public int ProductId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Số lượng mua tối thiểu là 1!")]
        public int Quantity { get; set; }
    }

    public class OrderDetailItemDto
    {
        public int OrderDetailId { get; set; }
        public int OrderId { get; set; }
        public string OrderCode { get; set; } = string.Empty;
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }
    }
}
