/*
 * Creado por SharpDevelop.
 * Usuario: CC1_PC36
 * Fecha: 08/12/2026
 * Hora: 11:53 a. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Data;
using System.Data.OleDb;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ProyectoFinal
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		private string cadenaConexion=@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + Application.StartupPath + @"\Database1.mdb;";
		public MainForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void BtnIngresarClick(object sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(txtUsuario.Text)|| string.IsNullOrWhiteSpace(txtContraseña.Text))
			{
				MessageBox.Show("Por favor, ingresa Usuario y Contraseña.","Aviso",MessageBoxButtons.OK,MessageBoxIcon.Warning);
				return;
			}
			using (OleDbConnection conn=new OleDbConnection(cadenaConexion))
			{
				try {
					conn.Open();
					string query= "SELECT COUNT(*) FROM Tabla1 WHERE Usuario=? AND Contraseña=?";
						using (OleDbCommand cmd=new OleDbCommand(query, conn))
					{
							cmd.Parameters.AddWithValue("@Usuario",txtUsuario.Text.Trim());
							cmd.Parameters.AddWithValue("@Contraseña",txtContraseña.Text.Trim());
							int coincidencias=Convert.ToInt32(cmd .ExecuteScalar());
							if(coincidencias > 0)
							{
								MessageBox.Show("¡Bienvenido al sistema, " + txtUsuario.Text + "!", "Acceso Correcto", MessageBoxButtons.OK, MessageBoxIcon.Information);
								FrmPrincipal menu =new FrmPrincipal();
								menu.Show();
								this.Hide();
							}
							else
							{
								MessageBox.Show("Usuario o contraseña incorrectos ", "Acceso incorrectos", MessageBoxButtons.OK, MessageBoxIcon.Error);

							}
					}
				} 
				catch (Exception ex)
				{
					 MessageBox.Show("Error de conexión con la base de datos:\n" + ex.Message,"Error Crítico",MessageBoxButtons.OK,MessageBoxIcon.Error);

				}
			}
		}
		
		
		void MainFormLoad(object sender, EventArgs e)
		{
			
		}
	}
}