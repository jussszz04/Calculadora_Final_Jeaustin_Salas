namespace Calculadora_Final_Jeaustin_Salas.Clases
{
    public class Factorial
    {
        public long Calcular(int numero)
        {
            long resultado = 1;

            for (int i = 1; i <= numero; i++)
            {
                resultado *= i;
            }

            return resultado;
        }
    }
}