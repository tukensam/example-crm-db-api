namespace ExampleCrmDbApi.Models;

public class UpdateOrganizationDto
{
  public required string Name { get; set; }
  
  public ICollection<Entities.User> Users { get; set; } = [];
}
