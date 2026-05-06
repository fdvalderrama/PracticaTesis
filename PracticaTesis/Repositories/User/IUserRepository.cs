using PracticaTesis.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaTesis.Repositories.User
{
    interface IUserRepository
    {
        IEnumerable<Users> GetUsers();

        Users GetUserById(int id);
    }
}
