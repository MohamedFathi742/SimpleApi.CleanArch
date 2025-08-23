using SimpleApi.Application.DTOs;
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

    public  Task<IEnumerable<Product>> GetAllAsync() => _repository.GetAllAsync();


    public  Task<Product> GetByIdAsync(int id) => _repository.GetByIdAsync(id);


    public async Task AddAsync(Product product) => _repository.AddAsync(product);


    public async Task UpdateAsync(Product product) => _repository.UpdateAsync(product);


    public async Task DeleteAsync(int id) => _repository.DeleteAsync(id);

    public async Task<PagedRespons<Product>> GitFilterdAsync(ProductFilterRequest request)
    {
        var query = _repository.Query();

        if (!string.IsNullOrEmpty(request.Keyword))
        {
            query = query.Where(p => p.Name.Contains(request.Keyword));
        }

        if (!string.IsNullOrEmpty(request.Category))
        {
            query = query.Where(p => p.Name == request.Category);
        }


        if (request.MinPrice.HasValue)
        {

            query = query.Where(p => p.Price >= request.MinPrice.Value);
        }
        if (request.MaxPrice.HasValue)
        {

            query = query.Where(p => p.Price <= request.MaxPrice.Value);
        }



        var totalCountOfProducts =  query.Count();

        var items =  query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();


        return new PagedRespons<Product>
        {
            Items = items,
            TotalCount = totalCountOfProducts,
            TotalPages = (int)Math.Ceiling((double)totalCountOfProducts / request.PageSize),
            PageSize = request.PageSize,
            PageNumber = request.PageNumber
        };
}
}