using CapaEntidad;
using CapaNegocio;
using CapaPresentacion.Utilidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CapaPresentacion.Modales
{
    public partial class mdNuevoProducto : Form
    {
        public Producto ProductoCreado { get; private set; }

        public mdNuevoProducto()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // Validaciones básicas
            if (string.IsNullOrWhiteSpace(txtCodigo.Text) ||
                string.IsNullOrWhiteSpace(txtNombre.Text) ||
                cbCategoria.SelectedItem == null)
            {
                MessageBox.Show("Complete todos los campos obligatorios.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Producto nuevo = new Producto
            {
                Codigo = txtCodigo.Text.Trim(),
                Nombre = txtNombre.Text.Trim(),
                Descripcion = txtDescripcion.Text.Trim(),
                oCategoria = new Categoria { IdCategoria = Convert.ToInt32(((OpcionCombo)cbCategoria.SelectedItem).Valor) },
                Estado = true
            };

            string mensaje;
            int idGenerado = new CN__Producto().Registrar(nuevo, out mensaje);

            if (idGenerado > 0)
            {
                nuevo.IdProducto = idGenerado;
                ProductoCreado = nuevo;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("No se pudo registrar el producto.\n" + mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void mdNuevoProducto_Load(object sender, EventArgs e)
        {
            // Cargar categorías
            cbCategoria.Items.Clear();
            foreach (var cat in new CN_Categoria().Listar())
            {
                cbCategoria.Items.Add(new OpcionCombo { Valor = cat.IdCategoria, Texto = cat.Descripcion });
            }
            cbCategoria.DisplayMember = "Texto";
            cbCategoria.ValueMember = "Valor";
            if (cbCategoria.Items.Count > 0)
                cbCategoria.SelectedIndex = 0;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            
        }
    }
}
