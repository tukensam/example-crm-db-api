using ExampleCrmDbApi.Models.Entities;

namespace ExampleCrmDbApi.Models;

public class UpdateHouseholdDto
{
  public required string Name { get; set; }
  
  public ICollection<User>? Users { get; set; } = [];
}
