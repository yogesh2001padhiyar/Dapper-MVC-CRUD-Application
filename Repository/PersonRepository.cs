using DapperDemoData.Data;
using DapperDemoData.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DapperDemoData.Repository
{
    public class PersonRepository : IPersonRepository
    {
        private readonly IDataAccess _db;

        public PersonRepository(IDataAccess db)
        {
            _db = db;
        }

        public async Task<bool> AddPerson(Person person)
        {
            try
            {
                string query = @"INSERT INTO dbo.Person (Name, Email, Address, Department) 
                                 VALUES (@Name, @Email, @Address, @Department)";
                await _db.SaveData(query, new
                {
                    person.Name,
                    person.Email,
                    person.Address,
                    person.Department
                }).ConfigureAwait(false);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("AddPerson Error: " + ex.Message);
                return false;
            }
        }

        public async Task<bool> DeletePerson(int id)
        {
            try
            {
                string query = "DELETE FROM dbo.Person WHERE Id = @Id";
                await _db.SaveData(query, new { Id = id }).ConfigureAwait(false);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("DeletePerson Error: " + ex.Message);
                return false;
            }
        }

        public async Task<IEnumerable<Person>> GetPeople()
        {
            string query = "SELECT * FROM dbo.Person";
            var people = await _db.GetData<Person, dynamic>(query, new { }).ConfigureAwait(false);
            return people;
        }

        public async Task<Person> GetPersonById(int id)
        {
            string query = "SELECT * FROM dbo.Person WHERE Id = @Id";
            var people = await _db.GetData<Person, dynamic>(query, new { Id = id }).ConfigureAwait(false);
            return people.FirstOrDefault();
        }

        public async Task<bool> UpdatePerson(Person person)
        {
            try
            {
                string query = @"UPDATE dbo.Person 
                                 SET Name = @Name, 
                                     Email = @Email,
                                     Address = @Address,
                                     Department = @Department 
                                 WHERE Id = @Id";
                await _db.SaveData(query, person).ConfigureAwait(false);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("UpdatePerson Error: " + ex.Message);
                return false;
            }
        }
    }
}
