using System;
using System.Collections.Generic;
using System.Text;

namespace CommerceFlow.ConsoleUI.Entities
{
    public class Product
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = "";
        public string Description { get; set; } = "";
        public decimal Price { get; set; }
        public int  StockQuantity { get; set; }
        public string ProductCode { get; set; } = "";
        public int CategoryId { get; set; }
        public bool IsActive { get; set; }
    }
}
