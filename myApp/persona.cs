using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace myApp
{
    internal class persona
    {
        public int Numero { get; set; }
        public string Nombree { get; set; }
        public string Telefono { get; set; }

        public persona( string Nombree, string Telefono, int Numero) 
        {
            this.Numero = Numero;
            this.Telefono = Telefono;
            this.Nombree = Nombree;
        }

    }
}
