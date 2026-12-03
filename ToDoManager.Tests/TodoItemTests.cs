using Microsoft.VisualBasic;
using System.Text.Json;

namespace ToDoManager.Tests;

public class TodoItemTests
{
    [SetUp]
    public void Setup()
    {
    }

    [Test]
    public void Test1()
    {
        Assert.Pass();
    }

    [TestCase (-1, true, true)]
    [TestCase (-1, false, false)]
    [TestCase (1, false, false)]
    [TestCase (1, true, true)]
    [TestCase (0, false, false)]
    [TestCase (0, true, true)]
    public void Deserialize_WithDifferentDueDates_PreservesCompletionStatus(
       int   dayFromatoday,
       bool savedStatus,
       bool expectedStatus
       )
    {
        //Arange
        DateTime dueDate = DateTime.Today.AddDays(dayFromatoday);

        string json = JsonSerializer.Serialize(new
        {
            ID = 1,
            Title = "Учебна задача",
            Description = "Учебна задача",
            DueDate = dueDate,
            IsCompleted = savedStatus,
        });

        //Act
        TodoItem? todo = JsonSerializer.Deserialize<TodoItem>(json);

        //Assert
        Assert.That(todo, Is.Not.Null);
        Assert.That(todo!.IsCompleted, Is.EqualTo(expectedStatus));
        Assert.That(todo.DueDate, Is.EqualTo(dueDate));
    }
}
