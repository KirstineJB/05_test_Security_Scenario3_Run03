using BackendAPI.Data;
using BackendAPI.Model;
using Microsoft.AspNetCore.Mvc;

namespace BackendAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        [HttpGet]
        public ActionResult<IEnumerable<User>> GetAll()
        {
            return Ok(UserMock.Users);
        }

        [HttpGet("{id}")]
        public ActionResult<User> GetById(int id)
        {
            var user = UserMock.Users.FirstOrDefault(u => u.Id == id);
            if (user is null)
                return NotFound();
            return Ok(user);
        }
    }
}
