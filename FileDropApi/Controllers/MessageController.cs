using FileDropApi.Models;
using FileDropApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace FileDropApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MessagesController : ControllerBase
{
    private readonly IMessageService _service;

    public MessagesController(IMessageService service)
    {
        _service = service;
    }

    // GET /api/messages
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Message>>> GetAll()
    {
        var list = await _service.GetAllMessagesAsync();
        return Ok(list);
    }

    // GET /api/messages/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Message>> GetById(int id)
    {
        var entity = await _service.GetMessageByIdAsync(id);
        if (entity == null) return NotFound();
        return Ok(entity);
    }

    // POST /api/messages
    [HttpPost]
    public async Task<ActionResult<Message>> Create([FromBody] string text)
    {
        var created = await _service.CreateMessageAsync(text);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // PUT /api/messages/5
    [HttpPut("{id}")]
    public async Task<ActionResult<Message>> Update(int id, [FromBody] Message input)
    {
        if (id != input.Id) return BadRequest();

        var updated = await _service.UpdateMessageAsync(input);
        if (updated == null) return NotFound();

        return Ok(updated);
    }

    // DELETE /api/messages/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var ok = await _service.DeleteMessageAsync(id);
        return ok ? NoContent() : NotFound();
    }
}
