using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace calculadorq_2
{
    internal class calculadora
    {
        public int numero1;
        public int numero2;

        public calculadora(int A, int B)
        {
            this.numero1 = A;
            this.numero2 = B;
        }
        public int suma()
        {


            int resultado = this.numero1 + this.numero2;


            Console.WriteLine($"la suma de {numero1} + {numero2} es : {resultado}");
           

            return resultado;
        }

        public static void Main(string[] args)
        {

            calculadora SUMA1 = new calculadora(10,50);
          int ResultadoDeLaSuma= SUMA1.suma();

            Console.WriteLine($"el resultado de la operacion es :{ResultadoDeLaSuma}");

        }
    }
}