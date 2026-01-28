using Libreria.WebApp.ServiceLibreria;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


namespace Libreria.WebApp.Store
{
    public partial class PruebaMensaje : System.Web.UI.Page
    {
        Service1Client cliente = new Service1Client();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnMensaje_click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            string edadRaw = txtEdad.Text.Trim();

            if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(edadRaw))
            {
                lblDebug.Visible = true;
                lblDebug.Text = "Por favor, completa todos los campos.";
                lblDebug.CssClass = "alert alert-warning d-block"; 
                return; 
            }

            if (int.TryParse(edadRaw, out int edad))
            {
                var mensaje = cliente.ObtenerMensaje(nombre, edad);

                lblDebug.Visible = true;
                lblDebug.Text = "Respuesta WCF: " + mensaje;
                lblDebug.CssClass = "alert alert-success d-block";
            }
            else
            {
                lblDebug.Visible = true;
                lblDebug.Text = "La edad debe ser un número válido.";
                lblDebug.CssClass = "alert alert-danger d-block";
            }
        }

    }
}