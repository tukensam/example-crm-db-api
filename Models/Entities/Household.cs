namespace ExampleCrmDbApi.Models.Entities;

public class Household
{
  public Guid Id { get; set; }

  public required string Name { get; set; }

  public Guid? PrimaryUserId { get; set;}

  // Household members (i.e., users) comprise a household.
  public ICollection<User> Users { get; set; }  = [];

  // Household members have relationships to each other.
  public ICollection<Relationship> Relationships { get; set; }  = [];
}
