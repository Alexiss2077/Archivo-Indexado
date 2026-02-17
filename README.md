# Archivos Indexados - Sistema de Gestión con Acceso Directo

Este proyecto implementa un sistema de gestión de archivos **indexados** en C# con Windows Forms. Los archivos indexados permiten **acceso directo** a registros mediante un índice, a diferencia de los archivos secuenciales que requieren lectura secuencial.

## 🎯 Características Principales

### Formatos Soportados

El sistema ahora soporta **tres formatos de archivo**:

1. **TXT (Texto Plano)**: Formato delimitado por pipes (|)
   - Archivo de datos: `.txt`
   - Archivo de índice: `.txt.idx.txt`
   
2. **CSV (Comma Separated Values)**: Formato estándar CSV con encabezados
   - Archivo de datos: `.csv`
   - Archivo de índice: `.csv.idx.csv`
   
3. **XML (Extensible Markup Language)**: Formato estructurado XML
   - Archivo de datos: `.xml`
   - Archivo de índice: `.xml.idx.xml`

### Arquitectura de Archivos Indexados

El sistema mantiene **dos archivos separados**:

1. **Archivo de Datos**: Contiene los registros completos
2. **Archivo de Índice**: Contiene el mapeo Clave → Posición

```
Archivo de Datos:              Archivo de Índice:
┌─────────────────┐           ┌──────────────────┐
│ Registro 1      │ ← Línea 0 │ "001" → 0        │
│ ID: 001         │           │ "002" → 1        │
├─────────────────┤           │ "003" → 2        │
│ Registro 2      │ ← Línea 1 └──────────────────┘
│ ID: 002         │
├─────────────────┤
│ Registro 3      │ ← Línea 2
│ ID: 003         │
└─────────────────┘
```

## 🔑 Diferencias: Archivos Secuenciales vs Indexados

| Aspecto | Archivos Secuenciales | Archivos Indexados |
|---------|----------------------|-------------------|
| **Acceso** | Secuencial (desde el inicio) | Directo (por clave) |
| **Búsqueda** | O(n) - lineal | O(1) - constante |
| **Modificación** | Requiere reescribir todo | Directo a la posición |
| **Archivos** | 1 archivo | 2 archivos (datos + índice) |
| **Espacio** | Menor | Mayor (índice adicional) |
| **Velocidad** | Lenta para búsquedas | Rápida para búsquedas |
| **Uso ideal** | Lectura completa | Búsquedas frecuentes |

## 📋 Operaciones Disponibles

### 1. Crear Archivo
- Crea un nuevo archivo indexado con los datos del DataGridView
- Genera automáticamente el índice
- Verifica que no haya IDs duplicados

### 2. Abrir Archivo
- Carga un archivo indexado existente
- Lee el índice en memoria
- Muestra todos los registros activos

### 3. Buscar por ID (⚡ Acceso Directo)
- **Ventaja clave**: Acceso O(1) mediante el índice
- Busca directamente en la posición indicada
- No requiere leer todo el archivo

### 4. Insertar Registro
- Agrega un nuevo registro al final del archivo
- Actualiza el índice automáticamente
- Verifica IDs duplicados

### 5. Modificar Registro
- Localiza el registro mediante el índice
- Modifica directamente en su posición
- No requiere reescribir el archivo completo

### 6. Eliminar Registro
- **Eliminación lógica**: Marca el registro como inactivo
- Mantiene la posición en el archivo
- Actualiza el estado en el índice

### 7. Reorganizar Archivo
- Elimina físicamente los registros inactivos
- Compacta el archivo y reconstruye el índice
- Libera espacio en disco

### 8. Ver Propiedades
- Muestra información del archivo de datos
- Muestra información del archivo de índice
- Estadísticas de uso

## 🏗️ Estructura del Proyecto

```
Archivo Indexado/
├── Form1.cs                      # Interfaz gráfica y lógica de eventos
├── Form1.Designer.cs             # Diseño generado del formulario
├── Form1.resx                    # Recursos del formulario
├── Program.cs                    # Punto de entrada de la aplicación
├── Registro.cs                   # Clase que representa un registro
├── EntradaIndice.cs              # Clase que representa una entrada del índice
├── TipoFormato.cs                # Enumeración de formatos soportados
├── IArchivoIndexado.cs           # Interfaz para implementaciones de archivos indexados
├── ArchivoIndexadoTXT.cs         # Implementación para formato TXT
├── ArchivoIndexadoCSV.cs         # Implementación para formato CSV
├── ArchivoIndexadoXML.cs         # Implementación para formato XML
└── Archivo Indexado.csproj       # Configuración del proyecto
```

## 🔧 Clases Principales

### Registro
Representa un registro de datos con campos:
- **ID** (Clave primaria)
- **Nombre**
- **Edad**
- **Email**
- **Activo** (para eliminación lógica)

Tamaño fijo: **200 bytes**

### EntradaIndice
Representa una entrada en el índice:
- **Clave** (ID del registro)
- **Posición** (ubicación en el archivo)
- **Activo** (estado del registro)

Tamaño fijo: **60 bytes**

### ArchivoIndexado
Gestiona todas las operaciones:
- Crear y cargar archivos
- CRUD con acceso directo
- Gestión del índice en memoria
- Reorganización de archivos

## 💾 Formato de Almacenamiento

### Formato TXT (Texto Plano)

**Archivo de Datos (.txt)**
```
001|Juan Pérez|25|juan@mail.com|1
002|María García|30|maria@mail.com|1
003|Pedro López|28|pedro@mail.com|0
```
Formato: `ID|Nombre|Edad|Email|Activo`

**Archivo de Índice (.txt.idx.txt)**
```
001|0|1
002|1|1
003|2|0
```
Formato: `Clave|Posicion|Activo`

### Formato CSV (Comma Separated Values)

**Archivo de Datos (.csv)**
```csv
ID,Nombre,Edad,Email,Activo
001,Juan Pérez,25,juan@mail.com,1
002,María García,30,maria@mail.com,1
003,Pedro López,28,pedro@mail.com,0
```

**Archivo de Índice (.csv.idx.csv)**
```csv
Clave,Posicion,Activo
001,1,1
002,2,1
003,3,0
```

### Formato XML (Extensible Markup Language)

**Archivo de Datos (.xml)**
```xml
<?xml version="1.0" encoding="utf-8"?>
<Registros>
  <Registro>
    <ID>001</ID>
    <Nombre>Juan Pérez</Nombre>
    <Edad>25</Edad>
    <Email>juan@mail.com</Email>
    <Activo>1</Activo>
  </Registro>
  <Registro>
    <ID>002</ID>
    <Nombre>María García</Nombre>
    <Edad>30</Edad>
    <Email>maria@mail.com</Email>
    <Activo>1</Activo>
  </Registro>
</Registros>
```

**Archivo de Índice (.xml.idx.xml)**
```xml
<?xml version="1.0" encoding="utf-8"?>
<Indice>
  <Entrada>
    <Clave>001</Clave>
    <Posicion>0</Posicion>
    <Activo>1</Activo>
  </Entrada>
  <Entrada>
    <Clave>002</Clave>
    <Posicion>1</Posicion>
    <Activo>1</Activo>
  </Entrada>
</Indice>
```

## ⚙️ Requisitos

- .NET 8.0 o superior
- Windows Forms
- Visual Studio 2022 o posterior (recomendado)

## 🚀 Cómo Usar

1. **Compilar el proyecto**:
   ```bash
   dotnet build
   ```

2. **Ejecutar la aplicación**:
   ```bash
   dotnet run
   ```

3. **Seleccionar formato**:
   - En el ComboBox inferior, elige entre TXT, CSV o XML

4. **Crear un archivo**:
   - Ingresa datos en el DataGridView (ID, Nombre, Edad, Email)
   - Haz clic en "Crear Archivo"
   - Elige la ubicación y nombre
   - El archivo se creará con la extensión del formato seleccionado

5. **Trabajar con el archivo**:
   - Usa "Abrir Archivo" para cargar un archivo existente
   - El formato se detecta automáticamente por la extensión
   - Usa "Buscar por ID" para acceso directo a registros
   - Modifica, inserta o elimina registros según necesites

6. **Ver el índice**:
   - El panel derecho muestra el índice completo
   - Cada entrada muestra: Clave, Posición y Estado

## 📊 Ejemplo de Uso

```csharp
// Crear un archivo indexado en formato TXT
IArchivoIndexado archivo = new ArchivoIndexadoTXT();
var registros = new List<Registro>
{
    new Registro { ID = "001", Nombre = "Juan", Edad = 25, Email = "juan@mail.com" },
    new Registro { ID = "002", Nombre = "María", Edad = 30, Email = "maria@mail.com" }
};
archivo.CrearArchivo("datos.txt", registros);

// O usar formato CSV
IArchivoIndexado archivoCSV = new ArchivoIndexadoCSV();
archivoCSV.CrearArchivo("datos.csv", registros);

// O usar formato XML
IArchivoIndexado archivoXML = new ArchivoIndexadoXML();
archivoXML.CrearArchivo("datos.xml", registros);

// Buscar un registro (O(1) - Acceso directo)
var registro = archivo.BuscarRegistro("001");
// No requiere leer todos los registros, va directo a la posición

// Modificar
registro.Edad = 26;
archivo.ModificarRegistro("001", registro);

// Eliminar (lógico)
archivo.EliminarRegistro("002");

// Reorganizar (eliminar físicamente)
archivo.Reorganizar();
```

## 🎓 Conceptos Clave

### Índice (Index)
Una estructura de datos que mantiene el mapeo entre claves y posiciones físicas en el archivo. Permite acceso directo sin búsqueda secuencial.

### Eliminación Lógica vs Física
- **Lógica**: Marca el registro como inactivo, pero lo mantiene en el archivo
- **Física**: Elimina el registro del archivo (mediante reorganización)

### Ventaja de Acceso Directo
```
Archivo Secuencial:          Archivo Indexado:
Buscar ID="050"              Buscar ID="050"
├─ Leer registro 1 ✗         └─ Consultar índice
├─ Leer registro 2 ✗           └─ Ir a posición 9800
├─ Leer registro 3 ✗           └─ Leer registro ✓
├─ ...                       Tiempo: O(1)
├─ Leer registro 50 ✓
Tiempo: O(n)
```

## 🔍 Casos de Uso Ideales

**Usa Archivos Indexados cuando**:
- Necesitas búsquedas frecuentes por clave
- Realizas muchas modificaciones específicas
- El acceso aleatorio es importante
- Tienes suficiente espacio para el índice

**Usa Archivos Secuenciales cuando**:
- Procesas todos los registros secuencialmente
- Raramente buscas registros específicos
- El espacio en disco es limitado
- La simplicidad es prioritaria

## 📝 Notas Técnicas

1. **Formatos de Texto**: Todos los formatos (TXT, CSV, XML) son legibles y editables en editores de texto
2. **Índice en Memoria**: El índice se carga completamente en RAM para máxima velocidad de búsqueda
3. **Sincronización**: El índice se actualiza en disco después de cada operación
4. **Fragmentación**: Los registros eliminados se marcan como inactivos y se eliminan físicamente con la reorganización
5. **Posición en Archivo**: 
   - TXT/CSV: Número de línea en el archivo
   - XML: Índice del elemento en la colección
6. **Compatibilidad**: Los archivos pueden ser leídos/editados por otras aplicaciones que soporten estos formatos

## 🤝 Contribuciones

Este es un proyecto educativo que demuestra el concepto de archivos indexados. Siéntete libre de:
- Agregar más funcionalidades
- Mejorar la interfaz
- Implementar índices secundarios
- Agregar compresión de datos

## 📚 Referencias

- Estructuras de Archivos - Folk, Zoellick, Riccardi
- File Structures: An Object-Oriented Approach with C++ - Michael J. Folk
- Database System Concepts - Silberschatz, Korth, Sudarshan

## 📄 Licencia

Este proyecto es de código abierto y está disponible para fines educativos.

---

**Desarrollado con fines educativos para demostrar el concepto de archivos indexados y acceso directo a registros.**
