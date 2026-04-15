using Microsoft.AspNetCore.Mvc;

namespace apbd6app;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll([FromQuery] int? minCapacity, [FromQuery] bool? hasProjector, [FromQuery] bool? activeOnly)
    {
        var query = MockData.Rooms.AsQueryable();

        if (minCapacity.HasValue) query = query.Where(r => r.Capacity >= minCapacity.Value);
        if (hasProjector.HasValue) query = query.Where(r => r.HasProjector == hasProjector.Value);
        if (activeOnly.HasValue && activeOnly.Value) query = query.Where(r => r.IsActive);

        return Ok(query.ToList());
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var room = MockData.Rooms.FirstOrDefault(r => r.Id == id);
        return room == null ? NotFound() : Ok(room);
    }

    [HttpGet("building/{buildingCode}")]
    public IActionResult GetByBuilding(string buildingCode)
    {
        var rooms = MockData.Rooms.Where(r => r.BuildingCode.Equals(buildingCode, StringComparison.OrdinalIgnoreCase));
        return Ok(rooms);
    }

    [HttpPost]
    public IActionResult Create([FromBody] Room room)
    {
        room.Id = MockData.Rooms.Max(r => r.Id) + 1;
        MockData.Rooms.Add(room);
        return CreatedAtAction(nameof(GetById), new { id = room.Id }, room);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] Room updatedRoom)
    {
        var index = MockData.Rooms.FindIndex(r => r.Id == id);
        if (index == -1) return NotFound();

        updatedRoom.Id = id;
        MockData.Rooms[index] = updatedRoom;
        return Ok(updatedRoom);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var room = MockData.Rooms.FirstOrDefault(r => r.Id == id);
        if (room == null) return NotFound();

        if (MockData.Reservations.Any(res => res.RoomId == id))
            return Conflict("Cannot delete room with existing reservations.");

        MockData.Rooms.Remove(room);
        return NoContent();
    }
}