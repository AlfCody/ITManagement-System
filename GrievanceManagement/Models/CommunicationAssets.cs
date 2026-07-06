using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ITManagement.Models
{
    [Table("COMMUNICATION_ASSETS")]
    public class CommunicationAssets
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public string? SYS_ID { get; set; }

        public string? ASSET_ID { get; set; }

        public string? ITEM_NAME { get; set; }

        public string? ASSET_TYPE { get; set; }

        public DateTime? PURCHASE_DATE { get; set; }

        public int? QUANTITY { get; set; }

        public string? LOCATION { get; set; }

        public string? REMARK { get; set; }

        public string? STATUS { get; set; }
    }
}
