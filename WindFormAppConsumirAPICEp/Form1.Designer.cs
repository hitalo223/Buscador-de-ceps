namespace WindFormAppConsumirAPICEp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            LbCep = new Label();
            TxtBoxCep = new TextBox();
            Btn1 = new Button();
            Dgv1 = new DataGridView();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)Dgv1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // LbCep
            // 
            LbCep.AutoSize = true;
            LbCep.Location = new Point(54, 130);
            LbCep.Name = "LbCep";
            LbCep.Size = new Size(107, 15);
            LbCep.TabIndex = 0;
            LbCep.Text = "Informe o seu CEP:";
            // 
            // TxtBoxCep
            // 
            TxtBoxCep.Location = new Point(56, 152);
            TxtBoxCep.Name = "TxtBoxCep";
            TxtBoxCep.PlaceholderText = "CEP";
            TxtBoxCep.Size = new Size(250, 23);
            TxtBoxCep.TabIndex = 1;
            // 
            // Btn1
            // 
            Btn1.BackColor = Color.DarkSeaGreen;
            Btn1.Location = new Point(57, 185);
            Btn1.Name = "Btn1";
            Btn1.Size = new Size(104, 23);
            Btn1.TabIndex = 2;
            Btn1.Text = "Enviar";
            Btn1.UseVisualStyleBackColor = false;
            Btn1.Click += Btn1_Click;
            // 
            // Dgv1
            // 
            Dgv1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Dgv1.Location = new Point(56, 238);
            Dgv1.Name = "Dgv1";
            Dgv1.Size = new Size(308, 150);
            Dgv1.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.Highlight;
            label1.Location = new Point(148, 95);
            label1.Name = "label1";
            label1.Size = new Size(139, 19);
            label1.TabIndex = 4;
            label1.Text = "Buscador de CEP";
            label1.Click += label1_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(161, 42);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(100, 50);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(441, 450);
            Controls.Add(pictureBox1);
            Controls.Add(label1);
            Controls.Add(Dgv1);
            Controls.Add(Btn1);
            Controls.Add(TxtBoxCep);
            Controls.Add(LbCep);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)Dgv1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label LbCep;
        private TextBox TxtBoxCep;
        private Button Btn1;
        private DataGridView Dgv1;
        private Label label1;
        private PictureBox pictureBox1;
    }
}
