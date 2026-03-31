using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Assigment.Models
{
    public class ComboItem
    {
        [ForeignKey(nameof(Combo))]
        public int ComboId { get; set; }
        public Combo Combo { get; set; } = null!;

        [ForeignKey(nameof(FoodItem))]
        public int FoodItemId { get; set; }
        public FoodItem FoodItem { get; set; } = null!;

        [Range(1, 100)]
        public int Quantity { get; set; }
    }
}
