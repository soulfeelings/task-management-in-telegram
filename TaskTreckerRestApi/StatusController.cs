using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace TaskTreckerRestApi
{
    [ApiController]
    [Route("api/[controller]")]
    public class StatusController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StatusController(AppDbContext context) => _context = context;

        // GET: api/statuses
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var statuses = await _context.Status.ToListAsync();
            return Ok(statuses);
        }

        // POST: api/statuses
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] StatusDto dto)
        {
            var status = new Status
            {
                NameStatus = dto.Name,
                ColorCode = dto.Color,
                IsSystem = false // Все создаваемые через API - кастомные
            };

            _context.Status.Add(status);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = status.IDstatus }, status);
        }

        // PUT: api/statuses/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] StatusDto dto)
        {
            var status = await _context.Status.FindAsync(id);
            if (status == null) return NotFound();

            // Системные статусы можно только переименовывать
            if (status.IsSystem && dto.Color != status.ColorCode)
                return BadRequest("Нельзя изменить цвет системного статуса");

            status.NameStatus = dto.Name;
            status.ColorCode = dto.Color;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/statuses/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var status = await _context.Status
                .Include(s => s.Tasks)
                .FirstOrDefaultAsync(s => s.IDstatus == id);

            if (status == null) return NotFound();

            if (status.IsSystem)
                return BadRequest("Нельзя удалить системный статус");

            if (status.Tasks.Any())
                return BadRequest("Нельзя удалить статус с привязанными задачами");

            _context.Status.Remove(status);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // GET: api/statuses/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var status = await _context.Status.FindAsync(id);
            return status == null ? NotFound() : Ok(status);
        }
    }

    public class StatusDto
    {
        public string Name { get; set; }
        public string? Color { get; set; }
    }
}
