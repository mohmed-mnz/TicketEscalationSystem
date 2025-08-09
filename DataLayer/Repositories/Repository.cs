using DataLayer;
using DataLayer.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Linq.Expressions;

namespace DataAcessLayer.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
    private readonly TicketsDBContext _context;
    private DbSet<T> entity;
    public Repository(TicketsDBContext context)
    {
        _context = context;
        entity = context.Set<T>();
    }
    public IQueryable<T> AsQueryable()=>  entity.AsQueryable();
    public IQueryable<T>? Where(Expression<Func<T, bool>> predicate)=>  entity.Where(predicate);
    public EntityEntry<T>? Attach(T record)=> entity.Attach(record);
    public async Task<int> CountAsync(Expression<Func<T, bool>> predicate)=> await _context.Set<T>().Where(predicate).CountAsync();
    public async Task<T>? FirstOrDefaultAsync(Expression<Func<T, bool>> predicates)=> await entity.FirstOrDefaultAsync(predicates) ?? throw new ApplicationException();
    public async Task<T?> SingleOrDefaultAsync(Expression<Func<T, bool>> predicate)=> await entity.SingleOrDefaultAsync(predicate);
    public async Task InsertAsync(T entity)=> await this.entity.AddAsync(entity);
    public T Add(T entity)=> _context.Set<T>().Add(entity).Entity;
    public void Delete(T entity)=> this.entity.Remove(entity);
    public T? Find(params object?[]? keyValues)=> entity.Find(keyValues);
    public async Task<T>? FindAsync(params object?[]? keyValues)=> await entity.FindAsync(keyValues) ?? throw new ApplicationException();
    public async Task<List<T>> GetAllAsync() => await entity.ToListAsync();
    public async Task<List<T>> GetListAsync(Expression<Func<T, bool>> predicate)=> await entity.Where(predicate).ToListAsync();
    public async Task<dynamic> GetEntityMaxId(Expression<Func<T, dynamic>> predicate)=> await entity.MaxAsync(predicate);
    public async Task Commit()=> await _context.SaveChangesAsync();
    

}
