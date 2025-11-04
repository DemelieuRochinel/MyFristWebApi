using Microsoft.AspNetCore.Http.HttpResults;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

//let build a todo list web api that will save our task and the 


List<Todo> todos = new List<Todo>();


//getting the target todo task.
app.MapGet("/todos/", () =>  todos);

app.MapGet("/todos{id}", Results<Ok<Todo>, NotFound> (int id) =>
{
    var targetTodo = todos.SingleOrDefault(t => t.Id == id);
    return targetTodo is null ? TypedResults.NotFound() : TypedResults.Ok(targetTodo);
});

//create a task
app.MapPost("/todos", (Todo task) =>
{
    todos.Add(task);
    return TypedResults.Created("/todos{id}", task);
});

//delating a task

app.MapDelete("/todos{id}", (int id) =>
{
    todos.RemoveAll(t => id == t.Id);
    return TypedResults.NoContent();
});

app.Run();
public record Todo
    (int Id, string Name, DateTime DueDate, bool IsCompleted);
