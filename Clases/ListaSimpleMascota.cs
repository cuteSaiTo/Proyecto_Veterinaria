using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_Veterinaria.Clases
{
    public class ListaSimpleMascota
    {
        public NodoMascota? Cabeza;

        //método que genera ID automàtico para cada mascota 
        public string GenerarID()
        {
            //el ID inicia en 1
            int id = 1;
            //nodo auxiliar que va a recorrer la lista enlazada desde la cabeza
            NodoMascota? aux = Cabeza;
            
            while (aux != null)
            {
                //convierte el Id del nodo a número
                int num = int.Parse(aux.ID);
                /* si el ID del nodo es mayor o igual al ID actual,
                 * entonces el próximo ID disponible será num+1
                */
                if (num >= id) 
                   id = num + 1;

                aux = aux.Siguiente;
            }
            //devuelve el ID en formato de 3 dígitos
            return id.ToString("000"); //por ejm: 001,002,003,...
        }
        /*método que sirve para verificar si ya existe una mascota
         * registrada con la misma fecha de próxima cita
        */
        public bool ExisteCita(string fecha)
        {
            //comienza desde el primer nodo
            NodoMascota actual = Cabeza;

            while (actual != null)
            {
                //compara la fecha del nodo actual con la fecha buscada
                if (actual.ProximaCita == fecha)
                {
                    return true; //si coincide significa que ya existe una cita en esa fecha
                }
                //avanza al siguiente nod 
                actual = actual.Siguiente;
            }
            return false; //no existe, se puede registrar
        }

        //método que inserta ordenado por ID
        public void InsertarOrdenado(NodoMascota nuevo)
        {
            /*si la lista esta vacía o el nuevo ID es menor que el ID de la cabeza
             * inserta el nuevo nodo al inicio 
             */
            if (Cabeza == null || int.Parse(nuevo.ID) < int.Parse(Cabeza.ID))
            {
                nuevo.Siguiente = Cabeza; //el nuevo nodo ahora apunta al anterior que estaba primero
                Cabeza = nuevo; //el nuevo se convierte en la nueva cabeza
                return;
            }
            //si no se inserta al inicio, recorre la lista 
            NodoMascota actual = Cabeza;
            /*avanza mientras el siguiente nodo exista 
             * y su ID sea menor que el ID del nodo nuevo
             */
            while (actual.Siguiente != null && int.Parse(actual.Siguiente.ID) < int.Parse(nuevo.ID))
            {
                actual = actual.Siguiente;
            }
            //cuando encuentra la posición correcta, el nuevo apunta al siguiente
            nuevo.Siguiente = actual.Siguiente;
            //y el actual ahora apunta al nuevo 
            actual.Siguiente = nuevo;
        }

        //devuelve la lista como tabla 
        public List<NodoMascota> ObtenerLista()
        {
            //se crea una lista temporal que guardará todas las mascotas 
            List<NodoMascota> lista = new List<NodoMascota>();
            //se utiliza un puntero auxiliar para recorrer la lista enlazada
            NodoMascota? aux = Cabeza;
            while (aux != null)
            {
                lista.Add(aux); //agrega el nodo actual a la lista 
                aux = aux.Siguiente; //avanza al siguiente nodo
            }
            return lista;
        }

        //método que guarda en txt
        public void GuardarEnTxt(string ruta)
        {
            //abre el archivo en modo escritura 
            //si existe el archivo, lo sobreescribe. Si no, lo creará. 
            using (StreamWriter sw = new StreamWriter(ruta))
            {
                NodoMascota? aux = Cabeza;
                while (aux != null) //recorre todos los nodos hasta llegar al final
                {
                    //escribirá los datos separadas por el "|"
                    sw.WriteLine( $"{aux.ID}|{aux.NombreMascota}|{aux.Dueno}|{aux.Tipo}|{aux.Raza}|{aux.Edad}|{aux.ProximaCita}");
                    aux = aux.Siguiente;
                }
            }
        }
        //método para cargar desde txt
        public void CargarDesdeTxt(string ruta)
        {
            if (!File.Exists(ruta))
                return;
            //abre el archivo en modo lectura
            using (StreamReader sr = new StreamReader(ruta))
            {
                string? linea;
                while ((linea = sr.ReadLine()) != null) //lee línea por línea
                {
                    string[] datos = linea.Split('|');
                    //crea un nuevo nodo usando los datos del archivo
                    NodoMascota nuevo = new NodoMascota()
                    {
                        ID = datos[0],
                        NombreMascota = datos[1],
                        Dueno = datos[2],
                        Tipo = datos[3],
                        Raza = datos[4],
                        Edad = datos[5],
                        ProximaCita = datos[6]
                    };
                    InsertarOrdenado(nuevo);
                }
            }
        }
        //método que elimina por ID
        public bool Eliminar(string id)
        {
            //si la lista está vacía no hay nada que eliminar
            if (Cabeza == null) return false;

            if (Cabeza.ID == id)
            {
                Cabeza = Cabeza.Siguiente;//se mueve la cabeza al siguiente nodo
                return true;
            }

            NodoMascota actual = Cabeza; //nodo auxiliar que recorre la lista 
            //recorre la lista buscando el nodo anterior al que se va a eliminar
            while (actual.Siguiente != null)
            {
                //si el siguiente nodo es el que queremos eliminar
                if (actual.Siguiente.ID == id)
                {
                    //saltamos ese nodo conectando con el que le sigue 
                    actual.Siguiente = actual.Siguiente.Siguiente;
                    return true;
                }
                //avanza al siguiente nodo
                actual = actual.Siguiente;
            }
            return false;
        }
    }
}
