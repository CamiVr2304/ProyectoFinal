/*
 * Creado por SharpDevelop.
 * Usuario: CC1_PC36
 * Fecha: 08/12/2026
 * Hora: 12:11 p. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace ProyectoFinal
{
	/// <summary>
	/// Description of FrmPrincipal.
	/// </summary>
	public partial class FrmPrincipal : Form
	{
		public FrmPrincipal()
		{
			
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			this.IsMdiContainer = true;
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		 private void AbrirFormulario(Form formulario)
        {
            for (int i = 0; i < this.MdiChildren.Length; i++)
            {
                if (this.MdiChildren[i].GetType() == formulario.GetType())
                {
                    this.MdiChildren[i].Activate();
                    formulario.Dispose();
                    return;
                }
            }

            formulario.MdiParent = this;
            formulario.Show();
        }
		
		void FrmPrincipalLoad(object sender, EventArgs e)
		{
		}
		
		void TsbProductosClick(object sender, EventArgs e)
		{
			AbrirFormulario(new FrmProductos());
		}
		
		void TsbAcercaDeClick(object sender, EventArgs e)
		{
			AbrirFormulario(new FrmAcercaDe());			
		}
		
		void TsbCerrarSesionClick(object sender, EventArgs e)
		{
			MainForm login = new MainForm();
    		login.Show();
    		this.Close();			
		}
		
		void TsbSalirClick(object sender, EventArgs e)
		{
			 DialogResult respuesta = MessageBox.Show("¿Estás seguro de que deseas salir del sistema?","Confirmar salida",MessageBoxButtons.YesNo,MessageBoxIcon.Question);

    if (respuesta == DialogResult.Yes)
    {
        Application.Exit();
    }
		}
	}
}
