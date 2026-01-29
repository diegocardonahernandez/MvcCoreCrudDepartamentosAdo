using Microsoft.AspNetCore.Mvc;
using MvcCoreCrudDepartamentosAdo.Models;
using MvcCoreCrudDepartamentosAdo.Repositories;
using System.Threading.Tasks;

namespace MvcCoreCrudDepartamentosAdo.Controllers
{
    public class DepartamentosController : Controller
    {
        RepositoryDepartamentos repo;

        public DepartamentosController()
        {
            this.repo = new RepositoryDepartamentos();
        }
        public async Task<IActionResult> Index()
        {
            List<Departamento> departamentos = await this.repo.GetDepartamentosAsync();
            return View(departamentos);
        }

        public async Task<IActionResult> DetallesDepartamento(int id)
        {
            Departamento dept = await this.repo.GetDepartamentoDetallesAsync(id);
            return View(dept);
        }

        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Crear(Departamento newDept)
        {
            await this.repo.InsertarDepartamentoAsync(newDept.Numero, newDept.Nombre, newDept.Localidad);
            ViewBag.Mensaje = "Hospital Insertado";
            return View();
        }

        public async Task<IActionResult> Editar(int id)
        {
            Departamento dept = await this.repo.GetDepartamentoDetallesAsync(id);
            return View(dept);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(Departamento deptEdit)
        {
            await this.repo.EditarDepartamentoAsync(deptEdit.Numero, deptEdit.Nombre, deptEdit.Localidad);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Eliminar(int id)
        {
            await this.repo.DeleteDepartamentoAsync(id);
            return RedirectToAction("Index");

        }

    }
}
