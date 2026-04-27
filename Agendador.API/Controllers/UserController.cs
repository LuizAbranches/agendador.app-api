using Agendador.Shared.Interfaces.Services;
using Agendador.Shared.Models;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Agendador.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UserController : ControllerBase
    {

        private readonly IUserService _service;

        public UserController(IUserService service)
        {
            _service = service;
        }

        [HttpPost]
        [Route("create")]
        public async Task<UserModel> Create(UserModel user)
        {
            var result = await _service.CreateUser(user);
            return result;
        }

        [HttpGet]
        [Route("get")]
        public async Task<UserModel> Get(string email)
        {
            var result = await _service.GetUser(email);
            return result;
        }

        [HttpPut]
        [Route("update")]
        public async Task<UserModel> Update(UserModel user)
        {
            var result = await _service.UpdateUser(user);
            return result;
        }

    }
}
