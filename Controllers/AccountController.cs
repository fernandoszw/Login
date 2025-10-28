using Microsoft.AspNetCore.Mvc;
using Rotina_28_10.Context;
using Rotina_28_10.Models;

namespace Rotina_28_10.Controllers
{
    public class AccountController : Controller
    {
        private readonly AgendaContext _context;

        public AccountController(AgendaContext context)
        {
            _context = context;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            var user = _context.Usuarios.FirstOrDefault(u => u.Username == username && u.Password == password);

            if (user != null)
            {
                HttpContext.Session.SetString("UsuarioLogado", user.Username);
                return RedirectToAction("Index", "Contato");
            }

            ViewBag.Erro = "Usuário ou senha inválidos.";
            return View();
        }

        public IActionResult Registrar()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Registrar(Usuario usuario)
        {
            if (ModelState.IsValid)
            {
                var existente = _context.Usuarios.FirstOrDefault(u => u.Username == usuario.Username);
                if (existente != null)
                {
                    ViewBag.Erro = "Usuário já existe.";
                    return View(usuario);
                }

                _context.Usuarios.Add(usuario);
                _context.SaveChanges();
                return RedirectToAction("Login");
            }

            return View(usuario);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
