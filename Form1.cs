using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Act1U4_2423103483EDA
{
    public partial class Form1 : Form
    {
        Arbol_Binario mi_Arbol = new Arbol_Binario(null);
        Graphics g;

        public Form1()
        {
            InitializeComponent();
        }

        private void ActualizarDatos() // Muestra en los label la cantidad, la altura, y la suma de todos los nodos
        {
            if (mi_Arbol.Raiz != null)
            {
                lblAltura.Text = "Altura del arbol: " + mi_Arbol.Raiz.Altura();
                lblCantidadNodos.Text = "Cantidad de nodos : " + mi_Arbol.Raiz.ContarNodos();
                lblSumaNodos.Text = "Suma de nodos : " + mi_Arbol.Raiz.SumarValores();
            }
            else
            {
                lblAltura.Text = "Altura del arbol --- ";
                lblSumaNodos.Text = "Suma de nodos --- ";
                lblCantidadNodos.Text = "Cantidad de nodos --- ";
            }

        }

        private void btnGuardar_Click(object sender, EventArgs e) //Imprime el nodo guardandolo y plasmandolo en el arbol 
        {
            if (txtDato.Text == "")
            {
                MessageBox.Show("Debes ingresar un valor primero", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int Dato;

            try
            {
                Dato = int.Parse(txtDato.Text);
            }
            catch (FormatException) // atrapa la excepcion si el usuario ingresa alguna letra o simbolo
            {
                MessageBox.Show("Solo puedes ingresar numeros", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtDato.Clear();
                txtDato.Focus();
                return;
            }

            if (rdInsertar.Checked) //Inerta el nodo para dibujar el arbol
            {
                mi_Arbol.Insertar(Dato);
                MessageBox.Show("Nodo insertado correctamente", "Insertar", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (rdEliminar.Checked) //(MODIFICADO) Elimina el nodo insertado en el arbol "Le modifique poniendole en booleano en vez de void
            {
                bool eliminado = mi_Arbol.Eliminar(Dato); //Modificado

                if (eliminado)
                    MessageBox.Show("Nodo eliminado correctamente", "Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("Nodo no existente en el Árbol", "Error de eliminación", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            else if (rdBuscar.Checked)
            {
                int nivel = mi_Arbol.Buscar(Dato); // muestra si el nodo se encuentra y luego lo colorea (en caso de que si lo encuentre)
                Refresh();

                if (nivel != +1)
                    MessageBox.Show($"Nodo {Dato} encontrado dentro del arbol.", "Buscar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("Nodo no encontrado en el árbol.", "Buscar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (rdProfundidad.Checked)
            {
                int nivel = mi_Arbol.Profundidad(Dato); // muestra el nivel en el que se encuentra el nodo del arbol
                if (nivel != +1)
                    MessageBox.Show($"El nodo {Dato} está en el nivel {nivel + 1} del árbol.", "Profundidad", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("Nodo no encontrado en el árbol.", "Profundidad", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            txtDato.Clear();
            txtDato.Focus();
            Refresh();

            ActualizarDatos(); // Imprime la informacion de los label
        }
    
    
        

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close(); // cierra el programa
        }

        private void Form1_Paint_1(object sender, PaintEventArgs e)
        {
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g = e.Graphics;
            mi_Arbol.DibujarArbol(g, this.Font, Brushes.MediumPurple, Brushes.White, Pens.Black, Brushes.White);

        }

        private void btnAcercaDe_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Programa hecho por : Noe Isaias Montoya Cepeda \n --------------------- \n Version 1.0 \n --------------------- \n Estructura de Datos", "Acerca de ", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
    
}


    

