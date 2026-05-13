using Motorlink.Proyectomecanica.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;

namespace Motorlink.Proyectomecanica.Controllers
{
    public class ClientesController : Controller
    {
        private readonly tallermecanicoEntities1 _db = new tallermecanicoEntities1();

        // GET: Clientes
        public ActionResult Index()
        {
            try
            {
                var lista = new ClientesLista
                {
                    Clientes = _db.Database
                    .SqlQuery<vercliente_Result>("EXEC vercliente")
                    .ToList()
                };
                return View(lista);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al obtener clientes: " + ex.Message;
                return View(new List<vercliente_Result>());
            }
        }

        // ── GET /Clientes/Detalle/5 ───────────────────────────────────────────
        // SP: veruncliente
        public ActionResult Detalle()
        {
            var id = Session["UsuarioID"];
            try
            {
                var cliente = _db.Database
                    .SqlQuery<veruncliente_Result>(
                        "EXEC veruncliente @id",
                        new SqlParameter("@id", id))
                    .FirstOrDefault();

                if (cliente == null)
                {
                    TempData["Error"] = "Cliente no encontrado.";
                    return RedirectToAction("Index");
                }

                return View(cliente);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al obtener cliente: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        // ── GET /Clientes/Crear ───────────────────────────────────────────────
        public ActionResult Crear()
        {
            return View(new CrearClienteVM());
        }

        // ── POST /Clientes/Crear ──────────────────────────────────────────────
        // SP: pa_crearcliente
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Crear(CrearClienteVM vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            try
            {
                _db.Database.ExecuteSqlCommand(
                    "EXEC pa_crearcliente @correo_electronico, @contrasena, @nombre_completo, @telefono, @direccion",
                    new SqlParameter("@correo_electronico", vm.Correo_electronico),
                    new SqlParameter("@contrasena", vm.Contrasena),
                    new SqlParameter("@nombre_completo", vm.Nombre),
                    new SqlParameter("@telefono", (object)vm.Telefono ?? DBNull.Value),
                    new SqlParameter("@direccion", (object)vm.Direccion ?? DBNull.Value)
                );

                TempData["Exito"] = "Cliente registrado correctamente.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al crear cliente: " + ex.Message);
                return View(vm);
            }
        }

        // ── GET /Clientes/Editar/5 ────────────────────────────────────────────
        public ActionResult Editar()
        {
            var id = Session["UsuarioID"];
            try
            {
                var cliente = _db.Database
                    .SqlQuery<veruncliente_Result>(
                        "EXEC veruncliente @id",
                        new SqlParameter("@id", id))
                    .FirstOrDefault();

                if (cliente == null)
                {
                    TempData["Error"] = "Cliente no encontrado.";
                    return RedirectToAction("Index");
                }

                var vm = new ActualizarClienteVM
                {
                    Id = cliente.id_cliente,
                    Nombre_completo = cliente.nombre_completo,
                    Telefono = cliente.telefono,
                    Direccion = cliente.direccion
                };

                return View(vm);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al cargar cliente: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        // ── POST /Clientes/Editar ─────────────────────────────────────────────
        // SP: pa_actualizarcliente
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Editar(ActualizarClienteVM vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            try
            {
                _db.Database.ExecuteSqlCommand(
                    "EXEC pa_actualizarcliente @id, @nombre_completo, @telefono, @direccion",
                    new SqlParameter("@id", vm.Id),
                    new SqlParameter("@nombre_completo", (object)vm.Nombre_completo ?? DBNull.Value),
                    new SqlParameter("@telefono", (object)vm.Telefono ?? DBNull.Value),
                    new SqlParameter("@direccion", (object)vm.Direccion ?? DBNull.Value)
                );
                TempData["Exito"] = "Cliente actualizado correctamente.";
                return RedirectToAction("Index", "Dashclient");


            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al actualizar cliente: " + ex.Message);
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