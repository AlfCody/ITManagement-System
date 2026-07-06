using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ITManagement.Models
{
    [Table("DEPT_LOGS")]
    public class DeptLogs
    {
        [Key]
        [Column("LOGIN_ID")]
        public string? LoginId { get; set; }

        [Column("LOGIN_PASS")]
        public string? LoginPass { get; set; }

        [Column("DEPT_NAME")]
        public string? DeptName { get; set; }

        [Column("DEPT_ADMIN")]
        public string? DeptAdmin { get; set; }

        [Column("DEPT_EMAIL")]
        public string? DeptEmail { get; set; }
        [Column("DEPT_LANDLINE")]
        public string? DeptLandline { get; set; }
    }
}
