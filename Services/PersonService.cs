using Microsoft.Identity.Client;
using WebApplication4.Models;
using System.Linq;

namespace WebApplication4.Services
{
    public class PersonService
    {
        private List<Person> persons = new List<Person>{
            new Person
            {
                Id=1,
                Name="Saad Khan",
                City="DIK",
                Phone="03130097143"
            },
            new Person
            {
                Id=2,
                Name="Shahid Ali",
                City="Multan",
                Phone="03130097143"
            },
            new Person
            {
                Id=3,
                Name="Shahab Khan",
                City="Layyah",
                Phone="03130097143"
            },
            new Person
            {
                Id=4,
                Name="Tariq Ahmad",
                City="Peshawar",
                Phone="03130097143"
            },
            new Person
            {
                Id=5,
                Name="Saim Ahmed But",
                City="Lahore",
                Phone="03130097143"
            }
        };
        public List<Person> GetAllPersons()
        {
            return persons;
        }
        public Person GetPersonByID(int id)
        {
            var result= persons.FirstOrDefault(p => p.Id == id);
            return result;
        }
    }
}
