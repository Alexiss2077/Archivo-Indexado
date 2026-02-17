using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Archivo_Indexado
{
    public partial class Form1 : Form
    {
        private string archivoActual = "";
        private IArchivoIndexado archivoIndexado;
        private TipoFormato formatoActual = TipoFormato.TXT;

        public Form1()
        {
            InitializeComponent();
            archivoIndexado = new ArchivoIndexadoTXT();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ConfigurarDataGridView();
            ConfigurarComboBoxFormato();
        }

        private void ConfigurarComboBoxFormato()
        {
            cmbFormato.Items.Clear();
            cmbFormato.Items.Add("TXT");
            cmbFormato.Items.Add("CSV");
            cmbFormato.Items.Add("XML");
            cmbFormato.SelectedIndex = 0;
        }

        private void cmbFormato_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cmbFormato.SelectedIndex)
            {
                case 0:
                    formatoActual = TipoFormato.TXT;
                    archivoIndexado = new ArchivoIndexadoTXT();
                    break;
                case 1:
                    formatoActual = TipoFormato.CSV;
                    archivoIndexado = new ArchivoIndexadoCSV();
                    break;
                case 2:
                    formatoActual = TipoFormato.XML;
                    archivoIndexado = new ArchivoIndexadoXML();
                    break;
            }
        }

        private void ConfigurarDataGridView()
        {
            // Configurar dgvDatos para entrada de datos
            dgvDatos.Columns.Clear();
            dgvDatos.Columns.Add("ID", "ID (Clave)");
            dgvDatos.Columns.Add("Nombre", "Nombre");
            dgvDatos.Columns.Add("Edad", "Edad");
            dgvDatos.Columns.Add("Email", "Email");
            dgvDatos.AllowUserToAddRows = true;

            // Configurar dgvPropiedades para mostrar el índice
            dgvPropiedades.Columns.Clear();
            dgvPropiedades.Columns.Add("Clave", "Clave (ID)");
            dgvPropiedades.Columns.Add("Posicion", "Posición en Archivo");
            dgvPropiedades.Columns.Add("Estado", "Estado");
            dgvPropiedades.AllowUserToAddRows = false;
            dgvPropiedades.ReadOnly = true;
        }

        private void BtnCrearArchivo_click(object sender, EventArgs e)
        {
            try
            {
                string filtro = formatoActual switch
                {
                    TipoFormato.TXT => "Archivo de Texto|*.txt|Todos los archivos|*.*",
                    TipoFormato.CSV => "Archivo CSV|*.csv|Todos los archivos|*.*",
                    TipoFormato.XML => "Archivo XML|*.xml|Todos los archivos|*.*",
                    _ => "Todos los archivos|*.*"
                };

                SaveFileDialog saveFileDialog = new SaveFileDialog
                {
                    Filter = filtro,
                    Title = $"Crear Archivo Indexado ({formatoActual})"
                };

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    archivoActual = saveFileDialog.FileName;
                    
                    // Obtener datos del DataGridView
                    List<Registro> registros = new List<Registro>();
                    
                    foreach (DataGridViewRow row in dgvDatos.Rows)
                    {
                        if (!row.IsNewRow && row.Cells[0].Value != null)
                        {
                            Registro registro = new Registro
                            {
                                ID = row.Cells[0].Value.ToString(),
                                Nombre = row.Cells[1].Value?.ToString() ?? "",
                                Edad = int.TryParse(row.Cells[2].Value?.ToString(), out int edad) ? edad : 0,
                                Email = row.Cells[3].Value?.ToString() ?? ""
                            };
                            registros.Add(registro);
                        }
                    }

                    if (registros.Count == 0)
                    {
                        MessageBox.Show("Debe ingresar al menos un registro con ID.", 
                            "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Crear archivo indexado
                    archivoIndexado.CrearArchivo(archivoActual, registros);
                    
                    string extensionIndice = formatoActual switch
                    {
                        TipoFormato.TXT => ".idx.txt",
                        TipoFormato.CSV => ".idx.csv",
                        TipoFormato.XML => ".idx.xml",
                        _ => ".idx"
                    };

                    MessageBox.Show($"Archivo indexado creado exitosamente:\n" +
                        $"Datos: {archivoActual}\n" +
                        $"Índice: {archivoActual}{extensionIndice}\n" +
                        $"Formato: {formatoActual}\n" +
                        $"Registros: {registros.Count}", 
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    MostrarIndice();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al crear archivo: {ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAbrir_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog openFileDialog = new OpenFileDialog
                {
                    Filter = "Archivos soportados|*.txt;*.csv;*.xml|Archivo de Texto|*.txt|Archivo CSV|*.csv|Archivo XML|*.xml|Todos los archivos|*.*",
                    Title = "Abrir Archivo Indexado"
                };

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    archivoActual = openFileDialog.FileName;
                    
                    // Detectar formato por extensión
                    string extension = Path.GetExtension(archivoActual).ToLower();
                    switch (extension)
                    {
                        case ".txt":
                            formatoActual = TipoFormato.TXT;
                            archivoIndexado = new ArchivoIndexadoTXT();
                            cmbFormato.SelectedIndex = 0;
                            break;
                        case ".csv":
                            formatoActual = TipoFormato.CSV;
                            archivoIndexado = new ArchivoIndexadoCSV();
                            cmbFormato.SelectedIndex = 1;
                            break;
                        case ".xml":
                            formatoActual = TipoFormato.XML;
                            archivoIndexado = new ArchivoIndexadoXML();
                            cmbFormato.SelectedIndex = 2;
                            break;
                        default:
                            MessageBox.Show("Formato de archivo no soportado. Use .txt, .csv o .xml", 
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                    }
                    
                    // Cargar archivo
                    archivoIndexado.CargarArchivo(archivoActual);
                    
                    // Mostrar datos
                    dgvDatos.Rows.Clear();
                    var registros = archivoIndexado.LeerTodosLosRegistros();
                    
                    foreach (var registro in registros)
                    {
                        dgvDatos.Rows.Add(registro.ID, registro.Nombre, registro.Edad, registro.Email);
                    }
                    
                    MostrarIndice();
                    
                    MessageBox.Show($"Archivo cargado exitosamente.\nFormato: {formatoActual}\nRegistros: {registros.Count}", 
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al abrir archivo: {ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(archivoActual) || !File.Exists(archivoActual))
                {
                    MessageBox.Show("Debe abrir un archivo primero.", 
                        "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string id = Microsoft.VisualBasic.Interaction.InputBox(
                    "Ingrese el ID a buscar:", "Buscar Registro", "");
                
                if (string.IsNullOrEmpty(id))
                    return;

                var registro = archivoIndexado.BuscarRegistro(id);
                
                if (registro != null)
                {
                    dgvDatos.Rows.Clear();
                    dgvDatos.Rows.Add(registro.ID, registro.Nombre, registro.Edad, registro.Email);
                    MessageBox.Show($"Registro encontrado:\nID: {registro.ID}\n" +
                        $"Nombre: {registro.Nombre}\nEdad: {registro.Edad}\nEmail: {registro.Email}", 
                        "Registro Encontrado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"No se encontró un registro con ID: {id}", 
                        "No Encontrado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al buscar: {ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(archivoActual) || !File.Exists(archivoActual))
                {
                    MessageBox.Show("Debe abrir un archivo primero.", 
                        "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string id = Microsoft.VisualBasic.Interaction.InputBox(
                    "Ingrese el ID del registro a modificar:", "Modificar Registro", "");
                
                if (string.IsNullOrEmpty(id))
                    return;

                var registroExistente = archivoIndexado.BuscarRegistro(id);
                
                if (registroExistente == null)
                {
                    MessageBox.Show($"No se encontró un registro con ID: {id}", 
                        "No Encontrado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Solicitar nuevos datos
                string nombre = Microsoft.VisualBasic.Interaction.InputBox(
                    "Nuevo nombre:", "Modificar Registro", registroExistente.Nombre);
                string edadStr = Microsoft.VisualBasic.Interaction.InputBox(
                    "Nueva edad:", "Modificar Registro", registroExistente.Edad.ToString());
                string email = Microsoft.VisualBasic.Interaction.InputBox(
                    "Nuevo email:", "Modificar Registro", registroExistente.Email);

                Registro nuevoRegistro = new Registro
                {
                    ID = id,
                    Nombre = nombre,
                    Edad = int.TryParse(edadStr, out int edad) ? edad : registroExistente.Edad,
                    Email = email
                };

                archivoIndexado.ModificarRegistro(id, nuevoRegistro);
                
                // Actualizar visualización
                var registros = archivoIndexado.LeerTodosLosRegistros();
                dgvDatos.Rows.Clear();
                foreach (var reg in registros)
                {
                    dgvDatos.Rows.Add(reg.ID, reg.Nombre, reg.Edad, reg.Email);
                }
                
                MostrarIndice();
                
                MessageBox.Show("Registro modificado exitosamente.", 
                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al modificar: {ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(archivoActual) || !File.Exists(archivoActual))
                {
                    MessageBox.Show("Debe abrir un archivo primero.", 
                        "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string id = Microsoft.VisualBasic.Interaction.InputBox(
                    "Ingrese el ID del registro a eliminar:", "Eliminar Registro", "");
                
                if (string.IsNullOrEmpty(id))
                    return;

                var resultado = MessageBox.Show($"¿Está seguro de eliminar el registro con ID: {id}?", 
                    "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                
                if (resultado == DialogResult.Yes)
                {
                    bool eliminado = archivoIndexado.EliminarRegistro(id);
                    
                    if (eliminado)
                    {
                        // Actualizar visualización
                        var registros = archivoIndexado.LeerTodosLosRegistros();
                        dgvDatos.Rows.Clear();
                        foreach (var reg in registros)
                        {
                            dgvDatos.Rows.Add(reg.ID, reg.Nombre, reg.Edad, reg.Email);
                        }
                        
                        MostrarIndice();
                        
                        MessageBox.Show("Registro eliminado exitosamente.", 
                            "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show($"No se encontró un registro con ID: {id}", 
                            "No Encontrado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar: {ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnInsertar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(archivoActual) || !File.Exists(archivoActual))
                {
                    MessageBox.Show("Debe abrir un archivo primero.", 
                        "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string id = Microsoft.VisualBasic.Interaction.InputBox(
                    "Ingrese el ID del nuevo registro:", "Insertar Registro", "");
                
                if (string.IsNullOrEmpty(id))
                    return;

                // Verificar si ya existe
                if (archivoIndexado.BuscarRegistro(id) != null)
                {
                    MessageBox.Show($"Ya existe un registro con ID: {id}", 
                        "ID Duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string nombre = Microsoft.VisualBasic.Interaction.InputBox(
                    "Nombre:", "Insertar Registro", "");
                string edadStr = Microsoft.VisualBasic.Interaction.InputBox(
                    "Edad:", "Insertar Registro", "0");
                string email = Microsoft.VisualBasic.Interaction.InputBox(
                    "Email:", "Insertar Registro", "");

                Registro nuevoRegistro = new Registro
                {
                    ID = id,
                    Nombre = nombre,
                    Edad = int.TryParse(edadStr, out int edad) ? edad : 0,
                    Email = email
                };

                archivoIndexado.InsertarRegistro(nuevoRegistro);
                
                // Actualizar visualización
                var registros = archivoIndexado.LeerTodosLosRegistros();
                dgvDatos.Rows.Clear();
                foreach (var reg in registros)
                {
                    dgvDatos.Rows.Add(reg.ID, reg.Nombre, reg.Edad, reg.Email);
                }
                
                MostrarIndice();
                
                MessageBox.Show("Registro insertado exitosamente.", 
                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al insertar: {ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnVerPropiedades_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(archivoActual) || !File.Exists(archivoActual))
                {
                    MessageBox.Show("Debe abrir un archivo primero.", 
                        "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                FileInfo fileInfo = new FileInfo(archivoActual);
                
                string extensionIndice = formatoActual switch
                {
                    TipoFormato.TXT => ".idx.txt",
                    TipoFormato.CSV => ".idx.csv",
                    TipoFormato.XML => ".idx.xml",
                    _ => ".idx"
                };

                FileInfo indexInfo = new FileInfo(archivoActual + extensionIndice);

                string propiedades = $"ARCHIVO DE DATOS:\n" +
                    $"Nombre: {fileInfo.Name}\n" +
                    $"Ruta: {fileInfo.FullName}\n" +
                    $"Formato: {formatoActual}\n" +
                    $"Tamaño: {fileInfo.Length} bytes ({fileInfo.Length / 1024.0:F2} KB)\n" +
                    $"Creación: {fileInfo.CreationTime}\n" +
                    $"Última modificación: {fileInfo.LastWriteTime}\n\n" +
                    $"ARCHIVO DE ÍNDICE:\n" +
                    $"Nombre: {indexInfo.Name}\n" +
                    $"Tamaño: {indexInfo.Length} bytes ({indexInfo.Length / 1024.0:F2} KB)\n" +
                    $"Entradas en índice: {archivoIndexado.ObtenerIndice().Count}\n\n" +
                    $"ESTADÍSTICAS:\n" +
                    $"Registros activos: {archivoIndexado.LeerTodosLosRegistros().Count}\n" +
                    $"Registros eliminados: {archivoIndexado.ObtenerIndice().Count(e => !e.Value.Activo)}";

                MessageBox.Show(propiedades, "Propiedades del Archivo Indexado", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al obtener propiedades: {ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MostrarIndice()
        {
            dgvPropiedades.Rows.Clear();
            var indice = archivoIndexado.ObtenerIndice();
            
            foreach (var entrada in indice.OrderBy(x => x.Key))
            {
                dgvPropiedades.Rows.Add(
                    entrada.Value.Clave, 
                    entrada.Value.Posicion, 
                    entrada.Value.Activo ? "Activo" : "Eliminado");
            }
        }

        private void btnReorganizar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(archivoActual) || !File.Exists(archivoActual))
                {
                    MessageBox.Show("Debe abrir un archivo primero.", 
                        "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var resultado = MessageBox.Show(
                    "¿Desea reorganizar el archivo?\n" +
                    "Esto eliminará físicamente los registros marcados como eliminados y " +
                    "recreará el índice.", 
                    "Reorganizar Archivo", 
                    MessageBoxButtons.YesNo, 
                    MessageBoxIcon.Question);
                
                if (resultado == DialogResult.Yes)
                {
                    int registrosEliminados = archivoIndexado.Reorganizar();
                    MostrarIndice();
                    
                    MessageBox.Show($"Archivo reorganizado exitosamente.\n" +
                        $"Registros eliminados físicamente: {registrosEliminados}", 
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al reorganizar: {ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
