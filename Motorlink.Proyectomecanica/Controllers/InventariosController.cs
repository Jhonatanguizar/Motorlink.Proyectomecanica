using Motorlink.Proyectomecanica.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;

namespace Motorlink.Proyectomecanica.Controllers
{
    public class InventariosController : Controller
    {
        private readonly tallermecanicoEntities1 _db = new tallermecanicoEntities1();

        public ActionResult Index()
        {
            try
            {
                var lista = _db.Database
                    .SqlQuery<vertodoinventario_Result>("EXEC vertodoinventario")
                    .ToList();

                return View(lista);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al obtener inventario: " + ex.Message;
                return View(new List<vertodoinventario_Result>());
            }
        }

        // ── GET /Inventario/Disponible?buscar=llanta&stockMinimo=false ────────
        // SP: sp_ConsultarInventarioDisponible
        public ActionResult Disponible(string buscar, bool stockMinimo = false)
        {
            try
            {
                var pBuscar = new SqlParameter("@buscar",
                    (object)buscar ?? DBNull.Value);
                var pStock = new SqlParameter("@stock_minimo", stockMinimo ? 1 : 0);

                var lista = _db.Database
                    .SqlQuery<sp_ConsultarInventarioDisponible_Result>(
                        "EXEC sp_ConsultarInventarioDisponible @buscar, @stock_minimo",
                        pBuscar, pStock)
                    .ToList();

                ViewBag.Buscar = buscar;
                ViewBag.StockMinimo = stockMinimo;
                return View((lista));
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al consultar inventario: " + ex.Message;
                return View(new List<sp_ConsultarInventarioDisponible_Result>());
            }
        }

        // ── GET /Inventario/Crear ─────────────────────────────────────────────
        public ActionResult Crear()
        {
            return View(new CrearInventarioVM());
        }

        // ── POST /Inventario/Crear ────────────────────────────────────────────
        // SP: crearinventario
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Crear(CrearInventarioVM vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            try
            {
                _db.Database.ExecuteSqlCommand(
                    "EXEC crearinventario @nombre, @desc, @cantidad, @precioc, @preciov, @unidadm",
                    new SqlParameter("@nombre", vm.nombre),
                    new SqlParameter("@desc", (object)vm.descripcion ?? DBNull.Value),
                    new SqlParameter("@cantidad", vm.cantidad),
                    new SqlParameter("@precioc", vm.precioc),
                    new SqlParameter("@preciov", vm.preciov),
                    new SqlParameter("@unidadm", vm.unidadm)
                );

                TempData["Exito"] = "Producto agregado al inventario correctamente.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al crear inventario: " + ex.Message);
                return View(vm);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _db.Dispose();
            base.Dispose(disposing);
        }
    }
}