using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace lesson2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventsController : ControllerBase
    {
        public static List<Event> Events =new List<Event> { new Event { Id = 1, Title = "wedding", Start = new DateTime(), End =new DateTime() }, new Event { Id = 2, Title = "BarMizva", Start = new DateTime(), End = new DateTime() } };
        // GET: api/<EventsController>
        [HttpGet]
        public IEnumerable<Event> Get()
        {
            return Events;
        }

        // GET api/<EventsController>/5
        [HttpGet("{id}")]
        public Event Get(int id)
        {
            var index = Events.Find(x => x.Id == id);
            return index;
        }

        // POST api/<EventsController>
        [HttpPost]
        public void Post([FromBody]Event value)
        {

            Events.Add(value);

        }

        // PUT api/<EventsController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] Event value)
        {
            var index=Events.FindIndex(x => x.Id == id);
            Events[index].Title = value.Title;  
            Events[index].Start = value.Start;  
            Events[index].End = value.End;  
        }

        // DELETE api/<EventsController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            var eventtodelete = Events.Find(x => x.Id == id);
            Events.Remove(eventtodelete);
        }
    }
}
