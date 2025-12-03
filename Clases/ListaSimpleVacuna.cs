using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_Veterinaria.Clases
{
    public class ListaSimpleVacuna
    {
        public NodoVacuna? Cabeza;

        // Genera ID automático
        public string GenerarID()
        {
            int id = 1;
            NodoVacuna? aux = Cabeza;

            while (aux != null)
            {
                int num = int.Parse(aux.IDVacuna);
                if (num >= id)
                    id = num + 1;

                aux = aux.Siguiente;
            }
            return id.ToString("000");
        }

        // Insertar ordenado por ID
        public void InsertarOrdenado(NodoVacuna nuevo)
        {
            if (Cabeza == null || int.Parse(nuevo.IDVacuna) < int.Parse(Cabeza.IDVacuna))
            {
                nuevo.Siguiente = Cabeza;
                Cabeza = nuevo;
                return;
            }
        

            NodoVacuna actual = Cabeza;

            while (actual.Siguiente != null &&
                   int.Parse(actual.Siguiente.IDVacuna) < int.Parse(nuevo.IDVacuna))
            {
                actual = actual.Siguiente;
            }

            nuevo.Siguiente = actual.Siguiente;
            actual.Siguiente = nuevo;
        }

        // Obtener lista como tabla
        public List<NodoVacuna> ObtenerLista()
        {
            List<NodoVacuna> lista = new List<NodoVacuna>();
            NodoVacuna? aux = Cabeza;

            while (aux != null)
            {
                lista.Add(aux);
                aux = aux.Siguiente;
            }
            return lista;
        }

        // Guardar en archivo
        public void GuardarEnTxt(string ruta)
        {
            using (StreamWriter sw = new StreamWriter(ruta))
            {
                NodoVacuna? aux = Cabeza;

                while (aux != null)
                {
                    sw.WriteLine($"{aux.IDVacuna}|{aux.NombreMascota}|{aux.TipoVacuna}|{aux.FechaVacuna}|{aux.ProximaDosis}|{aux.Dosis}|{aux.Veterinario}");
                    aux = aux.Siguiente;
                }
            }
        }

        // Cargar archivo
        public void CargarDesdeTxt(string ruta)
        {
            if (!File.Exists(ruta)) return;

            using (StreamReader sr = new StreamReader(ruta))
            {
                string? linea;

                while ((linea = sr.ReadLine()) != null)
                {
                    string[] datos = linea.Split('|');

                    NodoVacuna nuevo = new NodoVacuna()
                    {
                        IDVacuna = datos[0],
                        NombreMascota = datos[1],
                        TipoVacuna = datos[2],
                        FechaVacuna = datos[3],
                        ProximaDosis = datos[4],
                        Dosis = datos[5],
                        Veterinario = datos[6]
                    };

                    InsertarOrdenado(nuevo);
                }
            }
        }

        // Eliminar por ID
        public bool Eliminar(string id)
        {
            if (Cabeza == null) return false;

            if (Cabeza.IDVacuna == id)
            {
                Cabeza = Cabeza.Siguiente;
                return true;
            }

            NodoVacuna actual = Cabeza;

            while (actual.Siguiente != null)
            {
                if (actual.Siguiente.IDVacuna == id)
                {
                    actual.Siguiente = actual.Siguiente.Siguiente;
                    return true;
                }
                actual = actual.Siguiente;
            }

            return false;
        }
    }
}
