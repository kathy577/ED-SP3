using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ED_SP3
{
    internal class Nodo
    {
        public int CodigoExpediente { get; set; }    
        public string Categoria  { get; set; }
        public Nodo Anterior { get; set; }

        public Nodo()
        {
            CodigoExpediente = 0;
            Categoria = "";
            Anterior = null;
        }
    }
}
