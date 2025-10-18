using Microsoft.AspNetCore.Mvc;

namespace student_aspnet.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class Tests : ControllerBase               // тесты
    {
        [HttpGet]
        public IActionResult GetAllTests() => Ok("Список тестов");

        [HttpGet("{id:int}")]
        public IActionResult GetTestsByld(int id)
        {
            if (id == 1) { return Ok("Тест 1"); }
            return NotFound();
        }
        [HttpPost]
        public IActionResult CreateTest() => Created("/api/tests/1", "создан тест с ID:1");
        [HttpPut("{id}")]
        public IActionResult UpdateTest(int id) => NoContent();
        [HttpDelete("{id}")]
        public IActionResult DeleteTest(int id) => NoContent();
    }
}
