using Motorlink.Proyectomecanica.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;

namespace Motorlink.Proyectomecanica.Controllers
{
    public class TrabajadoresController : Controller
    {
        private readonly tallermecanicoEntities1 _db = new tallermecanicoEntities1();
        // GET: Trabajadores
        public ActionResult Index()
        {
            try
            {
                var trabajadores = _db.Database
                    .SqlQuery<vertrabajadores_Result>("EXEC vertrabajadores")
                    .ToList();

                var vm = new TrabajadoresLista
                {
                    Trabajadores = trabajadores
                };

                return View(vm);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al obtener trabajadores: " + ex.Message;

                return View(new TrabajadoresLista
                {
                    Trabajadores = new List<vertrabajadores_Result>()
                });
            }
        }


        // ── GET /Trabajadores/Detalle/5 ───────────────────────────────────────
        // SP: veruntrabajador
        public ActionResult Detalle()
        {
            try
            {
                var id = Session["UsuarioID"];
                var trabajador = _db.Database
                    .SqlQuery<veruntrabajador_Result>(
                        "EXEC veruntrabajador @id",
                        new SqlParameter("@id", id))
                    .FirstOrDefault();

                if (trabajador == null)
                {
                    TempData["Error"] = "Trabajador no encontrado.";
                    return RedirectToAction("Index");
                }

                return View(trabajador);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al obtener trabajador: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        // ── GET /Trabajadores/Crear ───────────────────────────────────────────
        public ActionResult Crear()
        {
            return View(new CrearTrabajadorVM());
        }

        // ── POST /Trabajadores/Crear ──────────────────────────────────────────
        // SP: pa_creartrabajador
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Crear(CrearTrabajadorVM vm)
        {

            if (!ModelState.IsValid)
                return View(vm);

            try
            {
                _db.Database.ExecuteSqlCommand(
                    "EXEC pa_creartrabajador @correo_electronico, @contrasena, @nombre, " +
                    "@apellidopaterno, @apellidomaterno, @id_tipo_cargo, @pago, @telefono",
                    new SqlParameter("@correo_electronico", vm.CorreoElectronico),
                    new SqlParameter("@contrasena", vm.Contrasena),
                    new SqlParameter("@nombre", vm.Nombre),
                    new SqlParameter("@apellidopaterno", vm.ApellidoPaterno),
                    new SqlParameter("@apellidomaterno", vm.ApellidoMaterno),
                    new SqlParameter("@id_tipo_cargo", vm.IdTipoCargo),
                    new SqlParameter("@pago", vm.Pago),
                    new SqlParameter("@telefono", vm.Telefono)
                );

                TempData["Exito"] = "Trabajador creado correctamente.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al crear trabajador: " + ex.Message);
                return View(vm);
            }
        }

        // ── GET /Trabajadores/Editar/5 ────────────────────────────────────────
        public ActionResult Editar()
        {
            var id = Session["UsuarioID"];
            try
            {
                var trabajador = _db.Database
                    .SqlQuery<veruntrabajador_Result>(
                        "EXEC veruntrabajador @id",
                        new SqlParameter("@id", id))
                    .FirstOrDefault();

                if (trabajador == null)
                {
                    TempData["Error"] = "Trabajador no encontrado.";
                    return RedirectToAction("Index");
                }

                var vm = new ActualizarTrabajadorVM
                {
                    Id = trabajador.id_trabajador,
                    Nombre = trabajador.nombre,
                    ApellidoPaterno = trabajador.apellidopaterno,
                    ApellidoMaterno = trabajador.apellidomaterno,
                    Telefono = trabajador.telefono
                };

                return View(vm);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al cargar trabajador: " + ex.Message;
                return RedirectToAction("Index");
            }
        }


        // ── POST /Trabajadores/Editar ─────────────────────────────────────────
        // SP: pa_actualizartrabajadores
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Editar(ActualizarTrabajadorVM vm)
        {
            var identificacion = Session["UsuarioID"];
            if (!ModelState.IsValid)
                return View(vm);

            try
            {
                _db.Database.ExecuteSqlCommand(
                     "EXEC pa_actualizartrbajadores @Id, @nombre, @apellidopaterno, @apellidomaterno, @telefono",
                     new SqlParameter("@Id", identificacion),
                     new SqlParameter("@nombre", (object)vm.Nombre ?? DBNull.Value),
                     new SqlParameter("@apellidopaterno", (object)vm.ApellidoPaterno ?? DBNull.Value),
                     new SqlParameter("@apellidomaterno", (object)vm.ApellidoMaterno ?? DBNull.Value),
                     new SqlParameter("@telefono", (object)vm.Telefono ?? DBNull.Value)
                 );

                TempData["Exito"] = "Trabajador actualizado correctamente.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al actualizar trabajador: " + ex.Message);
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