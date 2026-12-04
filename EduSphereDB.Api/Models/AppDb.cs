using Microsoft.EntityFrameworkCore;
namespace EduSphereDB.Api.Models;
// Schema-matched starter; replace with actual scaffold output after executing SQL.
public partial class AppDb(DbContextOptions<AppDb> options):DbContext(options) { public virtual DbSet<Account> Accounts {get;set;} public virtual DbSet<Course> Courses {get;set;} protected override void OnModelCreating(ModelBuilder b){b.Entity<Account>().ToTable("Accounts").HasIndex(x=>x.Email).IsUnique(); b.Entity<Course>().ToTable("Courses").HasIndex(x=>x.Code).IsUnique(); b.Entity<Course>().Property(x=>x.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()"); b.Entity<Course>().HasOne<Account>().WithMany().HasForeignKey(x=>x.TeacherId).OnDelete(DeleteBehavior.Restrict); } }
