using DapperDemoData.Models;
using DapperDemoData.Repository;
using Microsoft.AspNetCore.Mvc;

namespace DapperDemoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonController : ControllerBase
    {
        private readonly IPersonRepository _personRepository;

        public PersonController(IPersonRepository personRepository)
        {
            _personRepository = personRepository;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var people = await _personRepository.GetPeople();
            return Ok(people);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var person = await _personRepository.GetPersonById(id);
            if (person is null)
                return NotFound();

            return Ok(person);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Person person)
        {
            if (!ModelState.IsValid)
                return BadRequest("Invalid data");

            var result = await _personRepository.AddPerson(person);
            if (!result)
                return BadRequest("could not save data");

            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Person newPerson)
        {
            if (!ModelState.IsValid)
                return BadRequest("Invalid data");

            var person = await _personRepository.GetPersonById(id);
            if (person is null)
                return NotFound();

            newPerson.Id = id;
            var result = await _personRepository.UpdatePerson(newPerson);
            if (!result)
                return BadRequest("could not save data");

            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var person = await _personRepository.GetPersonById(id);
            if (person is null)
                return NotFound();

            var result = await _personRepository.DeletePerson(id);
            if (!result)
                return BadRequest("could not save data");

            return Ok();
        }
    }
}
