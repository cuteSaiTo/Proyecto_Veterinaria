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
    public partial class FrmRegistrarVacuna : Form
    {
        //Creamos la lista enlazada 
        ListaSimpleVacuna lista = new ListaSimpleVacuna();
        //Definamos el nombre del archivo donde se guardarán los datos
        string rutaTxt = "vacunas.txt";
        string idSeleccionado = "";

        public FrmRegistrarVacuna()
        {
            InitializeComponent();
            //Leemos los txt, para los datos viejos
            lista.CargarDesdeTxt(rutaTxt);
            ActualizarTabla();
        }

       //Método para refrescar la tabla
        private void ActualizarTabla()
        {
            tablaVacunas.DataSource = null;
            //Conectamos la tabla con nuestra lista de datos
            tablaVacunas.DataSource = lista.ObtenerLista();

            //ajusta para que visualmente se vea mejor 
            tablaVacunas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            tablaVacunas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tablaVacunas.ReadOnly = true;

            // oculta el id "Siguiente" 
            if (tablaVacunas.Columns.Contains("Siguiente"))
                tablaVacunas.Columns["Siguiente"].Visible = false;

            //renombra los encabezados 
            if (tablaVacunas.Columns.Contains("IDVacuna")) tablaVacunas.Columns["IDVacuna"].Visible = false;
            if (tablaVacunas.Columns.Contains("NombreMascota")) tablaVacunas.Columns["NombreMascota"].HeaderText = "Mascota";
            if (tablaVacunas.Columns.Contains("TipoVacuna")) tablaVacunas.Columns["TipoVacuna"].HeaderText = "Vacuna";
            if (tablaVacunas.Columns.Contains("FechaAplicacion")) tablaVacunas.Columns["FechaAplicacion"].HeaderText = "Aplicación";
            if (tablaVacunas.Columns.Contains("ProximaDosis")) tablaVacunas.Columns["ProximaDosis"].HeaderText = "Próxima Dosis";
            if (tablaVacunas.Columns.Contains("Dosis")) tablaVacunas.Columns["Dosis"].HeaderText = "Dosis";
            if (tablaVacunas.Columns.Contains("Veterinario")) tablaVacunas.Columns["Veterinario"].HeaderText = "Veterinario";

            tablaVacunas.ClearSelection();
        }


        private void btnGuardarVacuna_Click(object sender, EventArgs e)
        {
            //Crea nuevo nodo vacuna
            NodoVacuna nuevo = new NodoVacuna()
            {
                IDVacuna = lista.GenerarID(), //id lo genera automático
                NombreMascota = txtNombreMascota.Text,
                TipoVacuna = cmbTipoVacuna.Text,
                FechaVacuna = dtpFechaAplicacion.Text,
                ProximaDosis = dtpProximaDosis.Text,
                Dosis = txtDosis.Text,
                Veterinario = txtVeterinario.Text
            };
            //Insertar la lista enlazada
            lista.InsertarOrdenado(nuevo);

            //Guardar en archivo TXT
            lista.GuardarEnTxt(rutaTxt);

            //Actualiza la tabla data
            ActualizarTabla();

            //Limpiar campos
            txtNombreMascota.Clear();
            txtDosis.Clear();
            txtVeterinario.Clear();
            cmbTipoVacuna.SelectedIndex = -1;
            dtpFechaAplicacion.Value = DateTime.Now;
            dtpProximaDosis.Value = DateTime.Now;

            //Mensaje de que se registro correctamente
            MessageBox.Show("Vacuna registrada correctamente.");
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void FrmRegistrarVacuna_Load(object sender, EventArgs e)
        {
            ActualizarTabla();
        }


        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            //Verificar si hay algo selecionado en 'tablaVacuna'
            if (tablaVacunas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una fila para eliminar.");
                return;
            }

            //Obtenemos el valor de la celda 
            var valorCelda = tablaVacunas.SelectedRows[0].Cells["IDVacuna"].Value;

            // Verificamos si es nulo (vacío)
            if (valorCelda == null)
            {
                MessageBox.Show("La fila seleccionada está vacía o tiene un error.");
                return;
            }

            // Si no es nulo, ahora sí lo convertimos a texto
            string id = valorCelda.ToString();

            //se presenta un mensaje de confirmación
            DialogResult r = MessageBox.Show("¿Seguro que desea eliminar el registro de"+ id + "?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            // "r" guarda la rpta del usuario 
            if (r == DialogResult.No) return;

            //eliminar de lista enlazada
            bool eliminado = lista.Eliminar(id);

            if (!eliminado)
            {
                MessageBox.Show("No se pudo eliminar. El nombre no se encontro en la lista.");
                return;
            }
            //Guarda cambios en el txt
            lista.GuardarEnTxt(rutaTxt);
            ActualizarTabla();
            //Mostrará el mensaje 
            MessageBox.Show("Eliminada correctamente.");
        }
    }
}
