using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceAbstraction;
using Shared.Dtos.OrderModule;


namespace Persentation.Controllers
{
    public class OrderController(IServiceManager _serviceManager):APIBaseController
    {
        #region Create Order
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<OrderResult>>CreateOrder(OrderRequest orderDto)
        {
            //var Email = User.FindFirstValue(ClaimTypes.Email);
            var Order = await _serviceManager.OrderService.CreateOrder(orderDto, GetEmailFromToken());
            return Ok(Order);
        }
        #endregion#region MyRegion
        #region GetDeliveryMethods
        [Authorize]
        [HttpGet("DeliveryMethods")]
         public async Task<ActionResult<IEnumerable<DeliveryMethodResult>>>GetDeliveryMethods ()
        {
            var DeliveryMethods = await _serviceManager.OrderService.GetAllDeliveryMethods();
            return Ok(DeliveryMethods);
        }
        #endregion
        #region  GetAllOrdersByEmail
        [Authorize]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderResult>>>GetAllOrders()
        {
            var Order = await _serviceManager.OrderService.GetAllOrdersAsync(GetEmailFromToken());
            return Ok(Order);
        }
        #endregion
        #region  Get Order By Id
        [Authorize]
        [HttpGet("{id:guid}")]
         public async Task<ActionResult<OrderResult>>GetOrderById(Guid id)
        {
            var Order = await _serviceManager.OrderService.GetOrderByIdAsync(id);
            return Ok(Order);
        }
        #endregion



    }
}
