using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using TodoApi.Models;
using TodoApi.Services;

namespace TodoApi.Tests.Services;

public class TodoServiceTests : IDisposable
{
    private readonly Mock<ILogger<TodoService>> _loggerMock;
    private readonly TodoService _service;
    private readonly CancellationToken _cancellationToken;

    public TodoServiceTests()
    {
        _loggerMock = new Mock<ILogger<TodoService>>();
        _service = new TodoService(_loggerMock.Object);
        _cancellationToken = CancellationToken.None;
    }

    [Fact]
    public async Task CreateTodo_WithValidData_ShouldAddTodoAndReturnIt()
    {
        // Arrange
        var createDto = new CreateTodoDto(
            Title: "Test Todo",
            Description: "Test Description",
            Priority: PriorityLevel.High,
            DueDate: DateTime.UtcNow.AddDays(1)
        );

        // Act
        var result = await _service.CreateTodoAsync(createDto, _cancellationToken);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().BeGreaterThan(0);
        result.Title.Should().Be(createDto.Title);
        result.Description.Should().Be(createDto.Description);
        result.Priority.Should().Be(PriorityLevel.High);
        result.IsCompleted.Should().BeFalse();
        result.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public async Task CreateTodo_WithEmptyTitle_ShouldThrowArgumentException()
    {
        // Arrange
        var createDto = new CreateTodoDto(Title: "");

        // Act
        var act = () => _service.CreateTodoAsync(createDto, _cancellationToken);

        // Assert
        await act.Should().ThrowAsync<ArgumentException>()
            .WithMessage("*Title*");
    }

    [Fact]
    public async Task GetAllTodos_ShouldReturnAllTodos()
    {
        // Arrange
        await _service.CreateTodoAsync(new CreateTodoDto(Title: "Todo 1"), _cancellationToken);
        await _service.CreateTodoAsync(new CreateTodoDto(Title: "Todo 2"), _cancellationToken);
        await _service.CreateTodoAsync(new CreateTodoDto(Title: "Todo 3"), _cancellationToken);

        // Act
        var todos = await _service.GetAllTodosAsync(_cancellationToken);

        // Assert
        todos.Should().HaveCount(3);
    }

    [Fact]
    public async Task GetTodoSummaries_ShouldReturnOnlySummaryData()
    {
        // Arrange
        await _service.CreateTodoAsync(new CreateTodoDto(
            Title: "Test Todo", 
            Description: "Long description"), 
            _cancellationToken);

        // Act
        var summaries = await _service.GetTodoSummariesAsync(_cancellationToken);

        // Assert
        var summary = summaries.First();
        summary.Id.Should().BeGreaterThan(0);
        summary.Title.Should().Be("Test Todo");
        summary.IsCompleted.Should().BeFalse();
        summary.Priority.Should().Be(PriorityLevel.Medium);
    }

    [Fact]
    public async Task UpdateTodo_WithValidData_ShouldUpdateExistingTodo()
    {
        // Arrange
        var created = await _service.CreateTodoAsync(
            new CreateTodoDto(Title: "Original Title"), 
            _cancellationToken);
        
        var updateDto = new UpdateTodoDto(
            Title: "Updated Title",
            Description: "Updated Description",
            IsCompleted: true,
            DueDate: DateTime.UtcNow.AddDays(2),
            Priority: PriorityLevel.Critical,
            Tags: ["important", "urgent"]);

        // Act
        var result = await _service.UpdateTodoAsync(created.Id, updateDto, _cancellationToken);

        // Assert
        result.Should().NotBeNull();
        result!.Title.Should().Be("Updated Title");
        result.Description.Should().Be("Updated Description");
        result.IsCompleted.Should().BeTrue();
        result.Priority.Should().Be(PriorityLevel.Critical);
        result.Tags.Should().Contain(["important", "urgent"]);
    }

    [Fact]
    public async Task ToggleComplete_ShouldToggleIsCompleted()
    {
        // Arrange
        var created = await _service.CreateTodoAsync(
            new CreateTodoDto(Title: "Test"), 
            _cancellationToken);

        // Act
        var result1 = await _service.ToggleCompleteAsync(created.Id, _cancellationToken);
        var result2 = await _service.ToggleCompleteAsync(created.Id, _cancellationToken);

        // Assert
        result1!.IsCompleted.Should().BeTrue();
        result2!.IsCompleted.Should().BeFalse();
    }

    [Fact]
    public async Task GetTodosByPriority_ShouldReturnFilteredTodos()
    {
        // Arrange
        await _service.CreateTodoAsync(new CreateTodoDto(
            Title: "High Priority", 
            Priority: PriorityLevel.High), 
            _cancellationToken);
        await _service.CreateTodoAsync(new CreateTodoDto(
            Title: "Critical Priority", 
            Priority: PriorityLevel.Critical), 
            _cancellationToken);
        await _service.CreateTodoAsync(new CreateTodoDto(
            Title: "Medium Priority"), 
            _cancellationToken);

        // Act
        var highPriorityTodos = await _service.GetTodosByPriorityAsync(PriorityLevel.High, _cancellationToken);
        var criticalPriorityTodos = await _service.GetTodosByPriorityAsync(PriorityLevel.Critical, _cancellationToken);

        // Assert
        highPriorityTodos.Should().HaveCount(1);
        highPriorityTodos.First().Title.Should().Be("High Priority");
        criticalPriorityTodos.Should().HaveCount(1);
        criticalPriorityTodos.First().Title.Should().Be("Critical Priority");
    }

    [Fact]
    public async Task DeleteTodo_WithValidId_ShouldRemoveTodo()
    {
        // Arrange
        var created = await _service.CreateTodoAsync(
            new CreateTodoDto(Title: "To Delete"), 
            _cancellationToken);

        // Act
        var deleted = await _service.DeleteTodoAsync(created.Id, _cancellationToken);
        var getResult = await _service.GetTodoByIdAsync(created.Id, _cancellationToken);

        // Assert
        deleted.Should().BeTrue();
        getResult.Should().BeNull();
    }

    public void Dispose()
    {
        _service.Dispose();
    }
}