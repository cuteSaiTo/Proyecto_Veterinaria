using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_Veterinaria.Clases
{
    public class NodoMascota
    {
        public string ID {  get; set; }
        public string NombreMascota { get; set; }
        public string Dueno {  get; set; }
        public string Tipo { get; set; }
        public string Raza { get; set; }
        public string Edad {  get; set; }
        public string ProximaCita { get; set; }
        public NodoMascota? Siguiente { get; set; }
    }
}
