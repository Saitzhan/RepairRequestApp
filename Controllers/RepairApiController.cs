using Microsoft.AspNetCore.Mvc;
using RepairRequestApp.Models;
using Microsoft.EntityFrameworkCore;
using RepairRequestApp.Services; //Создаем пространство имен, где находится наш сервис


namespace RepairRequestApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RepairApiController : ControllerBase
    {
        private readonly ApplicationContext _context;//Создаем приватное поле для сервиса


        //Внедряем сервис через конструктор 
        public RepairApiController(ApplicationContext context)
        {
            _context = context;
        }

        [HttpGet("all")]
        public async Task <IActionResult> GetAll()
        {
            var requests = await _context.RepairRequests.ToListAsync();
            return Ok(requests);
        }

        [HttpGet("{id}")]
        public async Task <IActionResult> GetById(int id)
        {
            var request = await _context.RepairRequests.FindAsync(id);
            if (request == null)
            {
                return NotFound();
            }
            return Ok(request);
        }

        [HttpPost]
        public async Task <IActionResult> Create([FromBody] RepairRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            await _context.RepairRequests.AddAsync(request);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = request.Id }, request);
        }

        [HttpPut("{id}")]
        public async Task <IActionResult> Update(int id, [FromBody] RepairRequest updatedRequest)
        {
            var request = await _context.RepairRequests.FindAsync(id);
            if (request == null)
            {
                return NotFound();
            }

            request.Name = updatedRequest.Name;
            request.Type = updatedRequest.Type;

            _context.SaveChanges();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task <IActionResult> Delete(int id)
        {
            var request = await _context.RepairRequests.FindAsync(id);
            if (request == null)
            {
                return NotFound();
            }

            _context.RepairRequests.Remove(request);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet("search")]
        public async Task <IActionResult> Search(string? name, string? type)
        {
            var query = _context.RepairRequests.AsQueryable();

            if (!string.IsNullOrEmpty(name))
            {
                query = query.Where(r => r.Name.Contains(name));
            }

            if (!string.IsNullOrEmpty(type))
            {
                query = query.Where(r => r.Type.Contains(type));
            }

            var result = await query.ToListAsync();
            return Ok(result);
        }
    }
}
