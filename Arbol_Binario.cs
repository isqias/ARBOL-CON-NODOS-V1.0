using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Act1U4_2423103483EDA
{
    using System;
    using System.Drawing;
    using System.Threading;
    using System.Windows.Forms;

    public class Arbol_Binario
    {
        public Nodo_Arbol Raiz;

        public Arbol_Binario() { Raiz = null; }
        public Arbol_Binario(Nodo_Arbol nueva_raiz) { Raiz = nueva_raiz; }

        public int AlturaArbol() //Calcula la altura del arbol
        {
            return Raiz != null ? Raiz.Altura() - 1 : 0; 
        }

        public int TotalNodos() //Calcula el total de los nodos dentro del arbol
        {
            return Raiz != null ? Raiz.ContarNodos() : 0;
        }

        public int SumaTotal() // Calcula la suma total de los nodos de todo el arbol en general
        {
            return Raiz != null ? Raiz.SumarValores() : 0;
        }

        public void Insertar(int x) //inserta los valores del arbol
        {
            if (Raiz == null)
            {
                Raiz = new Nodo_Arbol(x, null, null, null);
                Raiz.nivel = 0;
            }
            else
            {
                Raiz = Raiz.Insertar(x, Raiz, Raiz.nivel);
            }
        }

        public bool Eliminar(int x) // Elimina un nodo del arbol
        {
            if (Raiz == null) return false;
            return Raiz.Eliminar(x, ref Raiz);
        }

        public int Buscar(int x, bool colorear = true) // Busca el nodo y lo colorea
        {
            if (Raiz == null) return -1;
            Raiz.LimpiarBusqueda();
            return Raiz.BuscarNivel(x, 0, colorear);
        }
        public int Profundidad(int x) //Muestra el nivel del nodo
        {
            if (Raiz == null) return -1;
            return Raiz.NivelNodo(x);
        }

        public void DibujarArbol(Graphics grafo, Font fuente, Brush Relleno, Brush RellenoFuente, Pen Lapiz, Brush encuentro)
        {
            int x = 400, y = 75;
            if (Raiz == null) return;
            Raiz.PosicionNodo(ref x, y);
            Raiz.DibujarRamas(grafo, Lapiz);
            Raiz.DibujarNodo(grafo, fuente, Relleno, RellenoFuente, Lapiz, encuentro);
        }
        public void colorear(Graphics grafo, Font fuente, Brush Relleno, Brush RellenoFuerte, Pen Lapiz, Nodo_Arbol Raiz, bool post, bool inor, bool preor)
        {
            Brush entorno = Brushes.Black;
            if (inor == true)
            {
                if (Raiz != null)
                {
                    colorear(grafo, fuente, Relleno, RellenoFuerte, Lapiz, Raiz.Izquierdo, post, inor, preor);
                    Raiz.colorear(grafo, fuente, entorno, RellenoFuerte, Lapiz);
                    Thread.Sleep(1000);
                    Raiz.colorear(grafo, fuente, Relleno, RellenoFuerte, Lapiz);
                    colorear(grafo, fuente, Relleno, RellenoFuerte, Lapiz, Raiz.Derecho, post, inor, preor);

                }
            }
            else if (preor == true)
            { 
            if (Raiz != null)
                {
                    Raiz.colorear(grafo, fuente, entorno, RellenoFuerte, Lapiz);
                    Thread.Sleep(2000);
                    Raiz.colorear(grafo, fuente, Relleno, RellenoFuerte, Lapiz);
                    colorear(grafo, fuente, Relleno, RellenoFuerte, Lapiz, Raiz.Izquierdo, post, inor, preor);
                }
            }

        }

    }
}

