using Microsoft.AspNetCore.Mvc;

namespace API_REST_tp.Controllers
{

    [ApiController]
    [Route("[controller]")]

    public class HomeController : ControllerBase
    {
        [HttpGet("Leer/{id}")]
        public string Get(string id)
        {
            return id switch
            {
                "1" => "Oscar",
                "2" => "Alberto",
                "3" => "Roberto",
                _ => throw new NotSupportedException("El id ingresado no es válido"),
            };
        }

        [HttpGet("ObtenerTodos")]
        public List<string> ObtenerTodos()
        {
            return new List<string> { "Oscar", "Alberto", "Roberto" };
        }

        [HttpGet("ObtenerCantidad")]
        public int ObtenerCantidad()
        {
            var lista = new List<string> { "Oscar", "Alberto", "Roberto" };
            return lista.Count;
        }
    }
}
