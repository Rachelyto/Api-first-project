using Entity;
using Microsoft.AspNetCore.Mvc;
using Service;
//This using isn't used in this file: you can remove it
using System.Text.Json;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace webAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        ILogger<UsersController> logger;
        private readonly IUserService userService;
        IConfiguration configuration;
        public UsersController(IUserService userService, IConfiguration configuration, ILogger<UsersController> logger)
        {
            this.logger = logger;
            this.userService = userService;
            this.configuration = configuration;
        }
        // GET: api/<UsersController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "rachely", "toledano" };
        }

        // GET api/<UsersController>/5
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            User user =await userService.GetUserById(id);
            if (user == null) return NoContent();
            return Ok(user);
        }
        [HttpPost("checkPassword")]
        //The assignment asks all functions to use async/await: return Task<int> here; the password-strength service's own call may stay synchronous
        public int PasswordCheck([FromBody] string password)
        {
            return userService.ValidatePassword(password);
        }

        // POST api/<UsersController>
        [HttpPost]
        public async Task<ActionResult<User>> Post([FromBody] User user)
        {
            User added =await userService.AddUser(user);
            if (added == null) return BadRequest();
            return CreatedAtAction(nameof(Get), new { id = added.Id },
            added);
        }
        // POST api/<UsersController>
        [HttpPost("login")]
        public async Task<ActionResult<User>> Post([FromBody] LoginUser loginUser)
        {
            User login =await userService.Login(loginUser);
            if(login == null) return NoContent();
            logger.LogInformation("user succesfully login");
            return Ok(login);
        }
        

        // PUT api/<UsersController>/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] User userToUpdate)
        {
            User update=await userService.UpdateUser(id, userToUpdate);
            if (update == null) return BadRequest();
            return Ok(update);
        }

        // DELETE api/<UsersController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }

    
}
