using System.ComponentModel.DataAnnotations;
using AniGame.ORM;
using AniGame.UnitTests.OrmTests.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AniGame.UnitTests.OrmTests;

[TestClass]
public class OrmUnitTests
{
    private static IOrmContext CreateOrm()
    {
        return new OrmContext(
            "Host=127.0.0.1;Port=1;Database=test;" +
            "Username=test;Timeout=1;Pooling=false");
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("   ")]
    public void Constructor_InvalidConnectionString_ThrowsException(
        string connectionString)
    {
        // Arrange, Act
        Action act = () => new OrmContext(connectionString);

        // Assert
        Assert.ThrowsExactly<ArgumentException>(act);
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("Users; invalid")]
    [DataRow("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789ab")]
    public async Task GetAllAsync_InvalidTableName_ThrowsException(
        string tableName)
    {
        // Arrange
        var orm = CreateOrm();

        // Act
        Func<Task> act = () => orm.GetAllAsync<User>(tableName);

        // Assert
        await Assert.ThrowsExactlyAsync<ArgumentException>(act);
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(-1)]
    public async Task GetByIdAsync_InvalidId_ThrowsException(int id)
    {
        // Arrange
        var orm = CreateOrm();

        // Act
        Func<Task> act = () => orm.GetByIdAsync<User>("Users", id);

        // Assert
        await Assert.ThrowsExactlyAsync<ArgumentOutOfRangeException>(act);
    }

    [TestMethod]
    public async Task GetByForeignKeyAsync_InvalidColumn_ThrowsException()
    {
        // Arrange
        var orm = CreateOrm();

        // Act
        Func<Task> act = () => orm.GetByForeignKeyAsync<Order>(
            "Orders", "UserId OR 1=1", 1);

        // Assert
        await Assert.ThrowsExactlyAsync<ArgumentException>(act);
    }

    [TestMethod]
    public async Task InsertAsync_NullEntity_ThrowsException()
    {
        // Arrange
        var orm = CreateOrm();

        // Act
        Func<Task> act = () => orm.InsertAsync<User>("Users", null!);

        // Assert
        await Assert.ThrowsExactlyAsync<ArgumentNullException>(act);
    }

    [TestMethod]
    [DataRow("", "test@example.com", 20)]
    [DataRow("Test", "invalid-email", 20)]
    [DataRow("Test", "test@example.com", -5)]
    public async Task InsertAsync_InvalidUser_ThrowsValidationException(
        string name, string email, int age)
    {
        // Arrange
        var orm = CreateOrm();

        var user = new User
        {
            Name = name,
            Email = email,
            Age = age
        };

        // Act
        Func<Task> act = () => orm.InsertAsync("Users", user);

        // Assert
        await Assert.ThrowsExactlyAsync<ValidationException>(act);
    }

    [TestMethod]
    public async Task InsertAsync_NegativePrice_ThrowsValidationException()
    {
        // Arrange
        var orm = CreateOrm();

        var product = new Product
        {
            Name = "Keyboard",
            Price = -100
        };

        // Act
        Func<Task> act = () => orm.InsertAsync("Products", product);

        // Assert
        await Assert.ThrowsExactlyAsync<ValidationException>(act);
    }

    [TestMethod]
    public async Task InsertAsync_ZeroQuantity_ThrowsValidationException()
    {
        // Arrange
        var orm = CreateOrm();

        var order = new Order
        {
            UserId = 1,
            ProductId = 1,
            Quantity = 0
        };

        // Act
        Func<Task> act = () => orm.InsertAsync("Orders", order);

        // Assert
        await Assert.ThrowsExactlyAsync<ValidationException>(act);
    }

    [TestMethod]
    public async Task UpdateAsync_InvalidUser_ThrowsValidationException()
    {
        // Arrange
        var orm = CreateOrm();

        var user = new User
        {
            Name = "Alex",
            Email = "alex@example.com",
            Age = -20
        };

        // Act
        Func<Task> act = () => orm.UpdateAsync("Users", 1, user);

        // Assert
        await Assert.ThrowsExactlyAsync<ValidationException>(act);
    }

    [TestMethod]
    public async Task GetAllAsync_ModelWithoutId_ThrowsException()
    {
        // Arrange
        var orm = CreateOrm();

        // Act
        Func<Task> act = () =>
            orm.GetAllAsync<ModelWithoutId>("Users");

        // Assert
        await Assert.ThrowsExactlyAsync<InvalidOperationException>(act);
    }

    [TestMethod]
    public async Task InsertAsync_ModelWithOnlyId_ThrowsException()
    {
        // Arrange
        var orm = CreateOrm();
        var model = new ModelWithOnlyId();

        // Act
        Func<Task> act = () => orm.InsertAsync("Users", model);

        // Assert
        await Assert.ThrowsExactlyAsync<InvalidOperationException>(act);
    }

    [TestMethod]
    public async Task InsertAsync_ForbiddenNull_ThrowsException()
    {
        // Arrange
        var orm = CreateOrm();

        var profile = new StrictUserProfile
        {
            UserId = 1,
            DisplayName = "AlexPlayer",
            Bio = null!
        };

        // Act
        Func<Task> act = () => orm.InsertAsync("UserProfiles", profile);

        // Assert
        await Assert.ThrowsExactlyAsync<InvalidOperationException>(act);
    }
}