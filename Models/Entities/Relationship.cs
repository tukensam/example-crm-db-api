using System.Text.Json.Serialization;

namespace ExampleCrmDbApi.Models.Entities;

public class Relationship
{
  public Guid Id { get; set; }

  public required string Type { get; set; }

  public Guid SourceUserId { get; set; }

  [JsonIgnore]
  public User? SourceUser { get; set; }

  public Guid TargetUserId { get; set; }

  [JsonIgnore]
  public User? TargetUser { get; set; }

  public Guid HouseholdId { get; set; }

  [JsonIgnore]
  public Household? Household {get; set;}
}
