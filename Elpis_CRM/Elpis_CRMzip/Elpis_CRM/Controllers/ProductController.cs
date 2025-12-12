using Elpis_CRM.Model;
using Elpis_CRM.Services;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Elpis_CRM.Controllers
{
    /// <summary>
    /// API controller for managing product-related operations within the CRM.
    /// Provides endpoints for retrieving, creating, updating, and deleting products.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly ProductService _productService;

        /// <summary>
        /// Initializes a new instance of the <see cref="ProductsController"/>.
        /// </summary>
        /// <param name="productService">Service responsible for product operations.</param>
        public ProductsController(ProductService productService)
        {
            _productService = productService;
        }

        /// <summary>
        /// Retrieves all products from the database.
        /// </summary>
        /// <returns>A list of all available products.</returns>
        [HttpGet]
        public async Task<ActionResult<List<Products>>> GetAll()
        {
            var products = await _productService.GetAllAsync();
            return Ok(products);
        }

        /// <summary>
        /// Retrieves a specific product by its name.
        /// </summary>
        /// <param name="name">Name of the product to retrieve.</param>
        /// <returns>The product matching the provided name.</returns>
        [HttpGet("byname/{name}")]
        public async Task<ActionResult<Products>> GetByName(string name)
        {
            var product = await _productService.GetProductName(name);

            if (product == null)
            {
                return NotFound($"No products name found for Name: {name}");
            }

            return product;
        }

        /// <summary>
        /// Retrieves products belonging to a specific category.
        /// </summary>
        /// <param name="category">The category to filter products by.</param>
        /// <returns>A list of products in the specified category.</returns>
        [HttpGet("{category}")]
        public async Task<ActionResult<List<Products>>> GetByCategory(string category)
        {
            var products = await _productService.GetByCategoryAsync(category);

            if (products == null || !products.Any())
            {
                return NotFound($"No products found for category: {category}");
            }

            return Ok(products);
        }

        /// <summary>
        /// Adds a new product to the database.
        /// </summary>
        /// <param name="product">The product data to insert.</param>
        /// <returns>A success message and the newly added product.</returns>
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] Products product)
        {
            if (product == null)
            {
                return BadRequest(new { Message = "Invalid product data." });
            }

            var newProduct = await _productService.AddAsync(product);
            return Ok(new
            {
                Message = "Product added successfully",
                Product = newProduct
            });
        }

        /// <summary>
        /// Updates an existing product using its name as the identifier.
        /// </summary>
        /// <param name="name">The product name to update.</param>
        /// <param name="product">Updated product details.</param>
        /// <returns>The updated product information.</returns>
        [HttpPut("{name}")]
        public async Task<ActionResult<Products>> Update(string name, Products product)
        {
            var updated = await _productService.UpdateAsync(name, product);

            if (updated == null)
            {
                return NotFound();
            }

            return Ok(updated);
        }

        /// <summary>
        /// Deletes a product by its name.
        /// </summary>
        /// <param name="name">Name of the product to delete.</param>
        /// <returns>No content if deletion is successful.</returns>
        [HttpDelete("{name}")]
        public async Task<IActionResult> Delete(string name)
        {
            var deleted = await _productService.DeleteAsync(name);

            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
