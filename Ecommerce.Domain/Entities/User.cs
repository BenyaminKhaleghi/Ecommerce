using Ecommerce.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Domain.Entities
{
    public class User : BaseEntity
    {
        public string FirstName { get; private set; } = default!;
        public string LastName { get; private set; } = default!;
        public string Email { get; private set; } = default!;
        public string PasswordHash { get; private set; } = default!;
        private User() { }
        public User(string firstName, string lastName, string email, string passwordHash) 
        {
            firstName = FirstName;
            lastName = LastName;
            email = Email;
            passwordHash = PasswordHash;
        }
    }
}
