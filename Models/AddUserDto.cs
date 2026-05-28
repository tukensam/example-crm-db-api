namespace ExampleCrmDbApi.Models;

public class AddUserDto
{
  public required string Name { get; set; }
  
  public required Guid OrganizationId { get; set; }
}
