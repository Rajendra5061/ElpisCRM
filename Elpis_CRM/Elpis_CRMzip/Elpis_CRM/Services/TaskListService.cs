using Elpis_CRM.Data;
using Elpis_CRM.Model;
using Microsoft.EntityFrameworkCore;

namespace Elpis_CRM.Services
{
    /// <summary>
    /// Service responsible for managing task list operations
    /// such as adding, retrieving, updating, and deleting tasks.
    /// </summary>
    public class TaskListService
    {
        private readonly AppDbContext _taskListDb;

        /// <summary>
        /// Initializes a new instance of the <see cref="TaskListService"/> class.
        /// </summary>
        /// <param name="taskListDb">Database context for task list operations.</param>
        public TaskListService(AppDbContext taskListDb)
        {
            _taskListDb = taskListDb;
        }

        /// <summary>
        /// Adds a new task to the database.
        /// </summary>
        /// <param name="task">Task object containing task details.</param>
        /// <returns>Returns the newly added task.</returns>
        public async Task<TaskList> AddTask(TaskList task)
        {
            _taskListDb.Tasks.Add(task);
            await _taskListDb.SaveChangesAsync();
            return task;
        }

        /// <summary>
        /// Retrieves all tasks from the database.
        /// </summary>
        /// <returns>List of all task entries.</returns>
        public async Task<List<TaskList>> GetAllTasks()
        {
            return await _taskListDb.Tasks.ToListAsync();
        }

        /// <summary>
        /// Updates a task based on its Title.
        /// </summary>
        /// <param name="Title">The title of the task to update.</param>
        /// <param name="task">Updated task details.</param>
        /// <returns>Returns the updated task if found, otherwise null.</returns>
        public async Task<TaskList> UpdateTask(string Title, TaskList task)
        {
            var existing = await _taskListDb.Tasks
                .FirstOrDefaultAsync(p => p.Title == Title);

            if (existing == null)
            {
                return null;
            }

            existing.Title = task.Title;
            existing.Description = task.Description;
            existing.TaskType = task.TaskType;
            existing.DueDate = task.DueDate;
            existing.OutCome = task.OutCome;
            existing.Owner = task.Owner;
            existing.RelatedTo = task.RelatedTo;
            existing.Collaborators = task.Collaborators;

            await _taskListDb.SaveChangesAsync();
            return existing;
        }

        /// <summary>
        /// Deletes a task from the database based on its Title.
        /// </summary>
        /// <param name="Title">The title of the task to delete.</param>
        /// <returns>True if deletion is successful, otherwise false.</returns>
        public async Task<bool> DeleteTask(string Title)
        {
            var task = await _taskListDb.Tasks.FindAsync(Title);

            if (task == null)
            {
                return false;
            }

            _taskListDb.Tasks.Remove(task);
            await _taskListDb.SaveChangesAsync();
            return true;
        }
    }
}
