using Microsoft.AspNetCore.Mvc;
using TodoApi.Models;
using TodoApi.Services;

namespace TodoApi.Controllers;

[ApiController]
[Route("api/todos")]
public class TodosController : ControllerBase
{
    private readonly TodoService _service;

    public TodosController(TodoService service)
    {
        _service = service;
    }

    // 1. GET /api/todos  -> get all tasks
    [HttpGet]
    public ActionResult<List<TodoItem>> GetAll()
    {
        return Ok(_service.GetAll());
    }

    // 2. GET /api/todos/5  -> get one task
    [HttpGet("{id:int}")]
    public ActionResult<TodoItem> GetById(int id)
    {
        var todo = _service.GetById(id);
        if (todo == null) return NotFound(new { message = $"Task {id} not found" });
        return Ok(todo);
    }

    // 3. POST /api/todos  -> add a task
    [HttpPost]
    public ActionResult<TodoItem> Create(TodoRequest request)
    {
        var todo = _service.Add(request);
        return CreatedAtAction(nameof(GetById), new { id = todo.Id }, todo);
    }

    // 4. PUT /api/todos/5  -> update a task
    [HttpPut("{id:int}")]
    public ActionResult<TodoItem> Update(int id, TodoRequest request)
    {
        var todo = _service.Update(id, request);
        if (todo == null) return NotFound(new { message = $"Task {id} not found" });
        return Ok(todo);
    }

    // 5. DELETE /api/todos/5  -> delete a task
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var deleted = _service.Delete(id);
        if (!deleted) return NotFound(new { message = $"Task {id} not found" });
        return NoContent();
    }

    // 6. PATCH /api/todos/5/toggle  -> mark done / not done
    [HttpPatch("{id:int}/toggle")]
    public ActionResult<TodoItem> Toggle(int id)
    {
        var todo = _service.ToggleComplete(id);
        if (todo == null) return NotFound(new { message = $"Task {id} not found" });
        return Ok(todo);
    }

    // 7. GET /api/todos/completed  -> only completed tasks
    [HttpGet("completed")]
    public ActionResult<List<TodoItem>> GetCompleted()
    {
        return Ok(_service.GetByStatus(true));
    }

    // 8. GET /api/todos/pending  -> only pending tasks
    [HttpGet("pending")]
    public ActionResult<List<TodoItem>> GetPending()
    {
        return Ok(_service.GetByStatus(false));
    }

    // 9. GET /api/todos/search?keyword=learn  -> search tasks
    [HttpGet("search")]
    public ActionResult<List<TodoItem>> Search([FromQuery] string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
            return BadRequest(new { message = "Keyword is required" });
        return Ok(_service.Search(keyword));
    }

    // 10. GET /api/todos/stats  -> counts
    [HttpGet("stats")]
    public IActionResult GetStats()
    {
        return Ok(_service.GetStats());
    }
}