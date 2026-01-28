using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using Libreria.WebApp.Domain;
using Libreria.WebApp.AutorService;

namespace Libreria.WebApp.data
{
    public class AutorRepository
    {
        private readonly string connectionString =
           ConfigurationManager.ConnectionStrings["libreria"].ConnectionString;

        public AutorModelo ObtenerAutorPorID(Int32 AutorID)
        {
            var Autor = new AutorModelo();
            using (SqlConnection cn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_Obtener_Autor", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@AutorID", SqlDbType.Int).Value = AutorID;

                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        Autor.AutorId = (int)dr["AutorId"];
                        Autor.Nombre = dr["Nombre"].ToString();

                        Autor.Nacionalidad = dr["Nacionalidad"].ToString();
                    }
                }
            }

                return Autor;
        }

        public  void EliminarAutor(int AutorID)
        {
            var Autor = new AutorModelo();
            using (SqlConnection cn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_Eliminar_Autor", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@AutorID", SqlDbType.Int).Value = AutorID;

                cn.Open();
                cmd.ExecuteNonQuery();

            }
        }

        public void ActualizarAutor(AutorModelo autor)
        {
            using (SqlConnection cn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_Actualizar_Autor", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@AutorID", SqlDbType.Int).Value = autor.AutorId;
                cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = autor.Nombre;
                cmd.Parameters.Add("@Nacionalidad", SqlDbType.VarChar, 50).Value = autor.Nacionalidad;

                cn.Open();
                cmd.ExecuteNonQuery();

            }
        }
        public bool AutorTieneLibros(int autorId)
        {
            int conteo = 0;
            using (SqlConnection cn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_Validar_Libros_Autor", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@AutorID", SqlDbType.Int).Value = autorId;

                cn.Open();
                conteo = (int)cmd.ExecuteScalar();
            }
            return conteo > 0;
        }

        public List<AutorModelo> AutoresPorNacionalidad(string nacionalidad)
        {
            List<AutorModelo> lista = new List<AutorModelo>();

            using (SqlConnection cn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_Obtener_Autores_Nacionalidad", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                if (string.IsNullOrWhiteSpace(nacionalidad))
                    cmd.Parameters.Add("@Nacionalidad", SqlDbType.VarChar).Value = DBNull.Value;
                else
                    cmd.Parameters.Add("@Nacionalidad", SqlDbType.VarChar).Value = nacionalidad;

                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new AutorModelo
                        {
                            AutorId = (int)dr["AutorId"],
                            Nombre = dr["Nombre"].ToString(),
                            Nacionalidad = dr["Nacionalidad"].ToString()
                        });
                    }
                }
            }

            return lista;

        }

        public List<AutorModelo> ObtenerAutores()
        {
            using (AutorService.ServiceAutorClient client = new AutorService.ServiceAutorClient())
            {
                try
                {
                    var autoresWCF = client.Obtener();
                    return autoresWCF.Select(a => new AutorModelo
                    {
                        AutorId = a.AutorId,
                        Nombre = a.Nombre,
                        Nacionalidad= a.Nacionalidad
                    }).ToList();
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al conectar con el servicio WCF: " + ex.Message);
                }
            }
        }
    
        public  void CrearAutor(AutorModelo autor)
        {
            using (SqlConnection cn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_Nuevo_Autor", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 100)
                    .Value = autor.Nombre;

                cmd.Parameters.Add("@Nacionalidad", SqlDbType.VarChar, 50)
                    .Value = autor.Nacionalidad;

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}