using Elpis_CRM.Model;
using Elpis_CRM.Services;
using Microsoft.AspNetCore.Mvc;

namespace Elpis_CRM.Controllers
{
    /// <summary>
    /// API Controller for managing task list operations such as
    /// adding, retrieving, updating, and deleting tasks.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class TaskListController : Controller
    {
        private readonly TaskListService _taskListService;

        /// <summary>
        /// Initializes a new instance of the <see cref="TaskListController"/> class.
        /// </summary>
        /// <param name="taskListService">Injected TaskList service instance.</param>
        public TaskListController(TaskListService taskListService)
        {
            _taskListService = taskListService;
        }

        /// <summary>
        /// Adds a new task to the task list.
        /// </summary>
        /// <param name="task">Task object containing task details.</param>
        /// <returns>Returns success message with created task details.</returns>
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] TaskList task)
        {
            if (task == null)
            {
                return BadRequest(new { Message = "Invalid Task data." });
            }

            var newTask = await _taskListService.AddTask(task);

            return Ok(new
            {
                Message = "Task added successfully",
                Product = newTask
            });
        }

        /// <summary>
        /// Retrieves all tasks from the database.
        /// </summary>
        /// <returns>List of all TaskList items.</returns>
        [HttpGet]
        public async Task<ActionResult<List<TaskList>>> GetAll()
        {
            var tasks = await _taskListService.GetAllTasks();
            return Ok(tasks);
        }

        /// <summary>
        /// Updates an existing task with the specified title.
        /// </summary>
        /// <param name="Title">Title of the task to update.</param>
        /// <param name="task">Updated task details.</param>
        /// <returns>Returns success message or NotFound if not found.</returns>
        [HttpPut("{Title}")]
        public async Task<ActionResult<TaskList>> Update(string Title, TaskList task)
        {
            var updated = await _taskListService.UpdateTask(Title, task);

            if (updated == null)
            {
                return NotFound($"Title not found with Name: {Title}");
            }
            return Ok("Updated successfully");
        }

        /// <summary>
        /// Deletes an existing task based on its title.
        /// </summary>
        /// <param name="Title">The title of the task to delete.</param>
        /// <returns>Returns success message or NotFound if task does not exist.</returns>
        [HttpDelete("{Title}")]
        public async Task<IActionResult> Delete(string Title)
        {
            var deleted = await _taskListService.DeleteTask(Title);

            if (deleted == null)
            {
                return NotFound($"Title not found with Name: {Title}");
            }
            return Ok("Deleted successfully");
        }
    }
}
