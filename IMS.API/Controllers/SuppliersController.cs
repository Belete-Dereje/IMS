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
    public class SuppliersController : ControllerBase
    {
        private readonly AppDbContext _dbContext;

        public SuppliersController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // GET: api/suppliers
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SupplierDto>>> GetSuppliers()
        {
            var suppliers = await _dbContext.Suppliers
                .Where(s => s.IsActive)
                .OrderBy(s => s.SupplierName)
                .Select(s => new SupplierDto
                {
                    Id = s.Id,
                    SupplierCode = s.SupplierCode,
                    SupplierName = s.SupplierName,
                    Phone = s.Phone,
                    Email = s.Email,
                    Address = s.Address
                })
                .ToListAsync();

            return Ok(suppliers);
        }

        // POST: api/suppliers
        [HttpPost]
        public async Task<ActionResult<SupplierDto>> CreateSupplier(SaveSupplierDto dto)
        {
            string code = dto.SupplierCode.Trim();
            string name = dto.SupplierName.Trim();

            if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(name))
            {
                return BadRequest(new { message = "Supplier code and supplier name are required." });
            }

            bool codeExists = await _dbContext.Suppliers
                .AnyAsync(s => s.IsActive && s.SupplierCode.ToLower() == code.ToLower());

            if (codeExists)
            {
                return Conflict(new { message = "This supplier code already exists." });
            }

            var supplier = new Supplier
            {
                SupplierCode = code,
                SupplierName = name,
                Phone = dto.Phone.Trim(),
                Email = dto.Email.Trim(),
                Address = dto.Address.Trim()
            };

            _dbContext.Suppliers.Add(supplier);
            await _dbContext.SaveChangesAsync();

            return Ok(ToDto(supplier));
        }

        // PUT: api/suppliers/{id}
        [HttpPut("{id:int}")]
        public async Task<ActionResult<SupplierDto>> UpdateSupplier(int id, SaveSupplierDto dto)
        {
            string code = dto.SupplierCode.Trim();
            string name = dto.SupplierName.Trim();

            if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(name))
            {
                return BadRequest(new { message = "Supplier code and supplier name are required." });
            }

            var supplier = await _dbContext.Suppliers.FindAsync(id);

            if (supplier == null)
            {
                return NotFound(new { message = "Supplier not found." });
            }

            bool codeExists = await _dbContext.Suppliers
                .AnyAsync(s => s.Id != id && s.IsActive && s.SupplierCode.ToLower() == code.ToLower());

            if (codeExists)
            {
                return Conflict(new { message = "This supplier code already exists." });
            }

            supplier.SupplierCode = code;
            supplier.SupplierName = name;
            supplier.Phone = dto.Phone.Trim();
            supplier.Email = dto.Email.Trim();
            supplier.Address = dto.Address.Trim();

            await _dbContext.SaveChangesAsync();

            return Ok(ToDto(supplier));
        }

        // DELETE: api/suppliers/{id}
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteSupplier(int id)
        {
            var supplier = await _dbContext.Suppliers.FindAsync(id);

            if (supplier == null)
            {
                return NotFound(new { message = "Supplier not found." });
            }

            bool isInUse = await _dbContext.Products
                .AnyAsync(p => p.SupplierId == id && p.IsActive);

            if (isInUse)
            {
                return Conflict(new
                {
                    message = "This supplier cannot be deleted because it is assigned to a product."
                });
            }

            _dbContext.Suppliers.Remove(supplier);
            await _dbContext.SaveChangesAsync();

            return NoContent();
        }

        private static SupplierDto ToDto(Supplier supplier)
        {
            return new SupplierDto
            {
                Id = supplier.Id,
                SupplierCode = supplier.SupplierCode,
                SupplierName = supplier.SupplierName,
                Phone = supplier.Phone,
                Email = supplier.Email,
                Address = supplier.Address
            };
        }
    }
}
