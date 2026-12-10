using Microsoft.EntityFrameworkCore.Storage;
using RecruitmentERP.Application.Interfaces;
using RecruitmentERP.Domain.Entities;
using RecruitmentERP.Infrastructure.Data;

namespace RecruitmentERP.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    private IDbContextTransaction? _transaction;

    public IRepository<Customer> Customers { get; }
    public IRepository<User> Users { get; }
    public IRepository<ForeignOffice> ForeignOffices { get; }
    public IRepository<RecruitmentOrder> Orders { get; }
    public IRepository<OrderStatusLog> OrderStatusLogs { get; }

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        Customers = new Repository<Customer>(context);
        Users = new Repository<User>(context);
        ForeignOffices = new Repository<ForeignOffice>(context);
        Orders = new Repository<RecruitmentOrder>(context);
        OrderStatusLogs = new Repository<OrderStatusLog>(context);
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public async Task BeginTransactionAsync()
    {
        _transaction = await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitTransactionAsync()
    {
        try
        {
            await SaveChangesAsync();
            if (_transaction != null)
                await _transaction.CommitAsync();
        }
        catch
        {
            await RollbackTransactionAsync();
            throw;
        }
        finally
        {
            if (_transaction != null)
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }
    }

    public async Task RollbackTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}
