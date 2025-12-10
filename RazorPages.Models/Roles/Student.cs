using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebApp.Models.Roles
{
    public class Student : AbstractUser
    {
        private string _role = EnumRoles.User.ToString();

        public override string Role
        {
            get => _role;
            set => _role = value;
        }

        public override int AccessLevel => 1;

        public Student(int id, string login, string firstName, string lastName, string password, string email) : base(id, login, firstName, lastName, password, email) { }
    }
}
