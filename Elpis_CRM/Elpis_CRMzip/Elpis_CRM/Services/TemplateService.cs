using Elpis_CRM.Data;
using Elpis_CRM.Model;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Elpis_CRM.Service
{
    /// <summary>
    /// Service responsible for performing CRUD operations on Templates.
    /// </summary>
    public class TemplateService
    {
        private readonly AppDbContext _templateDbContext;

        /// <summary>
        /// Initializes a new instance of the <see cref="TemplateService"/> class.
        /// </summary>
        /// <param name="templateDbContext">Database context used for Template operations.</param>
        public TemplateService(AppDbContext templateDbContext)
        {
            _templateDbContext = templateDbContext;
        }

        /// <summary>
        /// Adds a new template to the database.
        /// </summary>
        /// <param name="template">Template object to be added.</param>
        /// <returns>Returns the added <see cref="Template"/> object.</returns>
        public async Task<Template> AddTemplate(Template template)
        {
            _templateDbContext.Templates.Add(template);
            await _templateDbContext.SaveChangesAsync();
            return template;
        }

        public async Task<List<Template>> GetAllAsync()
        {
            return await _templateDbContext.Templates.ToListAsync();
        }

        /// <summary>
        /// Fetches a template by its name from the database.
        /// </summary>
        /// <param name="name">The name of the template to retrieve.</param>
        /// <returns>
        /// Returns the <see cref="Template"/> object if found; otherwise, <c>null</c>.
        /// </returns>
        public async Task<Template?> GetByNameAsync(string name)
        {
            return await _templateDbContext.Templates
                                           .FirstOrDefaultAsync(t => t.Name == name);
        }


        public async Task<Template> UpdateTemplate(string Name, Template template)
        {
            var existing = await _templateDbContext.Templates.FindAsync(Name);
            if (existing == null)
            {
                return null;
            }

            existing.Subject = template.Subject;
            existing.Body = template.Body;

            await _templateDbContext.SaveChangesAsync();
            return existing;
        }


        /// <summary>
        /// Deletes a template from the database by its name.
        /// </summary>
        /// <param name="name">The name of the template to delete.</param>
        /// <returns>
        /// Returns <c>true</c> if the template was successfully deleted; otherwise, <c>false</c>.
        /// </returns>
        public async Task<bool> DeleteTemplate(string name)
        {
            var template = await _templateDbContext.Templates.FindAsync(name);
            if (template == null)
            {
                return false;
            }
            _templateDbContext.Templates.Remove(template);
            await _templateDbContext.SaveChangesAsync();
            return true;
        }
    }
}