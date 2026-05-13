using Motorlink.Proyectomecanica.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;

namespace Motorlink.Proyectomecanica.Controllers
{
    public class VehiculosController : Controller
    {
        private readonly tallermecanicoEntities1 _db = new tallermecanicoEntities1();

        // GET: Vehiculos/PorCliente  ó  Vehiculos/PorCliente?idCliente=5
        public ActionResult PorCliente(int? idCliente)
        {
            // Si no viene por URL, lo tomamos de la sesión (cliente logueado)
            int? id = idCliente ?? Session["UsuarioID"] as int?;

            if (id == null)
            {
                TempData["Error"] = "No se pudo identificar al cliente.";
                return RedirectToAction("Index", "Sesiones");
            }

            try
            {
                var lista = _db.Database
                    .SqlQuery<vervehiculos_Result>(
                        "EXEC vervehiculos @idcliente",          // ← SP correcto con JOINs
                        new SqlParameter("@idcliente", Session["UsuarioID"]))
                    .ToList();

                ViewBag.IdCliente = id;
                return View(lista);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al obtener vehículos: " + ex.Message;
                return View(new List<vervehiculos_Result>());
            }
        }

        // GET: Vehiculos/Crear
        public ActionResult Crear()
        {
            return View(new CrearVehiculoVM());
        }

        // POST: Vehiculos/Crear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Crear(CrearVehiculoVM vm)
        {
            var identificador = Session["UsuarioID"];
            if (!ModelState.IsValid)
                return View(vm);

            try
            {
                _db.Database.ExecuteSqlCommand(
                    "EXEC pa_crearvehiculos @id_cliente, @id_catalogo, @marca, @num_serie, @color, @Kilometraje, @anio, @tipo_combustible",
                    new SqlParameter("@id_cliente", identificador),
                    new SqlParameter("@id_catalogo", vm.id_catalogo),
                    new SqlParameter("@marca", vm.marca),
                    new SqlParameter("@num_serie", vm.num_serie),
                    new SqlParameter("@color", (object)vm.color ?? DBNull.Value),
                    new SqlParameter("@Kilometraje", vm.Kilometraje),
                    new SqlParameter("@anio", vm.anio.ToString("yyyy-MM-dd")),
                    new SqlParameter("@tipo_combustible", (object)vm.tipo_combustible ?? DBNull.Value)
                );



                TempData["Success"] = "Vehículo registrado correctamente.";
                return RedirectToAction("PorCliente", new { idCliente = vm.id_cliente });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al crear vehículo: " + ex.Message);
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