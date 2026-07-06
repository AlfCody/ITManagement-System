using System.ComponentModel.DataAnnotations.Schema;

namespace ITManagement.Models
{
    [Table("COMM_COUNTER")]
    public class CommCounter
    {
        public int ID { get; set; }          // ← REQUIRED (Primary Key)

        public int LAST_NUMBER { get; set; }
    }
}