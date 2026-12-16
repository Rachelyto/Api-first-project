using AutoMapper;
using DTO;
using Entity;
using Microsoft.AspNetCore.Mvc;
using Service;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace webAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService orderService;
        private readonly IMapper mapper;
        public OrdersController(IOrderService orderService, IMapper mapper)
        {
            this.orderService = orderService;
            this.mapper = mapper;
        }
        // GET: api/<OrdersController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<OrdersController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<OrderDTOResponse>> Get(int id)
        {
            Order order=await orderService.GetOrderById(id);
            if (order == null)
                return NoContent();
            return Ok(mapper.Map<OrderDTOResponse>(order));
            
        }

        // POST api/<OrdersController>
        [HttpPost]
        public async Task<ActionResult<OrderDTOResponse>> Post([FromBody] OrderDTORequest orderDto)
        {
            Order added = mapper.Map<Order>(orderDto);
            added= await orderService.AddOrder(added);
            if (added == null) return BadRequest();
            OrderDTOResponse orderdtoget = mapper.Map<Order, OrderDTOResponse>(added);

            return CreatedAtAction(nameof(Get), new { id = orderdtoget.UserId },
            orderdtoget);
        }

        // PUT api/<OrdersController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<OrdersController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
