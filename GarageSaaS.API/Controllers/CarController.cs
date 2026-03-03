using GarageSaaS.Application.Cars.Commands.CreateCar;
using GarageSaaS.Application.Cars.Queries.GetAllCars;
using MediatR;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class CarsController : ControllerBase
{
    private readonly IMediator _mediator;

    public CarsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCarCommand command)
    {
        var carId = await _mediator.Send(command);
        return Ok(new { CarId = carId });
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var cars = await _mediator.Send(new GetAllCarsQuery());
        return Ok(cars);
    }
}