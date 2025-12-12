using Elpis_CRM.Model;
using Elpis_CRM.Services;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Elpis_CRM.Controllers
{
    /// <summary>
    /// API Controller responsible for managing Deals, including fetching,
    /// creating, updating, and deleting deal records.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class DealsController : Controller
    {
        private readonly DealsService _dealService;

        /// <summary>
        /// Initializes a new instance of the <see cref="DealsController"/> class.
        /// </summary>
        /// <param name="dealService">Service used to manage deal operations.</param>
        public DealsController(DealsService dealService)
        {
            _dealService = dealService;
        }

        /// <summary>
        /// Retrieves a deal by its unique name.
        /// </summary>
        /// <param name="Name">The name of the deal to retrieve.</param>
        /// <returns>
        /// Returns the deal if found; otherwise returns 404 Not Found.
        /// </returns>
        [HttpGet("{Name}")]
        public async Task<ActionResult<Deals>> GetById(string Name)
        {
            var deal = await _dealService.GetById(Name);
            if (deal == null)
            {
                return NotFound();
            }
            return deal;
        }

        /// <summary>
        /// Retrieves all deals available in the system.
        /// </summary>
        /// <returns>A list of all deals.</returns>
        [HttpGet]
        public async Task<ActionResult<List<Deals>>> GetAll()
        {
            return await _dealService.GetAllAsync();
        }

        /// <summary>
        /// Creates a new deal entry.
        /// </summary>
        /// <param name="deal">The deal object containing all necessary details.</param>
        /// <returns>The created deal object.</returns>
        [HttpPost]
        public async Task<ActionResult<Deals>> Create([FromBody] Deals deal)
        {
            var created = await _dealService.AddAsync(deal);
            return created;
        }

        /// <summary>
        /// Updates an existing deal based on its name.
        /// </summary>
        /// <param name="Name">The name of the deal to update.</param>
        /// <param name="deal">The updated deal object.</param>
        /// <returns>
        /// Returns the updated deal if successful; otherwise 404 Not Found.
        /// </returns>
        [HttpPut("{Name}")]
        public async Task<ActionResult<Deals>> Update(string Name, [FromBody] Deals deal)
        {
            var updated = await _dealService.UpdateAsync(Name, deal);
            if (updated == null)
            {
                return NotFound();
            }
            return updated;
        }

        /// <summary>
        /// Deletes a deal by its name.
        /// </summary>
        /// <param name="Name">The name of the deal to delete.</param>
        /// <returns>
        /// Returns success message if deleted; otherwise 404 Not Found.
        /// </returns>
        [HttpDelete("{Name}")]
        public async Task<ActionResult> Delete(string Name)
        {
            var result = await _dealService.DeleteAsync(Name);
            if (!result)
            {
                return NotFound();
            }
            return Ok("Deleted Successfully");
        }
    }
}
