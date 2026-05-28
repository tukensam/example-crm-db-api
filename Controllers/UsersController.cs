using ExampleCrmDbApi.Data;
using ExampleCrmDbApi.Models;
using ExampleCrmDbApi.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExampleCrmDbApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UsersController(ExampleCrmDbApiContext context) : Controller
{
  private readonly ExampleCrmDbApiContext context = context;

  [HttpGet]
  public IActionResult GetAllUsers()
  {
    var users = context.Users;

    return Ok(users);
  }

  [HttpGet]
  [Route("{id:guid}")]
  public IActionResult GetUserById(Guid id)
  {
    var user = context.Users.Find(id);

    if (user is null)
    {
      return NotFound("User not found");
    }
    
    return Ok(user);
  }

  [HttpPost]
  public IActionResult AddUser(AddUserDto addUserDto)
  {
    var userEntity = new User()
    {
      Name = addUserDto.Name,
      OrganizationId = addUserDto.OrganizationId
    };

    context.Users.Add(userEntity);
    context.SaveChanges();

    return Ok(userEntity);
  }

  [HttpPut]
  [Route("{id:guid}")]
  public IActionResult UpdateUser(Guid id, UpdateUserDto updateUserDto)
  {
    var user = context.Users.Find(id);

    if (user is null)
    {
      return NotFound("User not found");
    }
    
    user.Name = updateUserDto.Name;
    context.SaveChanges();

    return Ok(user);
  }

  [HttpPut]
  [Route("{userId:guid}/addToHousehold/{householdId:guid}")]
  public IActionResult AddUserToHousehold(Guid userId, Guid householdId)
  {
    var user = context.Users.Find(userId);

    if (user is null)
    {
      return NotFound("User not found");
    }
    
    user.HouseholdId = householdId;

    var household = context.Households.Find(householdId);

    if (household is null)
    {
      return NotFound();
    }

    context.SaveChanges();

    return Ok(user);
  }

  [HttpPut]
  [Route("{userId:guid}/removeFromHousehold")]
  public IActionResult RemoveUserFromHousehold(Guid userId)
  {
    var user = context.Users.Find(userId);

    if (user is null)
    {
      return NotFound("User not found");
    }
    
    user.HouseholdId = null;
    context.SaveChanges();

    return Ok(user);
  }

  [HttpDelete]
  [Route("{id:guid}")]
  public IActionResult DeleteUser(Guid id)
  {
    var user = context.Users.Find(id);

    if (user is null)
    {
      return NotFound("User not found");
    }

    context.Users.Remove(user);
    context.SaveChanges();

    return Ok(user);
  }
}
