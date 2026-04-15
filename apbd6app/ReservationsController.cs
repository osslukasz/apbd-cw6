using Microsoft.AspNetCore.Mvc;

namespace apbd6app;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll([FromQuery] DateTime? date, [FromQuery] string? status, [FromQuery] int? roomId)
    {
        var query = MockData.Reservations.AsQueryable();

        if (date.HasValue) query = query.Where(r => r.Date.Date == date.Value.Date);
        if (!string.IsNullOrEmpty(status)) query = query.Where(r => r.Status == status);
        if (roomId.HasValue) query = query.Where(r => r.RoomId == roomId.Value);

        return Ok(query.ToList());
    }

    [HttpPost]
    public IActionResult Create([FromBody] Reservation res)
    {
        var room = MockData.Rooms.FirstOrDefault(r => r.Id == res.RoomId);
        
        // Reguły biznesowe
        if (room == null) return BadRequest("Room does not exist.");
        if (!room.IsActive) return BadRequest("Room is inactive.");

        // Sprawdzenie kolizji
        bool hasCollision = MockData.Reservations.Any(r => 
            r.RoomId == res.RoomId && 
            r.Date.Date == res.Date.Date &&
            r.StartTime < res.EndTime && res.StartTime < r.EndTime);

        if (hasCollision) return Conflict("Room is already booked for this time.");

        res.Id = MockData.Reservations.Any() ? MockData.Reservations.Max(r => r.Id) + 1 : 1;
        MockData.Reservations.Add(res);
        return CreatedAtAction(nameof(GetById), new { id = res.Id }, res);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var res = MockData.Reservations.FirstOrDefault(r => r.Id == id);
        return res == null ? NotFound() : Ok(res);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var res = MockData.Reservations.FirstOrDefault(r => r.Id == id);
        if (res == null) return NotFound();
        
        MockData.Reservations.Remove(res);
        return NoContent();
    }
}