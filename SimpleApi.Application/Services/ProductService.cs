using SimpleApi.Domain.Entities;
using SimpleApi.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleApi.Application.Services;
public class ProductService(IRepository<Product> repository) : IProductService
{
    private readonly IRepository<Product> _repository = repository;

    public Task<IEnumerable<Product>> GetAllAsync() => _repository.GetAllAsync();


    public Task<Product> GetByIdAsync(int id)=> _repository.GetByIdAsync(id);


    public async Task AddAsync(Product product)=>_repository.AddAsync(product);


    public Task UpdateAsync(Product product) => _repository.UpdateAsync(product);
    

    public Task DeleteAsync(int id)=>_repository.DeleteAsync(id);
   
  

   
}
