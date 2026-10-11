using System;
using System.Collections.Generic;
using System.Text;

namespace BookStoreApp.Core.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int DisplayOrder { get; set; }
    }
}
