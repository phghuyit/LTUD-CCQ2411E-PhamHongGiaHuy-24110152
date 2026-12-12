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
    [Authorize]
    public class ProductsController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public ProductsController(SupermarketDbContext context)
        {
            _context = context;
        }

        // 1. GET /api/products: Lấy toàn bộ danh sách sản phẩm
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await _context.Products
                .AsNoTracking()
                .ToListAsync();
            return Ok(products);
        }

        // 2. GET /api/products/with-category: Lấy danh sách sản phẩm kèm tên nhóm hàng và cảnh báo tồn kho thấp
        [HttpGet("with-category")]
        public async Task<IActionResult> GetWithCategory()
        {
            var products = await QueryProjectedProducts().ToListAsync();
            return Ok(products);
        }

        // 3. GET /api/products/{id}: Lấy chi tiết 1 sản phẩm theo ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await QueryProjectedProducts()
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm trong CSDL!" });
            }

            return Ok(product);
        }

        // 4. GET /api/products/search?keyword=...: Tìm theo tên, mã vạch hoặc tên nhóm hàng
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return BadRequest(new { message = "Vui lòng nhập từ khóa tìm kiếm!" });
            }

            var result = await QueryProjectedProducts()
                .Where(p => p.ProductName.Contains(keyword)
                         || p.Barcode.Contains(keyword)
                         || p.CategoryName.Contains(keyword))
                .ToListAsync();

            return Ok(result);
        }

        // 5. GET /api/products/barcode/{barcode}: Tra cứu nhanh theo mã vạch POS
        [HttpGet("barcode/{barcode}")]
        public async Task<IActionResult> GetByBarcode(string barcode)
        {
            var product = await QueryProjectedProducts()
                .FirstOrDefaultAsync(p => p.Barcode == barcode);

            if (product == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm với mã vạch này!" });
            }

            return Ok(product);
        }

        // 6. GET /api/products/by-category/{categoryId}: Lọc sản phẩm theo nhóm hàng
        [HttpGet("by-category/{categoryId}")]
        public async Task<IActionResult> GetByCategory(int categoryId)
        {
            var products = await QueryProjectedProducts()
                .Where(p => p.CategoryId == categoryId)
                .ToListAsync();

            return Ok(products);
        }

        // 7. POST /api/products: Thêm mới sản phẩm
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ProductUpsertRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (!await _context.Categories.AnyAsync(c => c.CategoryId == request.CategoryId))
            {
                return NotFound(new { message = "Không tìm thấy nhóm hàng!" });
            }

            var barcode = request.Barcode.Trim();
            if (await _context.Products.AnyAsync(p => p.Barcode == barcode))
            {
                return Conflict(new { message = "Mã vạch sản phẩm này đã tồn tại trong CSDL!" });
            }

            var product = new Product
            {
                Barcode = barcode,
                ProductName = request.ProductName.Trim(),
                Price = request.Price,
                StockQuantity = request.StockQuantity,
                CategoryId = request.CategoryId
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            var created = await QueryProjectedProducts()
                .FirstAsync(p => p.ProductId == product.ProductId);

            return CreatedAtAction(nameof(GetById), new { id = product.ProductId }, created);
        }

        // 8. PUT /api/products/{id}: Cập nhật thông tin sản phẩm
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ProductUpsertRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm cần sửa!" });
            }

            if (!await _context.Categories.AnyAsync(c => c.CategoryId == request.CategoryId))
            {
                return NotFound(new { message = "Không tìm thấy nhóm hàng!" });
            }

            var barcode = request.Barcode.Trim();
            if (await _context.Products.AnyAsync(p => p.ProductId != id && p.Barcode == barcode))
            {
                return Conflict(new { message = "Mã vạch sản phẩm này đã tồn tại trong CSDL!" });
            }

            product.Barcode = barcode;
            product.ProductName = request.ProductName.Trim();
            product.Price = request.Price;
            product.StockQuantity = request.StockQuantity;
            product.CategoryId = request.CategoryId;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // 9. DELETE /api/products/{id}: Chỉ Admin mới được phép xóa sản phẩm
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm cần xóa!" });
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private IQueryable<ProductResponseDto> QueryProjectedProducts()
        {
            return _context.Products
                .Include(p => p.Category)
                .AsNoTracking()
                .Select(p => new ProductResponseDto
                {
                    ProductId = p.ProductId,
                    Barcode = p.Barcode,
                    ProductName = p.ProductName,
                    Price = p.Price,
                    StockQuantity = p.StockQuantity,
                    IsLowStock = p.StockQuantity <= 20,
                    CategoryId = p.CategoryId,
                    CategoryName = p.Category != null ? p.Category.CategoryName : string.Empty
                });
        }
    }

    public class ProductUpsertRequest
    {
        [Required(ErrorMessage = "Mã vạch không được để trống!")]
        [StringLength(50, ErrorMessage = "Mã vạch không vượt quá 50 ký tự!")]
        public string Barcode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tên sản phẩm không được để trống!")]
        [StringLength(150, ErrorMessage = "Tên sản phẩm không vượt quá 150 ký tự!")]
        public string ProductName { get; set; } = string.Empty;

        [Range(0, double.MaxValue, ErrorMessage = "Giá bán phải lớn hơn hoặc bằng 0!")]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Số lượng tồn kho không được âm!")]
        public int StockQuantity { get; set; }

        [Required]
        public int CategoryId { get; set; }
    }

    public class ProductResponseDto
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public bool IsLowStock { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
    }
}
