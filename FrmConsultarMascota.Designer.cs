namespace Proyecto_Veterinaria
{
    partial class FrmConsultarMascota
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            btnVolver = new Button();
            pictureBox4 = new PictureBox();
            label2 = new Label();
            pictureBox1 = new PictureBox();
            txtBuscar = new TextBox();
            btnBuscar = new Button();
            btnVerTodos = new Button();
            panel1 = new Panel();
            tablaConsultas = new DataGridView();
            pictureBox2 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tablaConsultas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(159, 12);
            label1.Name = "label1";
            label1.Size = new Size(385, 47);
            label1.TabIndex = 0;
            label1.Text = "Consultar Mascota";
            // 
            // btnVolver
            // 
            btnVolver.BackColor = Color.FromArgb(40, 55, 70);
            btnVolver.FlatStyle = FlatStyle.Flat;
            btnVolver.Font = new Font("Century Gothic", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVolver.ForeColor = Color.WhiteSmoke;
            btnVolver.Location = new Point(12, 12);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(94, 34);
            btnVolver.TabIndex = 1;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = Properties.Resources.consultaa_removebg_preview;
            pictureBox4.Location = new Point(565, 12);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(91, 72);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 17;
            pictureBox4.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(249, 101);
            label2.Name = "label2";
            label2.Size = new Size(207, 23);
            label2.TabIndex = 18;
            label2.Text = "Buscar por nombre: ";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.perro;
            pictureBox1.Location = new Point(24, 89);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(205, 224);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 19;
            pictureBox1.TabStop = false;
            // 
            // txtBuscar
            // 
            txtBuscar.Font = new Font("Century Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBuscar.Location = new Point(249, 163);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(247, 28);
            txtBuscar.TabIndex = 20;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = Color.FromArgb(40, 55, 70);
            btnBuscar.FlatStyle = FlatStyle.Flat;
            btnBuscar.Font = new Font("Century Gothic", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBuscar.ForeColor = Color.WhiteSmoke;
            btnBuscar.Location = new Point(249, 235);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(94, 40);
            btnBuscar.TabIndex = 21;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnVerTodos
            // 
            btnVerTodos.BackColor = Color.FromArgb(40, 55, 70);
            btnVerTodos.FlatStyle = FlatStyle.Flat;
            btnVerTodos.Font = new Font("Century Gothic", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVerTodos.ForeColor = Color.WhiteSmoke;
            btnVerTodos.Location = new Point(390, 235);
            btnVerTodos.Name = "btnVerTodos";
            btnVerTodos.Size = new Size(106, 40);
            btnVerTodos.TabIndex = 22;
            btnVerTodos.Text = "Ver todo";
            btnVerTodos.UseVisualStyleBackColor = false;
            btnVerTodos.Click += btnVerTodos_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(40, 55, 70);
            panel1.Controls.Add(tablaConsultas);
            panel1.Location = new Point(24, 349);
            panel1.Name = "panel1";
            panel1.Size = new Size(643, 317);
            panel1.TabIndex = 23;
            // 
            // tablaConsultas
            // 
            tablaConsultas.BackgroundColor = Color.WhiteSmoke;
            tablaConsultas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            tablaConsultas.Location = new Point(14, 12);
            tablaConsultas.Name = "tablaConsultas";
            tablaConsultas.RowHeadersWidth = 51;
            tablaConsultas.Size = new Size(618, 294);
            tablaConsultas.TabIndex = 0;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.pasear_al_perro;
            pictureBox2.Location = new Point(517, 142);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(139, 146);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 24;
            pictureBox2.TabStop = false;
            // 
            // FrmConsultarMascota
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(684, 703);
            Controls.Add(pictureBox2);
            Controls.Add(panel1);
            Controls.Add(btnVerTodos);
            Controls.Add(btnBuscar);
            Controls.Add(txtBuscar);
            Controls.Add(pictureBox1);
            Controls.Add(label2);
            Controls.Add(pictureBox4);
            Controls.Add(btnVolver);
            Controls.Add(label1);
            Name = "FrmConsultarMascota";
            Text = "FrmConsultarMascota";
            Load += FrmConsultarMascota_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)tablaConsultas).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnVolver;
        private PictureBox pictureBox4;
        private Label label2;
        private PictureBox pictureBox1;
        private TextBox txtBuscar;
        private Button btnBuscar;
        private Button btnVerTodos;
        private Panel panel1;
        private DataGridView tablaConsultas;
        private PictureBox pictureBox2;
    }
}