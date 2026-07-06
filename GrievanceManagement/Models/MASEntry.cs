using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ITManagement.Models
{
    [Table("MAS_ENTRY")]
    public class MASEntry
    {
        [Key]
        public string? ITEM_ID { get; set; }

        public string? ITEM_NAME { get; set; }

        public DateTime? DATE_OF_ENTRY { get; set; }

        public int TOTAL_QUANTITY { get; set; }

        public int CURRENT_QUANTITY { get; set; }

        public string? UNIT { get; set; }

        public string? REMARK { get; set; }
    }
}