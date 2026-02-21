using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practise_test
{
    public abstract class Person
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        
        public int Id { get; set; }

        public Person(string firstName, string lastName, int id)
        {
            FirstName = firstName;
            LastName = lastName;
            Id = id;
        }
        public abstract void DisplayFullName();
    }
}
