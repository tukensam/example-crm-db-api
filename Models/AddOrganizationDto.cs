namespace ExampleCrmDbApi.Models;

public class AddOrganizationDto
{
  public required string Name { get; set; }
  
  public ICollection<Entities.User> Users { get; set; } = [];
}
