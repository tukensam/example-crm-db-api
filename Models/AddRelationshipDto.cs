using ExampleCrmDbApi.Models.Entities;

namespace ExampleCrmDbApi.Models;

public class AddRelationshipDto
{
  public required string Type { get; set; }

  public required Guid SourceUserId { get; set; }

  public required Guid TargetUserId { get; set; }
  
  public required Guid HouseholdId { get; set; }
}
