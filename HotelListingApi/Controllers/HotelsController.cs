using HotelListingApi.Data;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace HotelListingApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class HotelsController : ControllerBase
{
    private static List<Hotel> hotels = new List<Hotel>
    {
        new Hotel { Id = 1,Name="Grand Plaza",Address="123 Main St, Cityville",Rating=4.5 },
        new Hotel { Id = 2,Name="Ocean View",Address="456 Beach Ave, Seaside",Rating=4.0 },
    };

    // GET: api/<HotelsController>
    [HttpGet]
    public ActionResult<IEnumerable<Hotel>> Get()
    {
        return Ok(hotels);
    }

    // GET api/<HotelsController>/5
    [HttpGet("{id}")]
    public ActionResult<Hotel> Get(int id)
    {
        var hotel = hotels.FirstOrDefault(h => h.Id == id);
        
        if (hotel == null)
        {
            return NotFound();
        }
       
        return Ok(hotel);
    }

    // POST api/<HotelsController>
    [HttpPost]
    public ActionResult<Hotel> Post([FromBody] Hotel value)
    {
        if(hotels.Any(h => h.Id == value.Id))
        {
            return BadRequest("Hotel with this Id already exists");
        }
        hotels.Add(value);
        return CreatedAtAction(nameof(Get), new { id = value.Id }, value);
    }

    // PUT api/<HotelsController>/5
    [HttpPut("{id}")]
    public ActionResult<Hotel> Put(int id, [FromBody] Hotel value)
    {
        var existingHotel = hotels.FirstOrDefault(h => h.Id == id);
        
        if (existingHotel == null)
        {
            return NotFound();
        }

        existingHotel.Name = value.Name;
        existingHotel.Address = value.Address;
        existingHotel.Rating = value.Rating;

        return NoContent();
    }

    // DELETE api/<HotelsController>/5
    [HttpDelete("{id}")]
    public ActionResult<Hotel> Delete(int id)
    {
        var hotel = hotels.FirstOrDefault(h => h.Id == id);
        
        if (hotel == null)
        {
            return NotFound();
        }
        hotels.Remove(hotel);
        return NoContent();
    }
}
