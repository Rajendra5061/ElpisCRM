using Elpis_CRM.Data;
using Elpis_CRM.Model;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Elpis_CRM.Services
{
    /// <summary>
    /// Provides CRUD operations for managing <see cref="Deals"/> entities.
    /// This service interacts with the database via the <see cref="AppDbContext"/>.
    /// </summary>
    public class DealsService
    {
        private readonly AppDbContext _DealsDb;

        /// <summary>
        /// Initializes a new instance of the <see cref="DealsService"/> class.
        /// </summary>
        /// <param name="dealsDb">The application's database context for deals.</param>
        public DealsService(AppDbContext dealsDb)
        {
            _DealsDb = dealsDb;
        }

        /// <summary>
        /// Retrieves a deal by its unique name.
        /// </summary>
        /// <param name="Name">The name of the deal to retrieve.</param>
        /// <returns>
        /// The <see cref="Deals"/> object if found; otherwise, <c>null</c>.
        /// </returns>
        public async Task<Deals> GetById(string Name)
        {
            var deal = await _DealsDb.Deals.FindAsync(Name);
            return deal;
        }

        /// <summary>
        /// Retrieves all deals from the database.
        /// </summary>
        /// <returns>
        /// A list of <see cref="Deals"/> representing all deal records.
        /// </returns>
        public async Task<List<Deals>> GetAllAsync()
        {
            var dealList = await _DealsDb.Deals.ToListAsync();
            return dealList;
        }

        /// <summary>
        /// Adds a new deal to the database.
        /// </summary>
        /// <param name="deal">The deal entity to be added.</param>
        /// <returns>
        /// The created <see cref="Deals"/> object.
        /// </returns>
        public async Task<Deals> AddAsync(Deals deal)
        {
            _DealsDb.Deals.Add(deal);
            await _DealsDb.SaveChangesAsync();
            return deal;
        }

        /// <summary>
        /// Updates an existing deal with new values.
        /// </summary>
        /// <param name="Name">The name of the deal to update.</param>
        /// <param name="deal">The updated deal data.</param>
        /// <returns>
        /// The updated <see cref="Deals"/> object, or <c>null</c> if the deal does not exist.
        /// </returns>
        public async Task<Deals> UpdateAsync(string Name, Deals deal)
        {
            var existing = await _DealsDb.Deals.FindAsync(Name);
            if (existing == null)
            {
                return null;
            }

            existing.Name = deal.Name;
            existing.DealValue = deal.DealValue;
            existing.AccountName = deal.AccountName;
            existing.RelatedContacts = deal.RelatedContacts;
            existing.DealStage = deal.DealStage;
            existing.EnquiryNumber = deal.EnquiryNumber;

            await _DealsDb.SaveChangesAsync();
            return existing;
        }

        /// <summary>
        /// Deletes a deal from the database.
        /// </summary>
        /// <param name="Name">The name of the deal to delete.</param>
        /// <returns>
        /// <c>true</c> if the deal was deleted successfully; otherwise, <c>false</c>.
        /// </returns>
        public async Task<bool> DeleteAsync(string Name)
        {
            var deal = await _DealsDb.Deals.FindAsync(Name);
            if (deal == null)
            {
                return false;
            }

            _DealsDb.Deals.Remove(deal);
            await _DealsDb.SaveChangesAsync();
            return true;
        }
    }
}
