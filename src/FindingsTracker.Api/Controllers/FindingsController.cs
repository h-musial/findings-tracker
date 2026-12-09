using FindingsTracker.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace FindingsTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FindingsController : ControllerBase
{
    // temporary storage, will be replaced by a DB
    private static readonly List<Finding> _findings = new();
    private static int _nextId = 1;

    [HttpGet]
    public ActionResult<List<Finding>> GetAll()
    {
        return Ok(_findings);
    }

    [HttpGet("{id:int}")]
    public ActionResult<Finding> GetById(int id)
    {
        var finding = _findings.FirstOrDefault(f => f.Id == id);
        if (finding is null)
        {
            return NotFound();
        }

        return Ok(finding);
    }

    [HttpPost]
    public ActionResult<Finding> Create(Finding finding)
    {
        finding.Id = _nextId++;
        finding.CreatedAt = DateTime.UtcNow;
        _findings.Add(finding);

        return CreatedAtAction(nameof(GetById), new { id = finding.Id }, finding);
    }
}