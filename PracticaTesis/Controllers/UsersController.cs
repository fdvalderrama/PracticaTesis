using PracticaTesis.Repositories.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace PracticaTesis.Controllers
{
    public class UsersController : ApiController
    {
        private readonly IUserRepository _userRepository;

        public UsersController()
        {
            _userRepository = new UserRepository();
        }

        public IHttpActionResult Get()
        {
            var users = _userRepository.GetUsers();
            return Ok(users);
        }

        public IHttpActionResult Get(int id)
        {
            var user = _userRepository.GetUserById(id);
            if (user == null) return NotFound();
            return Ok(user);
        }
    }
}