namespace ConsoleApp1Tests;

using Xunit;
using ConsoleApp1;

public class EmailValidatorTests
{
    [Fact]
    public void GivenValidEmail_WhenIsValidEmailCalled_ShouldReturnTrue()
    {
        var emailValidator = new EmailValidator();
        bool result = emailValidator.IsValidEmail("shepelenkomykhailo@gmail.com");
        Assert.True(result);
    }
    
    [Fact]
    public void GivenEmailWithoutAtSign_WhenIsValidEmailCalled_ShouldReturnTFalse()
    {
        var emailValidator = new EmailValidator();
        bool result = emailValidator.IsValidEmail("shepelenkomykhailogmail.com");
        Assert.False(result);
    }
    
    [Fact]
    public void GivenEmailWithoutDot_WhenIsValidEmailCalled_ShouldReturnTFalse()
    {
        var emailValidator = new EmailValidator();
        bool result = emailValidator.IsValidEmail("shepelenkomykhailo@gmailcom");
        Assert.False(result);
    }
    
    [Fact]
    public void GivenEmptyString_WhenIsValidEmailCalled_ShouldReturnTFalse()
    {
        var emailValidator = new EmailValidator();
        bool result = emailValidator.IsValidEmail("");
        Assert.False(result);
    }
}

public class TodoListTests
{
    [Fact]
    public void GivenValidTask_WhenAddTaskCalled_ShouldAddTask()
    {
        var todoList = new TodoList();
        int initialTasksCount = todoList.Count;

        todoList.AddTask("Task1");
        int finalTasksCount = todoList.Count;
        
        Assert.Equal(initialTasksCount + 1, finalTasksCount);
    }
    
    [Fact]
    public void GivenEmptyTask_WhenAddTaskCalled_ShouldThrowArgumentException()
    {
        var todoList = new TodoList();
        Assert.Throws<ArgumentException>(() => todoList.AddTask(""));
    }
    
    [Fact]
    public void GivenValidTasks_WhenGetTaskCalled_ShouldReturnTaskByIndex()
    {
        var todoList = new TodoList();
        todoList.AddTask("Task1");
        todoList.AddTask("Task2");
        todoList.AddTask("Task3");

        string firstTask = todoList.GetTask(0);
        string expectedFirstTask = "Task1";
        
        Assert.Equal(expectedFirstTask, firstTask);
    }
    
    [Fact]
    public void GivenValidTasks_WhenGetTaskCalled_ShouldThrowIndexOutOfRangeException()
    {
        var todoList = new TodoList();
        todoList.AddTask("Task1");
        Assert.Throws<IndexOutOfRangeException>(() => todoList.GetTask(-1));
    }
}

public class WordCounterTests
{
    [Fact]
    public void GivenCorrectSentence_WhenCountWordCalled_ShouldReturn2()
    {
        var wordCounter = new WordCounter();
        string sentence = "Hello World";

        int wordCount = wordCounter.CountWords(sentence);
        int expectedWordCount = 2;
        
        Assert.Equal(expectedWordCount, wordCount);
    }
    
    [Fact]
    public void GivenSentenceWithExtraSpaces_WhenCountWordCalled_ShouldReturn2()
    {
        var wordCounter = new WordCounter();
        string sentence = "Hello   World";

        int wordCount = wordCounter.CountWords(sentence);
        int expectedWordCount = 2;
        
        Assert.Equal(expectedWordCount, wordCount);
    }
    
    [Fact]
    public void GivenEmptyString_WhenCountWordCalled_ShouldReturn0()
    {
        var wordCounter = new WordCounter();
        string sentence = "";

        int wordCount = wordCounter.CountWords(sentence);
        int expectedWordCount = 0;
        
        Assert.Equal(expectedWordCount, wordCount);
    }
}

