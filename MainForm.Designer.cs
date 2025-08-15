namespace TareasWinFormsDesigner
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelForm;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtTitulo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cboPrioridad;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.CheckBox chkCompletada;
        private System.Windows.Forms.FlowLayoutPanel panelBtns;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Button btnBorrar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.Label lblStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelForm = new Panel();
            chkCompletada = new CheckBox();
            dtpFecha = new DateTimePicker();
            label3 = new Label();
            cboPrioridad = new ComboBox();
            label2 = new Label();
            txtTitulo = new TextBox();
            label1 = new Label();
            panelBtns = new FlowLayoutPanel();
            btnAgregar = new Button();
            btnEditar = new Button();
            btnBorrar = new Button();
            btnLimpiar = new Button();
            listView1 = new ListView();
            lblStatus = new Label();
            panelForm.SuspendLayout();
            panelBtns.SuspendLayout();
            SuspendLayout();
            // 
            // panelForm
            // 
            panelForm.BackColor = Color.White;
            panelForm.BorderStyle = BorderStyle.FixedSingle;
            panelForm.Controls.Add(chkCompletada);
            panelForm.Controls.Add(dtpFecha);
            panelForm.Controls.Add(label3);
            panelForm.Controls.Add(cboPrioridad);
            panelForm.Controls.Add(label2);
            panelForm.Controls.Add(txtTitulo);
            panelForm.Controls.Add(label1);
            panelForm.Dock = DockStyle.Top;
            panelForm.Location = new Point(0, 0);
            panelForm.Margin = new Padding(3, 4, 3, 4);
            panelForm.Name = "panelForm";
            panelForm.Padding = new Padding(9, 11, 9, 11);
            panelForm.Size = new Size(914, 146);
            panelForm.TabIndex = 0;
            // 
            // chkCompletada
            // 
            chkCompletada.AutoSize = true;
            chkCompletada.Location = new Point(377, 64);
            chkCompletada.Margin = new Padding(3, 4, 3, 4);
            chkCompletada.Name = "chkCompletada";
            chkCompletada.Size = new Size(109, 25);
            chkCompletada.TabIndex = 6;
            chkCompletada.Text = "Completada";
            chkCompletada.UseVisualStyleBackColor = true;
            // 
            // dtpFecha
            // 
            dtpFecha.CustomFormat = "yyyy-MM-dd";
            dtpFecha.Format = DateTimePickerFormat.Custom;
            dtpFecha.Location = new Point(194, 61);
            dtpFecha.Margin = new Padding(3, 4, 3, 4);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(159, 27);
            dtpFecha.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(18, 67);
            label3.Name = "label3";
            label3.Size = new Size(164, 20);
            label3.TabIndex = 4;
            label3.Text = "Fecha (AAAA-MM-DD):";
            // 
            // cboPrioridad
            // 
            cboPrioridad.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPrioridad.FormattingEnabled = true;
            cboPrioridad.Items.AddRange(new object[] { "Baja", "Media", "Alta" });
            cboPrioridad.Location = new Point(549, 13);
            cboPrioridad.Margin = new Padding(3, 4, 3, 4);
            cboPrioridad.Name = "cboPrioridad";
            cboPrioridad.Size = new Size(137, 28);
            cboPrioridad.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(469, 19);
            label2.Name = "label2";
            label2.Size = new Size(73, 20);
            label2.TabIndex = 2;
            label2.Text = "Prioridad:";
            // 
            // txtTitulo
            // 
            txtTitulo.Location = new Point(80, 13);
            txtTitulo.Margin = new Padding(3, 4, 3, 4);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.Size = new Size(365, 27);
            txtTitulo.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(18, 19);
            label1.Name = "label1";
            label1.Size = new Size(50, 20);
            label1.TabIndex = 0;
            label1.Text = "Titulo:";
            // 
            // panelBtns
            // 
            panelBtns.BackColor = Color.Transparent;
            panelBtns.Controls.Add(btnAgregar);
            panelBtns.Controls.Add(btnEditar);
            panelBtns.Controls.Add(btnBorrar);
            panelBtns.Controls.Add(btnLimpiar);
            panelBtns.Dock = DockStyle.Top;
            panelBtns.Location = new Point(0, 146);
            panelBtns.Margin = new Padding(3, 4, 3, 4);
            panelBtns.Name = "panelBtns";
            panelBtns.Padding = new Padding(7, 8, 7, 8);
            panelBtns.Size = new Size(914, 59);
            panelBtns.TabIndex = 1;
            panelBtns.Paint += panelBtns_Paint;
            // 
            // btnAgregar
            // 
            btnAgregar.BackColor = Color.FromArgb(13, 110, 253);
            btnAgregar.FlatAppearance.BorderSize = 0;
            btnAgregar.FlatStyle = FlatStyle.Flat;
            btnAgregar.ForeColor = Color.White;
            btnAgregar.Location = new Point(10, 12);
            btnAgregar.Margin = new Padding(3, 4, 3, 4);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(103, 37);
            btnAgregar.TabIndex = 0;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnEditar
            // 
            btnEditar.BackColor = Color.FromArgb(13, 110, 253);
            btnEditar.FlatAppearance.BorderSize = 0;
            btnEditar.FlatStyle = FlatStyle.Flat;
            btnEditar.ForeColor = Color.White;
            btnEditar.Location = new Point(120, 12);
            btnEditar.Margin = new Padding(3, 4, 3, 4);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(103, 37);
            btnEditar.TabIndex = 1;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = false;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnBorrar
            // 
            btnBorrar.BackColor = Color.FromArgb(13, 110, 253);
            btnBorrar.FlatAppearance.BorderSize = 0;
            btnBorrar.FlatStyle = FlatStyle.Flat;
            btnBorrar.ForeColor = Color.White;
            btnBorrar.Location = new Point(230, 12);
            btnBorrar.Margin = new Padding(3, 4, 3, 4);
            btnBorrar.Name = "btnBorrar";
            btnBorrar.Size = new Size(103, 37);
            btnBorrar.TabIndex = 2;
            btnBorrar.Text = "Borrar";
            btnBorrar.UseVisualStyleBackColor = false;
            btnBorrar.Click += btnBorrar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.FromArgb(13, 110, 253);
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.Location = new Point(339, 12);
            btnLimpiar.Margin = new Padding(3, 4, 3, 4);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(103, 37);
            btnLimpiar.TabIndex = 3;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // listView1
            // 
            listView1.Dock = DockStyle.Fill;
            listView1.Location = new Point(0, 205);
            listView1.Margin = new Padding(3, 4, 3, 4);
            listView1.Name = "listView1";
            listView1.Size = new Size(914, 456);
            listView1.TabIndex = 2;
            listView1.UseCompatibleStateImageBehavior = false;
            // 
            // lblStatus
            // 
            lblStatus.Dock = DockStyle.Bottom;
            lblStatus.ForeColor = Color.Gray;
            lblStatus.Location = new Point(0, 661);
            lblStatus.Name = "lblStatus";
            lblStatus.Padding = new Padding(9, 0, 0, 0);
            lblStatus.Size = new Size(914, 32);
            lblStatus.TabIndex = 3;
            lblStatus.Text = "Listo";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(230, 240, 255);
            ClientSize = new Size(914, 693);
            Controls.Add(listView1);
            Controls.Add(panelBtns);
            Controls.Add(panelForm);
            Controls.Add(lblStatus);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(866, 624);
            Name = "MainForm";
            Text = "Tareas basico (Designer)";
            panelForm.ResumeLayout(false);
            panelForm.PerformLayout();
            panelBtns.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
