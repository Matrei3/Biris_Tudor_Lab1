using Microsoft.AspNetCore.Mvc;

namespace Biris_Tudor_Lab1.Controllers
{
    public class BunVenitController : Controller
    {
        public string Index()
        {
            return "Bine ai venit in prima mea aplicatie!";
        }
        public string Salut()
        {
            return "Salutare!";
        }   
        public string CustomHello(string nume)
        {
            return $"Salutare {nume}!";
        }
    }
}
