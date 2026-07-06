using ITManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace ITManagement.Data

{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<DeptLogs> DeptLogs { get; set; }
        
        public DbSet<ITInventory> ITInventory { get; set; }
        public DbSet<DisposalList> DisposalList { get; set; }
        public DbSet<NoIdCounter> NoIdCounter { get; set; }
        public DbSet<CommunicationAssets> CommunicationAssets { get; set; }
        
        public DbSet<CommCounter> CommCounter { get; set; }
        public DbSet<MASEntry> MASEntry { get; set; }
        public DbSet<MASTransaction> MASTransaction { get; set; }
        public DbSet<MASCounter> MASCounter { get; set; }
        public DbSet<MASTransactionCounter> MASTransactionCounter { get; set; }

    }

}
