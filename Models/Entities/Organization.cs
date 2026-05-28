namespace ExampleCrmDbApi.Models.Entities;

public class Organization
{
  public Guid Id { get; set; }

  public required string Name { get; set; }

  // Users comprise an organization.
  public ICollection<Guid> UserIds { get; set; } = [];

  public ICollection<User> Users { get; set; } = [];
}
