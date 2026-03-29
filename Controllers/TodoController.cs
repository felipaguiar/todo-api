using Microsoft.AspNetCore.Mvc;
using TodoApi.Domain.Entities;
using TodoApi.Domain.Enums;
using TodoApi.Domain.Interface;

namespace TodoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoController : ControllerBase
    {
        private readonly ITodoService _service;

        public TodoController(ITodoService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var items = await _service.GetAllTodo();
            return Ok(items);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(long id)
        {
            var item = await _service.GetById(id);
            if (item == null)
            {
                return NotFound();
            }
            return Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> Create(TodoItem item)
        {
            await _service.Add(item);
            return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
        }

        [HttpPut]
        public async Task<IActionResult> Update(long id, TodoItem item)
        {
            if (item.Id != id)
            {
                return BadRequest();
            }

            await _service.Update(item);

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var result = await _service.Delete(id);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }

        [HttpGet("{status}/{expirationDate}")]
        public async Task<IActionResult> GetByStatusAndExpirationDate(TodoStatus status, DateOnly expirationDate)
        {
            var item = await _service.GetByStatusAndExpirationDate(status, expirationDate);
            if (item == null)
            {
                return NotFound();
            }
            return Ok(item);
        }
    }
}
