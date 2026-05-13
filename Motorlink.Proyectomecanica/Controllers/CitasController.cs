using Motorlink.Proyectomecanica.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;

namespace Motorlink.Proyectomecanica.Controllers
{
    public class CitasController : Controller
    {
        // Contexto Database-First generado por EF6
        private readonly tallermecanicoEntities1 _db = new tallermecanicoEntities1();

        // ── GET /Citas/Index?fecha=2025-05-01&idTrabajador=3&estado=Cita ──────
        // SP: sp_ObtenerCitasPorFecha


        public ActionResult Index(DateTime? fecha, string estado)
        {
            try
            {
                var hoy = DateTime.Today.ToString("yyyy-MM-dd");
                var lista = new CitasLista
                {
                    Citas = _db.Database
                    .SqlQuery<sp_ObtenerCitasPorFecha_Result>("EXEC sp_ObtenerCitasPorFecha @fecha",
                    new SqlParameter("@fecha", hoy)
                    )
                    .ToList()
                };
                return View(lista);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al obtener citas: " + ex.Message;
                return View(new List<sp_ObtenerCitasPorFecha_Result>());
            }
        }

        // ── GET /Citas/Detalle/5 ──────────────────────────────────────────────
        // SP: verunacita
        // Usa la entidad Agendar_Citas generada por EF6 (no la clase Cita manual)
        public ActionResult Detalle()
        {
            var id = Session["UsuarioID"];
            try
            {
                // Agendar_Citas es la entidad generada por tallermecanicoEntities1
                var cita = _db.Database
                    .SqlQuery<verunacita_Result>(
                        "EXEC verunacita @id",
                        new SqlParameter("@id", id))
                    .FirstOrDefault();

                if (cita == null)
                {
                    TempData["Error"] = "Cita no encontrada.";
                    return RedirectToAction("Index");
                }

                return View(cita);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al obtener cita: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        // ── GET /Citas/Crear ──────────────────────────────────────────────────
        public ActionResult Crear()
        {
            var vm = new CrearCitaVM
            {
                FechaCita = DateTime.Today,
                Estado = "Cita"
            };
            return View(vm);
        }

        // ── POST /Citas/Crear ─────────────────────────────────────────────────
        // SP: crearcita
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Crear(CrearCitaVM vm)
        {
            var identificacion = Session["UsuarioID"];
            if (!ModelState.IsValid)
                return View(vm);

            // Validar que hora tenga formato HH:mm o HH:mm:ss
            TimeSpan horaParseada;
            if (!TimeSpan.TryParse(vm.HoraCita, out horaParseada))
            {
                ModelState.AddModelError("hora", "El formato de hora no es válido (use HH:mm).");
                return View(vm);
            }

            try
            {
                _db.Database.ExecuteSqlCommand(
                    "EXEC crearcita @idcliente, @idvehiculo, @idtrabajador, @fechacita, @hora, @estado",
                    new SqlParameter("@idcliente", identificacion),
                    new SqlParameter("@idvehiculo", vm.IdVehiculo),
                    new SqlParameter("@idtrabajador", vm.IdTrabajador),
                    new SqlParameter("@fechacita", vm.FechaCita.ToString("yyyy-MM-dd")),
                    // Se envía como string con segundos para compatibilidad con el SP
                    new SqlParameter("@hora", horaParseada.ToString(@"hh\:mm\:ss")),
                    new SqlParameter("@estado", string.IsNullOrEmpty(vm.Estado) ? "Cita" : vm.Estado)
                );

                TempData["Exito"] = "Cita creada correctamente.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al crear cita: " + ex.Message);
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