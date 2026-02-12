namespace Ferreteria
{
    partial class Productos
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Productos));
            panel1 = new Panel();
            label5 = new Label();
            lbEntrar = new Label();
            pictureBox2 = new PictureBox();
            label2 = new Label();
            pictureBox1 = new PictureBox();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label11 = new Label();
            btnInsertar = new Button();
            btnActualizar = new Button();
            btnDelete = new Button();
            btnLimpiar = new Button();
            txtNombreDelProducto = new TextBox();
            txtCantidad = new TextBox();
            txtPrecio = new TextBox();
            cmbCategoria = new ComboBox();
            dgvProductos = new DataGridView();
            lbClose = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(0, 0, 64);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(lbEntrar);
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(pictureBox1);
            panel1.Location = new Point(1, 2);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(185, 488);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ButtonHighlight;
            label5.Location = new Point(61, 112);
            label5.Name = "label5";
            label5.Size = new Size(107, 25);
            label5.TabIndex = 11;
            label5.Text = "Productos";
            // 
            // lbEntrar
            // 
            lbEntrar.AutoSize = true;
            lbEntrar.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbEntrar.ForeColor = SystemColors.ButtonHighlight;
            lbEntrar.Location = new Point(38, 418);
            lbEntrar.Name = "lbEntrar";
            lbEntrar.Size = new Size(75, 25);
            lbEntrar.TabIndex = 10;
            lbEntrar.Text = "Entrar";
            lbEntrar.Click += label4_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(18, 106);
            pictureBox2.Margin = new Padding(3, 2, 3, 2);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(38, 29);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 6;
            pictureBox2.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(38, 58);
            label2.Name = "label2";
            label2.Size = new Size(107, 25);
            label2.TabIndex = 5;
            label2.Text = "Ferreteria";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(66, 17);
            pictureBox1.Margin = new Padding(3, 2, 3, 2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(64, 39);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.ActiveCaptionText;
            label6.Location = new Point(191, 19);
            label6.Name = "label6";
            label6.Size = new Size(220, 25);
            label6.TabIndex = 5;
            label6.Text = " Nombre del Producto";
            label6.Click += label6_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = SystemColors.ActiveCaptionText;
            label7.Location = new Point(824, 19);
            label7.Name = "label7";
            label7.Size = new Size(72, 25);
            label7.TabIndex = 6;
            label7.Text = "Precio";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = SystemColors.ActiveCaptionText;
            label8.Location = new Point(652, 19);
            label8.Name = "label8";
            label8.Size = new Size(99, 25);
            label8.TabIndex = 7;
            label8.Text = "Cantidad";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.ForeColor = SystemColors.ActiveCaptionText;
            label11.Location = new Point(479, 19);
            label11.Name = "label11";
            label11.Size = new Size(104, 25);
            label11.TabIndex = 10;
            label11.Text = "Categoria";
            // 
            // btnInsertar
            // 
            btnInsertar.BackColor = Color.FromArgb(0, 0, 64);
            btnInsertar.ForeColor = SystemColors.ButtonHighlight;
            btnInsertar.Location = new Point(197, 113);
            btnInsertar.Margin = new Padding(3, 2, 3, 2);
            btnInsertar.Name = "btnInsertar";
            btnInsertar.Size = new Size(226, 22);
            btnInsertar.TabIndex = 11;
            btnInsertar.Text = "Insertar";
            btnInsertar.UseVisualStyleBackColor = false;
            btnInsertar.Click += btnInsertar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.FromArgb(0, 0, 64);
            btnActualizar.ForeColor = SystemColors.ButtonHighlight;
            btnActualizar.Location = new Point(479, 116);
            btnActualizar.Margin = new Padding(3, 2, 3, 2);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(132, 22);
            btnActualizar.TabIndex = 12;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click_1;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(0, 0, 64);
            btnDelete.ForeColor = SystemColors.ButtonHighlight;
            btnDelete.Location = new Point(654, 116);
            btnDelete.Margin = new Padding(3, 2, 3, 2);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(114, 22);
            btnDelete.TabIndex = 13;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.FromArgb(0, 0, 64);
            btnLimpiar.ForeColor = SystemColors.ButtonHighlight;
            btnLimpiar.Location = new Point(824, 113);
            btnLimpiar.Margin = new Padding(3, 2, 3, 2);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(109, 22);
            btnLimpiar.TabIndex = 14;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // txtNombreDelProducto
            // 
            txtNombreDelProducto.Location = new Point(199, 60);
            txtNombreDelProducto.Margin = new Padding(3, 2, 3, 2);
            txtNombreDelProducto.Name = "txtNombreDelProducto";
            txtNombreDelProducto.Size = new Size(224, 23);
            txtNombreDelProducto.TabIndex = 15;
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new Point(654, 61);
            txtCantidad.Margin = new Padding(3, 2, 3, 2);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(110, 23);
            txtCantidad.TabIndex = 16;
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(824, 59);
            txtPrecio.Margin = new Padding(3, 2, 3, 2);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(110, 23);
            txtPrecio.TabIndex = 17;
            // 
            // cmbCategoria
            // 
            cmbCategoria.FormattingEnabled = true;
            cmbCategoria.Items.AddRange(new object[] { "Productos", "Nombre Del Producto", "Categoria", "Cantidad", "Precio", "Plomeria" });
            cmbCategoria.Location = new Point(479, 59);
            cmbCategoria.Margin = new Padding(3, 2, 3, 2);
            cmbCategoria.Name = "cmbCategoria";
            cmbCategoria.Size = new Size(133, 23);
            cmbCategoria.TabIndex = 18;
            // 
            // dgvProductos
            // 
            dgvProductos.BackgroundColor = SystemColors.ControlLight;
            dgvProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProductos.Location = new Point(199, 195);
            dgvProductos.Margin = new Padding(3, 2, 3, 2);
            dgvProductos.Name = "dgvProductos";
            dgvProductos.RowHeadersWidth = 51;
            dgvProductos.Size = new Size(744, 262);
            dgvProductos.TabIndex = 19;
            dgvProductos.CellClick += dgvProductos_CellClick;
            // 
            // lbClose
            // 
            lbClose.AutoSize = true;
            lbClose.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbClose.ForeColor = SystemColors.ActiveCaptionText;
            lbClose.Location = new Point(1000, 34);
            lbClose.Name = "lbClose";
            lbClose.Size = new Size(27, 25);
            lbClose.TabIndex = 20;
            lbClose.Text = "X";
            lbClose.Click += lbClose_Click;
            // 
            // Productos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1083, 484);
            Controls.Add(lbClose);
            Controls.Add(dgvProductos);
            Controls.Add(cmbCategoria);
            Controls.Add(txtPrecio);
            Controls.Add(txtCantidad);
            Controls.Add(txtNombreDelProducto);
            Controls.Add(btnLimpiar);
            Controls.Add(btnDelete);
            Controls.Add(btnActualizar);
            Controls.Add(btnInsertar);
            Controls.Add(label11);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(panel1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "Productos";
            Text = "Productos";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private Label label2;
        private Label label5;
        private Label lbEntrar;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label11;
        private Button btnInsertar;
        private Button btnActualizar;
        private Button btnDelete;
        private Button btnLimpiar;
        private TextBox txtNombreDelProducto;
        private TextBox txtCantidad;
        private TextBox txtPrecio;
        private ComboBox cmbCategoria;
        private DataGridView dgvProductos;
        private Label lbClose;
    }
}