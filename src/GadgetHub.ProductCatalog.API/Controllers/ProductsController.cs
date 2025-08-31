using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GadgetHub.ProductCatalog.API.Data;
using GadgetHub.Shared.Models;

namespace GadgetHub.ProductCatalog.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly ProductCatalogDbContext _context;
        private readonly ILogger<ProductsController> _logger;

        public ProductsController(ProductCatalogDbContext context, ILogger<ProductsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Get all products with optional filtering
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts(
            [FromQuery] string? category = null,
            [FromQuery] string? brand = null,
            [FromQuery] bool activeOnly = true)
        {
            try
            {
                var query = _context.Products.AsQueryable();

                if (activeOnly)
                    query = query.Where(p => p.IsActive);

                if (!string.IsNullOrEmpty(category))
                    query = query.Where(p => p.Category.ToLower().Contains(category.ToLower()));

                if (!string.IsNullOrEmpty(brand))
                    query = query.Where(p => p.Brand.ToLower().Contains(brand.ToLower()));

                var products = await query.OrderBy(p => p.Name).ToListAsync();
                return Ok(products);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving products");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Get product by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetProduct(int id)
        {
            try
            {
                var product = await _context.Products.FindAsync(id);

                if (product == null)
                {
                    return NotFound($"Product with ID {id} not found");
                }

                return Ok(product);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving product {ProductId}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Get products by multiple IDs
        /// </summary>
        [HttpPost("batch")]
        public async Task<ActionResult<IEnumerable<Product>>> GetProductsBatch([FromBody] List<int> productIds)
        {
            try
            {
                if (productIds == null || !productIds.Any())
                {
                    return BadRequest("Product IDs are required");
                }

                var products = await _context.Products
                    .Where(p => productIds.Contains(p.Id) && p.IsActive)
                    .ToListAsync();

                return Ok(products);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving products batch");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Get product by SKU
        /// </summary>
        [HttpGet("sku/{sku}")]
        public async Task<ActionResult<Product>> GetProductBySku(string sku)
        {
            try
            {
                var product = await _context.Products
                    .FirstOrDefaultAsync(p => p.SKU == sku && p.IsActive);

                if (product == null)
                {
                    return NotFound($"Product with SKU {sku} not found");
                }

                return Ok(product);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving product by SKU {SKU}", sku);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Search products by name or description
        /// </summary>
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<Product>>> SearchProducts([FromQuery] string query)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(query))
                {
                    return BadRequest("Search query is required");
                }

                var products = await _context.Products
                    .Where(p => p.IsActive && 
                               (p.Name.ToLower().Contains(query.ToLower()) ||
                                p.Description.ToLower().Contains(query.ToLower())))
                    .OrderBy(p => p.Name)
                    .ToListAsync();

                return Ok(products);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching products with query {Query}", query);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Get all product categories
        /// </summary>
        [HttpGet("categories")]
        public async Task<ActionResult<IEnumerable<string>>> GetCategories()
        {
            try
            {
                var categories = await _context.Products
                    .Where(p => p.IsActive)
                    .Select(p => p.Category)
                    .Distinct()
                    .OrderBy(c => c)
                    .ToListAsync();

                return Ok(categories);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving categories");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Get all product brands
        /// </summary>
        [HttpGet("brands")]
        public async Task<ActionResult<IEnumerable<string>>> GetBrands()
        {
            try
            {
                var brands = await _context.Products
                    .Where(p => p.IsActive)
                    .Select(p => p.Brand)
                    .Distinct()
                    .OrderBy(b => b)
                    .ToListAsync();

                return Ok(brands);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving brands");
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
