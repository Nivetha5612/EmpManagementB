using EmployeeTaskManagement.DTOs;
using EmployeeTaskManagement.Models;
using EmployeeTaskManagement.Repositories.Interfaces;
using EmployeeTaskManagement.Hubs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace EmployeeTaskManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly ITaskRepository _repo;
        private readonly IHubContext<TaskHub> _hub;

        public TasksController(ITaskRepository repo, IHubContext<TaskHub> hub)
        {
            _repo = repo;
            _hub = hub;
        }

        // GET ALL TASKS
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var tasks = await _repo.GetAllAsync();
            return Ok(tasks);
        }

        // CREATE TASK
        [HttpPost]
        public async Task<IActionResult> Create(CreateTaskDto dto)
        {
            var task = new TaskItem
            {
                Title = dto.Title,
                Description = dto.Description,
                DueDate = dto.DueDate,
                EmployeeId = dto.EmployeeId,
                StatusId = dto.Status,
                CreatedAt = DateTime.UtcNow
            };

            var result = await _repo.AddAsync(task);

            // SIGNALR NOTIFICATION
            await _hub.Clients.All.SendAsync("ReceiveTaskUpdate", "Task Created");

            return Ok(result);
        }

        // GET TASKS BY STATUS
        [HttpGet("status/{statusId}")]
        public async Task<IActionResult> GetByStatus(int statusId)
        {
            var tasks = await _repo.GetByStatusAsync(statusId);
            return Ok(tasks);
        }

        
        [HttpPut("update-status")]
        public async Task<IActionResult> UpdateStatus([FromBody] UpdateTaskStatusDto dto)
        {
            try
            {
                await _repo.UpdateStatusAsync(dto.TaskId, dto.StatusId);

               
                await _hub.Clients.All.SendAsync("ReceiveTaskUpdate", "Task Updated");

                return Ok("Task status updated successfully");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

       
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _repo.DeleteAsync(id);

           
            await _hub.Clients.All.SendAsync("ReceiveTaskUpdate", "Task Deleted");

            return Ok("Task deleted");
        }

        
        [HttpGet("employee/{employeeId}")]
        public async Task<IActionResult> GetTasksByEmployee(int employeeId)
        {
            var tasks = await _repo.GetTasksByEmployeeAsync(employeeId);
            return Ok(tasks);
        }
    }
}