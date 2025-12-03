namespace Proyecto_Veterinaria
{
    partial class FrmCitasProximas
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
            pictureBox5 = new PictureBox();
            label2 = new Label();
            dtpFechaBusqueda = new DateTimePicker();
            btnBuscarFecha = new Button();
            btnVerTodo = new Button();
            panel1 = new Panel();
            tablaCitas = new DataGridView();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tablaCitas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(230, 9);
            label1.Name = "label1";
            label1.Size = new Size(333, 47);
            label1.TabIndex = 0;
            label1.Text = "Control de Citas";
            // 
            // btnVolver
            // 
            btnVolver.BackColor = Color.FromArgb(40, 55, 70);
            btnVolver.FlatStyle = FlatStyle.Flat;
            btnVolver.Font = new Font("Century Gothic", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVolver.ForeColor = Color.WhiteSmoke;
            btnVolver.Location = new Point(12, 12);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(86, 36);
            btnVolver.TabIndex = 1;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // pictureBox5
            // 
            pictureBox5.Image = Properties.Resources.proxima_removebg_preview;
            pictureBox5.Location = new Point(693, 12);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(73, 66);
            pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox5.TabIndex = 18;
            pictureBox5.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(26, 90);
            label2.Name = "label2";
            label2.Size = new Size(213, 23);
            label2.TabIndex = 19;
            label2.Text = "Ver citas para el día:";
            // 
            // dtpFechaBusqueda
            // 
            dtpFechaBusqueda.CalendarFont = new Font("Century Gothic", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpFechaBusqueda.CustomFormat = "dd/MM/yyyy hh:mm tt";
            dtpFechaBusqueda.Font = new Font("Century Gothic", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpFechaBusqueda.Format = DateTimePickerFormat.Custom;
            dtpFechaBusqueda.Location = new Point(26, 135);
            dtpFechaBusqueda.Name = "dtpFechaBusqueda";
            dtpFechaBusqueda.Size = new Size(263, 30);
            dtpFechaBusqueda.TabIndex = 20;
            // 
            // btnBuscarFecha
            // 
            btnBuscarFecha.BackColor = Color.FromArgb(40, 55, 70);
            btnBuscarFecha.FlatStyle = FlatStyle.Flat;
            btnBuscarFecha.Font = new Font("Century Gothic", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBuscarFecha.ForeColor = Color.WhiteSmoke;
            btnBuscarFecha.Location = new Point(26, 189);
            btnBuscarFecha.Name = "btnBuscarFecha";
            btnBuscarFecha.Size = new Size(103, 41);
            btnBuscarFecha.TabIndex = 21;
            btnBuscarFecha.Text = "Buscar";
            btnBuscarFecha.UseVisualStyleBackColor = false;
            btnBuscarFecha.Click += btnBuscarFecha_Click;
            // 
            // btnVerTodo
            // 
            btnVerTodo.BackColor = Color.FromArgb(40, 55, 70);
            btnVerTodo.FlatStyle = FlatStyle.Flat;
            btnVerTodo.Font = new Font("Century Gothic", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVerTodo.ForeColor = Color.WhiteSmoke;
            btnVerTodo.Location = new Point(172, 189);
            btnVerTodo.Name = "btnVerTodo";
            btnVerTodo.Size = new Size(117, 41);
            btnVerTodo.TabIndex = 22;
            btnVerTodo.Text = "Ver todo";
            btnVerTodo.UseVisualStyleBackColor = false;
            btnVerTodo.Click += btnVerTodo_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(40, 55, 70);
            panel1.Controls.Add(tablaCitas);
            panel1.Location = new Point(332, 90);
            panel1.Name = "panel1";
            panel1.Size = new Size(434, 387);
            panel1.TabIndex = 23;
            // 
            // tablaCitas
            // 
            tablaCitas.BackgroundColor = Color.WhiteSmoke;
            tablaCitas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            tablaCitas.Location = new Point(11, 11);
            tablaCitas.Name = "tablaCitas";
            tablaCitas.RowHeadersWidth = 51;
            tablaCitas.Size = new Size(413, 365);
            tablaCitas.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.documento;
            pictureBox1.Location = new Point(26, 268);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(263, 198);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 24;
            pictureBox1.TabStop = false;
            // 
            // FrmCitasProximas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(778, 489);
            Controls.Add(pictureBox1);
            Controls.Add(panel1);
            Controls.Add(btnVerTodo);
            Controls.Add(btnBuscarFecha);
            Controls.Add(dtpFechaBusqueda);
            Controls.Add(label2);
            Controls.Add(pictureBox5);
            Controls.Add(btnVolver);
            Controls.Add(label1);
            Name = "FrmCitasProximas";
            Text = "FrmCitasProximas";
            Load += FrmCitasProximas_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)tablaCitas).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnVolver;
        private PictureBox pictureBox5;
        private Label label2;
        private DateTimePicker dtpFechaBusqueda;
        private Button btnBuscarFecha;
        private Button btnVerTodo;
        private Panel panel1;
        private DataGridView tablaCitas;
        private PictureBox pictureBox1;
    }
}