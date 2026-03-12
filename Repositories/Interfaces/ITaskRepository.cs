using EmployeeTaskManagement.Models;

namespace EmployeeTaskManagement.Repositories.Interfaces
{
    public interface ITaskRepository
    {
        Task<IEnumerable<TaskItem>> GetAllAsync();

        Task<TaskItem> AddAsync(TaskItem task);

        Task UpdateStatusAsync(int taskId, int statusId);

        Task DeleteAsync(int id);

        Task<IEnumerable<TaskItem>> GetTasksByEmployeeAsync(int employeeId);

        Task<IEnumerable<TaskItem>> GetByStatusAsync(int statusId);
    }
}