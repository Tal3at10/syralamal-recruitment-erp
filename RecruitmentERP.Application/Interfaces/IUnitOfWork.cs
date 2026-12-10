using RecruitmentERP.Domain.Entities;

namespace RecruitmentERP.Application.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IRepository<Customer> Customers { get; }
    IRepository<User> Users { get; }
    IRepository<ForeignOffice> ForeignOffices { get; }
    IRepository<RecruitmentOrder> Orders { get; }
    IRepository<OrderStatusLog> OrderStatusLogs { get; }
    
    Task<int> SaveChangesAsync();
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}
