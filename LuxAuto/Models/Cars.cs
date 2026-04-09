using System.ComponentModel.DataAnnotations; //Allows basic database rule, murag katong Data Validation

namespace LuxAuto.Models
{
    public class Cars
    {
        [Key]
        public int Car_Id { get; set; }
        public required string Car_Name { get; set; }
        public required string Car_Brand { get; set; }
        public int Car_Price { get; set; }
        public required string Image { get; set; }
        public bool Availability { get; set; }

        public List<Transactions> Transaction { get; set; } = new();
    }
}
