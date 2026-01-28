using Libreria.WebApp.Domain;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace Libreria.WebApp.data
{
    public class LibroRepository
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["libreria"].ConnectionString;

        public List<AutorModelo> ObtenerAutores()
        {
            var autores = new List<AutorModelo>();
            using (SqlConnection cn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_Obtener_Autores", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        autores.Add(new AutorModelo
                        {
                            AutorId = Convert.ToInt32(dr["AutorId"]),
                            Nombre = dr["Nombre"].ToString()
                        });
                    }
                }
            }
            return autores;
        }

        public DataTable ObtenerCategorias()
        {
            DataTable dt = new DataTable();
            using (SqlConnection cn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT CategoriaID, Nombre FROM Categorias", cn);
                cn.Open();
                dt.Load(cmd.ExecuteReader());
            }
            return dt;
        }

        public LibroModelo ObtenerLibroPorID(int libroId)
        {
            var libro = new LibroModelo();
            using (SqlConnection cn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_Obtener_Libros_Por_ID", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@LibroID", SqlDbType.Int).Value = libroId;
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        libro.LibroId = Convert.ToInt32(dr["LibroID"]);
                        libro.Titulo = dr["Titulo"].ToString();
                        libro.Precio = dr["Precio"] != DBNull.Value ? Convert.ToDecimal(dr["Precio"]) : 0m;
                        libro.Stock = dr["Stock"] != DBNull.Value ? Convert.ToInt32(dr["Stock"]) : 0;
                        libro.FechaPublicacion = dr["FechaPublicacion"] != DBNull.Value ? Convert.ToDateTime(dr["FechaPublicacion"]) : DateTime.Now;
                        libro.CategoriaId = Convert.ToInt32(dr["CategoriaID"]);
                        libro.AutorId = Convert.ToInt32(dr["AutorID"]);
                    }
                }
            }
            return libro;
        }

        public void CrearLibro(LibroModelo libro)
        {
            using (SqlConnection cn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_Nuevo_Libro", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Titulo", libro.Titulo);
                cmd.Parameters.AddWithValue("@Precio", libro.Precio);
                cmd.Parameters.AddWithValue("@Stock", libro.Stock);
                cmd.Parameters.AddWithValue("@Fecha", libro.FechaPublicacion);
                cmd.Parameters.AddWithValue("@CategoriaID", libro.CategoriaId);
                cmd.Parameters.AddWithValue("@AutorID", libro.AutorId);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void ActualizarLibro(LibroModelo libro)
        {
            using (SqlConnection cn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_Actualizar_Libro", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@LibroID", libro.LibroId);
                cmd.Parameters.AddWithValue("@Titulo", libro.Titulo);
                cmd.Parameters.AddWithValue("@Precio", libro.Precio);
                cmd.Parameters.AddWithValue("@Stock", libro.Stock);
                cmd.Parameters.AddWithValue("@Fecha", libro.FechaPublicacion);
                cmd.Parameters.AddWithValue("@CategoriaID", libro.CategoriaId);
                cmd.Parameters.AddWithValue("@AutorID", libro.AutorId);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void EliminarLibro(int libroId)
        {
            using (SqlConnection cn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_Eliminar_Libro", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@LibroID", libroId);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<LibroModelo> ObtenerLibros()
        {
            using (ServiceLibro.ServiceLibroClient client = new ServiceLibro.ServiceLibroClient())
            {
                try
                {
                    var librosWCF = client.Obtener();
                    return librosWCF.Select(l => new LibroModelo
                    {
                        LibroId = l.LibroId,
                        Titulo = l.Titulo,
                        Precio = l.Precio,
                        Stock = l.Stock,
                        FechaPublicacion = l.FechaPublicacion,
                        NombreAutor = l.NombreAutor,
                        NombreCategoria = l.NombreCategoria
                    }).ToList();

                }
                catch (Exception ex)
                {
                    throw new Exception("Error al conectar con el servicio WCF: " + ex.Message);
                }
            }
        }

    }
}