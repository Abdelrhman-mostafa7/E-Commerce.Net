using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using AutoMapper.Execution;
using DomianLayer.Models.OrderModule;
using Microsoft.Extensions.Configuration;
using Shared.Dtos.OrderModule;


namespace Service
{
    internal class OrderItemPictureUrlResolver(IConfiguration configuration) : IValueResolver<OrderItem, OrderItemDto, string>
    {

        public string Resolve(OrderItem source, OrderItemDto destination, string destMember, ResolutionContext context)
        {
            if(string.IsNullOrEmpty(source.Product.PictureUrl))
            {
                return string.Empty;
            }
          
                var Url = $"{configuration.GetSection("URLS")["BaseUrl"]}{source.Product.PictureUrl}";

            return Url;
        }
    }
}
