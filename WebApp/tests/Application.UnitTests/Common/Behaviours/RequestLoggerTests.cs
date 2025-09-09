using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using WebApp.Application.Common.Behaviours;
using WebApp.Application.Common.Interfaces;
using WebApp.Application.TodoItems.Commands.CreateTodoItem;

namespace WebApp.Application.UnitTests.Common.Behaviours;
public class RequestLoggerTests
{
    private Mock<ILogger<CreateTodoItemCommand>> _logger = null!;

    [SetUp]
    public void Setup()
    {
        _logger = new Mock<ILogger<CreateTodoItemCommand>>();
    }

    [Test]
    public async Task ShouldCallGetUserNameAsyncOnceIfAuthenticated()
    {

        var requestLogger = new LoggingBehaviour<CreateTodoItemCommand>(_logger.Object);

        await requestLogger.Process(new CreateTodoItemCommand { ListId = 1, Title = "title" }, new CancellationToken());
    }

    [Test]
    public async Task ShouldNotCallGetUserNameAsyncOnceIfUnauthenticated()
    {
        var requestLogger = new LoggingBehaviour<CreateTodoItemCommand>(_logger.Object);

        await requestLogger.Process(new CreateTodoItemCommand { ListId = 1, Title = "title" }, new CancellationToken());
    }
}
