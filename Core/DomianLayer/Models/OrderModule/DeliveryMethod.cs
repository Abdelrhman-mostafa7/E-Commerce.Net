using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DomainLayer.Models;

namespace DomianLayer.Models.OrderModule
{
    public class DeliveryMethod:BaseEntity<int>
    {
        public string ShortName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string DeliveryTime { get; set; } = string.Empty;
        public decimal Cost { get; set; }   // 👈 تم تعديل الاسم من Price إلى Cost
    }
}
