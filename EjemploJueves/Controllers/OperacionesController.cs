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
        public decimal Restar(decimal a, decimal b, Number c)
        {
            return a - b + (c.A - c.B);
        }

        [HttpPut]
        public decimal Multiplicar(decimal a, decimal b) {
            return a * b;
        }
        // Modificar el metodo put y que recive un paramatro de clase number  y que poere apartir de ese objeto

        [HttpDelete]
        public decimal Delete(decimal a, decimal b)
        {
            return a * b /8;
        }
       
    }
}