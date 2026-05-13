using Motorlink.Proyectomecanica.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;

namespace Motorlink.Proyectomecanica.Controllers
{
    public class NotificacionesController : Controller
    {
        // GET: Notificaciones
        private readonly tallermecanicoEntities1 _db = new tallermecanicoEntities1();

        // ── GET /Notificaciones/PorUsuario?idUsuario=3&soloNoLeidas=false&tipo= ──
        // SP: sp_ObtenerNotificacionesUsuario
        public ActionResult PorUsuario(bool soloNoLeidas = false, string tipo = null)
        {
            if (Session["UsuarioID"] == null)
            {
                TempData["Error"] = "Sesión no válida.";
                return RedirectToAction("Index", "Dashclient");
            }
            try
            {
                var pTipo = new SqlParameter("@tipo",
                    (object)tipo ?? DBNull.Value);

                var notificaciones = _db.Database
                    .SqlQuery<sp_ObtenerNotificacionesUsuario_Result>(
                        "EXEC sp_ObtenerNotificacionesUsuario @id_usuario, @solo_no_leidas, @tipo",
                        new SqlParameter("@id_usuario", Session["UsuarioID"]),
                        new SqlParameter("@solo_no_leidas", soloNoLeidas ? 1 : 0),
                        pTipo)
                    .ToList();

                var vm = new NotificacionesLista
                {
                    Notificaciones = notificaciones
                };

                ViewBag.IdUsuario = Session["UsuarioID"];
                ViewBag.SoloNoLeidas = soloNoLeidas;
                ViewBag.Tipo = tipo;

                return View(vm);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al obtener notificaciones: " + ex.Message;

                return View(new NotificacionesLista
                {
                    Notificaciones = new List<sp_ObtenerNotificacionesUsuario_Result>()
                });
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _db.Dispose();
            base.Dispose(disposing);
        }
    }
}
