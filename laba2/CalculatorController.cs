using Microsoft.AspNetCore.Mvc;
using laba2.Data;
using laba2.Models;

namespace laba2
{
    [ApiController]
    [Route("api/[controller]")]
    public class CalculatorController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CalculatorController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("calculate")]
        public IActionResult Calculate([FromBody] CalcRequest request)
        {
            double result = request.A + request.B;

            var calculation = new Calculation
            {
                A = request.A,
                B = request.B,
                Result = result,
                CreatedAt = DateTime.Now
            };

            _context.Calculations.Add(calculation);
            _context.SaveChanges();

            return Ok(result);
        }

        [HttpGet("history")]
        public IActionResult GetHistory()
        {
            var history = _context.Calculations.ToList();
            return Ok(history);
        }
    }

    public class CalcRequest
    {
        public double A { get; set; }
        public double B { get; set; }
    }
}
