
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Registro_Calificacion_KerenG
{
    public partial class Form1 : Form
    {
        ErrorProvider error = new ErrorProvider();

        int aprobados = 0;
        int reprobados = 0;
        int estudiantes = 0;

        double sumaPromedios = 0;
        double promedioMayor = 0;

      
        List<string> listaEstudiantes = new List<string>();

        public Form1()
        {
            InitializeComponent();

            error.ContainerControl = this;
            error.BlinkStyle = ErrorBlinkStyle.NeverBlink;

         
            Registrarbutton.Click -= Registrarbutton_Click;
            Registrarbutton.Click += Registrarbutton_Click;

            Nuevobutton.Click -= button2_Click;
            Nuevobutton.Click += button2_Click;

            Resumenbutton.Click -= button3_Click;
            Resumenbutton.Click += button3_Click;

            Salirbutton.Click -= Salirbutton_Click;
            Salirbutton.Click += Salirbutton_Click;
        }

       
        private void Registrarbutton_Click(object sender, EventArgs e)
        {
            error.Clear();

            bool valido = true;

            double nota1 = 0;
            double nota2 = 0;
            double nota3 = 0;

            if (Matriculabox.Text.Trim() == "")
            {
                error.SetError(Matriculabox, "Ingrese la matricula");
                valido = false;
            }

          
            if (NombreBox.Text.Trim() == "")
            {
                error.SetError(NombreBox, "Ingrese el nombre");
                valido = false;
            }
            else
            {
                for (int i = 0; i < NombreBox.Text.Length; i++)
                {
                    if (!char.IsLetter(NombreBox.Text[i]) &&
                        !char.IsWhiteSpace(NombreBox.Text[i]))
                    {
                        error.SetError(NombreBox,
                            "El nombre no puede tener numeros ni simbolos");

                        valido = false;
                        break;
                    }
                }
            }

            
            try
            {
                nota1 = Convert.ToDouble(NotaBox1.Text);

                if (nota1 < 0 || nota1 > 100)
                {
                    error.SetError(NotaBox1,
                        "La nota debe estar entre 0 y 100");

                    valido = false;
                }
            }
            catch
            {
                error.SetError(NotaBox1, "Ingrese una nota numerica");
                valido = false;
            }

         
            try
            {
                nota2 = Convert.ToDouble(NotaBox2.Text);

                if (nota2 < 0 || nota2 > 100)
                {
                    error.SetError(NotaBox2,
                        "La nota debe estar entre 0 y 100");

                    valido = false;
                }
            }
            catch
            {
                error.SetError(NotaBox2, "Ingrese una nota numerica");
                valido = false;
            }

          
            try
            {
                nota3 = Convert.ToDouble(NotaBox3.Text);

                if (nota3 < 0 || nota3 > 100)
                {
                    error.SetError(NotaBox3,
                        "La nota debe estar entre 0 y 100");

                    valido = false;
                }
            }
            catch
            {
                error.SetError(NotaBox3, "Ingrese una nota numerica");
                valido = false;
            }

          
            if (valido == false)
            {
                MessageBox.Show("Revise los campos señalados.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

          
            double promedio = (nota1 + nota2 + nota3) / 3;

            PromedioText.Text = "Promedio: " + promedio.ToString("F2");

            string estado;

           
            if (promedio >= 70)
            {
                EstadoText.Text = "Estado: Aprobado";

                estado = "Aprobado";

                aprobados++;
            }
            else
            {
                EstadoText.Text = "Estado: Reprobado";

                estado = "Reprobado";

                reprobados++;

             
                MessageBox.Show(
                    "El estudiante tiene un promedio menor de 70.",
                    "Advertencia",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

         
            string registro = "Matricula: " + Matriculabox.Text +
                             "\nNombre: " + NombreBox.Text +
                             "\nNota 1: " + nota1 +
                             "\nNota 2: " + nota2 +
                             "\nNota 3: " + nota3 +
                             "\nPromedio: " + promedio.ToString("F2") +
                             "\nEstado: " + estado;

            listaEstudiantes.Add(registro);

          
            estudiantes++;

            AprobadosText.Text = "Aprobados: " + aprobados;
            ReprobadosText.Text = "Reprobados: " + reprobados;

            sumaPromedios = sumaPromedios + promedio;

            double promedioCurso = sumaPromedios / estudiantes;

            PromText.Text = "Promedio del curso: " +
                            promedioCurso.ToString("F2");

          
            if (estudiantes == 1 || promedio > promedioMayor)
            {
                promedioMayor = promedio;
            }

            MayorText.Text = "Mayor: " + promedioMayor.ToString("F2");
        }

  
        private void button2_Click(object sender, EventArgs e)
        {
            Matriculabox.Clear();
            NombreBox.Clear();
            NotaBox1.Clear();
            NotaBox2.Clear();
            NotaBox3.Clear();

            PromedioText.Text = "Promedio:";
            EstadoText.Text = "Estado:";

            error.Clear();

            Matriculabox.Focus();
        }

        
        private void button3_Click(object sender, EventArgs e)
        {
            if (estudiantes == 0)
            {
                MessageBox.Show(
                    "No hay estudiantes registrados.",
                    "Advertencia",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            else
            {
                double promedioCurso = sumaPromedios / estudiantes;

                string mensaje = "RESUMEN DEL CURSO\n\n";

                mensaje += "Total de estudiantes: " + estudiantes + "\n";
                mensaje += "Aprobados: " + aprobados + "\n";
                mensaje += "Reprobados: " + reprobados + "\n";

                mensaje += "Promedio del curso: " +
                           promedioCurso.ToString("F2") + "\n";

                mensaje += "Promedio mayor: " +
                           promedioMayor.ToString("F2");

                mensaje += "\n\nREGISTRO DE ESTUDIANTES\n\n";

                for (int i = 0; i < listaEstudiantes.Count; i++)
                {
                    mensaje += "Estudiante " + (i + 1) + "\n";
                    mensaje += listaEstudiantes[i] + "\n\n";
                }

            
                MessageBox.Show(
                    mensaje,
                    "Resumen del curso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

      
        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void NotaBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void Salirbutton_Click(object sender, EventArgs e)
        {
          
            DialogResult respuesta;

            respuesta = MessageBox.Show(
                "¿Esta seguro que desea salir?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
