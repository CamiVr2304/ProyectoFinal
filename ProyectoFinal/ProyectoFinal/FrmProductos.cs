/*
 * Creado por SharpDevelop.
 * Usuario: CC1_PC36
 * Fecha: 08/12/2026
 * Hora: 12:11 p. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;


namespace ProyectoFinal
{
    public partial class FrmProductos : Form
    {
        int idSeleccionado = 0;


        public FrmProductos()
        {
            InitializeComponent();


            btnGuardar.Click += BtnGuardarClick;
            btnActualizar.Click += BtnActualizarClick;
            btnEliminar.Click += BtnEliminarClick;
            btnLimpiar.Click += BtnLimpiarClick;
            txtBuscar.TextChanged += TxtBuscarTextChanged;
            dgvProductos.CellClick += DgvProductosCellClick;


            dgvProductos.ReadOnly = true;
            dgvProductos.AllowUserToAddRows = false;
            dgvProductos.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvProductos.MultiSelect = false;
            dgvProductos.AutoGenerateColumns = true;


            MostrarProductos();
        }
        void MostrarProductos()
        {
            using (OleDbConnection conn =
                new OleDbConnection(Conexion.Cadena))
            {
                try
                {
                    conn.Open();


                    string sql = "SELECT * FROM [Tabla2]";


                    OleDbDataAdapter da =
                        new OleDbDataAdapter(sql, conn);


                    DataTable tabla = new DataTable();


                    da.Fill(tabla);


                    dgvProductos.DataSource = tabla;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Error al mostrar productos: " + ex.Message);
                }
            }
        }


        void BtnGuardarClick(object sender, EventArgs e)
        {
            decimal precio;
            int existencia;


            if (txtClave.Text.Trim() == "" ||
                txtNombre.Text.Trim() == "" ||
                txtCategoria.Text.Trim() == "" ||
                txtPrecio.Text.Trim() == "" ||
                txtExistencia.Text.Trim() == "")
            {
                MessageBox.Show("Completa los campos obligatorios.");
                return;
            }


            if (!decimal.TryParse(txtPrecio.Text, out precio) ||
                precio < 0)
            {
                MessageBox.Show("Ingresa un precio válido.");
                return;
            }


            if (!int.TryParse(txtExistencia.Text, out existencia) ||
                existencia < 0)
            {
                MessageBox.Show("Ingresa una existencia válida.");
                return;
            }


            using (OleDbConnection conn =
                new OleDbConnection(Conexion.Cadena))
            {
                try
                {
                    conn.Open();


                    string sql ="INSERT INTO [Tabla2] " +"(Clave, Nombre, Categoria, Precio, Existencia, Descripcion) " +"VALUES (?, ?, ?, ?, ?, ?)";


                    using (OleDbCommand cmd =
                        new OleDbCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@Clave", txtClave.Text.Trim());


                        cmd.Parameters.AddWithValue(
                            "@Nombre", txtNombre.Text.Trim());


                        cmd.Parameters.AddWithValue(
                            "@Categoria", txtCategoria.Text.Trim());


                        cmd.Parameters.AddWithValue(
                            "@Precio", precio);


                        cmd.Parameters.AddWithValue(
                            "@Existencia", existencia);


                        cmd.Parameters.AddWithValue(
                            "@Descripcion", txtDescripcion.Text.Trim());


                        cmd.ExecuteNonQuery();
                    }


                    MessageBox.Show("Producto guardado correctamente.");


                    MostrarProductos();
                    LimpiarCampos();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al guardar: " + ex.Message);
                }
            }
        }


        void BtnActualizarClick(object sender, EventArgs e)
        {
            decimal precio;
            int existencia;


            if (idSeleccionado == 0)
            {
                MessageBox.Show("Selecciona un producto de la tabla.");
                return;
            }


            if (txtClave.Text.Trim() == "" ||
                txtNombre.Text.Trim() == "" ||
                txtCategoria.Text.Trim() == "" ||
                txtPrecio.Text.Trim() == "" ||
                txtExistencia.Text.Trim() == "")
            {
                MessageBox.Show("Completa los campos obligatorios.");
                return;
            }


            if (!decimal.TryParse(txtPrecio.Text, out precio) ||
                precio < 0)
            {
                MessageBox.Show("Ingresa un precio válido.");
                return;
            }


            if (!int.TryParse(txtExistencia.Text, out existencia) ||
                existencia < 0)
            {
                MessageBox.Show("Ingresa una existencia válida.");
                return;
            }


            using (OleDbConnection conn =
                new OleDbConnection(Conexion.Cadena))
            {
                try
                {
                    conn.Open();


                    string sql =
                        "UPDATE Productos SET Clave=?, Nombre=?, " +
                        "Categoria=?, Precio=?, Existencia=?, Descripcion=? " +
                        "WHERE Id=?";


                    using (OleDbCommand cmd =
                        new OleDbCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@Clave", txtClave.Text.Trim());


                        cmd.Parameters.AddWithValue(
                            "@Nombre", txtNombre.Text.Trim());


                        cmd.Parameters.AddWithValue(
                            "@Categoria", txtCategoria.Text.Trim());


                        cmd.Parameters.AddWithValue(
                            "@Precio", precio);


                        cmd.Parameters.AddWithValue(
                            "@Existencia", existencia);


                        cmd.Parameters.AddWithValue(
                            "@Descripcion", txtDescripcion.Text.Trim());


                        cmd.Parameters.AddWithValue(
                            "@Id", idSeleccionado);


                        int filas = cmd.ExecuteNonQuery();


                        if (filas > 0)
                        {
                            MessageBox.Show(
                                "Producto actualizado correctamente.");
                        }
                        else
                        {
                            MessageBox.Show("No se encontró el producto.");
                        }
                    }


                    MostrarProductos();
                    LimpiarCampos();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al actualizar: " + ex.Message);
                }
            }
        }



        void BtnEliminarClick(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Selecciona un producto de la tabla.");
                return;
            }


            DialogResult respuesta = MessageBox.Show(
                "¿Deseas eliminar este producto?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);


            if (respuesta == DialogResult.Yes)
            {
                using (OleDbConnection conn =
                    new OleDbConnection(Conexion.Cadena))
                {
                    try
                    {
                        conn.Open();


                        string sql =
                            "DELETE FROM Productos WHERE Id=?";


                        using (OleDbCommand cmd =
                            new OleDbCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue(
                                "@Id", idSeleccionado);


                            int filas = cmd.ExecuteNonQuery();


                            if (filas > 0)
                            {
                                MessageBox.Show(
                                    "Producto eliminado correctamente.");
                            }
                            else
                            {
                                MessageBox.Show("No se encontró el producto.");
                            }
                        }


                        MostrarProductos();
                        LimpiarCampos();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al eliminar: " + ex.Message);
                    }
                }
            }
        }




        void TxtBuscarTextChanged(object sender, EventArgs e)
        {
            using (OleDbConnection conn =
                new OleDbConnection(Conexion.Cadena))
            {
                try
                {
                    conn.Open();


                    string sql =
                        "SELECT * FROM Productos " +
                        "WHERE Clave LIKE ? OR Nombre LIKE ? " +
                        "OR Categoria LIKE ?";


                    using (OleDbCommand cmd =
                        new OleDbCommand(sql, conn))
                    {
                        string buscar =
                            "%" + txtBuscar.Text.Trim() + "%";


                        cmd.Parameters.AddWithValue("@Clave", buscar);
                        cmd.Parameters.AddWithValue("@Nombre", buscar);
                        cmd.Parameters.AddWithValue("@Categoria", buscar);


                        OleDbDataAdapter da =
                            new OleDbDataAdapter(cmd);


                        DataTable tabla = new DataTable();


                        da.Fill(tabla);


                        dgvProductos.DataSource = tabla;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al buscar: " + ex.Message);
                }
            }
        }



        void DgvProductosCellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila =
                    dgvProductos.Rows[e.RowIndex];


                if (fila.Cells["Id"].Value == DBNull.Value)
                {
                    return;
                }


                idSeleccionado =
                    Convert.ToInt32(fila.Cells["Id"].Value);


                txtClave.Text =
                    Convert.ToString(fila.Cells["Clave"].Value);


                txtNombre.Text =
                    Convert.ToString(fila.Cells["Nombre"].Value);


                txtCategoria.Text =
                    Convert.ToString(fila.Cells["Categoria"].Value);


                txtPrecio.Text =
                    Convert.ToString(fila.Cells["Precio"].Value);


                txtExistencia.Text =
                    Convert.ToString(fila.Cells["Existencia"].Value);


                txtDescripcion.Text =
                    Convert.ToString(fila.Cells["Descripcion"].Value);
            }
        }


        void LimpiarCampos()
        {
            idSeleccionado = 0;


            txtClave.Clear();
            txtNombre.Clear();
            txtCategoria.Clear();
            txtPrecio.Clear();
            txtExistencia.Clear();
            txtDescripcion.Clear();


            dgvProductos.ClearSelection();
        }


        void BtnLimpiarClick(object sender, EventArgs e)
        {
            LimpiarCampos();
        }
    }
}
