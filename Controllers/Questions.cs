using Microsoft.AspNetCore.Mvc;

namespace student_aspnet.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class Questions : ControllerBase               // тесты
    {
        [HttpGet]
        public IActionResult GetAllQestions() => Ok("Список вопросов");

        [HttpGet("{id:int}")]
        public IActionResult GetQestionsByld(int id)
        {
            if (id == 1) { return Ok("Вопрос 1"); }
            return NotFound();
        }
        [HttpPost]
        public IActionResult CreateQestions() => Created("/api/tests/1", "создан вопрос с ID:1");
        [HttpPut("{id}")]
        public IActionResult UpdateQestions(int id) => NoContent();
        [HttpDelete("{id}")]
        public IActionResult DeleteQestions(int id) => NoContent();
    }
}
