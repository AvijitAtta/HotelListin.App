using HotelListing.API.Data;

namespace HotelListing.API.Repositories
{
    public interface ICountryRepository
    {
        IEnumerable<Country> GetAll();
        Country? Get(int id);
        void Add(Country country);
        bool Update(int id, Country country);
        bool Delete(int id);
    }
}
