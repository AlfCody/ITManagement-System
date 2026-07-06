using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ITManagement.Models
{
    [Table("MAS_TRANSACTION_COUNTER")]
    public class MASTransactionCounter
    {
        [Key]
        public int ID { get; set; }

        public int LAST_NUMBER { get; set; }
    }
}