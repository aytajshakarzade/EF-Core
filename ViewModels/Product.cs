using EF_Core.Models.Base;

namespace EF_Core.ViewModels
{
    public class Product:BaseEntity
    {
        public string ImageUrl { get; set; }
        public string Category { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
    }
}
