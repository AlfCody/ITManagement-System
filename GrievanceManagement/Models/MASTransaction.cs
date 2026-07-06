using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ITManagement.Models
{
    [Table("MAS_TRANSACTION")]
    public class MASTransaction
    {
        [Key]
        public string? SYS_ID { get; set; }

        public string? ITEM_ID { get; set; }

        public string? ISSUED_TO { get; set; }

        public string? ISSUED_BY { get; set; }

        public DateTime? DATE_USED { get; set; }

        public int USED_QUANTITY { get; set; }

        public string? REMARK { get; set; }
    }
}