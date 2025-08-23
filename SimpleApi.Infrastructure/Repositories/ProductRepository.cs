using Microsoft.EntityFrameworkCore;
using SimpleApi.Application.DTOs;
using SimpleApi.Domain.Entities;
using SimpleApi.Domain.Repositories;
using SimpleApi.Infrastructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleApi.Infrastructure.Repositories;
public class ProductRepository(AppDbContext context) : IRepository<Product>
{
    private readonly AppDbContext _context = context;
    public async Task<IEnumerable<Product>> GetAllAsync()
    => await _context.Products.ToListAsync();

    public async Task<Product> GetByIdAsync(int id)
    => await _context.Products.FindAsync(id);

    public async Task AddAsync(Product product)
    {
        await _context.Products.AddAsync(product);
        await _context.SaveChangesAsync();

    }
    public async Task UpdateAsync(Product product)
    {
        _context.Products.Update(product);
        await _context.SaveChangesAsync();
    }
    public async Task DeleteAsync(int id)
    {
        var result = await _context.Products.FindAsync(id);
        if (result != null)
        {
            _context.Remove(result);
            await _context.SaveChangesAsync();

        }

    }

    public IQueryable<Product> Query() => _context.Set<Product>().AsQueryable();


    

}
