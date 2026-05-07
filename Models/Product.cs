using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ProductCRUDApp.Models
{
    internal class Product
    {
        public int Id { get; set; }
        [Column(TypeName ="varchar(100)")]
        public string Name { get; set; }
        public decimal Price { get; set; }
    }
}
