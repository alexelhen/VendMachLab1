using System.Reflection.Metadata.Ecma335;

namespace vendmach.Models
{
    public class Product
    {
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        public override string ToString()
        {
            return $"{Name} - {Price:C} (Осталось: {Quantity})";
        }
    }
}