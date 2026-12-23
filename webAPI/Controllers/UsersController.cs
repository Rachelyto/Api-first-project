using AutoMapper;
using DTO;
using Entity;
using Microsoft.AspNetCore.Mvc;
using Service;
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
        IMapper mapper;
        public UsersController(IUserService userService, IConfiguration configuration, ILogger<UsersController> logger, IMapper mapper)
        {
            this.logger = logger;
            this.userService = userService;
            this.configuration = configuration;
            this.mapper = mapper;
        }
        // GET: api/<UsersController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "rachely", "toledano" };
        }

        // GET api/<UsersController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult> Get(int id)
        {
            User user =await userService.GetUserById(id);
            if (user == null) return NoContent();
            return Ok(mapper.Map<UserDTOResponse>(user));
        }
        [HttpPost("checkPassword")]
        public int PasswordCheck([FromBody] string password)
        {
            return userService.ValidatePassword(password);
        }

        // POST api/<UsersController>
        [HttpPost]
        public async Task<ActionResult<UserDTOResponse>> Post([FromBody] UserDTORequest user)
        {
            User added =mapper.Map<User>(user);
            added = await userService.AddUser(added);
            if (added == null) return BadRequest();
            UserDTOResponse userDTO = mapper.Map<User, UserDTOResponse>(added);
            return CreatedAtAction(nameof(Get), new { id = userDTO.Id }, userDTO);

        }
        // POST api/<UsersController>
        //The assignment asks controller actions to use DTOs (for example UserDTORequest), not the type LoginUser from the Entities project
        [HttpPost("login")]
        public async Task<ActionResult<UserDTOResponse>> Post([FromBody] LoginUser loginUser)
        {
            User login =await userService.Login(loginUser);
            if(login == null) return NoContent();
            logger.LogInformation("user succesfully login");
            return Ok(mapper.Map<UserDTOResponse>(login));
        }
        

        // PUT api/<UsersController>/5
        [HttpPut("{id}")]
        public async Task<ActionResult<UserDTOResponse>> Put(int id, [FromBody] UserDTORequest userToUpdate)
        {
            User update=mapper.Map<User>(userToUpdate);
            update = await userService.UpdateUser(id, update);
            if (update == null) return BadRequest();
            return Ok(mapper.Map<UserDTOResponse>(update));
        }

        // DELETE api/<UsersController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }

    
}
