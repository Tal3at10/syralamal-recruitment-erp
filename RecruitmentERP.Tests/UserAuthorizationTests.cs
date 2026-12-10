using RecruitmentERP.Domain.Entities;
using RecruitmentERP.Domain.Enums;
using Xunit;

namespace RecruitmentERP.Tests;

public class UserAuthorizationTests
{
    [Fact]
    public void Admin_CanAccessAllOrders()
    {
        // Arrange
        var adminUser = User.Create("Admin", "admin@test.com", "hash", UserRole.Admin);
        var order = RecruitmentOrder.Create("1001", 1, "Ethiopia", "Housemaid", 2, null, "");

        // Act
        var canAccess = adminUser.CanAccessOrder(order);

        // Assert
        Assert.True(canAccess);
    }

    [Fact]
    public void Sales_CanAccessOwnOrders()
    {
        // Arrange
        var salesUser = User.Create("Sales", "sales@test.com", "hash", UserRole.Sales);
        salesUser.GetType().GetProperty("Id")!.SetValue(salesUser, 2); // Set ID to 2
        
        var order = RecruitmentOrder.Create("1001", 1, "Ethiopia", "Housemaid", 2, null, "");

        // Act
        var canAccess = salesUser.CanAccessOrder(order);

        // Assert
        Assert.True(canAccess);
    }

    [Fact]
    public void Sales_CannotAccessOthersOrders()
    {
        // Arrange
        var salesUser = User.Create("Sales", "sales@test.com", "hash", UserRole.Sales);
        salesUser.GetType().GetProperty("Id")!.SetValue(salesUser, 2);
        
        var order = RecruitmentOrder.Create("1001", 1, "Ethiopia", "Housemaid", 999, null, "");

        // Act
        var canAccess = salesUser.CanAccessOrder(order);

        // Assert
        Assert.False(canAccess);
    }

    [Fact]
    public void Operations_CanAccessProcessingOrders()
    {
        // Arrange
        var opsUser = User.Create("Operations", "ops@test.com", "hash", UserRole.Operations);
        var order = RecruitmentOrder.Create("1001", 1, "Ethiopia", "Housemaid", 2, null, "");
        order.GetType().GetProperty("Id")!.SetValue(order, 100); // Set ID
        
        // Update status to Processing
        order.UpdateStatus(OrderStatus.Contracted, 1);
        order.UpdateStatus(OrderStatus.Processing, 1);

        // Act
        var canAccess = opsUser.CanAccessOrder(order);

        // Assert
        Assert.True(canAccess);
    }

    [Fact]
    public void Operations_CannotAccessNewOrders()
    {
        // Arrange
        var opsUser = User.Create("Operations", "ops@test.com", "hash", UserRole.Operations);
        var order = RecruitmentOrder.Create("1001", 1, "Ethiopia", "Housemaid", 2, null, "");
        // Order status is New by default

        // Act
        var canAccess = opsUser.CanAccessOrder(order);

        // Assert
        Assert.False(canAccess);
    }

    [Fact]
    public void Sales_CanUpdateStatusUpToCVSelected()
    {
        // Arrange
        var salesUser = User.Create("Sales", "sales@test.com", "hash", UserRole.Sales);

        // Act & Assert
        Assert.True(salesUser.CanUpdateOrderStatus(OrderStatus.New));
        Assert.True(salesUser.CanUpdateOrderStatus(OrderStatus.Contracted));
        Assert.True(salesUser.CanUpdateOrderStatus(OrderStatus.CVSelected));
        Assert.False(salesUser.CanUpdateOrderStatus(OrderStatus.Processing));
    }

    [Fact]
    public void Operations_CanUpdateProcessingStagesOnly()
    {
        // Arrange
        var opsUser = User.Create("Operations", "ops@test.com", "hash", UserRole.Operations);

        // Act & Assert
        Assert.False(opsUser.CanUpdateOrderStatus(OrderStatus.New));
        Assert.False(opsUser.CanUpdateOrderStatus(OrderStatus.Contracted));
        Assert.True(opsUser.CanUpdateOrderStatus(OrderStatus.Processing));
        Assert.True(opsUser.CanUpdateOrderStatus(OrderStatus.FlightBooked));
        Assert.True(opsUser.CanUpdateOrderStatus(OrderStatus.Arrived));
    }

    [Fact]
    public void OrderStatusLog_CreatedWhenStatusUpdated()
    {
        // Arrange
        var order = RecruitmentOrder.Create("1001", 1, "Ethiopia", "Housemaid", 2, null, "");
        order.GetType().GetProperty("Id")!.SetValue(order, 100); // Set ID
        var initialLogCount = order.StatusLogs.Count;

        // Act
        order.UpdateStatus(OrderStatus.Contracted, 1);

        // Assert
        Assert.Equal(initialLogCount + 1, order.StatusLogs.Count);
        var log = order.StatusLogs.Last();
        Assert.Equal(OrderStatus.New, log.OldStatus);
        Assert.Equal(OrderStatus.Contracted, log.NewStatus);
        Assert.Equal(1, log.ChangedByUserId);
    }

    [Fact]
    public void CannotUpdateToSameStatus()
    {
        // Arrange
        var order = RecruitmentOrder.Create("1001", 1, "Ethiopia", "Housemaid", 2, null, "");

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => 
            order.UpdateStatus(OrderStatus.New, 1));
    }
}
