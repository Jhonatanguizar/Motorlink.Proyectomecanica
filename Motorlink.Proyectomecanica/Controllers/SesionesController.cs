using Motorlink.Proyectomecanica.Models;
using System;
using System.Linq;
using System.Web.Mvc;

namespace Motorlink.Proyectomecanica.Controllers
{
    public class SesionesController : Controller
    {
        private readonly tallermecanicoEntities1 _db = new tallermecanicoEntities1();
        // GET: Sesiones
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult Index(LoginViewModel inicio)
        {
            if (!ModelState.IsValid) return View(inicio);

            try
            {
                // Usar ADO.NET directo — evita el mapeo de columnas del EDMX
                var connStr = System.Configuration.ConfigurationManager
                                    .ConnectionStrings["tallermecanicoEntities1"]
                                    .ConnectionString;

                // Extraer la connection string SQL del metadata de EF
                var builder = new System.Data.EntityClient.EntityConnectionStringBuilder(connStr);
                var sqlConn = new System.Data.SqlClient.SqlConnection(
                                  builder.ProviderConnectionString);

                int rol = 0, idUsuario = 0;
                string mensaje = "";

                using (sqlConn)
                {
                    sqlConn.Open();
                    using (var cmd = new System.Data.SqlClient.SqlCommand("paInciodesesion", sqlConn))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@correo", inicio.Correo);
                        cmd.Parameters.AddWithValue("@contrasena", inicio.Password);

                        var pRol = new System.Data.SqlClient.SqlParameter("@rol", System.Data.SqlDbType.Int)
                        { Direction = System.Data.ParameterDirection.Output };
                        var pId = new System.Data.SqlClient.SqlParameter("@idusuario", System.Data.SqlDbType.Int)
                        { Direction = System.Data.ParameterDirection.Output };

                        cmd.Parameters.Add(pRol);
                        cmd.Parameters.Add(pId);

                        // Leer el resultset para que los OUTPUT se llenen
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                                mensaje = reader[0]?.ToString() ?? "";
                        }

                        rol = pRol.Value != DBNull.Value ? Convert.ToInt32(pRol.Value) : 0;
                        idUsuario = pId.Value != DBNull.Value ? Convert.ToInt32(pId.Value) : 0;
                    }
                }

                if (rol > 0 && idUsuario > 0)
                {
                    Session["UsuarioID"] = idUsuario;
                    Session["Rol"] = rol;
                    Session["Correo"] = inicio.Correo;

                    if (rol == 3) return RedirectToAction("Index", "Dashadmin");
                    if (rol == 2) return RedirectToAction("Index", "Dashworker");
                    if (rol == 1) return RedirectToAction("Index", "Dashclient");
                }

                ModelState.AddModelError("", string.IsNullOrEmpty(mensaje)
                    ? "Correo o contraseña incorrectos." : mensaje);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al iniciar sesión: " + ex.Message);
            }

            return View(inicio);
        }


        // GET: Sesiones/Registrarse
        public ActionResult Registrarse()
        {
            return View(new CrearClienteVM());
        }

        // POST: Sesiones/Registrarse
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Registrarse(CrearClienteVM model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var result = _db.pa_crearcliente(
                        model.Correo_electronico,
                        model.Contrasena,
                        model.Nombre,
                        model.Telefono,
                        model.Direccion
                    ).FirstOrDefault();

                    if (result == "Éxito" || result == "Exito")
                    {
                        TempData["SuccessMessage"] = "Cliente registrado exitosamente. Por favor inicie sesión.";
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        ModelState.AddModelError("", result ?? "Error al crear el cliente");
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al procesar la solicitud: " + ex.Message);
                }
            }

            return View(model);
        }

        // GET: Sesiones/Logout
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Index", "Sesiones");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _db.Dispose();
            }
            base.Dispose(disposing);
        }
    }

}