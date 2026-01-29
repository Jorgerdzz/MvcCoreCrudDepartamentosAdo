using Microsoft.AspNetCore.Mvc;
using MvcCoreCrudDepartamentosAdo.Models;
using MvcCoreCrudDepartamentosAdo.Repositories;
using System.Threading.Tasks;

namespace MvcCoreCrudDepartamentosAdo.Controllers
{
    public class DepartamentoController : Controller
    {
        RepositoryDepartamento repo;

        public DepartamentoController()
        {
            this.repo = new RepositoryDepartamento();
        }

        public async Task<IActionResult> Departamentos()
        {
            List<Departamento> departamentos = await this.repo.GetDepartamentosAsync();
            return View(departamentos);
        }

        public async Task<IActionResult> Edit(int id)
        {
            Departamento departamento = await this.repo.GetDepartamentoAsync(id);
            return View(departamento);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, string nombre, string localidad)
        {
            await this.repo.EditDepartamentoAsync(id, nombre, localidad);
            return RedirectToAction("Departamentos");
        }

        public async Task<IActionResult> Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(int id, string nombre, string localidad)
        {
            await this.repo.CreateDepartamentoAsync(id, nombre, localidad);
            return RedirectToAction("Departamentos");
        }

        public async Task<IActionResult> Delete(int id)
        {
            await this.repo.DeleteDepartamento(id);
            return RedirectToAction("Departamentos");
        }

    }
}
