using FindingsTracker.Api.Data;
using FindingsTracker.Api.Dtos;
using FindingsTracker.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FindingsTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FindingsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<FindingResponse>>> GetAll()
    {
        var findings = await db.Findings
            .AsNoTracking()
            .OrderByDescending(f => f.CreatedAt)
            .ToListAsync();

        return Ok(findings.Select(FindingResponse.From).ToList());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<FindingResponse>> GetById(int id)
    {
        var finding = await db.Findings
            .AsNoTracking()
            .FirstOrDefaultAsync(f => f.Id == id);

        if (finding is null)
        {
            return NotFound();
        }

        return Ok(FindingResponse.From(finding));
    }

    [HttpPost]
    public async Task<ActionResult<FindingResponse>> Create(CreateFindingRequest request)
    {
        var finding = new Finding
        {
            Title = request.Title,
            Target = request.Target,
            Severity = request.Severity
        };

        db.Findings.Add(finding);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = finding.Id }, FindingResponse.From(finding));
    }

    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(int id, UpdateStatusRequest request)
    {
        var finding = await db.Findings.FirstOrDefaultAsync(f => f.Id == id);

        if (finding is null)
        {
            return NotFound();
        }

        finding.Status = request.Status;
        await db.SaveChangesAsync();

        return NoContent();
    }
}
