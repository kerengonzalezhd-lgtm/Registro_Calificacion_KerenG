namespace Registro_Calificacion_KerenG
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
            texto = new Label();
            Matriculatext = new Label();
            NombreText = new Label();
            NotaText1 = new Label();
            NotaText2 = new Label();
            NotaText3 = new Label();
            PromedioText = new Label();
            EstadoText = new Label();
            AprobadosText = new Label();
            Registrarbutton = new Button();
            Nuevobutton = new Button();
            Resumenbutton = new Button();
            Salirbutton = new Button();
            Matriculabox = new TextBox();
            NombreBox = new TextBox();
            NotaBox1 = new TextBox();
            NotaBox2 = new TextBox();
            NotaBox3 = new TextBox();
            ReprobadosText = new Label();
            PromText = new Label();
            MayorText = new Label();
            SuspendLayout();
            // 
            // texto
            // 
            texto.AutoSize = true;
            texto.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            texto.Location = new Point(26, 16);
            texto.Name = "texto";
            texto.Size = new Size(170, 20);
            texto.TabIndex = 0;
            texto.Text = "Registro de calificacion";
            // 
            // Matriculatext
            // 
            Matriculatext.AutoSize = true;
            Matriculatext.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Italic);
            Matriculatext.Location = new Point(28, 60);
            Matriculatext.Name = "Matriculatext";
            Matriculatext.Size = new Size(61, 15);
            Matriculatext.TabIndex = 1;
            Matriculatext.Text = "Matricula:";
            // 
            // NombreText
            // 
            NombreText.AutoSize = true;
            NombreText.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Italic);
            NombreText.Location = new Point(237, 60);
            NombreText.Name = "NombreText";
            NombreText.Size = new Size(55, 15);
            NombreText.TabIndex = 2;
            NombreText.Text = "Nombre:";
            // 
            // NotaText1
            // 
            NotaText1.AutoSize = true;
            NotaText1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Italic);
            NotaText1.Location = new Point(28, 102);
            NotaText1.Name = "NotaText1";
            NotaText1.Size = new Size(45, 15);
            NotaText1.TabIndex = 3;
            NotaText1.Text = "Nota 1:";
            NotaText1.Click += label4_Click;
            // 
            // NotaText2
            // 
            NotaText2.AutoSize = true;
            NotaText2.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Italic);
            NotaText2.Location = new Point(162, 102);
            NotaText2.Name = "NotaText2";
            NotaText2.Size = new Size(46, 15);
            NotaText2.TabIndex = 4;
            NotaText2.Text = "Nota 2:";
            // 
            // NotaText3
            // 
            NotaText3.AutoSize = true;
            NotaText3.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Italic);
            NotaText3.Location = new Point(306, 102);
            NotaText3.Name = "NotaText3";
            NotaText3.Size = new Size(46, 15);
            NotaText3.TabIndex = 5;
            NotaText3.Text = "Nota 3:";
            // 
            // PromedioText
            // 
            PromedioText.AutoSize = true;
            PromedioText.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Italic);
            PromedioText.Location = new Point(26, 158);
            PromedioText.Name = "PromedioText";
            PromedioText.Size = new Size(63, 15);
            PromedioText.TabIndex = 6;
            PromedioText.Text = "Promedio:";
            // 
            // EstadoText
            // 
            EstadoText.AutoSize = true;
            EstadoText.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Italic);
            EstadoText.Location = new Point(162, 158);
            EstadoText.Name = "EstadoText";
            EstadoText.Size = new Size(46, 15);
            EstadoText.TabIndex = 7;
            EstadoText.Text = "Estado:";
            // 
            // AprobadosText
            // 
            AprobadosText.AutoSize = true;
            AprobadosText.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Italic);
            AprobadosText.Location = new Point(306, 158);
            AprobadosText.Name = "AprobadosText";
            AprobadosText.Size = new Size(70, 15);
            AprobadosText.TabIndex = 8;
            AprobadosText.Text = "Aprobados:";
            AprobadosText.Click += label9_Click;
            // 
            // Registrarbutton
            // 
            Registrarbutton.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Italic);
            Registrarbutton.Location = new Point(23, 288);
            Registrarbutton.Name = "Registrarbutton";
            Registrarbutton.Size = new Size(110, 29);
            Registrarbutton.TabIndex = 9;
            Registrarbutton.Text = "Registrar";
            Registrarbutton.UseVisualStyleBackColor = true;
            // 
            // Nuevobutton
            // 
            Nuevobutton.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Italic);
            Nuevobutton.Location = new Point(139, 287);
            Nuevobutton.Name = "Nuevobutton";
            Nuevobutton.Size = new Size(105, 31);
            Nuevobutton.TabIndex = 10;
            Nuevobutton.Text = "Nuevo";
            Nuevobutton.UseVisualStyleBackColor = true;
            Nuevobutton.Click += button2_Click;
            // 
            // Resumenbutton
            // 
            Resumenbutton.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Italic);
            Resumenbutton.Location = new Point(250, 287);
            Resumenbutton.Name = "Resumenbutton";
            Resumenbutton.Size = new Size(91, 30);
            Resumenbutton.TabIndex = 11;
            Resumenbutton.Text = "Resumen";
            Resumenbutton.UseVisualStyleBackColor = true;
            Resumenbutton.Click += button3_Click;
            // 
            // Salirbutton
            // 
            Salirbutton.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Italic);
            Salirbutton.Location = new Point(447, 285);
            Salirbutton.Name = "Salirbutton";
            Salirbutton.Size = new Size(98, 32);
            Salirbutton.TabIndex = 12;
            Salirbutton.Text = "Salir";
            Salirbutton.UseVisualStyleBackColor = true;
            // 
            // Matriculabox
            // 
            Matriculabox.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Italic);
            Matriculabox.Location = new Point(94, 52);
            Matriculabox.Name = "Matriculabox";
            Matriculabox.Size = new Size(117, 24);
            Matriculabox.TabIndex = 13;
            // 
            // NombreBox
            // 
            NombreBox.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Italic);
            NombreBox.Location = new Point(297, 52);
            NombreBox.Name = "NombreBox";
            NombreBox.Size = new Size(104, 24);
            NombreBox.TabIndex = 14;
            // 
            // NotaBox1
            // 
            NotaBox1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Italic);
            NotaBox1.Location = new Point(81, 100);
            NotaBox1.Name = "NotaBox1";
            NotaBox1.Size = new Size(75, 24);
            NotaBox1.TabIndex = 15;
            // 
            // NotaBox2
            // 
            NotaBox2.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Italic);
            NotaBox2.Location = new Point(219, 101);
            NotaBox2.Name = "NotaBox2";
            NotaBox2.Size = new Size(72, 24);
            NotaBox2.TabIndex = 16;
            // 
            // NotaBox3
            // 
            NotaBox3.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Italic);
            NotaBox3.Location = new Point(357, 102);
            NotaBox3.Name = "NotaBox3";
            NotaBox3.Size = new Size(71, 24);
            NotaBox3.TabIndex = 17;
            NotaBox3.TextChanged += NotaBox3_TextChanged;
            // 
            // ReprobadosText
            // 
            ReprobadosText.AutoSize = true;
            ReprobadosText.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Italic);
            ReprobadosText.Location = new Point(306, 183);
            ReprobadosText.Name = "ReprobadosText";
            ReprobadosText.Size = new Size(75, 15);
            ReprobadosText.TabIndex = 18;
            ReprobadosText.Text = "Reprobados:";
            // 
            // PromText
            // 
            PromText.AutoSize = true;
            PromText.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Italic);
            PromText.Location = new Point(28, 202);
            PromText.Name = "PromText";
            PromText.Size = new Size(114, 15);
            PromText.TabIndex = 19;
            PromText.Text = "Promedio del curso:";
            // 
            // MayorText
            // 
            MayorText.AutoSize = true;
            MayorText.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Italic);
            MayorText.Location = new Point(28, 226);
            MayorText.Name = "MayorText";
            MayorText.Size = new Size(45, 15);
            MayorText.TabIndex = 20;
            MayorText.Text = "Mayor:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.RosyBrown;
            ClientSize = new Size(800, 450);
            Controls.Add(MayorText);
            Controls.Add(PromText);
            Controls.Add(ReprobadosText);
            Controls.Add(NotaBox3);
            Controls.Add(NotaBox2);
            Controls.Add(NotaBox1);
            Controls.Add(NombreBox);
            Controls.Add(Matriculabox);
            Controls.Add(Salirbutton);
            Controls.Add(Resumenbutton);
            Controls.Add(Nuevobutton);
            Controls.Add(Registrarbutton);
            Controls.Add(AprobadosText);
            Controls.Add(EstadoText);
            Controls.Add(PromedioText);
            Controls.Add(NotaText3);
            Controls.Add(NotaText2);
            Controls.Add(NotaText1);
            Controls.Add(NombreText);
            Controls.Add(Matriculatext);
            Controls.Add(texto);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label texto;
        private Label Matriculatext;
        private Label NombreText;
        private Label NotaText1;
        private Label NotaText2;
        private Label NotaText3;
        private Label PromedioText;
        private Label EstadoText;
        private Label AprobadosText;
        private Button Registrarbutton;
        private Button Nuevobutton;
        private Button Resumenbutton;
        private Button Salirbutton;
        private TextBox Matriculabox;
        private TextBox NombreBox;
        private TextBox NotaBox1;
        private TextBox NotaBox2;
        private TextBox NotaBox3;
        private Label ReprobadosText;
        private Label PromText;
        private Label MayorText;
    }
}
