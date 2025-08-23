using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SimpleApi.Application.DTOs;
using SimpleApi.Application.Services;
using SimpleApi.Domain.Entities;

namespace SimpleApi.Api1.Controllers;
[Route("api/[controller]")]
[ApiController]
public class ProductsController(IProductService productService) : ControllerBase
{
    private readonly IProductService _productService = productService;

    [HttpGet("")]
    public async Task<IActionResult> GetAll() 
    {
    var products=await _productService.GetAllAsync();
        return Ok(products);
    
    }
  

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        


        var product= await _productService.GetByIdAsync(id);

        if (product == null) return NotFound();

        return Ok(product);
    }
    [HttpGet("Pagination")]
    public async Task<IActionResult> GetFilterd([FromQuery]ProductFilterRequest request )
    {
        var products = await _productService.GitFilterdAsync( request);
        return Ok(products);

    }
    [HttpPost("{product}")]
    public async Task<IActionResult> AddProduct(Product product)
    {
          await  _productService.AddAsync(product);
       
        return CreatedAtAction(nameof(GetById),new { id=product.Id}, product);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProduct([FromRoute]int id,Product product)
    {
        if (id != product.Id) return BadRequest();
        await _productService.UpdateAsync(product);
        return NoContent();
    
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduct(int id)
    { 
    if(id==null)return BadRequest();
    await _productService.DeleteAsync(id);
        return NoContent(); 
    
    }

}
