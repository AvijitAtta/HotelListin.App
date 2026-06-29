using HotelListing.API.Data;

namespace HotelListing.API.Repositories
{
    public class CountryRepository : ICountryRepository
    {
        private readonly List<Country> _countries = new()
        {
            new Country { Id = 1, Name = "United States", ShortName = "US" },
            new Country { Id = 2, Name = "Canada", ShortName = "CA" },
            new Country { Id = 3, Name = "United Kingdom", ShortName = "UK" }
        };

        public IEnumerable<Country> GetAll() => _countries;

        public Country? Get(int id) => _countries.FirstOrDefault(c => c.Id == id);

        public void Add(Country country)
        {
            _countries.Add(country);
        }

        public bool Update(int id, Country country)
        {
            var existing = _countries.FirstOrDefault(c => c.Id == id);
            if (existing == null) return false;

            existing.Name = country.Name;
            existing.ShortName = country.ShortName;
            return true;
        }

        public bool Delete(int id)
        {
            var existing = _countries.FirstOrDefault(c => c.Id == id);
            if (existing == null) return false;

            _countries.Remove(existing);
            return true;
        }
    }
}
