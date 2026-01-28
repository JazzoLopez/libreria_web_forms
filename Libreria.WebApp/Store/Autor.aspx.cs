using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Libreria.WebApp.data;
using Libreria.WebApp.Domain;

namespace Libreria.WebApp.Store
{
    public partial class Autor : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarLista();
            }
        }

        private void CargarLista(string filtro = null)
        {
            try
            {
                AutorRepository repo = new AutorRepository();
                gvAutores.DataSource = string.IsNullOrEmpty(filtro)
                    ? repo.ObtenerAutores()
                    : repo.AutoresPorNacionalidad(filtro);
                gvAutores.DataBind();
            }
            catch (Exception ex)
            {
                lblDebug.Text = "Error de carga: " + ex.Message;
            }
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            CargarLista(txtBuscarNacionalidad.Text.Trim());
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            lblDebug.Visible = false;

            if (string.IsNullOrWhiteSpace(txtNombreAutor.Text) || string.IsNullOrWhiteSpace(txtNacionalidad.Text))
            {
                MostrarError("Error: El servidor detectó campos vacíos.");
                return;
            }

            try
            {
                AutorRepository repo = new AutorRepository();

                AutorModelo autor = new AutorModelo
                {
                    Nombre = txtNombreAutor.Text.Trim(),
                    Nacionalidad = txtNacionalidad.Text.Trim()
                };

                if (string.IsNullOrEmpty(hfAutorId.Value))
                {
                    repo.CrearAutor(autor);
                }
                else
                {
                    autor.AutorId = Convert.ToInt32(hfAutorId.Value);
                    repo.ActualizarAutor(autor);
                }

                CargarLista();
                LimpiarInputs();
            }
            catch (Exception ex)
            {
                MostrarError("Error en la operación: " + ex.Message);
            }
        }

        protected void gvAutores_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Editar")
            {
                int id = Convert.ToInt32(e.CommandArgument);

                try
                {
                    AutorRepository repo = new AutorRepository();
                    var autor = repo.ObtenerAutorPorID(id); 

                    if (autor != null)
                    {
                        txtNombreAutor.Text = autor.Nombre;
                        txtNacionalidad.Text = autor.Nacionalidad;

                        hfAutorId.Value = id.ToString();

                        btnGuardar.Text = "Actualizar Autor";
                        btnGuardar.CssClass = "btn btn-warning w-100";
                    }
                }
                catch (Exception ex)
                {
                    MostrarError("Error al cargar datos: " + ex.Message);
                }
            }
        }

        private void LimpiarInputs()
        {
            txtNombreAutor.Text = string.Empty;
            txtNacionalidad.Text = string.Empty;
            hfAutorId.Value = string.Empty; 

            btnGuardar.Text = "Guardar Autor";
            btnGuardar.CssClass = "btn btn-success w-100";
            lblDebug.Visible = false;
        }

        private void MostrarError(string mensaje)
        {
            lblDebug.Text = mensaje;
            lblDebug.Visible = true;
        }

        protected void btnConfirmarEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                int idEliminar = Convert.ToInt32(hfIdEliminar.Value);

                if (idEliminar > 0)
                {
                    AutorRepository repo = new AutorRepository();
                    if (repo.AutorTieneLibros(idEliminar))
                    {
                        MostrarError("No se puede eliminar: El autor tiene libros registrados en el inventario.");
                        hfIdEliminar.Value = "";
                        return;
                    }
                    repo.EliminarAutor(idEliminar);

                    hfIdEliminar.Value = "";
                    CargarLista();
                    MostrarError("Autor eliminado con éxito."); 
                }
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo eliminar: " + ex.Message);
            }
        }

        protected void gvAutores_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvAutores.PageIndex = e.NewPageIndex;

            CargarLista(txtBuscarNacionalidad.Text.Trim());
        }
    }
}