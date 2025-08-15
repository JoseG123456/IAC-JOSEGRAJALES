using System;
using System.Windows.Forms;

namespace TareasWinFormsDesigner
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            listView1.FullRowSelect = true;
            listView1.HideSelection = false;
            listView1.MultiSelect = false;
            listView1.View = View.Details;
            listView1.Columns.Add("Titulo", 320);
            listView1.Columns.Add("Prioridad", 120, HorizontalAlignment.Center);
            listView1.Columns.Add("Fecha", 130, HorizontalAlignment.Center);
            listView1.Columns.Add("Estado", 120, HorizontalAlignment.Center);
            cboPrioridad.SelectedIndex = 1; // Media
            dtpFecha.CustomFormat = "yyyy-MM-dd";
            dtpFecha.Format = DateTimePickerFormat.Custom;
            listView1.SelectedIndexChanged += (s, e) => RellenarDesdeSeleccion();
        }

        bool ValidarForm()
        {
            if (string.IsNullOrWhiteSpace(txtTitulo.Text))
            {
                MessageBox.Show("El titulo es obligatorio.", "Validacion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitulo.Focus();
                return false;
            }
            return true;
        }

        void PintarFilas()
        {
            for (int i = 0; i < listView1.Items.Count; i++)
            {
                listView1.Items[i].BackColor = (i % 2 == 0) ? System.Drawing.Color.White : System.Drawing.ColorTranslator.FromHtml("#f2f6ff");
            }
        }

        void RellenarDesdeSeleccion()
        {
            if (listView1.SelectedItems.Count == 0) return;
            var it = listView1.SelectedItems[0];
            txtTitulo.Text = it.SubItems[0].Text;
            cboPrioridad.SelectedItem = it.SubItems[1].Text;
            DateTime d;
            if (DateTime.TryParse(it.SubItems[2].Text, out d))
                dtpFecha.Value = d;
            chkCompletada.Checked = (it.SubItems[3].Text == "Hecha");
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (!ValidarForm()) return;
            var estado = chkCompletada.Checked ? "Hecha" : "Pendiente";
            var item = new ListViewItem(new[] {
                txtTitulo.Text.Trim(),
                cboPrioridad.Text,
                dtpFecha.Value.ToString("yyyy-MM-dd"),
                estado
            });
            listView1.Items.Add(item);
            PintarFilas();
            lblStatus.Text = "Agregado.";
            btnLimpiar.PerformClick();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Selecciona una fila.", "Editar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!ValidarForm()) return;

            var it = listView1.SelectedItems[0];
            it.SubItems[0].Text = txtTitulo.Text.Trim();
            it.SubItems[1].Text = cboPrioridad.Text;
            it.SubItems[2].Text = dtpFecha.Value.ToString("yyyy-MM-dd");
            it.SubItems[3].Text = chkCompletada.Checked ? "Hecha" : "Pendiente";
            PintarFilas();
            lblStatus.Text = "Editado.";
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Selecciona una fila.", "Borrar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            listView1.Items.Remove(listView1.SelectedItems[0]);
            PintarFilas();
            lblStatus.Text = "Borrado.";
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtTitulo.Text = "";
            cboPrioridad.SelectedIndex = 1; // Media
            dtpFecha.Value = DateTime.Today;
            chkCompletada.Checked = false;
            txtTitulo.Focus();
            lblStatus.Text = "Listo";
        }

        private void panelBtns_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
