using Microsoft.AspNetCore.Mvc;
using Rotina_28_10.Context;
using Rotina_28_10.Models;

namespace Rotina_28_10.Controllers
{
    public class ContatoController : Controller
    {
        private readonly AgendaContext _context;

        public ContatoController(AgendaContext context)
        {
            _context = context;
        }

        // 🔒 Método auxiliar para verificar login
        private bool UsuarioNaoLogado()
        {
            return string.IsNullOrEmpty(HttpContext.Session.GetString("UsuarioLogado"));
        }

        // GET: Contato
        public IActionResult Index()
        {
            if (UsuarioNaoLogado())
                return RedirectToAction("Login", "Account");

            var contatos = _context.Contatos.ToList();
            return View(contatos);
        }

        // GET: Contato/Criar
        public IActionResult Criar()
        {
            if (UsuarioNaoLogado())
                return RedirectToAction("Login", "Account");

            return View();
        }

        // POST: Contato/Criar
        [HttpPost]
        public IActionResult Criar(Contato contato)
        {
            if (UsuarioNaoLogado())
                return RedirectToAction("Login", "Account");

            if (ModelState.IsValid)
            {
                _context.Contatos.Add(contato);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            return View(contato);
        }

        // GET: Contato/Editar/id
        public IActionResult Editar(int id)
        {
            if (UsuarioNaoLogado())
                return RedirectToAction("Login", "Account");

            var contato = _context.Contatos.Find(id);

            if (contato == null)
                return RedirectToAction(nameof(Index));

            return View(contato);
        }

        // POST: Contato/Editar
        [HttpPost]
        public IActionResult Editar(Contato contato)
        {
            if (UsuarioNaoLogado())
                return RedirectToAction("Login", "Account");

            var contatoBanco = _context.Contatos.Find(contato.Id);

            if (contatoBanco == null)
                return RedirectToAction(nameof(Index));

            contatoBanco.Nome = contato.Nome;
            contatoBanco.Telefone = contato.Telefone;
            contatoBanco.Ativo = contato.Ativo;

            _context.Contatos.Update(contatoBanco);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        // GET: Contato/Detalhes/id
        public IActionResult Detalhes(int id)
        {
            if (UsuarioNaoLogado())
                return RedirectToAction("Login", "Account");

            var contato = _context.Contatos.Find(id);

            if (contato == null)
                return RedirectToAction(nameof(Index));

            return View(contato);
        }

        // GET: Contato/Deletar/id
        public IActionResult Deletar(int id)
        {
            if (UsuarioNaoLogado())
                return RedirectToAction("Login", "Account");

            var contato = _context.Contatos.Find(id);

            if (contato == null)
                return RedirectToAction(nameof(Index));

            return View(contato);
        }

        // POST: Contato/Deletar
        [HttpPost]
        public IActionResult Deletar(Contato contato)
        {
            if (UsuarioNaoLogado())
                return RedirectToAction("Login", "Account");

            var contatoBanco = _context.Contatos.Find(contato.Id);

            if (contatoBanco == null)
                return RedirectToAction(nameof(Index));

            _context.Contatos.Remove(contatoBanco);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}
