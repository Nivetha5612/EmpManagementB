using EmployeeTaskManagement.Data;
using EmployeeTaskManagement.Models;
using EmployeeTaskManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTaskManagement.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly AppDbContext _context;

        public TaskRepository(AppDbContext context)
        {
            _context = context;
        }

        // Get all tasks
        public async Task<IEnumerable<TaskItem>> GetAllAsync()
        {
            return await _context.Tasks
                .Include(t => t.Employee)
                .Include(t => t.Status)
                .ToListAsync();
        }

        // Get task by id
        public async Task<TaskItem?> GetByIdAsync(int id)
        {
            return await _context.Tasks
                .Include(t => t.Employee)
                .Include(t => t.Status)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        // Add task
        public async Task<TaskItem> AddAsync(TaskItem task)
        {
            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();
            return task;
        }

        // Update task
        public async Task<TaskItem?> UpdateAsync(int id, TaskItem updatedTask)
        {
            var task = await _context.Tasks.FindAsync(id);

            if (task == null)
                return null;

            task.Title = updatedTask.Title;
            task.Description = updatedTask.Description;
            task.EmployeeId = updatedTask.EmployeeId;
            task.StatusId = updatedTask.StatusId;
            task.DueDate = updatedTask.DueDate;

            await _context.SaveChangesAsync();

            return task;
        }

        // Delete task
        public async Task DeleteAsync(int id)
        {
            var task = await _context.Tasks.FindAsync(id);

            if (task != null)
            {
                _context.Tasks.Remove(task);
                await _context.SaveChangesAsync();
            }
        }

        // Tasks by employee
        public async Task<IEnumerable<TaskItem>> GetTasksByEmployeeAsync(int employeeId)
        {
            return await _context.Tasks
                .Where(t => t.EmployeeId == employeeId)
                .Include(t => t.Status)
                .ToListAsync();
        }

        // Tasks by status
        public async Task<IEnumerable<TaskItem>> GetByStatusAsync(int statusId)
        {
            return await _context.Tasks
                .Where(t => t.StatusId == statusId)
                .Include(t => t.Employee)
                .ToListAsync();
        }
        public async Task UpdateStatusAsync(int taskId, int statusId)
        {
            var task = await _context.Tasks.FindAsync(taskId);

            if (task != null)
            {
                task.StatusId = statusId;
                await _context.SaveChangesAsync();
            }
        }

    }
}