using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_Veterinaria.Clases
{
    public class NodoVacuna
    {
        public string IDVacuna { get; set; }
        public string NombreMascota { get; set; }
        public string TipoVacuna { get; set; }
        public string Dosis { get; set; }
        public string Veterinario { get; set; }
        public string FechaVacuna { get; set; }
        public string ProximaDosis { get; set; }

        // Enlace al siguiente nodo de la lista enlazada
        public NodoVacuna? Siguiente { get; set; }
    }
}
