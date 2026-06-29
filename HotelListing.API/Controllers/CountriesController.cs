using HotelListing.API.Data;
using HotelListing.API.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace HotelListing.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CountriesController : ControllerBase
    {
        private readonly ICountryRepository _repository;

        public CountriesController(ICountryRepository repository)
        {
            _repository = repository;
        }

        // GET: api/Countries
        [HttpGet]
        public ActionResult<IEnumerable<Country>> Get()
        {
            var countries = _repository.GetAll();
            return Ok(countries);
        }

        // GET: api/Countries/5
        [HttpGet("{id}")]
        public ActionResult<Country> Get(int id)
        {
            var country = _repository.Get(id);
            if (country == null)
            {
                return NotFound();
            }

            return Ok(country);
        }

        // POST: api/Countries
        [HttpPost]
        public ActionResult<Country> Post([FromBody] Country newCountry)
        {
            if (_repository.Get(newCountry.Id) != null)
            {
                return BadRequest("Country with this Id already exists.");
            }

            _repository.Add(newCountry);
            return CreatedAtAction(nameof(Get), new { id = newCountry.Id }, newCountry);
        }

        // PUT: api/Countries/5
        [HttpPut("{id}")]
        public ActionResult Put(int id, [FromBody] Country updatedCountry)
        {
            var updated = _repository.Update(id, updatedCountry);
            if (!updated)
            {
                return NotFound();
            }

            return NoContent();
        }

        // DELETE: api/Countries/5
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var deleted = _repository.Delete(id);
            if (!deleted)
            {
                return NotFound(new { message = "Country not found." });
            }

            return NoContent();
        }
    }
}
