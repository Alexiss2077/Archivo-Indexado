namespace Archivo_Indexado
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            BtnCrearArchivo = new Button();
            labelDatos = new Label();
            btnEliminar = new Button();
            btnVerPropiedades = new Button();
            dgvDatos = new DataGridView();
            dgvPropiedades = new DataGridView();
            btnAbrir = new Button();
            btnModificar = new Button();
            btnBuscar = new Button();
            btnInsertar = new Button();
            btnReorganizar = new Button();
            labelIndice = new Label();
            cmbFormato = new ComboBox();
            labelFormato = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvDatos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPropiedades).BeginInit();
            SuspendLayout();
            // 
            // BtnCrearArchivo
            // 
            BtnCrearArchivo.Location = new Point(41, 517);
            BtnCrearArchivo.Name = "BtnCrearArchivo";
            BtnCrearArchivo.Size = new Size(180, 62);
            BtnCrearArchivo.TabIndex = 2;
            BtnCrearArchivo.Text = "Crear Archivo";
            BtnCrearArchivo.UseVisualStyleBackColor = true;
            BtnCrearArchivo.Click += BtnCrearArchivo_click;
            // 
            // labelDatos
            // 
            labelDatos.AutoSize = true;
            labelDatos.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            labelDatos.Location = new Point(12, 12);
            labelDatos.Name = "labelDatos";
            labelDatos.Size = new Size(160, 23);
            labelDatos.TabIndex = 0;
            labelDatos.Text = "Registros de Datos";
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(644, 517);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(180, 62);
            btnEliminar.TabIndex = 4;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnVerPropiedades
            // 
            btnVerPropiedades.Location = new Point(1257, 517);
            btnVerPropiedades.Name = "btnVerPropiedades";
            btnVerPropiedades.Size = new Size(210, 62);
            btnVerPropiedades.TabIndex = 6;
            btnVerPropiedades.Text = "Ver Propiedades";
            btnVerPropiedades.UseVisualStyleBackColor = true;
            btnVerPropiedades.Click += btnVerPropiedades_Click;
            // 
            // dgvDatos
            // 
            dgvDatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDatos.Location = new Point(12, 38);
            dgvDatos.Name = "dgvDatos";
            dgvDatos.RowHeadersWidth = 51;
            dgvDatos.Size = new Size(868, 380);
            dgvDatos.TabIndex = 8;
            // 
            // dgvPropiedades
            // 
            dgvPropiedades.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPropiedades.Location = new Point(930, 38);
            dgvPropiedades.Name = "dgvPropiedades";
            dgvPropiedades.RowHeadersWidth = 51;
            dgvPropiedades.Size = new Size(618, 380);
            dgvPropiedades.TabIndex = 9;
            // 
            // btnAbrir
            // 
            btnAbrir.Location = new Point(41, 610);
            btnAbrir.Name = "btnAbrir";
            btnAbrir.Size = new Size(180, 62);
            btnAbrir.TabIndex = 10;
            btnAbrir.Text = "Abrir Archivo";
            btnAbrir.UseVisualStyleBackColor = true;
            btnAbrir.Click += btnAbrir_Click;
            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(443, 517);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(180, 62);
            btnModificar.TabIndex = 11;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = true;
            btnModificar.Click += btnModificar_Click;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(242, 517);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(180, 62);
            btnBuscar.TabIndex = 12;
            btnBuscar.Text = "Buscar por ID";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnInsertar
            // 
            btnInsertar.Location = new Point(845, 517);
            btnInsertar.Name = "btnInsertar";
            btnInsertar.Size = new Size(180, 62);
            btnInsertar.TabIndex = 13;
            btnInsertar.Text = "Insertar";
            btnInsertar.UseVisualStyleBackColor = true;
            btnInsertar.Click += btnInsertar_Click;
            // 
            // btnReorganizar
            // 
            btnReorganizar.Location = new Point(1046, 517);
            btnReorganizar.Name = "btnReorganizar";
            btnReorganizar.Size = new Size(190, 62);
            btnReorganizar.TabIndex = 14;
            btnReorganizar.Text = "Reorganizar";
            btnReorganizar.UseVisualStyleBackColor = true;
            btnReorganizar.Click += btnReorganizar_Click;
            // 
            // labelIndice
            // 
            labelIndice.AutoSize = true;
            labelIndice.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            labelIndice.Location = new Point(930, 12);
            labelIndice.Name = "labelIndice";
            labelIndice.Size = new Size(211, 23);
            labelIndice.TabIndex = 15;
            labelIndice.Text = "Índice (Clave -> Posición)";
            // 
            // cmbFormato
            // 
            cmbFormato.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFormato.FormattingEnabled = true;
            cmbFormato.Location = new Point(180, 442);
            cmbFormato.Name = "cmbFormato";
            cmbFormato.Size = new Size(300, 28);
            cmbFormato.TabIndex = 16;
            cmbFormato.SelectedIndexChanged += cmbFormato_SelectedIndexChanged;
            // 
            // labelFormato
            // 
            labelFormato.AutoSize = true;
            labelFormato.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelFormato.Location = new Point(12, 442);
            labelFormato.Name = "labelFormato";
            labelFormato.Size = new Size(149, 20);
            labelFormato.TabIndex = 17;
            labelFormato.Text = "Formato de archivo:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1600, 724);
            Controls.Add(labelFormato);
            Controls.Add(cmbFormato);
            Controls.Add(labelIndice);
            Controls.Add(btnReorganizar);
            Controls.Add(btnInsertar);
            Controls.Add(btnBuscar);
            Controls.Add(btnModificar);
            Controls.Add(btnAbrir);
            Controls.Add(dgvPropiedades);
            Controls.Add(dgvDatos);
            Controls.Add(btnVerPropiedades);
            Controls.Add(btnEliminar);
            Controls.Add(BtnCrearArchivo);
            Controls.Add(labelDatos);
            Name = "Form1";
            Text = "Archivos Indexados - TXT, CSV, XML";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDatos).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPropiedades).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button BtnCrearArchivo;
        private Label labelDatos;
        private Button btnEliminar;
        private Button btnVerPropiedades;
        private DataGridView dgvDatos;
        private DataGridView dgvPropiedades;
        private Button btnAbrir;
        private Button btnModificar;
        private Button btnBuscar;
        private Button btnInsertar;
        private Button btnReorganizar;
        private Label labelIndice;
        private ComboBox cmbFormato;
        private Label labelFormato;
    }
}
