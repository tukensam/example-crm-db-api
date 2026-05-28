using System.Text.Json.Serialization;

namespace ExampleCrmDbApi.Models.Entities;

public class User
{
  public Guid Id { get; set; }

  public required string Name { get; set; }

  // A user is part of a household.
  public Guid? HouseholdId { get; set; } // Foreign key

  [JsonIgnore]
  public Household? Household { get; set; }

  // A user is part of an organization.
  public Guid? OrganizationId { get; set; } // Foreign key

  [JsonIgnore]
  public Organization? Organization { get; set; }


  // A user is part of relationships.
  // public ICollection<Relationship>? Relationships { get; set; }  = [];
}
