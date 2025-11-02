using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.Models;

public class TodoTests
{
    [Fact]
    public async Task CanCreateAndQueryTodo()
    {
        var opts = new DbContextOptionsBuilder<TodoDb>()
            .UseInMemoryDatabase("testdb").Options;

        await using var db = new TodoDb(opts);
        db.Todos.Add(new Todo { Title = "write tests" });
        await db.SaveChangesAsync();

        var it = await db.Todos.FirstAsync();
        Assert.Equal("write tests", it.Title);
        Assert.False(it.Done);
    }
}
