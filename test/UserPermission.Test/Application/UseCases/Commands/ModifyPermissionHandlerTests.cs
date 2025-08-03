using Dsr.Architecture.Domain.Entities;
using Moq;
using NUnit.Framework;
using System.Threading;
using System.Threading.Tasks;
using UserPermission.Application.UseCases.Commands;
using UserPermission.Domain.Entities;
using UserPermission.Domain.Entities.DTOs;
using UserPermission.Domain.Interfaces.Application.UseCases.Commands;
using UserPermission.Domain.Interfaces.Infrastructure;
using UserPermission.Domain.Interfaces.Infrastructure.Messaging;
using UserPermission.Domain.Interfaces.Infrastructure.Repositories;

namespace UserPermission.Test.Application.UseCases.Commands;

/// <summary>
/// Contains unit tests for the <see cref="ModifyPermissionHandler"/> class.
/// </summary>
[TestFixture]
public class ModifyPermissionHandlerTests
{
    private Mock<IUnitOfWork> _unitOfWorkMock;
    private Mock<IKafkaProducerService> _kafkaProducerServiceMock;
    private Mock<IElasticsearchRepository> _elasticsearchRepositoryMock;
    private ModifyPermissionHandler _handler;

    /// <summary>
    /// Sets up the test environment before each test.
    /// </summary>
    [SetUp]
    public void SetUp()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _kafkaProducerServiceMock = new Mock<IKafkaProducerService>();
        _elasticsearchRepositoryMock = new Mock<IElasticsearchRepository>();
        _handler = new ModifyPermissionHandler(
            _unitOfWorkMock.Object,
            _kafkaProducerServiceMock.Object,
            _elasticsearchRepositoryMock.Object);
    }

    /// <summary>
    /// Verifies that the handler returns success when a valid request is provided.
    /// </summary>
    [Test]
    public async Task Handle_GivenValidRequest_ShouldReturnSuccess()
    {
        // Arrange
        var request = new ModifyPermissionUseCase(new Permission());
        _unitOfWorkMock.Setup(u => u.PermissionRepository.UpdateAsync(It.IsAny<Permission>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ResultSimple());

        // Act
        var result = await _handler.Handle(request, CancellationToken.None);

        // Assert
        Assert.That(result.ResultCode, Is.EqualTo(0));
        _unitOfWorkMock.Verify(u => u.CompleteAsync(It.IsAny<CancellationToken>()), Times.Once);
        _elasticsearchRepositoryMock.Verify(e => e.IndexPermissionAsync(It.IsAny<Permission>(), "ModifyPermission", It.IsAny<CancellationToken>()), Times.Once);
        _kafkaProducerServiceMock.Verify(k => k.ProduceMessageAsync(It.IsAny<KafkaOperationDto>()), Times.Once);
    }

    /// <summary>
    /// Verifies that the handler returns an error when a null request is provided.
    /// </summary>
    [Test]
    public async Task Handle_GivenNullRequest_ShouldReturnError()
    {
        // Arrange
        var request = new ModifyPermissionUseCase(null);

        // Act
        var result = await _handler.Handle(request, CancellationToken.None);

        // Assert
        Assert.That(result.ErrorMessage, Is.EqualTo("Invalid request"));
    }

    /// <summary>
    /// Verifies that the handler returns an error when the UpdateAsync operation fails.
    /// </summary>
    [Test]
    public async Task Handle_WhenUpdateAsyncFails_ShouldReturnError()
    {
        // Arrange
        var request = new ModifyPermissionUseCase(new Permission());
        _unitOfWorkMock.Setup(u => u.PermissionRepository.UpdateAsync(It.IsAny<Permission>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ResultSimple(1, "Error"));

        // Act
        var result = await _handler.Handle(request, CancellationToken.None);

        // Assert
        Assert.That(result.ErrorMessage, Is.EqualTo("Error"));
        _unitOfWorkMock.Verify(u => u.CompleteAsync(It.IsAny<CancellationToken>()), Times.Never);
        _elasticsearchRepositoryMock.Verify(e => e.IndexPermissionAsync(It.IsAny<Permission>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        _kafkaProducerServiceMock.Verify(k => k.ProduceMessageAsync(It.IsAny<KafkaOperationDto>()), Times.Never);
    }
}
