using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Asp256.Models;
using Microsoft.AspNetCore.Authorization;

namespace Asp256.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [Authorize]
        public IActionResult About()
        {
            ViewData["Message"] = "Descripcion de la Aplicacion";

            return View();
        }

        public IActionResult Contact()
        {
            ViewData["Message"] = "Formulario de Contacto.";

            return View();
        }

        [Authorize]
        public IActionResult Consultas()
        {
            ViewData["Message"] = "Consultas";

            return View();
        }
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}