namespace Calculadora_Final_Jeaustin_Salas.Clases
{
    public class Fibonacci
    {
        public string Calcular(int cantidad)
        {
            int a = 0;
            int b = 1;
            string serie = "";

            for (int i = 0; i < cantidad; i++)
            {
                serie += a + " ";

                int c = a + b;
                a = b;
                b = c;
            }

            return serie;
        }
    }
}