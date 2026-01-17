using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagementSystem2
{
    internal class Student
    {
        private string firstName;
        private string lastName;
        private int groupId;

        public Student(string firstName, string lastName, int groupId)
        {
            this.firstName = firstName;
            this.lastName = lastName;
            this.groupId = groupId;
        }

        public string FirstName
        {
            get { return firstName; }
        }

        public string LastName
        {
            get { return lastName; }
        }

        public int GroupId
        {
            get { return groupId; }
        }
    }
}
