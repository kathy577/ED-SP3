using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ED_SP3
{
    internal class Pila
    {
        public Nodo Primero { get; set; } // Base
        public Nodo Ultimo { get; set; }  // Tope

        public Pila()
        {
            Primero = null;
            Ultimo = null;
        }

        public void Agregar(Nodo nodo)
        {
            if (Ultimo == null)
            {
                Ultimo = nodo;
                nodo.Anterior = null;
            }
            else
            {
                nodo.Anterior = Ultimo;
                Ultimo = nodo;
            }
        }

        public Nodo Eliminar()
        {
            Nodo eliminado = Ultimo;
            if (Ultimo != null)
            {
                Ultimo = Ultimo.Anterior;
                if(Ultimo == null)
                {
                    Primero = null;
                }
            }
            return eliminado;
        }

        public List<Nodo> Listar()
        {
            List<Nodo> lista = new List<Nodo>();
            Nodo nodo = Ultimo;
            while (nodo != null) {
                lista.Add (nodo);
                nodo = nodo.Anterior;
            }
            return lista;
        }

        public Nodo Buscar(int CodigoExpediente)
        {
            return null;
        }

    }
}
