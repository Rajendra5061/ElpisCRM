using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Elpis_CRM.Model;

namespace Elpis_CRM.Data
{
    /// <summary>
    /// Represents the Entity Framework Core database context for the Elpis CRM application.
    /// This class manages all entity sets (tables) and handles database interactions.
    /// </summary>
    public class AppDbContext : DbContext
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AppDbContext"/> class
        /// using the specified database context options.
        /// </summary>
        /// <param name="options">Options used to configure the database context.</param>
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        /// <summary>
        /// Gets or sets the Login table containing user authentication data.
        /// </summary>
        public DbSet<LoginModel> Login { get; set; }

        /// <summary>
        /// Gets or sets the Accounts table that stores CRM account information.
        /// </summary>
        public DbSet<Accounts> Accounts { get; set; }

        /// <summary>
        /// Gets or sets the Contacts table that holds contact information related to accounts.
        /// </summary>
        public DbSet<Contacts> Contacts { get; set; }

        /// <summary>
        /// Gets or sets the Products table storing product-related details.
        /// </summary>
        public DbSet<Products> Products { get; set; }

        /// <summary>
        /// Gets or sets the Deals table representing deal opportunities in the CRM.
        /// </summary>
        public DbSet<Deals> Deals { get; set; }

        /// <summary>
        /// Gets or sets the Templates table containing email or document templates.
        /// </summary>
        public DbSet<Template> Templates { get; set; }

        /// <summary>
        /// Gets or sets the Tasks table for managing task list items.
        /// </summary>
        public DbSet<TaskList> Tasks { get; set; }
    }
}
