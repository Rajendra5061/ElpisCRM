using Elpis_CRM.Model;
using Elpis_CRM.Service;
using Microsoft.AspNetCore.Mvc;

namespace Elpis_CRM.Controllers
{
    /// <summary>
    /// API Controller for managing Contact records in the CRM system.
    /// Provides endpoints for creating, reading, updating, and deleting Contacts.
    /// Automatically syncs RelatedContacts in Accounts based on the service logic.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ContactController : Controller
    {
        private readonly ContactService _contactService;

        /// <summary>
        /// Initializes a new instance of the <see cref="ContactController"/> class.
        /// </summary>
        /// <param name="service">Injected ContactService instance.</param>
        public ContactController(ContactService service)
        {
            _contactService = service;
        }

        /// <summary>
        /// Retrieves all contacts available in the system.
        /// </summary>
        /// <returns>A list of contacts.</returns>
        [HttpGet]
        public async Task<ActionResult<List<Contacts>>> GetAll()
        {
            var contacts = await _contactService.GetAllContacts();
            return Ok(contacts);
        }

        /// <summary>
        /// Retrieves a contact by unique Name.
        /// </summary>
        /// <param name="Name">The contact name to search for.</param>
        /// <returns>The matching contact if found.</returns>
        [HttpGet("{Name}")]
        public async Task<ActionResult<Contacts>> GetById(string Name)
        {
            var contact = await _contactService.GetByIdContact(Name);

            if (contact == null)
            {
                return NotFound($"Contact with name '{Name}' not found.");
            }
            return Ok(contact);
        }

        /// <summary>
        /// Creates a new contact record and updates RelatedContacts
        /// for the associated account automatically.
        /// </summary>
        /// <param name="contact">The contact data to create.</param>
        /// <returns>The newly created contact.</returns>
        [HttpPost]
        public async Task<ActionResult<Contacts>> Create([FromBody] Contacts contact)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var created = await _contactService.AddContact(contact);

            if (created == null)
            {
                return StatusCode(500, "Failed to create contact.");
            }
            return CreatedAtAction(nameof(GetById), new { Name = created.Name }, created);
        }

        /// <summary>
        /// Updates an existing contact by name.
        /// Automatically refreshes RelatedContacts in Accounts when account changes.
        /// </summary>
        /// <param name="Name">The existing contact name.</param>
        /// <param name="contact">The updated contact details.</param>
        /// <returns>Message indicating update status.</returns>
        [HttpPut("{Name}")]
        public async Task<ActionResult> Update(string Name, [FromBody] Contacts contact)
        {
            var updated = await _contactService.UpdateContact(Name, contact);

            if (updated == null)
            {
                return NotFound($"Contact with name '{Name}' not found.");
            }
            return Ok("Updated Successfully");
        }

        /// <summary>
        /// Deletes a contact by name and updates RelatedContacts automatically.
        /// </summary>
        /// <param name="Name">The contact name to delete.</param>
        /// <returns>Message indicating delete status.</returns>
        [HttpDelete("{Name}")]
        public async Task<ActionResult> Delete(string Name)
        {
            var result = await _contactService.DeleteContact(Name);

            if (!result)
            {
                return NotFound($"Contact with name '{Name}' not found.");
            }
            return Ok("Deleted Successfully");
        }
    }
}
