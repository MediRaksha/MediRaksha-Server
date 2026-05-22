using Microsoft.AspNetCore.Mvc;
using WebApplication1.Interface;
using WebApplication1.Models.Login;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserRepository _repository;

        public AuthController(IUserRepository repository)
        {
            _repository = repository;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody]LoginRequest request)
        {
            bool result = _repository.Login(request);

            return Ok(result);
        }
    }
}
