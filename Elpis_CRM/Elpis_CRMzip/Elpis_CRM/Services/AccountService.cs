using Elpis_CRM.Data;
using Elpis_CRM.Model;
using Microsoft.EntityFrameworkCore;
using System;

namespace Elpis_CRM.Services
{
    /// <summary>
    /// Provides CRUD operations for managing <see cref="Accounts"/> entities.
    /// This service interacts with the database through the <see cref="AppDbContext"/>.
    /// </summary>
    public class AccountService
    {
        private readonly AppDbContext _db;

        /// <summary>
        /// Initializes a new instance of the <see cref="AccountService"/> class.
        /// </summary>
        /// <param name="db">The application's database context.</param>
        public AccountService(AppDbContext db)
        {
            _db = db;
        }

        /// <summary>
        /// Retrieves all account records from the database.
        /// </summary>
        /// <returns>
        /// A list of <see cref="Accounts"/> objects representing all accounts.
        /// </returns>
        public async Task<List<Accounts>> GetAllAsync()
        {
            var accountList = await _db.Accounts.ToListAsync();
            return accountList;
        }

        /// <summary>
        /// Retrieves an account by its unique name.
        /// </summary>
        /// <param name="Name">The name of the account to fetch.</param>
        /// <returns>
        /// The <see cref="Accounts"/> object if found; otherwise, <c>null</c>.
        /// </returns>
        public async Task<Accounts> GetByIdAsync(string Name)
        {
            var account = await _db.Accounts.FindAsync(Name);
            return account;
        }

        /// <summary>
        /// Adds a new account to the database.
        /// </summary>
        /// <param name="account">The account entity to be added.</param>
        /// <returns>
        /// The created <see cref="Accounts"/> object.
        /// </returns>
        public async Task<Accounts> AddAsync(Accounts account)
        {
            _db.Accounts.Add(account);
            await _db.SaveChangesAsync();
            return account;
        }

        /// <summary>
        /// Updates an existing account with new values.
        /// </summary>
        /// <param name="Name">The name of the account to update.</param>
        /// <param name="account">The updated account information.</param>
        /// <returns>
        /// The updated <see cref="Accounts"/> object, or <c>null</c> if the account is not found.
        /// </returns>
        public async Task<Accounts> UpdateAsync(string Name, Accounts account)
        {
            var existing = await _db.Accounts.FindAsync(Name);
            if (existing == null)
            {
                return null;
            }

            existing.RelatedContacts = account.RelatedContacts;
            existing.Website = account.Website;
            existing.OpenDealsAmount = account.OpenDealsAmount;
            existing.SalesOwner = account.SalesOwner;
            existing.NextActivity = account.NextActivity;
            existing.Enquiry = account.Enquiry;

            await _db.SaveChangesAsync();
            return existing;
        }

        /// <summary>
        /// Deletes an account from the database.
        /// </summary>
        /// <param name="Name">The name of the account to delete.</param>
        /// <returns>
        /// <c>true</c> if the account was successfully deleted; otherwise, <c>false</c>.
        /// </returns>
        public async Task<bool> DeleteAsync(string Name)
        {
            var account = await _db.Accounts.FindAsync(Name);
            if (account == null)
            {
                return false;
            }

            _db.Accounts.Remove(account);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
