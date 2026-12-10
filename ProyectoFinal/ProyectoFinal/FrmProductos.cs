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


        // string cadena = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" +Application.StartupPath + "\\Database1.mdb;";
        string cadena = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" +Application.StartupPath + "\\Database1.mdb;";

        public FrmProductos()
        {
            InitializeComponent();


            btnGuardar.Click += BtnGuardarClick;
            btnActualizar.Click += BtnActualizarClick;
            btnEliminar.Click += BtnEliminarClick;
            btnLimpiar.Click += BtnLimpiarClick;
            btnBuscar.Click += BtnBuscarClick;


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
            using (OleDbConnection conn = new OleDbConnection(cadena))
            {
                try
                {
                    conn.Open();


                    string sql = "SELECT * FROM Tabla2";
                    

                    // OleDbCommand com = new OleDbCommand(sql, conn);
                    OleDbCommand cmd=new OleDbCommand(sql, conn);
                    OleDbDataAdapter adaptador = new OleDbDataAdapter(cmd);
                    
                    DataTable tabla = new DataTable();
                    
                    adaptador.Fill(tabla);

                    dgvProductos.DataSource = tabla;


                    ConfigurarColumnas();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al mostrar productos: " + ex.Message);
                }
            }
        }


        void ConfigurarColumnas()
        {
            if (dgvProductos.Columns.Contains("Id"))
                dgvProductos.Columns["Id"].HeaderText = "ID";


            if (dgvProductos.Columns.Contains("IdProducto"))
                dgvProductos.Columns["IdProducto"].HeaderText = "Clave";


            if (dgvProductos.Columns.Contains("Producto"))
                dgvProductos.Columns["Producto"].HeaderText = "Nombre";


            if (dgvProductos.Columns.Contains("IdCategoria"))
                dgvProductos.Columns["IdCategoria"].HeaderText = "Categoría";


            if (dgvProductos.Columns.Contains("Precio"))
                dgvProductos.Columns["Precio"].HeaderText = "Precio";


            if (dgvProductos.Columns.Contains("Existencia"))
                dgvProductos.Columns["Existencia"].HeaderText = "Existencia";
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
                MessageBox.Show("Completa los campos");
                return;
            }


            if (!decimal.TryParse(txtPrecio.Text, out precio) || precio < 0)
            {
                MessageBox.Show("Ingresa un precio que sea valido");
                return;
            }


            if (!int.TryParse(txtExistencia.Text, out existencia) ||
                existencia < 0)
            {
                MessageBox.Show("Ingresa una existencia que sea valido");
                return;
            }


            using (OleDbConnection conn = new OleDbConnection(cadena))
            {
                try
                {
                    conn.Open();


                    string sql ="INSERT INTO [Tabla2] " +"([IdProducto], [IdCategoria], [Producto], [Precio], [Existencia]) " +"VALUES (?, ?, ?, ?, ?)";

                    using (OleDbCommand cmd = new OleDbCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@IdProducto", txtClave.Text.Trim());
                        cmd.Parameters.AddWithValue("@IdCategoria", txtCategoria.Text.Trim());
                        cmd.Parameters.AddWithValue("@Producto", txtNombre.Text.Trim());
                        cmd.Parameters.AddWithValue("@Precio", precio);
                        cmd.Parameters.AddWithValue("@Existencia", existencia);


                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Producto guardado");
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


            if (txtClave.Text.Trim() == "" ||txtNombre.Text.Trim() == "" ||txtCategoria.Text.Trim() == "" ||txtPrecio.Text.Trim() == "" ||txtExistencia.Text.Trim() == "")
            {
                MessageBox.Show("Completa los campos ");
                return;
            }


            if (!decimal.TryParse(txtPrecio.Text, out precio) || precio < 0)
            {
                MessageBox.Show("Ingresa un precio que sea valido");
                return;
            }


            if (!int.TryParse(txtExistencia.Text, out existencia) ||
                existencia < 0)
            {
                MessageBox.Show("Ingresa una existencia valida");
                return;
            }


            using (OleDbConnection conn = new OleDbConnection(cadena))
            {
                try
                {
                    conn.Open();


                    string sql ="UPDATE [Tabla2] SET " +"[IdProducto]=?, [IdCategoria]=?, [Producto]=?, " +"[Precio]=?, [Existencia]=? WHERE [Id]=?";

                    using (OleDbCommand cmd = new OleDbCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@IdProducto", txtClave.Text.Trim());
                        cmd.Parameters.AddWithValue("@IdCategoria", txtCategoria.Text.Trim());
                        cmd.Parameters.AddWithValue("@Producto", txtNombre.Text.Trim());
                        cmd.Parameters.AddWithValue("@Precio", precio);
                        cmd.Parameters.AddWithValue("@Existencia", existencia);
                        cmd.Parameters.AddWithValue("@Id", idSeleccionado);


                        int filas = cmd.ExecuteNonQuery();


                        if (filas > 0)
                            MessageBox.Show("Producto actualizado");
                        else
                            MessageBox.Show("No se encontró el producto");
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
                MessageBox.Show("Selecciona un producto de la tabla");
                return;
            }

            DialogResult respuesta = MessageBox.Show("¿Deseas eliminar el producto?","Confirmar eliminación",MessageBoxButtons.YesNo,MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                using (OleDbConnection conn = new OleDbConnection(cadena))
                {
                    try
                    {
                        conn.Open();


                        string sql = "DELETE FROM [Tabla2] WHERE [Id]=?";


                        using (OleDbCommand cmd = new OleDbCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@Id", idSeleccionado);


                            int filas = cmd.ExecuteNonQuery();


                            if (filas > 0)
                                MessageBox.Show("Producto eliminado");
                            else
                                MessageBox.Show("No se encontró el producto");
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


        void BuscarProductos()
        {
            using (OleDbConnection conn = new OleDbConnection(cadena))
            {
                try
                {
                    conn.Open();
                    string sql ="SELECT * FROM [Tabla2] " +"WHERE CStr([IdProducto]) LIKE ? " +"OR CStr([IdCategoria]) LIKE ? " +"OR [Producto] LIKE ?";
                    using (OleDbCommand cmd = new OleDbCommand(sql, conn))
                    {
                        string buscar = "" + txtBuscar.Text.Trim() + "";
                        cmd.Parameters.AddWithValue("@IdProducto", buscar);
                        cmd.Parameters.AddWithValue("@IdCategoria", buscar);
                        cmd.Parameters.AddWithValue("@Producto", buscar);
                        OleDbDataAdapter da = new OleDbDataAdapter(cmd);
                        DataTable tabla = new DataTable();
                        da.Fill(tabla);
                        dgvProductos.DataSource = tabla;
                        ConfigurarColumnas();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al buscar: " + ex.Message);
                }
            }
        }

        void TxtBuscarTextChanged(object sender, EventArgs e)
        {
            BuscarProductos();
        }


        void BtnBuscarClick(object sender, EventArgs e)
        {
            BuscarProductos();
        }

        void DgvProductosCellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvProductos.Rows[e.RowIndex];

                if (fila.Cells["Id"].Value == DBNull.Value)
                    return;
                
                idSeleccionado =Convert.ToInt32(fila.Cells["Id"].Value);
                txtClave.Text =Convert.ToString(fila.Cells["IdProducto"].Value);
                txtNombre.Text =Convert.ToString(fila.Cells["Producto"].Value);
                txtCategoria.Text =Convert.ToString(fila.Cells["IdCategoria"].Value);
                txtPrecio.Text =Convert.ToString(fila.Cells["Precio"].Value);
                txtExistencia.Text =Convert.ToString(fila.Cells["Existencia"].Value);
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
            txtBuscar.Clear();
            dgvProductos.ClearSelection();
            MostrarProductos();
        }
        void BtnLimpiarClick(object sender, EventArgs e)
        {
            LimpiarCampos();
        }
    }
}