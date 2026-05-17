using Microsoft.AspNetCore.Mvc;
using SakilaApp.Models;
using System.Diagnostics;

namespace SakilaApp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var elementos = new List<Elemento>
            {
                new Elemento { Title = "Películas", Description = "Explora nuestra colección de películas clásicas del dataset Sakila." },
                new Elemento { Title = "Usuarios", Description = "Registra tu cuenta y accede a todas las funciones de la aplicación." },
                new Elemento { Title = "Actores", Description = "Descubre a los actores y actrices que protagonizan tus títulos favoritos." },
                new Elemento { Title = "Categorías", Description = "Navega entre géneros como Acción, Comedia, Drama y muchos más." },
                new Elemento { Title = "Tiendas", Description = "Encuentra la información de nuestras diferentes sucursales." },
                new Elemento { Title = "Inventario", Description = "Consulta la disponibilidad de cada película en nuestras tiendas." },
                new Elemento { Title = "Alquileres", Description = "Gestiona y revisa el historial de alquileres de los clientes." },
                new Elemento { Title = "Seguridad", Description = "Aplicación completa con autenticación, roles y validaciones." }
            };
            return View(elementos);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
