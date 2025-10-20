using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PeopleWithBackend.Data
{
    public class PeopleRepository
    {
        private readonly string _connectionString;

        public PeopleRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public List<Person> GetPeople()
        {
            using var ctx = new PeopleDataContext(_connectionString);
            return ctx.People.ToList();
        }

        public void Add(Person p)
        {
            using var ctx = new PeopleDataContext(_connectionString);
            ctx.People.Add(p);
            ctx.SaveChanges();
        }

        public void Delete(List<int> ids)
        {
           using var ctx = new PeopleDataContext(_connectionString);
            var idsDelete = ctx.People.Where(p => ids.Contains(p.Id));
            ctx.People.RemoveRange(idsDelete);
            ctx.SaveChanges();
        }

        public void Update(Person p)
        {
           using var ctx = new PeopleDataContext(_connectionString);
            ctx.People.Update(p);
            ctx.SaveChanges();
            
        }
    }
}
