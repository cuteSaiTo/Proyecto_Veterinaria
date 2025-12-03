using Proyecto_Veterinaria.Clases;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto_Veterinaria
{
    public partial class FrmConsultarMascota : Form
    {
        ListaSimpleVacuna lista = new ListaSimpleVacuna();
        string rutaTxt = "vacunas.txt";

        public FrmConsultarMascota()
        {
            InitializeComponent();
        }

        private void FrmConsultarMascota_Load(object sender, EventArgs e)
        {
            //Al abrir cargamos la lista enlazada
            lista.CargarDesdeTxt(rutaTxt);

            //Mostramos los datos de la tabla
            ActualizarTabla(lista.ObtenerLista());
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string nombreBuscado = txtBuscar.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(nombreBuscado))
            {
                MessageBox.Show("Escribe un nombre para buscar.");
                return;
            }

            // Pedimos todos los nodos a la lista enlazada
            List<NodoVacuna> todaLaLista = lista.ObtenerLista();

            // Creamos una lista temporal vacía
            List<NodoVacuna> resultadosEncontrados = new List<NodoVacuna>();

            // Recorre nodo por nodo
            foreach (NodoVacuna nodo in todaLaLista)
            {
                // Si el nombre coincide 
                if (nodo.NombreMascota.ToLower().Contains(nombreBuscado))
                {
                    resultadosEncontrados.Add(nodo); // Lo agregamos a los resultados
                }
            }

            // Si encuentra algo, lo muestra
            if (resultadosEncontrados.Count > 0)
            {
                ActualizarTabla(resultadosEncontrados);
            }
            else
            {
                // Si no, limpia la tabla y envia un mensaje
                tablaConsultas.DataSource = null;
                MessageBox.Show("No se encontró ninguna mascota con ese nombre.");
            }
        }

        private void btnVerTodos_Click(object sender, EventArgs e)
        {
            txtBuscar.Clear();
            // Simplemente volvemos a cargar la lista completa 
            ActualizarTabla(lista.ObtenerLista());
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ActualizarTabla(List<NodoVacuna> datos)
        {
            tablaConsultas.DataSource = null;
            tablaConsultas.DataSource = datos;

            // Ajusta visualmente
            tablaConsultas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            tablaConsultas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tablaConsultas.ReadOnly = true; // no se edita

            // Ocultar ID y puntero Siguiente
            if (tablaConsultas.Columns.Contains("IDVacuna"))
                tablaConsultas.Columns["IDVacuna"].Visible = false;

            if (tablaConsultas.Columns.Contains("Siguiente"))
                tablaConsultas.Columns["Siguiente"].Visible = false;

            tablaConsultas.ClearSelection();
        }
    }
}
