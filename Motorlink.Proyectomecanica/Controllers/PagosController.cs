using Motorlink.Proyectomecanica.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;

namespace Motorlink.Proyectomecanica.Controllers
{
    public class PagosController : Controller
    {
        private readonly tallermecanicoEntities1 _db = new tallermecanicoEntities1();
        // GET: PagosNotificaciones
        public ActionResult PorCliente()
        {
            var identificacion = Session["UsuarioID"];
            if (identificacion == null)
            {
                TempData["Error"] = "Sesión no válida.";
                return RedirectToAction("Index", "Dashclient");
            }
            try
            {

                var lista = new PagosClienteLista
                {

                    Pagos = _db.Database
                   .SqlQuery<verpagos_Result>("EXEC verpagos @idcliente", new SqlParameter("@idcliente", identificacion))
                   .ToList()
                };
                return View(lista);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al obtener pagos: " + ex.Message;

                return View(new PagosClienteLista
                {
                    Pagos = new List<verpagos_Result>()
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