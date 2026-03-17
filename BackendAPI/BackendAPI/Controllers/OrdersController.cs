using BackendAPI.Data;
using BackendAPI.Model;
using Microsoft.AspNetCore.Mvc;

namespace BackendAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        [HttpGet]
        public ActionResult<IEnumerable<Order>> GetAll()
        {
            return Ok(OrderMock.Orders);
        }

        [HttpGet("{id}")]
        public ActionResult<Order> GetById(int id)
        {
            var order = OrderMock.Orders.FirstOrDefault(o => o.Id == id);
            if (order is null)
                return NotFound();
            return Ok(order);
        }

        [HttpGet("user/{userId}")]
        public ActionResult<IEnumerable<Order>> GetByUser(int userId)
        {
            var orders = OrderMock.Orders.Where(o => o.UserId == userId).ToList();
            return Ok(orders);
        }
    }
}
