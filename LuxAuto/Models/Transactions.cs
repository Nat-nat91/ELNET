using System.ComponentModel.DataAnnotations; //Allows basic database rule, murag katong Data Validation
using System.ComponentModel.DataAnnotations.Schema; //Allows Database mapping like "ForeignKeys"

namespace LuxAuto.Models
{
    public class Transactions
    {
        [Key]
        public int Transact_Id { get; set; }

        public int User_Id { get; set; }
        public int Car_Id { get; set; }
        public DateTime Date { get; set; }

        //Foreign Keys
        [ForeignKey("User_Id")]
        public required Users User { get; set; }

        [ForeignKey("Car_Id")]
        public required Cars Car { get; set; }
    }
}
