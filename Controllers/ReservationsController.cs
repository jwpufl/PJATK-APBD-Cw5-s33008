using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReservationsController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll([FromQuery] DateTime? date, [FromQuery] string? status, [FromQuery] int? roomId)
        {
            var query = StaticData.Reservations.AsQueryable();

            if (date.HasValue) query = query.Where(r => r.Date.Date == date.Value.Date);
            if (!string.IsNullOrEmpty(status)) query = query.Where(r => r.Status == status);
            if (roomId.HasValue) query = query.Where(r => r.RoomId == roomId);

            return Ok(query.ToList());
        }

        [HttpPost]
        public IActionResult Create(Reservation res)
        {
            var room = StaticData.Rooms.FirstOrDefault(r => r.Id == res.RoomId);
            
            // Reguły biznesowe
            if (room == null) return BadRequest("Room does not exist.");
            if (!room.IsActive) return BadRequest("Room is inactive.");

            // Sprawdzenie kolizji czasowych
            bool collision = StaticData.Reservations.Any(r => 
                r.RoomId == res.RoomId && 
                r.Date.Date == res.Date.Date &&
                r.Status != "cancelled" &&
                res.StartTime < r.EndTime && res.EndTime > r.StartTime);

            if (collision) return Conflict("Time slot already occupied.");

            res.Id = StaticData.Reservations.Any() ? StaticData.Reservations.Max(r => r.Id) + 1 : 1;
            StaticData.Reservations.Add(res);
            return CreatedAtAction(nameof(GetAll), new { id = res.Id }, res);
        }
        
        // ... Pozostałe metody (GetById, Update, Delete) analogicznie do RoomsController
    }
}