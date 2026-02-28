using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.RateLimiting;
using TodoApi.Models;
using TodoApi.Services;

namespace TodoApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[EnableRateLimiting("fixed")]
public class TodoController : ControllerBase
{
    private readonly ITodoService _todoService;
    private readonly ILogger<TodoController> _logger;

    public TodoController(ITodoService todoService, ILogger<TodoController> logger)
    {
        _todoService = todoService;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType<IEnumerable<TodoItem>>(StatusCodes.Status200OK)]
    [EndpointSummary("Get all todos")]
    [EndpointDescription("Returns all todo items ordered by priority and due date")]
    public async Task<Ok<IEnumerable<TodoItem>>> GetTodos(CancellationToken cancellationToken)
    {
        var todos = await _todoService.GetAllTodosAsync(cancellationToken);
        return TypedResults.Ok(todos);
    }

    [HttpGet("summaries")]
    [ProducesResponseType<IEnumerable<TodoSummary>>(StatusCodes.Status200OK)]
    [EndpointSummary("Get todo summaries")]
    public async Task<Ok<IEnumerable<TodoSummary>>> GetTodoSummaries(CancellationToken cancellationToken)
    {
        var summaries = await _todoService.GetTodoSummariesAsync(cancellationToken);
        return TypedResults.Ok(summaries);
    }

    [HttpGet("statistics")]
    [ProducesResponseType<TodoStatistics>(StatusCodes.Status200OK)]
    [EndpointSummary("Get todo statistics")]
    public async Task<Ok<TodoStatistics>> GetStatistics(CancellationToken cancellationToken)
    {
        var stats = await _todoService.GetStatisticsAsync(cancellationToken);
        return TypedResults.Ok(stats);
    }

    [HttpGet("search")]
    [ProducesResponseType<IEnumerable<TodoItem>>(StatusCodes.Status200OK)]
    [EndpointSummary("Search todos")]
    public async Task<Ok<IEnumerable<TodoItem>>> SearchTodos([FromQuery] string q, CancellationToken cancellationToken)
    {
        var todos = await _todoService.SearchTodosAsync(q, cancellationToken);
        return TypedResults.Ok(todos);
    }

    [HttpGet("{id}", Name = "GetTodo")]
    [ProducesResponseType<TodoItem>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<Results<Ok<TodoItem>, NotFound<string>>> GetTodo(int id, CancellationToken cancellationToken)
    {
        var todo = await _todoService.GetTodoByIdAsync(id, cancellationToken);
        
        return todo is not null 
            ? TypedResults.Ok(todo) 
            : TypedResults.NotFound($"Todo with id {id} not found");
    }

    [HttpGet("priority/{priority}")]
    [ProducesResponseType<IEnumerable<TodoItem>>(StatusCodes.Status200OK)]
    public async Task<Ok<IEnumerable<TodoItem>>> GetTodosByPriority(PriorityLevel priority, CancellationToken cancellationToken)
    {
        var todos = await _todoService.GetTodosByPriorityAsync(priority, cancellationToken);
        return TypedResults.Ok(todos);
    }

    [HttpPost]
    [ProducesResponseType<TodoItem>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<Results<CreatedAtRoute<TodoItem>, BadRequest<string>>> CreateTodo(
        CreateTodoDto todoDto, 
        CancellationToken cancellationToken)
    {
        try
        {
            var todo = await _todoService.CreateTodoAsync(todoDto, cancellationToken);
            
            return TypedResults.CreatedAtRoute(
                todo, 
                nameof(GetTodo), 
                new { id = todo.Id });
        }
        catch (ArgumentException ex)
        {
            return TypedResults.BadRequest(ex.Message);
        }
    }

    [HttpPut("{id}")]
    [ProducesResponseType<TodoItem>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<Results<Ok<TodoItem>, BadRequest<string>, NotFound<string>>> UpdateTodo(
        int id, 
        UpdateTodoDto todoDto, 
        CancellationToken cancellationToken)
    {
        try
        {
            var todo = await _todoService.UpdateTodoAsync(id, todoDto, cancellationToken);
            
            return todo is not null 
                ? TypedResults.Ok(todo) 
                : TypedResults.NotFound($"Todo with id {id} not found");
        }
        catch (ArgumentException ex)
        {
            return TypedResults.BadRequest(ex.Message);
        }
    }

    [HttpPatch("{id}/toggle")]
    [ProducesResponseType<TodoItem>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<Results<Ok<TodoItem>, NotFound<string>>> ToggleComplete(int id, CancellationToken cancellationToken)
    {
        var todo = await _todoService.ToggleCompleteAsync(id, cancellationToken);
        
        return todo is not null 
            ? TypedResults.Ok(todo) 
            : TypedResults.NotFound($"Todo with id {id} not found");
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<Results<NoContent, NotFound<string>>> DeleteTodo(int id, CancellationToken cancellationToken)
    {
        var deleted = await _todoService.DeleteTodoAsync(id, cancellationToken);
        
        return deleted 
            ? TypedResults.NoContent() 
            : TypedResults.NotFound($"Todo with id {id} not found");
    }
}