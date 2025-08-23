using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleApi.Application.DTOs;
public class ProductFilterRequest
{
    public string? Keyword { get; set; }     
    public string? Category { get; set; }    
    public decimal? MinPrice { get; set; }   
    public decimal? MaxPrice { get; set; }   
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;




}
