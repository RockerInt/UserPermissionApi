using Dsr.Architecture.Domain.Entities;
using Moq;
using NUnit.Framework;
using UserPermission.Application.UseCases.Queries;
using UserPermission.Domain.Entities;
using UserPermission.Domain.Entities.DTOs;
using UserPermission.Domain.Interfaces.Application.UseCases.Queries;
using UserPermission.Domain.Interfaces.Infrastructure.Messaging;
using UserPermission.Domain.Interfaces.Infrastructure.Repositories;

namespace UserPermission.Test.Application.UseCases.Queries;

/// <summary>
/// Contains unit tests for the <see cref="GetPermissionsHandler"/> class.
/// </summary>
[TestFixture]
public class GetPermissionsHandlerTests
{
    private Mock<IPermissionRepository> _permissionRepositoryMock;
    private Mock<IKafkaProducerService> _kafkaProducerServiceMock;
    private Mock<IElasticsearchRepository> _elasticsearchRepositoryMock;
    private GetPermissionsHandler _handler;

    /// <summary>
    /// Sets up the test environment before each test.
    /// </summary>
    [SetUp]
    public void SetUp()
    {
        _permissionRepositoryMock = new Mock<IPermissionRepository>();
        _kafkaProducerServiceMock = new Mock<IKafkaProducerService>();
        _elasticsearchRepositoryMock = new Mock<IElasticsearchRepository>();
        _handler = new GetPermissionsHandler(
            _permissionRepositoryMock.Object,
            _kafkaProducerServiceMock.Object,
            _elasticsearchRepositoryMock.Object);
    }

    /// <summary>
    /// Verifies that the handler returns permissions when they exist.
    /// </summary>
    [Test]
    public async Task Handle_WhenPermissionsExist_ShouldReturnPermissions()
    {
        // Arrange
        var permissions = new List<Permission> { new Permission() };
        _permissionRepositoryMock.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Result<IEnumerable<Permission>>(permissions));

        // Act
        var result = await _handler.Handle(new GetPermissionsUseCase(), CancellationToken.None);

        // Assert
        Assert.That(result.Content, Is.Not.Null);
        Assert.That(result.Content?.Count, Is.EqualTo(1));
        _elasticsearchRepositoryMock.Verify(e => e.IndexPermissionAsync(It.IsAny<Permission>(), "GetPermissions", It.IsAny<CancellationToken>()), Times.Once);
        _kafkaProducerServiceMock.Verify(k => k.ProduceMessageAsync(It.IsAny<KafkaOperationDto>()), Times.Once);
    }

    /// <summary>
    /// Verifies that the handler returns an empty list when no permissions exist.
    /// </summary>
    [Test]
    public async Task Handle_WhenNoPermissionsExist_ShouldReturnEmptyList()
    {
        // Arrange
        _permissionRepositoryMock.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Result<IEnumerable<Permission>>([]));

        // Act
        var result = await _handler.Handle(new GetPermissionsUseCase(), CancellationToken.None);

        // Assert
        Assert.That(result.ErrorMessage, Is.EqualTo("No permissions found."));
    }

    /// <summary>
    /// Verifies that the handler returns an error when the repository returns an error.
    /// </summary>
    [Test]
    public async Task Handle_WhenRepositoryReturnsError_ShouldReturnError()
    {
        // Arrange
        _permissionRepositoryMock.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Result<IEnumerable<Permission>>(null, 1, "Error"));

        // Act
        var result = await _handler.Handle(new GetPermissionsUseCase(), CancellationToken.None);

        // Assert
        Assert.That(result.ErrorMessage, Is.EqualTo("Error"));
    }
}
