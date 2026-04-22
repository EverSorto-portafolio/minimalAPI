using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EjemploJueves.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OperacionesController : ControllerBase
    {
        [HttpGet ("suma")]
        public decimal Suma(decimal a, decimal b) { 
            return a + b;
        }
        
        [HttpPost]
        public decimal Restar(decimal a, decimal b)
        {
            return a - b;
        }

    }
}