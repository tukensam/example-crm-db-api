using ExampleCrmDbApi.Data;
using ExampleCrmDbApi.Models;
using ExampleCrmDbApi.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExampleCrmDbApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class HouseholdsController(ExampleCrmDbApiContext context) : Controller
{
  private readonly ExampleCrmDbApiContext context = context;

  [HttpGet]
  public IActionResult GetAllHouseholds()
  {
    var households = context.Households
                      .Include(h => h.Users)
                      .Include(h => h.Relationships);

    return Ok(households);
  }

  [HttpGet]
  [Route("{id:guid}")]
  public IActionResult GetHouseholdById(Guid id)
  {
    var household = context.Households
                      .Include(h => h.Users)
                      .Include(h => h.Relationships)
                      .FirstOrDefault(h => id == h.Id);

    if (household is null)
    {
      return NotFound("Household not found");
    }
    return Ok(household);
  }

  [HttpPost]
  public IActionResult AddHousehold(AddHouseholdDto addHouseholdDto)
  {
    var householdEntity = new Household()
    {
      Name = addHouseholdDto.Name,
    };

    context.Households.Add(householdEntity);
    context.SaveChanges();

    return Ok(householdEntity);
  }

  [HttpPut]
  [Route("{id:guid}")]
  public IActionResult UpdateHousehold(Guid id, UpdateHouseholdDto updateHouseholdDto)
  {
    var household = context.Households.Find(id);

    if (household is null)
    {
      return NotFound("Household not found");
    }
    
    household.Name ??= updateHouseholdDto.Name;
    household.Users ??= updateHouseholdDto.Users;

    context.SaveChanges();

    return Ok(household);
  }

  [HttpDelete]
  [Route("{id:guid}")]
  public IActionResult DeleteHousehold(Guid id)
  {
    var household = context.Households.Find(id);

    if (household is null)
    {
      return NotFound("Household not found");
    }

    context.Households.Remove(household);

    context.SaveChanges();

    return Ok(household);
  }

  [HttpPut]
  [Route("{id:guid}/addUser/{userId:guid}")]
  public IActionResult AddUserToHousehold(Guid id, Guid userId)
  {
    var household = context.Households.Find(id);

    if (household is null)
    {
      return NotFound("Household not found");
    }

    var user = context.Users.Find(userId);

    if (user is null)
    {
      return NotFound("User not found");
    }

    household.Users.Add(user);

    household.PrimaryUserId ??= user.Id;

    context.SaveChanges();

    return Ok(household);
  }

  [HttpDelete]
  [Route("{householdId:guid}/deleteUser/{userId:guid}")]
  public IActionResult DeleteUserFromHousehold(Guid householdId, Guid userId)
  {
    var household = context.Households.Find(householdId);

    if (household is null)
    {
      return NotFound("Household not found");
    }

    var user = context.Users.Find(userId);

    if (user is null)
    {
      return NotFound("User not found");
    }

    if (household.Users is not null && household.Users.Contains(user))
    {
      household.Users.Remove(user);

      if (household.PrimaryUserId == user.Id)
      {
        household.PrimaryUserId = null;
      }

      context.SaveChanges();

      return Ok(household);
    }

    return NotFound("User not found in household");
  }

  [HttpPut]
  [Route("{id:guid}/addRelationship")]
  public IActionResult AddUserToHousehold(Guid id, AddRelationshipDto addRelationshipDto)
  {
    var household = context.Households.Find(id);

    if (household is null)
    {
      return NotFound("Household not found");
    }

    var relationshipEntity = new Relationship()
    {
      SourceUserId = addRelationshipDto.SourceUserId,
      Type = addRelationshipDto.Type,
      TargetUserId = addRelationshipDto.TargetUserId,
      HouseholdId = id
    };

    household.Relationships.Add(relationshipEntity);

    context.SaveChanges();

    return Ok(household);
  }

  [HttpDelete]
  [Route("{householdId:guid}/deleteRelationship/{relationshipId:guid}")]
  public IActionResult DeleteRelationshipFromHousehold(Guid householdId, Guid relationshipId)
  {
    var household = context.Households.Find(householdId);

    if (household is null)
    {
      return NotFound("Household not found");
    }

    var relationship = context.Relationships.Find(relationshipId);

    if (relationship is null)
    {
      return NotFound("Relationship not found");
    }

    if (household.Relationships is not null && household.Relationships.Contains(relationship))
    {
      household.Relationships.Remove(relationship);

      context.SaveChanges();

      return Ok(household);
    }
    return NotFound("Relationship not found in household");
  }

  [HttpPut]
  [Route("{householdId:guid}/addPrimaryUser/{userId:guid}")]
  public IActionResult AddPrimaryUser(Guid householdId, Guid userId)
  {
    var household = context.Households.Find(householdId);

    if (household is null)
    {
      return NotFound("Household not found");
    }

    var user = context.Users.Find(userId);

    if (user is null)
    {
      return NotFound("User not found");
    }

    household.PrimaryUserId = userId;

    context.SaveChanges();

    return Ok(household);
  }

  [HttpDelete]
  [Route("{householdId:guid}/deletePrimaryUser")]
  public IActionResult DeletePrimaryUser(Guid householdId)
  {
    var household = context.Households.Find(householdId);

    if (household is null)
    {
      return NotFound("Household not found");
    }

    var userId = household.PrimaryUserId;

    var user = context.Users.Find(userId);

    household.PrimaryUserId = null;

    context.SaveChanges();

    return Ok(household);
  }
}
