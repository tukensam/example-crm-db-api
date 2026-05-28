using ExampleCrmDbApi.Data;
using ExampleCrmDbApi.Models;
using ExampleCrmDbApi.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExampleCrmDbApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OrganizationsController(ExampleCrmDbApiContext context) : Controller
{
  private readonly ExampleCrmDbApiContext context = context;

  [HttpGet]
  public IActionResult GetAllOrganizations()
  {       
    var orgs = context.Organizations.Include(o => o.Users);

    return Ok(orgs);
  }

  [HttpGet]
  [Route("{id:guid}")]
  public IActionResult GetOrganizationById(Guid id)
  {                          
    var org = context.Organizations
                .Include(o => o.Users)
                .FirstOrDefault(o => id == o.Id);

    if (org is null)
    {
      return NotFound("Organization not found");
    }

    return Ok(org);
  }

  [HttpPost]
  public IActionResult AddOrganization(AddOrganizationDto addOrganizationDto)
  {
    var orgEntity = new Organization()
    {
      Name = addOrganizationDto.Name
    };

    context.Organizations.Add(orgEntity);
    context.SaveChanges();

    return Ok(orgEntity);
  }

  [HttpPut]
  [Route("{id:guid}")]
  public IActionResult UpdateOrganization(Guid id, UpdateOrganizationDto updateOrganizationDto)
  {
    var org = context.Organizations.Find(id);

    if (org is null)
    {
      return NotFound("Organization not found");
    }
    
    org.Name = updateOrganizationDto.Name;
    org.Users = updateOrganizationDto.Users;

    context.SaveChanges();

    return Ok(org);
  }

  [HttpDelete]
  [Route("{id:guid}")]
  public IActionResult DeleteOrganization(Guid id)
  {
    var org = context.Organizations.Find(id);

    if (org is null)
    {
      return NotFound("Organization not found");
    }

    context.Organizations.Remove(org);

    context.SaveChanges();

    return Ok(org);
  }

  [HttpPut]
  [Route("{id:guid}/addUser")]
  public IActionResult AddUserToOrganization(Guid id, AddUserDto addUserDto)
  {
    var org = context.Organizations.Find(id);

    if (org is null)
    {
      return NotFound("Organization not found");
    }

    var newUser = new User
    {
      Name = addUserDto.Name,
      OrganizationId = id,
      Organization = org
    };

    context.Users.Add(newUser);
    org.UserIds.Add(newUser.Id);

    context.SaveChanges();

    return Ok(org);
  }

  [HttpDelete]
  [Route("{orgId:guid}/deleteUser/{userId:guid}")]
  public IActionResult DeleteUserFromOrganization(Guid orgId, Guid userId)
  {
    var org = context.Organizations.Find(orgId);

    if (org is null)
    {
      return NotFound("Organization not found");
    }

    var user = context.Users.Find(userId);

    if (user is null)
    {
      return NotFound("User not found");
    }

    if (org.Users is not null && org.Users.Contains(user))
    {
      org.Users.Remove(user);
      context.SaveChanges();

      return Ok(org);
    }

    return NotFound("User not found in organization");
  }
}