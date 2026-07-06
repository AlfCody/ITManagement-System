using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("DISPOSAL_LIST")]
public class DisposalList
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    [Column("ASSET_ID")]
    public string AssetId { get; set; }

    [Column("MODEL")]
    public string Model { get; set; }

    [Column("PURCHASE_DATE")]
    public DateTime? PurchaseDate { get; set; }

    [Column("DISPOSED_DATE")]
    public DateTime? DisposedDate { get; set; }

    [Column("DISPOSAL_YEAR")]
    public int? DisposalYear { get; set; }

    [Column("DESCRIPTION")]
    public string Description { get; set; }
}
