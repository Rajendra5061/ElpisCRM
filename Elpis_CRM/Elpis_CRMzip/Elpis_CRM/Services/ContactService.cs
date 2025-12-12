using Elpis_CRM.Data;
using Elpis_CRM.Model;
using Microsoft.EntityFrameworkCore;

namespace Elpis_CRM.Service
{
    /// <summary>
    /// Service responsible for performing CRUD operations on Contacts 
    /// and maintaining the RelatedContacts field inside Accounts.
    /// </summary>
    public class ContactService
    {
        private readonly AppDbContext _contactsDb;
        private readonly AppDbContext _accountsDb;

        /// <summary>
        /// Initializes a new instance of the <see cref="ContactService"/> class.
        /// </summary>
        /// <param name="contactDb">Database context for Contacts.</param>
        /// <param name="accountsDb">Database context for Accounts.</param>
        public ContactService(AppDbContext contactDb, AppDbContext accountsDb)
        {
            _contactsDb = contactDb;
            _accountsDb = accountsDb;
        }

        /// <summary>
        /// Retrieves all contacts from the database.
        /// </summary>
        /// <returns>A list of all contact records.</returns>
        public async Task<List<Contacts>> GetAllContacts()
        {
            return await _contactsDb.Contacts.ToListAsync();
        }

        /// <summary>
        /// Retrieves a specific contact using the contact Name as key.
        /// </summary>
        /// <param name="Name">The unique contact name.</param>
        /// <returns>The contact record if found; otherwise null.</returns>
        public async Task<Contacts> GetByIdContact(string Name)
        {
            return await _contactsDb.Contacts.FindAsync(Name);
        }

        /// <summary>
        /// Adds a new contact to the database and updates the RelatedContacts list for the account.
        /// </summary>
        /// <param name="contact">The contact entity to be added.</param>
        /// <returns>The created contact entity.</returns>
        public async Task<Contacts> AddContact(Contacts contact)
        {
            try
            {
                _contactsDb.Contacts.Add(contact);
                await _contactsDb.SaveChangesAsync();

                // Update RelatedContacts for the account
                await UpdateRelatedContacts(contact.Accounts);

                return contact;
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR:");
                Console.WriteLine(ex.Message);
                Console.WriteLine(ex.StackTrace);
                throw;
            }
        }

        /// <summary>
        /// Updates an existing contact and refreshes RelatedContacts 
        /// for both old and new accounts if the account was changed.
        /// </summary>
        /// <param name="Name">The existing contact name.</param>
        /// <param name="updated">The updated contact details.</param>
        /// <returns>The updated contact object, or null if not found.</returns>
        public async Task<Contacts> UpdateContact(string Name, Contacts contact)
        {
            var existing = await _contactsDb.Contacts.FindAsync(Name);
            if (existing == null)
            {
                return null;
            }
            string oldAccount = existing.Accounts;

            // Update contact fields
            existing.Email = contact.Email;
            existing.Phone = contact.Phone;
            existing.Work = contact.Work;
            existing.NextActivity = contact.NextActivity;
            existing.Accounts = contact.Accounts;
            existing.Score = contact.Score;
            existing.Tags = contact.Tags;
            existing.SalesOwner = contact.SalesOwner;
            existing.Status = contact.Status;
            existing.FirstName = contact.FirstName;
            existing.LastName = contact.LastName;
            existing.Address = contact.Address;
            existing.City = contact.City;

            await _contactsDb.SaveChangesAsync();

            // Update RelatedContacts for appropriate accounts
            if (oldAccount != contact.Accounts)
            {
                await UpdateRelatedContacts(oldAccount);
                await UpdateRelatedContacts(contact.Accounts);
            }
            else
            {
                await UpdateRelatedContacts(contact.Accounts);
            }

            return existing;
        }

        /// <summary>
        /// Deletes a contact from the database and updates RelatedContacts
        /// for the associated account.
        /// </summary>
        /// <param name="Name">The contact name to delete.</param>
        /// <returns>True if deletion was successful; false otherwise.</returns>
        public async Task<bool> DeleteContact(string Name)
        {
            var contact = await _contactsDb.Contacts.FindAsync(Name);
            if (contact == null)
            {
                return false;
            }
            string accountName = contact.Accounts;

            _contactsDb.Contacts.Remove(contact);
            await _contactsDb.SaveChangesAsync();

            // Refresh related contacts for this account
            await UpdateRelatedContacts(accountName);

            return true;
        }

        /// <summary>
        /// Updates the RelatedContacts field inside the Accounts table by 
        /// rebuilding the comma-separated list of all contacts under the given account.
        /// </summary>
        /// <param name="accountName">The account whose contact list must be refreshed.</param>
        private async Task UpdateRelatedContacts(string accountName)
        {
            if (string.IsNullOrEmpty(accountName))
            {
                return;
            }
            var account = await _accountsDb.Accounts
                .FirstOrDefaultAsync(a => a.Name == accountName);

            if (account == null)
            {
                return;
            }
            // Fetch all contact names linked to this account
            var contactNames = await _contactsDb.Contacts
                .Where(c => c.Accounts == accountName)
                .Select(c => c.Name)
                .ToListAsync();

            /// <summary>
            /// Sets the RelatedContacts field for the account.
            /// Joins the list of contact names into a single comma-separated string.
            /// If the list is null or empty, assigns an empty string.
            /// </summary>
            if (contactNames != null && contactNames.Count > 0)
            {
                // Join all contact names with commas
                account.RelatedContacts = string.Join(",", contactNames);
            }
            else
            {
                // If no contacts exist, store an empty string
                account.RelatedContacts = "";
            }
            await _accountsDb.SaveChangesAsync();
        }
    }
}

