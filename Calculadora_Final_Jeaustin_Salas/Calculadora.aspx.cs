using System;
using System.Web.UI;
using Calculadora_Final_Jeaustin_Salas.Clases;

namespace Calculadora_Final_Jeaustin_Salas
{
    public partial class WebForm1 : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        // Validar dos numeros
        private bool ValidarDosNumeros(out double n1, out double n2)
        {
            bool numero1 = double.TryParse(txtNumero1.Text, out n1);
            bool numero2 = double.TryParse(txtNumero2.Text, out n2);

            return numero1 && numero2;
        }

        // Validar un numero
        private bool ValidarUnNumero(out double n)
        {
            return double.TryParse(txtNumero1.Text, out n);
        }

        protected void btnSumar_Click(object sender, EventArgs e)
        {
            double n1, n2;

            if (ValidarDosNumeros(out n1, out n2))
            {
                Suma suma = new Suma();
                txtResultado.Text = suma.Calcular(n1, n2).ToString();
            }
            else
            {
                txtResultado.Text = "Ingrese numeros validos";
            }
        }

        protected void btnRestar_Click(object sender, EventArgs e)
        {
            double n1, n2;

            if (ValidarDosNumeros(out n1, out n2))
            {
                Resta resta = new Resta();
                txtResultado.Text = resta.Calcular(n1, n2).ToString();
            }
            else
            {
                txtResultado.Text = "Ingrese numeros validos";
            }
        }

        protected void btnMultiplicar_Click(object sender, EventArgs e)
        {
            double n1, n2;

            if (ValidarDosNumeros(out n1, out n2))
            {
                Multiplicacion multiplicacion = new Multiplicacion();
                txtResultado.Text = multiplicacion.Calcular(n1, n2).ToString();
            }
            else
            {
                txtResultado.Text = "Ingrese numeros validos";
            }
        }

        protected void btnDividir_Click(object sender, EventArgs e)
        {
            double n1, n2;

            if (ValidarDosNumeros(out n1, out n2))
            {
                if (n2 == 0)
                {
                    txtResultado.Text = "No se puede dividir entre cero";
                    return;
                }

                Division division = new Division();
                txtResultado.Text = division.Calcular(n1, n2).ToString();
            }
            else
            {
                txtResultado.Text = "Ingrese numeros validos";
            }
        }

        protected void btnPotencia2_Click(object sender, EventArgs e)
        {
            double n;

            if (ValidarUnNumero(out n))
            {
                Potencia2 potencia = new Potencia2();
                txtResultado.Text = potencia.Calcular(n).ToString();
            }
            else
            {
                txtResultado.Text = "Ingrese un numero";
            }
        }

        protected void btnPotencia3_Click(object sender, EventArgs e)
        {
            double n;

            if (ValidarUnNumero(out n))
            {
                Potencia3 potencia = new Potencia3();
                txtResultado.Text = potencia.Calcular(n).ToString();
            }
            else
            {
                txtResultado.Text = "Ingrese un numero";
            }
        }

        protected void btnRaiz_Click(object sender, EventArgs e)
        {
            double n;

            if (ValidarUnNumero(out n))
            {
                if (n < 0)
                {
                    txtResultado.Text = "No existe raiz cuadrada de numeros negativos";
                    return;
                }

                RaizCuadrada raiz = new RaizCuadrada();
                txtResultado.Text = raiz.Calcular(n).ToString();
            }
            else
            {
                txtResultado.Text = "Ingrese un numero";
            }
        }

        protected void btnFactorial_Click(object sender, EventArgs e)
        {
            int n;

            if (int.TryParse(txtNumero1.Text, out n) && n >= 0)
            {
                Factorial factorial = new Factorial();
                txtResultado.Text = factorial.Calcular(n).ToString();
            }
            else
            {
                txtResultado.Text = "Ingrese un entero positivo";
            }
        }

        protected void btnFibonacci_Click(object sender, EventArgs e)
        {
            int n;

            if (int.TryParse(txtNumero1.Text, out n) && n > 0)
            {
                Fibonacci fibonacci = new Fibonacci();
                txtResultado.Text = fibonacci.Calcular(n);
            }
            else
            {
                txtResultado.Text = "Ingrese un entero mayor que cero";
            }
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNumero1.Text = "";
            txtNumero2.Text = "";
            txtResultado.Text = "";
        }
    }
}