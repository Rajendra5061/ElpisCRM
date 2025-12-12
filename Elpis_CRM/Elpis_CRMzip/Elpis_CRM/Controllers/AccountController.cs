using Elpis_CRM.Model;
using Elpis_CRM.Services;
using Microsoft.AspNetCore.Mvc;

namespace Elpis_CRM.Controllers
{
    /// <summary>
    /// API Controller responsible for managing Accounts in the CRM system.
    /// Provides CRUD operations such as create, update, delete, and fetch accounts.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AccountsController : ControllerBase
    {
        private readonly AccountService _service;

        /// <summary>
        /// Initializes a new instance of the <see cref="AccountsController"/> class.
        /// </summary>
        /// <param name="service">The service layer handling business logic for accounts.</param>
        public AccountsController(AccountService service)
        {
            _service = service;
        }

        /// <summary>
        /// Retrieves all account records.
        /// </summary>
        /// <returns>A list of all accounts.</returns>
        [HttpGet]
        public async Task<ActionResult<List<Accounts>>> GetAll()
        {
            return await _service.GetAllAsync();
        }

        /// <summary>
        /// Retrieves a single account using its unique Name.
        /// </summary>
        /// <param name="Name">The account name to search for.</param>
        /// <returns>The matching account if found; otherwise, NotFound.</returns>
        [HttpGet("{Name}")]
        public async Task<ActionResult<Accounts>> GetById(string Name)
        {
            var account = await _service.GetByIdAsync(Name);
            if (account == null)
            {
                return NotFound();
            }
            return account;
        }

        /// <summary>
        /// Creates a new account.
        /// </summary>
        /// <param name="account">The account model to be created.</param>
        /// <returns>The created account with a 201 Created response.</returns>
        [HttpPost]
        public async Task<ActionResult<Accounts>> Create([FromBody] Accounts account)
        {
            var created = await _service.AddAsync(account);
            return CreatedAtAction(nameof(GetById), new { Name = created.Name }, created);
        }

        /// <summary>
        /// Updates an existing account identified by Name.
        /// </summary>
        /// <param name="Name">The account name to update.</param>
        /// <param name="account">The updated account data.</param>
        /// <returns>The updated account if found; otherwise, NotFound.</returns>
        [HttpPut("{Name}")]
        public async Task<ActionResult<Accounts>> Update(string Name, [FromBody] Accounts account)
        {
            var updated = await _service.UpdateAsync(Name, account);
            if (updated == null)
            {
                return NotFound();
            }
            return updated;
        }

        /// <summary>
        /// Deletes an account using its Name.
        /// </summary>
        /// <param name="Name">The account name to delete.</param>
        /// <returns>NoContent if deleted successfully; otherwise, NotFound.</returns>
        [HttpDelete("{Name}")]
        public async Task<ActionResult> Delete(string Name)
        {
            var result = await _service.DeleteAsync(Name);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
