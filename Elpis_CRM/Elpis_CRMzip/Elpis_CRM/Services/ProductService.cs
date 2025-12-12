using Elpis_CRM.Data;
using Elpis_CRM.Model;
using Microsoft.EntityFrameworkCore;

namespace Elpis_CRM.Services
{
    /// <summary>
    /// Provides CRUD operations and category-based filtering 
    /// for managing products in the Elpis CRM system.
    /// </summary>
    public class ProductService
    {
        private readonly AppDbContext _productDb;

        /// <summary>
        /// Initializes a new instance of the <see cref="ProductService"/> class.
        /// </summary>
        /// <param name="productDb">The application's database context for products.</param>
        public ProductService(AppDbContext productDb)
        {
            _productDb = productDb;
        }

        /// <summary>
        /// Retrieves all products from the database.
        /// </summary>
        /// <returns>A list of all <see cref="Products"/>.</returns>
        public async Task<List<Products>> GetAllAsync()
        {
            var productList = await _productDb.Products.ToListAsync();
            return productList;
        }

        /// <summary>
        /// Retrieves a product by its name (primary key).
        /// </summary>
        /// <param name="name">The name of the product to find.</param>
        /// <returns>The matching <see cref="Products"/> if found; otherwise, null.</returns>
        public async Task<Products> GetProductName(string name)
        {
            var product = await _productDb.Products.FindAsync(name);
            return product;
        }

        /// <summary>
        /// Retrieves all products belonging to a specific category.
        /// </summary>
        /// <param name="category">The category to filter products by.</param>
        /// <returns>A list of products within the specified category.</returns>
        public async Task<List<Products>> GetByCategoryAsync(string category)
        {
            var productCategory = await _productDb.Products
                                   .Where(p => p.Category == category)
                                   .ToListAsync();
            return productCategory;
        }

        /// <summary>
        /// Adds a new product to the database.
        /// </summary>
        /// <param name="Product">The product object to be added.</param>
        /// <returns>The newly added product.</returns>
        public async Task<Products> AddAsync(Products Product)
        {
            _productDb.Products.Add(Product);
            await _productDb.SaveChangesAsync();
            return Product;
        }

        /// <summary>
        /// Updates an existing product by name.
        /// </summary>
        /// <param name="Name">The name of the product to update.</param>
        /// <param name="Product">The updated product data.</param>
        /// <returns>
        /// The updated <see cref="Products"/> object if found; otherwise, null.
        /// </returns>
        public async Task<Products> UpdateAsync(string Name, Products Product)
        {
            var existing = await _productDb.Products.FindAsync(Name);
            if (existing == null)
            {
                return null;
            }

            existing.Active = Product.Active;
            existing.BaseCurrencyAmount = Product.BaseCurrencyAmount;
            existing.Category = Product.Category;
            existing.CreatedAt = Product.CreatedAt;
            existing.CreatedBy = Product.CreatedBy;

            await _productDb.SaveChangesAsync();
            return existing;
        }

        /// <summary>
        /// Deletes a product by name.
        /// </summary>
        /// <param name="Name">The name of the product to delete.</param>
        /// <returns><c>true</c> if deletion succeeded; otherwise, <c>false</c>.</returns>
        public async Task<bool> DeleteAsync(string Name)
        {
            var product = await _productDb.Products.FindAsync(Name);
            if (product == null)
            {
                return false;
            }

            _productDb.Products.Remove(product);
            await _productDb.SaveChangesAsync();
            return true;
        }
    }
}
