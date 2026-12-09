/*
 * Creado por SharpDevelop.
 * Usuario: CC1_PC36
 * Fecha: 08/12/2026
 * Hora: 12:11 p. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
namespace ProyectoFinal
{
	partial class FrmPrincipal
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		
		/// <summary>
		/// Disposes resources used by the form.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing) {
				if (components != null) {
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}
		
		/// <summary>
		/// This method is required for Windows Forms designer support.
		/// Do not change the method contents inside the source code editor. The Forms designer might
		/// not be able to load this method if it was changed manually.
		/// </summary>
		private void InitializeComponent()
		{
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmPrincipal));
			this.toolStrip1 = new System.Windows.Forms.ToolStrip();
			this.tsbProductos = new System.Windows.Forms.ToolStripButton();
			this.tsbAcercaDe = new System.Windows.Forms.ToolStripButton();
			this.tsbCerrarSesion = new System.Windows.Forms.ToolStripButton();
			this.tsbSalir = new System.Windows.Forms.ToolStripButton();
			this.toolStrip1.SuspendLayout();
			this.SuspendLayout();
			// 
			// toolStrip1
			// 
			this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
									this.tsbProductos,
									this.tsbAcercaDe,
									this.tsbCerrarSesion,
									this.tsbSalir});
			this.toolStrip1.Location = new System.Drawing.Point(0, 0);
			this.toolStrip1.Name = "toolStrip1";
			this.toolStrip1.Size = new System.Drawing.Size(418, 25);
			this.toolStrip1.TabIndex = 0;
			this.toolStrip1.Text = "CRUD";
			// 
			// tsbProductos
			// 
			this.tsbProductos.Image = ((System.Drawing.Image)(resources.GetObject("tsbProductos.Image")));
			this.tsbProductos.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tsbProductos.Name = "tsbProductos";
			this.tsbProductos.Size = new System.Drawing.Size(81, 22);
			this.tsbProductos.Text = "Productos";
			this.tsbProductos.Click += new System.EventHandler(this.TsbProductosClick);
			// 
			// tsbAcercaDe
			// 
			this.tsbAcercaDe.Image = ((System.Drawing.Image)(resources.GetObject("tsbAcercaDe.Image")));
			this.tsbAcercaDe.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tsbAcercaDe.Name = "tsbAcercaDe";
			this.tsbAcercaDe.Size = new System.Drawing.Size(77, 22);
			this.tsbAcercaDe.Text = "AcercaDe";
			this.tsbAcercaDe.Click += new System.EventHandler(this.TsbAcercaDeClick);
			// 
			// tsbCerrarSesion
			// 
			this.tsbCerrarSesion.Image = ((System.Drawing.Image)(resources.GetObject("tsbCerrarSesion.Image")));
			this.tsbCerrarSesion.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tsbCerrarSesion.Name = "tsbCerrarSesion";
			this.tsbCerrarSesion.Size = new System.Drawing.Size(95, 22);
			this.tsbCerrarSesion.Text = "Cerrar sesion";
			this.tsbCerrarSesion.Click += new System.EventHandler(this.TsbCerrarSesionClick);
			// 
			// tsbSalir
			// 
			this.tsbSalir.Image = ((System.Drawing.Image)(resources.GetObject("tsbSalir.Image")));
			this.tsbSalir.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tsbSalir.Name = "tsbSalir";
			this.tsbSalir.Size = new System.Drawing.Size(57, 22);
			this.tsbSalir.Text = "SALIR";
			this.tsbSalir.Click += new System.EventHandler(this.TsbSalirClick);
			// 
			// FrmPrincipal
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.ActiveCaption;
			this.ClientSize = new System.Drawing.Size(418, 297);
			this.Controls.Add(this.toolStrip1);
			this.IsMdiContainer = true;
			this.Name = "FrmPrincipal";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "FrmPrincipal";
			this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			this.Load += new System.EventHandler(this.FrmPrincipalLoad);
			this.toolStrip1.ResumeLayout(false);
			this.toolStrip1.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();
		}
		private System.Windows.Forms.ToolStripButton tsbSalir;
		private System.Windows.Forms.ToolStripButton tsbCerrarSesion;
		private System.Windows.Forms.ToolStripButton tsbAcercaDe;
		private System.Windows.Forms.ToolStripButton tsbProductos;
		private System.Windows.Forms.ToolStrip toolStrip1;
	}
}
