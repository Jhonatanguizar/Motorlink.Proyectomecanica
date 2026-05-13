using Motorlink.Proyectomecanica.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;

namespace Motorlink.Proyectomecanica.Controllers
{
    public class HorariosController : Controller
    {
        // GET: Horarios
        private readonly tallermecanicoEntities1 _db = new tallermecanicoEntities1();
        public ActionResult Index()
        {
            try
            {
                var lista = new HorariosLista
                {
                    Horario = _db.Database
                    .SqlQuery<todosloshorarios_Result>("EXEC verhorariotrabajador_Result")
                    .ToList()
                };
                return View(lista);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al obtener horarios: " + ex.Message;
                return View(new List<todosloshorarios_Result>());
            }
        }

        // ── GET /Horarios/Detalle/5 ───────────────────────────────────────────
        // SP: verunhorario
        public ActionResult Detalle()
        {
            var id = Session["UsuarioID"];
            try
            {
                var horario = _db.Database
                    .SqlQuery<verunhorario_Result>(
                        "EXEC verunhorario @id",
                        new SqlParameter("@id", id))
                    .FirstOrDefault();

                if (horario == null)
                {
                    TempData["Error"] = "Horario no encontrado.";
                    return RedirectToAction("Index");
                }

                return View(horario);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al obtener horario: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        // ── GET /Horarios/PorTrabajador/5 ────────────────────────────────────
        // SP: verhorariotrabajador
        public ActionResult PorTrabajador()
        {
            if (Session["UsuarioID"] == null)
            {
                TempData["Error"] = "Debe iniciar sesión.";
                return RedirectToAction("Index", "Login");
            }

            try
            {
                int idTrabajador = (int)Session["UsuarioID"];

                var lista = _db.Database
                    .SqlQuery<verhorariotrabajador_Result>(
                        "EXEC verhorariotrabajador @idt",
                        new SqlParameter("@idt", idTrabajador))
                    .ToList();

                var vm = new HorarioTLista { HorarioT = lista };
                return View(vm);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al obtener tu horario: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        // ── GET /Horarios/Crear ───────────────────────────────────────────────
        public ActionResult Crear()
        {
            ViewBag.DiasValidos = new[]
            {
                "Lunes","Martes","Miercoles","Jueves","Viernes","Sabado","Domingo"
            };
            return View(new CrearHorarioTrabajoVM());
        }

        // ── POST /Horarios/Crear ──────────────────────────────────────────────
        // SP: pa_crear_horario_trabajador
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Crear(CrearHorarioTrabajoVM vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            try
            {
                _db.Database.ExecuteSqlCommand(
                    "EXEC pa_crear_horario_trabajador @id_trabajador, @dia_semana, @hora_inicio, @hora_fin, @disponible",
                    new SqlParameter("@id_trabajador", vm.IdTrabajador),
                    new SqlParameter("@dia_semana", vm.DiaSemana),
                    new SqlParameter("@hora_inicio", vm.HoraInicio.ToString(@"hh\:mm\:ss")),
                    new SqlParameter("@hora_fin", vm.HoraFin.ToString(@"hh\:mm\:ss")),
                    new SqlParameter("@disponible", vm.Disponible ? 1 : 0)
                );

                TempData["Exito"] = "Horario creado correctamente.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al crear horario: " + ex.Message);
                return View(vm);
            }
        }

        // ── GET /Horarios/Editar/5 ────────────────────────────────────────────
        public ActionResult Editar(int id)
        {
            try
            {
                var horario = _db.Database
                    .SqlQuery<verunhorario_Result>(
                        "EXEC verunhorario @id",
                        new SqlParameter("@id", id))
                    .FirstOrDefault();

                if (horario == null)
                {
                    TempData["Error"] = "Horario no encontrado.";
                    return RedirectToAction("Index");
                }

                var vm = new verunhorario_Result
                {
                    id_horario = horario.id_horario,
                    dia_semana = horario.dia_semana,
                    hora_inicio = horario.hora_inicio,
                    hora_fin = horario.hora_fin
                };

                ViewBag.DiasValidos = new[]
                {
                    "Lunes","Martes","Miercoles","Jueves","Viernes","Sabado","Domingo"
                };
                return View(vm);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al cargar horario: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        // ── POST /Horarios/Editar ─────────────────────────────────────────────
        // SP: actualizarhorario
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Editar(ActualizarHorarioVM vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            try
            {
                _db.Database.ExecuteSqlCommand(
                    "EXEC actualizarhorario @id, @dia_semana, @horai, @horaf",
                    new SqlParameter("@id", vm.Id),
                    new SqlParameter("@dia_semana", vm.DiaSemana),
                    new SqlParameter("@horai", vm.HoraInicio.ToString(@"hh\:mm\:ss")),
                    new SqlParameter("@horaf", vm.HoraFin.ToString(@"hh\:mm\:ss"))
                );

                TempData["Exito"] = "Horario actualizado correctamente.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al actualizar horario: " + ex.Message);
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