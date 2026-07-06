using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ITManagement.Models
{


    [Table("NOID_COUNTER")]
    public class NoIdCounter
    {
        [Key]
        [Column("ID")]
        public int Id { get; set; }

        [Column("LAST_NUMBER")]
        public int LastNumber { get; set; }
    }
}