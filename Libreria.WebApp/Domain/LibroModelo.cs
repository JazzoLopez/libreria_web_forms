using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Libreria.WebApp.Domain
{
    public class LibroModelo
    {
        public int LibroId { get; set; }
        public string Titulo { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public DateTime FechaPublicacion { get; set; }
        public int CategoriaId { get; set; }
        public int AutorId { get; set; }
        public string NombreAutor { get; set; }
        public string NombreCategoria { get; set; }
    }
}