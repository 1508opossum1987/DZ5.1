using Microsoft.AspNetCore.Mvc;
using DZ5._1.Models;
using System.Security.Cryptography.X509Certificates;

namespace DZ5._1.Controllers
{
    public class HomeController : Controller
    {
        [HttpGet("/")]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("/Index")]
        public IActionResult Stroka ()
        {
            StrokaModel model = new StrokaModel();
            return View(model);
        }

        [HttpGet("/welcomemessage")]
        public IActionResult WelcomeMessage ()
        {
            DateTime dateTime = DateTime.Now;
            WelcomeMessageModel model= new WelcomeMessageModel();
            return View(model);
        }

        [HttpGet("/time")]
        public IActionResult Time ()
        {
            DateTime dateTime = DateTime.Now;
            TimeModel model = new TimeModel() 
            { 
                Time = dateTime.ToShortTimeString()
            };
            return View(model);
        }
    }

    
}
