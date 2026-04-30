using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1
{
    internal class Payloads
    {
        static public int count = 0;
        public struct Product
        {
            public string Name;
            public double Price;
            public string Fornecedor;
            public double Tamanho;
            public string Cor;
            public int Id;
        }
    }
}
