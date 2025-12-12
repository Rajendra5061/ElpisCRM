using Elpis_CRM.Model;
using Elpis_CRM.Service;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Elpis_CRM.Controllers
{
    /// <summary>
    /// API controller for managing template operations such as 
    /// creating, retrieving, and deleting templates.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class TemplateController : ControllerBase
    {
        private readonly TemplateService _templateService;

        /// <summary>
        /// Initializes a new instance of the <see cref="TemplateController"/> class.
        /// </summary>
        /// <param name="templateService">Service instance used to handle template logic.</param>
        public TemplateController(TemplateService templateService)
        {
            _templateService = templateService;
        }

        /// <summary>
        /// Creates a new template and saves it to the database.
        /// </summary>
        /// <param name="template">The <see cref="Template"/> object to create.</param>
        /// <returns>
        /// Returns the created <see cref="Template"/> with a 201 Created response, 
        /// including the location header of the new resource.
        /// </returns>
        [HttpPost]
        public async Task<ActionResult<Template>> Create([FromBody] Template template)
        {
            var created = await _templateService.AddTemplate(template);
            return CreatedAtAction(nameof(GetByName), new { Name = created.Name }, created);
        }

        [HttpGet]
        public async Task<ActionResult<List<Template>>> GetAll()
        {
            return await _templateService.GetAllAsync();
        }

        /// <summary>
        /// Retrieves a template by its unique name.
        /// </summary>
        /// <param name="name">The name of the template to fetch.</param>
        /// <returns>
        /// Returns <see cref="Template"/> details if found; otherwise, 
        /// returns a 404 Not Found response.
        /// </returns>
        [HttpGet("{name}")]
        public async Task<ActionResult<Template>> GetByName(string name)
        {
            var template = await _templateService.GetByNameAsync(name);
            if (template == null)
            {
                return NotFound($"No template found for name '{name}'.");
            }
            return Ok(template);
        }

        [HttpPut("{Name}")]
        public async Task<ActionResult<Template>> UpdateTemplate(string Name, [FromBody] Template template)
        {
            var updated = await _templateService.UpdateTemplate(Name, template);
            if (updated == null)
            {
                return NotFound();
            }
            return Ok("Updated successfully");
        }


        /// <summary>
        /// Deletes a template from the database using its name.
        /// </summary>
        /// <param name="Name">The name of the template to delete.</param>
        /// <returns>
        /// Returns 200 OK if the template was deleted successfully, 
        /// or 404 Not Found if it doesn’t exist.
        /// </returns>
        [HttpDelete("{Name}")]
        public async Task<ActionResult> Delete(string Name)
        {
            var result = await _templateService.DeleteTemplate(Name);
            if (!result)
            {
                return NotFound($"Template '{Name}' not found.");
            }
            return Ok("Deleted Successfully");
        }
    }
}
