using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ITManagement.Models
{
    [Table("IT_INVENTORY")]
    public class ITInventory
    {
        [Key]
        [MaxLength(15)]
        [Column("ASSET_ID")]
        public string? AssetId { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("ASSET_TYPE")]
        public string? AssetType { get; set; }

        [MaxLength(200)]
        [Column("MODEL")]
        public string? Model { get; set; }

        [MaxLength(15)]
        [Column("IP_ADDRESS")]
        public string? IpAddress { get; set; }

        [MaxLength(200)]
        [Column("DEPARTMENT")]
        public string? Department { get; set; }

        [MaxLength(10)]
        [Column("EMP_NO")]
        public string? EmpNo { get; set; }
        [MaxLength(100)]
        [Column("EMP_NAME")]
        public string? EmpName { get; set; }
        [MaxLength(100)]
        [Column("DEVICE_NAME")]
        public string? DeviceName { get; set; }
        [MaxLength(50)]
        [Column("USERNAME")]
        public string? Username { get; set; }
        [MaxLength(50)]
        [Column("PASSWORD")]
        public string? Password { get; set; }
        [MaxLength(100)]
        [Column("WAR_TYPE")]
        public string? WarType { get; set; }
        [Column("PURCHASE_DATE")]
        public DateTime? PurchaseDate { get; set; }
        [Column("SERIAL_NUMBER")]
        public string? SerialNumber { get; set; }
        [Column("MAC_ADDRESS")]                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                         
        public string? MacAddress { get; set; }
        [Column("OS")]
        public string? OS { get; set; }
        [Column("RAM")]
        public string? RAM { get; set; }
        [Column("STORAGE")]
        public string? Storage { get; set; }
        [Column("MSOFFICE")]
        public string? MSOffice { get; set; }
        [Column("BATTERY_TYPE")] 
        public string? BatteryType { get; set; }
        [Column("NORMAL_PORT")] 
        public string? NormalPort { get; set; }
        [Column("SPF_PORT")] 
        public string? SFPPort { get; set; }
        [MaxLength(500)]
        [Column("DISCRIPTION", TypeName ="NVARCHAR2(500)")]
        public string? Discription { get; set; }
        [MaxLength(20)]
        [Column("STATUS")]
        public string? Status { get; set; }
        [MaxLength(100)]
        [Column("REMARK")]
        public string? Remark { get; set; }
    }
}
