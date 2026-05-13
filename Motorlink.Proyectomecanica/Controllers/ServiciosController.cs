using Motorlink.Proyectomecanica.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;

namespace Motorlink.Proyectomecanica.Controllers
{
    public class ServiciosController : Controller
    {
        private readonly tallermecanicoEntities1 _db = new tallermecanicoEntities1();
        // GET: Servicios
        public ActionResult Index()
        {
            try
            {
                var servicios = _db.Database
                    .SqlQuery<verservicios>("EXEC verservicios")
                    .ToList();

                var vm = new VerserviciosLista
                {
                    Servicios = servicios
                };

                return View(vm);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al obtener servicios: " + ex.Message;

                return View(new VerserviciosLista
                {
                    Servicios = new List<verservicios>()
                });
            }
        }

        // ── GET /Servicios/Detalle/5 ──────────────────────────────────────────
        // SP: verunsercvicios
        public ActionResult Detalle(int id)
        {
            try
            {
                var servicio = _db.Database
                    .SqlQuery<verunsercvicios_Result>(
                        "EXEC verunsercvicios @id",
                        new SqlParameter("@id", id))
                    .FirstOrDefault();

                if (servicio == null)
                {
                    TempData["Error"] = "Servicio no encontrado.";
                    return RedirectToAction("Index");
                }

                return View(servicio);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al obtener servicio: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        // ── GET /Servicios/Crear ──────────────────────────────────────────────
        public ActionResult Crear()
        {
            return View(new CrearServicioVM());
        }

        // ── POST /Servicios/Crear ─────────────────────────────────────────────
        // SP: crearservicio
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Crear(CrearServicioVM vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            try
            {
                _db.Database.ExecuteSqlCommand(
                    "EXEC crearservicio @nombre, @descripcion, @precio, @tiempoest",
                    new SqlParameter("@nombre", vm.nombre),
                    new SqlParameter("@descripcion", (object)vm.descripcion ?? DBNull.Value),
                    new SqlParameter("@precio", vm.precio),
                    new SqlParameter("@tiempoest", vm.tiempoest)
                );

                TempData["Exito"] = "Servicio creado correctamente.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al crear servicio: " + ex.Message);
                return View(vm);
            }
        }

        // ── GET /Servicios/Editar/5 ───────────────────────────────────────────
        public ActionResult Editar(int id)
        {
            try
            {
                var servicio = _db.Database
                    .SqlQuery<verunsercvicios_Result>(
                        "EXEC verunsercvicios @id",
                        new SqlParameter("@id", id))
                    .FirstOrDefault();

                if (servicio == null)
                {
                    TempData["Error"] = "Servicio no encontrado.";
                    return RedirectToAction("Index");
                }

                var vm = new ActualizarServicioVM
                {
                    id = servicio.id_servicio,
                    nombre = servicio.nombre_servicio,
                    des = servicio.descripcion,
                    precio = servicio.precio,
                    tiempo = servicio.tiempo_estimado ?? 0,
                    activo = servicio.activo
                };

                return View(vm);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al cargar servicio: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        // ── POST /Servicios/Editar ────────────────────────────────────────────
        // SP: actualizarhorario (actualiza Menu_Servicios)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Editar(ActualizarServicioVM vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            try
            {
                _db.Database.ExecuteSqlCommand(
                    "EXEC actualizarservicio @id, @nombre, @des, @precio, @tiempo, @estatus",
                    new SqlParameter("@id", vm.id),
                    new SqlParameter("@nombre", vm.nombre),
                    new SqlParameter("@des", (object)vm.des ?? DBNull.Value),
                    new SqlParameter("@precio", vm.precio),
                    new SqlParameter("@tiempo", vm.tiempo),
                    new SqlParameter("@estatus", vm.activo ? "Activo" : "Inactivo")

                );

                TempData["Exito"] = "Servicio actualizado correctamente.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al actualizar servicio: " + ex.Message);
                return View(vm);
            }
        }

        // ── POST /Servicios/Eliminar/5 ────────────────────────────────────────
        // Desactiva el servicio (activo = 0)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Eliminar(int id)
        {
            try
            {
                _db.Database.ExecuteSqlCommand(
                    "UPDATE Menu_Servicios SET activo = 0 WHERE id_servicio = {0}", id);

                TempData["Exito"] = "Servicio desactivado correctamente.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al eliminar servicio: " + ex.Message;
            }

            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _db.Dispose();
            base.Dispose(disposing);
        }
    }
}