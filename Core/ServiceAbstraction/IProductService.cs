using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared;
using Shared.Dtos.ProductModule;


namespace ServiceAbstraction
{
    public interface IProductService
    {
        //Get All Products
      Task< PaginatedResult<ProductResultDto>> GetAllProductsAsync(ProductQueryParams queryParams);
        //Get Product By Id
        Task<ProductResultDto?> GetProductByIdAsync(int Id);
        // Get All Types
        Task<IEnumerable<TypeResultDto>> GetAllTypesAsync();
        //Get All Brands
        Task<IEnumerable<BrandResultDto>> GetAllBrandsAsync();
    }
}
