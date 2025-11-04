using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Indexer__Reflection__Exception
{
    public class LoginCheck
    {

        public void LoginChecker(string username, string password)
        {
            var users = new Dictionary<string, string> 
            {
                
                { "shaig", "shaig123" },
                { "blockedUser", "blockedUser123" }

            };

            if (!users.ContainsKey(username))
            {
                throw new UserNotFoundException("User not found.");
            }

            if (users[username] != password)
            {
                throw new InvalidPasswordException("Invalid password.");
            }

            if (username == "blockedUser")
            {
                throw new UnauthorizedAccessException("Access denied. Account is blocked.");
            }

            Console.WriteLine("Login successful.");
        }

    }
}
