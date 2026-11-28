using Microsoft.AspNetCore.Mvc;
using UniversityEvents.Api.Models;
using UniversityEvents.Api.Services;

namespace UniversityEvents.Api.Controllers;

/// <summary>Controller yalnız sorğunu qəbul edib servisə ötürür; try-catch yoxdur, xətanı middleware tutur.</summary>
[ApiController]
[Route("api/[controller]")]
public class EventsController : ControllerBase
{
    private readonly IEventService _service;

    public EventsController(IEventService service)
    {
        _service = service;
    }

    // POST api/events
    [HttpPost]
    public IActionResult Create([FromBody] CreateEventRequest request)
    {
        var created = _service.AddEvent(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // GET api/events
    [HttpGet]
    public IActionResult GetAll() => Ok(_service.GetAll());

    // GET api/events/5   (id string qəbul edilir ki, "abc" kimi dəyər də idarə olunsun)
    [HttpGet("{id}")]
    public IActionResult GetById(string id) => Ok(_service.FindById(id));

    // GET api/events/stats   (debugging üçün qəsdən xətalı endpoint)
    [HttpGet("stats")]
    public IActionResult Stats() => Ok(new { AverageParticipants = _service.GetAverageParticipants() });
}
