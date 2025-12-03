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
    public partial class FrmCitasProximas : Form
    {
        //Instancia la lista de las vacunas 
        ListaSimpleVacuna lista = new ListaSimpleVacuna();
        //Define la ruta del archivo que va a leer
        string rutaTxt = "vacunas.txt";
        public FrmCitasProximas()
        {
            InitializeComponent();
        }

        private void FrmCitasProximas_Load(object sender, EventArgs e)
        {
            //Carga los datos del archivo txt
            lista.CargarDesdeTxt(rutaTxt);
            //Muestra todas las citas de la tabla
            ActualizarTabla(lista.ObtenerLista());
            //Muestra las fecha guardada
            dtpFechaBusqueda.Format = DateTimePickerFormat.Long;
        }

        private void btnBuscarFecha_Click(object sender, EventArgs e)
        {
            // Obtenemos el texto exacto de la fecha que seleccionamos
            string fechaBuscada = dtpFechaBusqueda.Text;

            List<NodoVacuna> todaLaLista = lista.ObtenerLista();
            List<NodoVacuna> resultados = new List<NodoVacuna>();

            // Recorre la lista buscando coincidencias en "ProximaDosis"
            foreach (NodoVacuna nodo in todaLaLista)
            {
                // Comparamos si la fecha guardada es igual a la que se selecciono 
                // Usamos .Trim() para quitar espacios vacíos que puedan estorbar
                if (nodo.ProximaDosis.Trim() == fechaBuscada.Trim())
                {
                    resultados.Add(nodo); //ya cuando se encuentra la fecha, agrega a los resultados 
                }
            }

            // Resultados
            if (resultados.Count > 0)
            {
                //Se actualiza la tabla si se encuentra la fecha
                ActualizarTabla(resultados);
            }
            else
            {
                //Si no se encuentra la fecha, envia un mensaje 
                tablaCitas.DataSource = null;
                MessageBox.Show("No hay citas programadas para el " + fechaBuscada);
            }
        }

        private void btnVerTodo_Click(object sender, EventArgs e)
        {
            //Se vuelve a cargar la tabla completa sin filtros 
            ActualizarTabla(lista.ObtenerLista());
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ActualizarTabla(List<NodoVacuna> datos)
        {
            tablaCitas.DataSource = null;
            tablaCitas.DataSource = datos;

            //ajusta para que visualmente se vea mejor 
            tablaCitas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            tablaCitas.ReadOnly = true;
            tablaCitas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Oculta columnas que no interesan tanto en esta vista
            if (tablaCitas.Columns.Contains("IDVacuna")) tablaCitas.Columns["IDVacuna"].Visible = false;
            if (tablaCitas.Columns.Contains("Siguiente")) tablaCitas.Columns["Siguiente"].Visible = false;

        }
    }
}

