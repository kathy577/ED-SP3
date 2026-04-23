using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ED_SP3
{
    public partial class Form1 : Form

    {
        Pila principal = new Pila();
        Pila pilaA = new Pila();
        Pila pilaB = new Pila();    


        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbCategoria.SelectedIndex = 0;
            txtExpediente.Focus();  
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            Nodo nuevo = new Nodo ();   
            nuevo.CodigoExpediente = int.Parse(txtExpediente.Text);
            nuevo.Categoria = cmbCategoria.Text;

            principal.Agregar(nuevo);

            MostrarExpediente();
            txtExpediente.Text = "";
            txtExpediente.Focus ();

            
       
        }
   
        private void MostrarExpediente()
        {
            int cantidad = 0;
            
            grExpedientes.Rows.Clear();
            List<Nodo> nodos = principal.Listar();
                foreach (Nodo n in nodos)
                {
                   grExpedientes.Rows.Add(n.CodigoExpediente.ToString() , n.Categoria);
                        cantidad++;
                }
                     if (cantidad < 5 )
                     {
                          DistribuirExpediente();
                     }

        }

        private void DistribuirExpediente()
        {
            pilaA = new Pila();
            pilaB = new Pila();

            List<Nodo> nodos = principal.Listar();
            foreach (Nodo n in nodos)

           
            {
                if (n.Categoria == "A")
                    pilaA.Agregar(n);
                else if (n.Categoria == "B")
                    pilaB.Agregar(n);

                
            }


            MostrarExpedienteA();
            MostrarExpedienteB();

        }


        private void MostrarExpedienteA()
        {
            grExpedientesA.Rows.Clear();
            List<Nodo> nodosA = pilaA.Listar();
                foreach (Nodo n in nodosA)
                {
                grExpedientesA.Rows.Add(n.CodigoExpediente , n.Categoria);
                }


        }

        private void MostrarExpedienteB()
        {
            grExpedientesB.Rows.Clear();
            List<Nodo> nodosB = pilaB.Listar();
            foreach (Nodo n in nodosB)
            {
                grExpedientesB.Rows.Add(n.CodigoExpediente , n.Categoria);
            }

        }


        private void btnQuitar_Click(object sender, EventArgs e)
        {
            principal.Eliminar();
            MostrarExpediente();
        }

        private void grExpedientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
