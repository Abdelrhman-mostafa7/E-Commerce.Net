using AutoMapper;
using DomainLayer.Models;
using Microsoft.Extensions.Configuration;
using Shared.Dtos.ProductModule;
namespace Services.MappingProfiles
{
    public class PictureUrlResolver(IConfiguration _configurations) : IValueResolver<Product, ProductResultDto, string>
    {
        //Map [product ==> productResultDto]

        public string Resolve(Product source, ProductResultDto destination, string destMember, ResolutionContext context)
        {
            if (string.IsNullOrEmpty(source.PictureUrl)) return string.Empty;
            return $"{_configurations.GetSection("URLS")["BaseUrl"]}{source.PictureUrl}";
            //baseUrl/images/products/chicken.png
        }
    }
}
