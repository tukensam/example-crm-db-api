using ExampleCrmDbApi.Data;
using ExampleCrmDbApi.Models;
using ExampleCrmDbApi.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExampleCrmDbApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RelationshipsController(ExampleCrmDbApiContext context) : Controller
{
  private readonly ExampleCrmDbApiContext context = context;

  [HttpGet]
  public IActionResult GetAllRelationships()
  {
    var relationships = context.Relationships;

    return Ok(relationships);
  }

  [HttpGet]
  [Route("{id:guid}")]
  public IActionResult GetRelationshipById(Guid id)
  {
    var relationship = context.Relationships.Find(id);

    if (relationship is null)
    {
      return NotFound("Relationship not found");
    }
    return Ok(relationship);
  }

  [HttpPost]
  public IActionResult AddRelationship(AddRelationshipDto addRelationshipDto)
  {
    var relationshipEntity = new Relationship()
    {
      HouseholdId = addRelationshipDto.HouseholdId,
      SourceUserId = addRelationshipDto.SourceUserId,
      Type = addRelationshipDto.Type,
      TargetUserId = addRelationshipDto.TargetUserId
    };

    context.Relationships.Add(relationshipEntity);
    context.SaveChanges();

    return Ok(relationshipEntity);
  }

  [HttpDelete]
  [Route("{id:guid}")]
  public IActionResult DeleteRelationship(Guid id)
  {
    var relationship = context.Relationships.Find(id);

    if (relationship is null)
    {
      return NotFound("Relationship not found");
    }

    context.Relationships.Remove(relationship);
    context.SaveChanges();

    return Ok(relationship);
  }
}
