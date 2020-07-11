using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace WebApi.Controllers
{
    public class UsersController : ApiController
    {
        private readonly UsersRepository _usersRepository;

        public UsersController()
        {
            _usersRepository = new UsersRepository();
        }

        [HttpGet]
        public IEnumerable<EdlWPF.enUser> List()
        {
            return _usersRepository.All;
        }
    }

    public class UsersRepository
    {
        private List<EdlWPF.enUser> _users;

        public UsersRepository()
        {
            GetData();
        }

        private void GetData()
        {
            _users = new BrlWPF.brUsers().GetList("MC");
        }

        public IEnumerable<EdlWPF.enUser> All
        {
            get
            {
                return _users;
            }
        }
    }
}
