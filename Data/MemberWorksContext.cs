using ExampleCrmDbApi.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExampleCrmDbApi.Data;

public class ExampleCrmDbApiContext : DbContext
{
  // can remove DBcontext type if only one context
  public ExampleCrmDbApiContext(DbContextOptions<ExampleCrmDbApiContext> options) : base(options)
  {
  } 

  public DbSet<Household> Households { get; set; }
  public DbSet<Organization> Organizations { get; set; }
  public DbSet<Relationship> Relationships { get; set; }
  public DbSet<User> Users { get; set; }

  protected override void OnModelCreating(ModelBuilder modelBuilder) 
  {
    modelBuilder.Entity<Organization>()
      .HasMany(e => e.Users)
      .WithOne(e => e.Organization)
      .HasForeignKey(e => e.OrganizationId)
      .HasPrincipalKey(e => e.Id);
  }
}
