using CrudPessoas.Models;
using System;
using System.Linq;
using System.Web.Mvc;

namespace CrudPessoas.Controllers
{
    public class PessoaController : Controller
    {
        private AppDbContext db = new AppDbContext();

        public ActionResult Index()
        {
            return View();
        }

        public JsonResult Listar()
        {
            return Json(db.Pessoas.ToList(), JsonRequestBehavior.AllowGet);
        }

        private bool MaiorDeIdade(DateTime dataNascimento)
        {
            var hoje = DateTime.Today;
            var idade = hoje.Year - dataNascimento.Year;

            if (dataNascimento > hoje.AddYears(-idade))
                idade--;

            return idade >= 18;
        }

        [HttpPost]
        public JsonResult Criar(Pessoa pessoa)
        {
            if (!MaiorDeIdade(pessoa.DataNascimento))
                return Json(new { erro = "Deve ter 18 anos" });

            if (db.Pessoas.Any(p => p.Email == pessoa.Email))
                return Json(new { erro = "Email já existe" });

            db.Pessoas.Add(pessoa);
            db.SaveChanges();

            return Json(pessoa);
        }

        [HttpPost]
        public JsonResult Atualizar(Pessoa pessoa)
        {
            var existente = db.Pessoas.Find(pessoa.Id);

            if (existente == null)
                return Json(new { erro = "Não encontrado" });

            if (!MaiorDeIdade(pessoa.DataNascimento))
                return Json(new { erro = "Deve ter 18 anos" });

            if (db.Pessoas.Any(p => p.Email == pessoa.Email && p.Id != pessoa.Id))
                return Json(new { erro = "Email já existe" });

            existente.Nome = pessoa.Nome;
            existente.Email = pessoa.Email;
            existente.DataNascimento = pessoa.DataNascimento;

            db.SaveChanges();

            return Json(existente);
        }

        [HttpPost]
        public JsonResult Excluir(int id)
        {
            var pessoa = db.Pessoas.Find(id);

            if (pessoa != null)
            {
                db.Pessoas.Remove(pessoa);
                db.SaveChanges();
            }

            return Json(true);
        }
    }
}