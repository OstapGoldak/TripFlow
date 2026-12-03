using System.Data.Common;
using TripFlow.BLL;

namespace TripFlow.Tests;

/// <summary>
/// Модульні тести UserErrorMessages: користувач отримує зрозуміле повідомлення,
/// а технічний текст винятку не потрапляє на екран.
/// </summary>
public class UserErrorMessagesTests
{
    private const string Action = "Не вдалося зберегти подію";

    // DbException абстрактний (його спадкує SqlException), тому для тесту потрібен власний нащадок
    private sealed class FakeDbException(string message) : DbException(message);

    [Fact]
    public void Describe_DatabaseError_ReturnsDatabaseMessage()
    {
        var message = UserErrorMessages.Describe(Action, new FakeDbException("Login failed for user"));

        Assert.Equal($"{Action}. {UserErrorMessages.Database}", message);
    }

    [Fact]
    public void Describe_AccessDenied_ReturnsFileAccessMessage()
    {
        var message = UserErrorMessages.Describe(Action, new UnauthorizedAccessException("Access to C:\\x is denied"));

        Assert.Equal($"{Action}. {UserErrorMessages.FileAccess}", message);
    }

    [Fact]
    public void Describe_IoErrorAndItsSubclasses_ReturnFileReadWriteMessage()
    {
        Assert.EndsWith(UserErrorMessages.FileReadWrite,
            UserErrorMessages.Describe(Action, new IOException("The file is in use")));
        Assert.EndsWith(UserErrorMessages.FileReadWrite,
            UserErrorMessages.Describe(Action, new FileNotFoundException("Could not find file")));
    }

    [Fact]
    public void Describe_Timeout_ReturnsTimeoutMessage()
    {
        var message = UserErrorMessages.Describe(Action, new TimeoutException());

        Assert.Equal($"{Action}. {UserErrorMessages.Timeout}", message);
    }

    [Fact]
    public void Describe_UnknownError_ReturnsGeneralMessage()
    {
        var message = UserErrorMessages.Describe(Action, new InvalidOperationException("Sequence contains no elements"));

        Assert.Equal($"{Action}. {UserErrorMessages.Unexpected}", message);
    }

    [Theory]
    [InlineData("Login failed for user 'DOMAIN\\artem'")]
    [InlineData("Cannot open database \"TripFlow\" requested by the login")]
    public void Describe_NeverShowsTechnicalDetails(string technicalText)
    {
        var fromDatabase = UserErrorMessages.Describe(Action, new FakeDbException(technicalText));
        var fromUnknown = UserErrorMessages.Describe(Action, new Exception(technicalText));

        Assert.DoesNotContain(technicalText, fromDatabase);
        Assert.DoesNotContain(technicalText, fromUnknown);
    }

    [Fact]
    public void Describe_SingleWrappedException_UsesInnerException()
    {
        var wrapped = new AggregateException(new FakeDbException("Network error"));

        var message = UserErrorMessages.Describe(Action, wrapped);

        Assert.EndsWith(UserErrorMessages.Database, message);
    }

    [Theory]
    [InlineData("Не вдалося зберегти подію.")]
    [InlineData("  Не вдалося зберегти подію  ")]
    public void Describe_ActionWithDotOrSpaces_IsNormalized(string action)
    {
        var message = UserErrorMessages.Describe(action, new TimeoutException());

        Assert.Equal($"{Action}. {UserErrorMessages.Timeout}", message);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Describe_EmptyAction_Throws(string action)
    {
        Assert.Throws<ArgumentException>(() => UserErrorMessages.Describe(action, new TimeoutException()));
    }

    [Fact]
    public void Describe_NullException_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => UserErrorMessages.Describe(Action, null!));
    }
}
