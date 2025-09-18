using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace EventsAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventsController : ControllerBase
    {
        public static List<Events> events = new List<Events>(){ new Events {Id=1,Title="wedding",Start=new DateTime(),End=new DateTime()}, new Events { Id = 2, Title = "Bar-mitzva", Start = new DateTime(), End = new DateTime() } };
        // GET: api/<EventsController>
        [HttpGet]
        public IEnumerable<Events> Get()
        {
            return events;
        }

        // GET api/<EventsController>/5
        [HttpGet("{id}")]
        public Events Get(int id)
        {
            var index=events.FindIndex(e => e.Id==id);
            return events[index];
        }

        // POST api/<EventsController>
        [HttpPost]
        public void Post([FromBody] Events value)
        {
            events.Add(value);
        }

        // PUT api/<EventsController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] Events value)
        {
            var index = events.FindIndex(e => e.Id == id);
            events[index].Title =value.Title;
            events[index].Start = value.Start;
            events[index].End = value.End;
        }

        // DELETE api/<EventsController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            var ev= events.Find(e => e.Id == id);
            events.Remove(ev);
        }
    }
}
