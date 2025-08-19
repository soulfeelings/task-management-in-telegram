using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace TaskTreckerRestApi
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TasksController(AppDbContext context) => _context = context;

        // GET: api/tasks?search=текст&projectId=1&cursor=0&limit=10
        [HttpGet]
        public async Task<IActionResult> GetTasks(
            [FromQuery] string? search,
            [FromQuery] int? projectId,
            [FromQuery] int cursor = 0,
            [FromQuery] int limit = 10)
        {
            var query = _context.Tasks.AsQueryable();

            if (!string.IsNullOrEmpty(search))
                query = query.Where(t => t.NameTask.Contains(search));

            if (projectId.HasValue)
                query = query.Where(t => t.ProjectID == projectId);

            var tasks = await query
                .Where(t => t.IDtask > cursor)
                .OrderBy(t => t.IDtask)
                .Take(limit)
                .ToListAsync();

            var nextCursor = tasks.LastOrDefault()?.IDtask;
            return Ok(new { tasks, nextCursor });
        }

        // POST api/tasks
        [HttpPost]
        public async Task<IActionResult> CreateTask([FromBody] Task task)
        {
            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetTasks), new { id = task.IDtask }, task);
        }

        // DELETE api/tasks/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null) return NotFound();

            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
