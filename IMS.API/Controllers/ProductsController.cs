using IMS.API.DTOs;
using IMS.Data.Context;
using IMS.Data.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IMS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _dbContext;

        public ProductsController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // GET: api/products
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetProducts()
        {
            var products = await _dbContext.Products
                .Where(p => p.IsActive)
                .OrderBy(p => p.ProductName)
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    ProductCode = p.ProductCode,
                    ProductName = p.ProductName,
                    CategoryId = p.CategoryId,
                    CategoryName = p.Category != null ? p.Category.Name : string.Empty,
                    SupplierId = p.SupplierId,
                    SupplierCode = p.Supplier != null ? p.Supplier.SupplierCode : string.Empty,
                    SupplierName = p.Supplier != null ? p.Supplier.SupplierName : string.Empty,
                    Unit = p.Unit,
                    PurchaseCost = p.PurchaseCost,
                    SellingPrice = p.SellingPrice,
                    Quantity = p.Quantity,
                    MinimumStock = p.MinimumStock
                })
                .ToListAsync();

            return Ok(products);
        }

        // POST: api/products
        [HttpPost]
        public async Task<IActionResult> CreateProduct(SaveProductDto dto)
        {
            var validationResult = await ValidateProductAsync(dto, null);

            if (validationResult != null)
            {
                return validationResult;
            }

            var product = new Product
            {
                ProductCode = dto.ProductCode.Trim(),
                ProductName = dto.ProductName.Trim(),
                CategoryId = dto.CategoryId,
                SupplierId = dto.SupplierId,
                Unit = dto.Unit.Trim(),
                PurchaseCost = dto.PurchaseCost,
                SellingPrice = dto.SellingPrice,
                Quantity = dto.Quantity,
                MinimumStock = dto.MinimumStock
            };

            _dbContext.Products.Add(product);
            await _dbContext.SaveChangesAsync();

            var created = await GetProductDtoAsync(product.Id);
            return Ok(created);
        }

        // PUT: api/products/{id}
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateProduct(int id, SaveProductDto dto)
        {
            var product = await _dbContext.Products.FindAsync(id);

            if (product == null)
            {
                return NotFound(new { message = "Product not found." });
            }

            var validationResult = await ValidateProductAsync(dto, id);

            if (validationResult != null)
            {
                return validationResult;
            }

            bool isAdmin = User.IsInRole("Admin");
            if (!isAdmin && (dto.PurchaseCost != product.PurchaseCost || dto.SellingPrice != product.SellingPrice))
            {
                return Forbid();
            }

            product.ProductCode = dto.ProductCode.Trim();
            product.ProductName = dto.ProductName.Trim();
            product.CategoryId = dto.CategoryId;
            product.SupplierId = dto.SupplierId;
            product.Unit = dto.Unit.Trim();
            product.PurchaseCost = dto.PurchaseCost;
            product.SellingPrice = dto.SellingPrice;
            product.Quantity = dto.Quantity;
            product.MinimumStock = dto.MinimumStock;

            await _dbContext.SaveChangesAsync();

            var updated = await GetProductDtoAsync(product.Id);
            return Ok(updated);
        }

        // DELETE: api/products/{id}
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _dbContext.Products.FindAsync(id);

            if (product == null)
            {
                return NotFound(new { message = "Product not found." });
            }

            _dbContext.Products.Remove(product);

            try
            {
                await _dbContext.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Conflict(new
                {
                    message = "This product cannot be deleted because it has stock transactions."
                });
            }

            return NoContent();
        }

        private async Task<IActionResult?> ValidateProductAsync(SaveProductDto dto, int? productId)
        {
            string code = dto.ProductCode.Trim();
            string name = dto.ProductName.Trim();
            string unit = dto.Unit.Trim();

            if (string.IsNullOrWhiteSpace(code) ||
                string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(unit))
            {
                return BadRequest(new
                {
                    message = "Product code, product name, and unit are required."
                });
            }

            if (dto.PurchaseCost < 0 ||
                dto.SellingPrice < 0 ||
                dto.Quantity < 0 ||
                dto.MinimumStock < 0)
            {
                return BadRequest(new
                {
                    message = "Prices, quantity, and minimum stock cannot be negative."
                });
            }

            if (dto.SellingPrice < dto.PurchaseCost)
            {
                return BadRequest(new
                {
                    message = "Selling price cannot be less than buying price."
                });
            }

            bool codeExists = await _dbContext.Products
                .AnyAsync(p => p.IsActive &&
                               p.ProductCode.ToLower() == code.ToLower() &&
                               (productId == null || p.Id != productId));

            if (codeExists)
            {
                return Conflict(new { message = "This product code already exists." });
            }

            bool categoryExists = await _dbContext.Categories
                .AnyAsync(c => c.Id == dto.CategoryId && c.IsActive);

            if (!categoryExists)
            {
                return BadRequest(new { message = "The selected category was not found." });
            }

            if (dto.SupplierId.HasValue)
            {
                bool supplierExists = await _dbContext.Suppliers
                    .AnyAsync(s => s.Id == dto.SupplierId.Value && s.IsActive);

                if (!supplierExists)
                {
                    return BadRequest(new { message = "The selected supplier was not found." });
                }
            }

            return null;
        }

        private async Task<ProductDto> GetProductDtoAsync(int id)
        {
            return await _dbContext.Products
                .Where(p => p.Id == id)
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    ProductCode = p.ProductCode,
                    ProductName = p.ProductName,
                    CategoryId = p.CategoryId,
                    CategoryName = p.Category != null ? p.Category.Name : string.Empty,
                    SupplierId = p.SupplierId,
                    SupplierCode = p.Supplier != null ? p.Supplier.SupplierCode : string.Empty,
                    SupplierName = p.Supplier != null ? p.Supplier.SupplierName : string.Empty,
                    Unit = p.Unit,
                    PurchaseCost = p.PurchaseCost,
                    SellingPrice = p.SellingPrice,
                    Quantity = p.Quantity,
                    MinimumStock = p.MinimumStock
                })
                .FirstAsync();
        }
    }
}
