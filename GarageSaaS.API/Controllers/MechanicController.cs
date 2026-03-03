using GarageSaaS.Application.Common.Interfaces;
using GarageSaaS.Domain.Entities;
using GarageSaaS.Infrastructure;
using GarageSaaS.Infrastructure.MultiTenancy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


[ApiController]
[Route("api/[controller]")]
public class MechanicController : ControllerBase
{
    private readonly GarageDbContext _context;
    private readonly ITenantProvider _tenantProvider;

    public MechanicController(GarageDbContext context, ITenantProvider tenantProvider)
    {
        _context = context;
        _tenantProvider = tenantProvider;
    }

    [HttpPost]
    public async Task<IActionResult> Create(string firstName, string lastName, string nationalId, string phone, DateTime dob)
    {
        var garageId = _tenantProvider.GetTenantGuid();

        var mechanic = new Mechanic(firstName, lastName, nationalId, phone, dob, garageId);

        _context.Mechanics.Add(mechanic);
        await _context.SaveChangesAsync();

        return Ok(mechanic);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var garageId = _tenantProvider.GetTenantGuid();

        var mechanics = await _context.Mechanics
            .Where(x => x.GarageId == garageId)
            .ToListAsync();

        return Ok(mechanics);
    }
}