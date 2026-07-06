using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ITManagement.Models
{
    [Table("MAS_COUNTER")]
    public class MASCounter
    {
        [Key]
        public int ID { get; set; }

        public int LAST_NUMBER { get; set; }
    }
}