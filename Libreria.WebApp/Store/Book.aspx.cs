using Libreria.WebApp.data;
using Libreria.WebApp.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Libreria.WebApp.Store
{
    public partial class Book : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LlenarCatalogos();
                CargarGridLibros();
            }
        }

        private void LlenarCatalogos()
        {
            LibroRepository repo = new LibroRepository();

            ddlCategoria.DataSource = repo.ObtenerCategorias();
            ddlCategoria.DataTextField = "Nombre";
            ddlCategoria.DataValueField = "CategoriaID";
            ddlCategoria.DataBind();
            ddlCategoria.Items.Insert(0, new ListItem("-- Seleccione Categoría --", "0"));

            AutorRepository repoAutor = new AutorRepository();
            ddlAutor.DataSource = repoAutor.ObtenerAutores();
            ddlAutor.DataTextField = "Nombre";
            ddlAutor.DataValueField = "AutorId";
            ddlAutor.DataBind();
            ddlAutor.Items.Insert(0, new ListItem("-- Seleccione Autor --", "0"));
        }

        private void CargarGridLibros()
        {
            try
            {
                LibroRepository repo = new LibroRepository();
                var lista = repo.ObtenerLibros();

                if (lista.Count > 0)
                {
                    gvLibros.DataSource = lista;
                    gvLibros.DataBind();
                }
                else
                {
                    gvLibros.DataSource = null;
                    gvLibros.DataBind();
                }
            }
            catch (Exception ex)
            {
                lblDebug.Text = "Error al llenar la tabla: " + ex.Message;
                lblDebug.Visible = true;
            }
        }

        protected void gvLibros_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Editar")
            {
                int id = Convert.ToInt32(e.CommandArgument);
                try
                {
                    LibroRepository repo = new LibroRepository();
                    var libro = repo.ObtenerLibroPorID(id);

                    if (libro != null)
                    {
                        txtTitulo.Text = libro.Titulo;
                        txtPrecio.Text = libro.Precio.ToString("F2");
                        txtStock.Text = libro.Stock.ToString();
                        txtFecha.Text = libro.FechaPublicacion.ToString("yyyy-MM-dd");

                        ddlCategoria.SelectedValue = libro.CategoriaId.ToString();
                        ddlAutor.SelectedValue = libro.AutorId.ToString();

                        hfLibroId.Value = id.ToString();
                        btnGuardarLibro.Text = "Actualizar Libro";
                        btnGuardarLibro.CssClass = "btn btn-warning w-100 btn-sm";
                        lblDebug.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    lblDebug.Text = "Error al cargar libro: " + ex.Message;
                    lblDebug.Visible = true;
                }
            }
        }

        protected void BtnGuardarLibro_Click(object sender, EventArgs e)
        {
            try
            {
                LibroModelo libro = new LibroModelo
                {
                    Titulo = txtTitulo.Text.Trim(),
                    Precio = Convert.ToDecimal(txtPrecio.Text),
                    Stock = Convert.ToInt32(txtStock.Text),
                    FechaPublicacion = Convert.ToDateTime(txtFecha.Text),
                    CategoriaId = Convert.ToInt32(ddlCategoria.SelectedValue),
                    AutorId = Convert.ToInt32(ddlAutor.SelectedValue)
                };

                LibroRepository repo = new LibroRepository();

                if (string.IsNullOrEmpty(hfLibroId.Value))
                {
                    repo.CrearLibro(libro);
                }
                else
                {
                    libro.LibroId = Convert.ToInt32(hfLibroId.Value);
                    repo.ActualizarLibro(libro);
                }

                CargarGridLibros();
                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                lblDebug.Text = "Error: " + ex.Message;
                lblDebug.Visible = true;
            }
        }

        protected void btnConfirmarEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(hfIdEliminar.Value);
                new LibroRepository().EliminarLibro(id);
                CargarGridLibros();
            }
            catch (Exception ex)
            {
                lblDebug.Text = "Error al eliminar: " + ex.Message;
                lblDebug.Visible = true;
            }
        }
        private void LimpiarFormulario()
        {
            txtTitulo.Text = string.Empty;
            txtPrecio.Text = string.Empty;
            txtStock.Text = string.Empty;
            txtFecha.Text = string.Empty;

            if (ddlCategoria.Items.Count > 0)
                ddlCategoria.SelectedIndex = 0;

            if (ddlAutor.Items.Count > 0)
                ddlAutor.SelectedIndex = 0;


            hfLibroId.Value = string.Empty;

            btnGuardarLibro.Text = "Guardar Libro";
            btnGuardarLibro.CssClass = "btn btn-primary w-100 btn-sm";

            lblDebug.Text = string.Empty;
            lblDebug.Visible = false;
        }

        protected void gvLibros_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvLibros.PageIndex = e.NewPageIndex;
            CargarGridLibros();
        }
    }
}