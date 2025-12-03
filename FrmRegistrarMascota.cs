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
    public partial class FrmRegistrarMascota : Form
    {
        ListaSimpleMascota lista = new ListaSimpleMascota();
        string rutaTxt = "mascotas.txt";
        private string idSeleccionado = "";

        public FrmRegistrarMascota()
        {
            InitializeComponent();
            lista.CargarDesdeTxt(rutaTxt);
            ActualizarTabla();
        }
        private void ActualizarTabla()
        {
            dgvMascotas.DataSource = null;
            dgvMascotas.DataSource = lista.ObtenerLista();

            //ajusta para que visualmente se vea mejor 
            dgvMascotas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvMascotas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMascotas.ReadOnly = true;

            // oculta "Siguiente" 
            if (dgvMascotas.Columns.Contains("Siguiente"))
                dgvMascotas.Columns["Siguiente"].Visible = false;

            //renombra los encabezados 
            if (dgvMascotas.Columns.Contains("ID")) dgvMascotas.Columns["ID"].HeaderText = "Código";
            if (dgvMascotas.Columns.Contains("NombreMascota")) dgvMascotas.Columns["NombreMascota"].HeaderText = "Nombre de la Mascota";
            if (dgvMascotas.Columns.Contains("Dueno")) dgvMascotas.Columns["Dueno"].HeaderText = "Dueño";
            if (dgvMascotas.Columns.Contains("Tipo")) dgvMascotas.Columns["Tipo"].HeaderText = "Tipo";
            if (dgvMascotas.Columns.Contains("Raza")) dgvMascotas.Columns["Raza"].HeaderText = "Raza";
            if (dgvMascotas.Columns.Contains("Edad")) dgvMascotas.Columns["Edad"].HeaderText = "Edad";
            if (dgvMascotas.Columns.Contains("ProximaCita")) dgvMascotas.Columns["ProximaCita"].HeaderText = "Próxima Cita";

            dgvMascotas.ClearSelection();
        }
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            string fechaCita = dtpProximaCita.Text;

            //verifica si la fecha ya está registrada 
            if (lista.ExisteCita(fechaCita))
            {
                MessageBox.Show("Ya existe una mascota registrada con esa fecha de cita. Elige otra fecha.");
                return; //no registra la mascota
            }
            //crea nodo nuevo
            NodoMascota nuevo = new NodoMascota()

            {
                ID = lista.GenerarID(), //id lo genera automático
                NombreMascota = txtNombreMascota.Text,
                Dueno = txtNombreDueno.Text,
                Tipo = txtTipoAnimal.Text,
                Raza = txtRaza.Text,
                Edad = txtEdad.Text,
                ProximaCita = fechaCita
            };

            //inserta ordenado en la lista enlazada 
            lista.InsertarOrdenado(nuevo);
            //guarda en txt
            lista.GuardarEnTxt(rutaTxt);
            //actualiza el dtv
            ActualizarTabla();
            //limpia los campos
            txtNombreMascota.Clear();
            txtNombreDueno.Clear();
            txtTipoAnimal.Clear();
            txtRaza.Clear();
            txtEdad.Clear();
            dtpProximaCita.Value = DateTime.Now;
            //se presentará un mensaje 
            MessageBox.Show("Mascota registrada correctamente.");
        }
        private void atras_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        //para mostrar correctamente los encabezados de la tabla 
        private void FrmRegistrarMascota_Load(object sender, EventArgs e)
        {
            ActualizarTabla();
        }

        //evento que sirve para saber que fila ha seleccionado el usuario 
        private void dgvMascotas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            //obtiene el ID de la mascota
            string id = dgvMascotas.Rows[e.RowIndex].Cells["ID"].Value.ToString();

            //guarda el ID seleccionado para el botón Eliminar
            idSeleccionado = id;
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvMascotas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una mascota para eliminar.");
                return;
            }

            //obtiene ID como string
            string id = dgvMascotas.SelectedRows[0].Cells["ID"].Value.ToString();

            //se presenta un mensaje de confirmación
            DialogResult r = MessageBox.Show("¿Seguro que desea eliminar esta mascota?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            // "r" guarda la rpta del usuario 
            if (r == DialogResult.No) return;

            //eliminar de lista enlazada
            bool eliminado = lista.Eliminar(id);

            if (!eliminado)
            {
                MessageBox.Show("No se pudo eliminar. ID no encontrado.");
                return;
            }
            //guarda cambios en el txt
            lista.GuardarEnTxt(rutaTxt);  
            ActualizarTabla();
            //mostrará el mensaje 
            MessageBox.Show("Mascota eliminada correctamente.");
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
