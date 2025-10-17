using Act1U4_2423103483EDA;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

public class Nodo_Arbol
{
    public int info;
    public Nodo_Arbol Izquierdo;
    public Nodo_Arbol Derecho;
    public Nodo_Arbol Padre;
    public int altura;
    public int nivel;

    public Rectangle nodo;
    private const int Radio = 30;
    private const int DistanciaH = 80;
    private const int DistanciaV = 50;
    private int CoordenadaX;
    private int CoordenadaY;

    public bool BuscarNodo;

    public Nodo_Arbol() { BuscarNodo = false; }

    public Nodo_Arbol(int nueva_info, Nodo_Arbol izquierdo, Nodo_Arbol derecho, Nodo_Arbol padre)
    {
        info = nueva_info;
        Izquierdo = izquierdo;
        Derecho = derecho;
        Padre = padre;
        altura = 0;
        nivel = 0;
        BuscarNodo = false;
    }

    public Nodo_Arbol Insertar(int x, Nodo_Arbol t, int Level)
    {
        if (t == null)
        {
            t = new Nodo_Arbol(x, null, null, null);
            t.nivel = Level;
            t.altura = 0;
            return t;
        }
        else if (x < t.info)
        {
            Level++;
            t.Izquierdo = Insertar(x, t.Izquierdo, Level);
            if (t.Izquierdo != null) t.Izquierdo.Padre = t;
        }
        else if (x > t.info)
        {
            Level++;
            t.Derecho = Insertar(x, t.Derecho, Level);
            if (t.Derecho != null) t.Derecho.Padre = t;
        }
        else
        {
            MessageBox.Show("Dato existente en el Árbol", "Error de Ingreso", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        int altIzq = Alturas(t.Izquierdo);
        int altDer = Alturas(t.Derecho);
        t.altura = (altIzq > altDer ? altIzq : altDer) + 1;

        return t;
    }

    public bool Eliminar(int x, ref Nodo_Arbol t)
    {
        if (t == null)
            return false;

        if (x < t.info)
            return Eliminar(x, ref t.Izquierdo);
        else if (x > t.info)
            return Eliminar(x, ref t.Derecho);
        else
        {
            Nodo_Arbol NodoEliminar = t;

            if (NodoEliminar.Derecho == null)
                t = NodoEliminar.Izquierdo;
            else if (NodoEliminar.Izquierdo == null)
                t = NodoEliminar.Derecho;
            else
            {
                int altIzq = Alturas(t.Izquierdo);
                int altDer = Alturas(t.Derecho);

                if (altIzq >= altDer)
                {
                    Nodo_Arbol AuxiliarNodo = null;
                    Nodo_Arbol Auxiliar = t.Izquierdo;
                    bool bandera = false;

                    while (Auxiliar.Derecho != null)
                    {
                        AuxiliarNodo = Auxiliar;
                        Auxiliar = Auxiliar.Derecho;
                        bandera = true;
                    }

                    t.info = Auxiliar.info;
                    NodoEliminar = Auxiliar;

                    if (bandera)
                        AuxiliarNodo.Derecho = Auxiliar.Izquierdo;
                    else
                        t.Izquierdo = Auxiliar.Izquierdo;
                }
                else
                {
                    Nodo_Arbol AuxiliarNodo = null;
                    Nodo_Arbol Auxiliar = t.Derecho;
                    bool bandera = false;

                    while (Auxiliar.Izquierdo != null)
                    {
                        AuxiliarNodo = Auxiliar;
                        Auxiliar = Auxiliar.Izquierdo;
                        bandera = true;
                    }

                    t.info = Auxiliar.info;
                    NodoEliminar = Auxiliar;

                    if (bandera)
                        AuxiliarNodo.Izquierdo = Auxiliar.Derecho;
                    else
                        t.Derecho = Auxiliar.Derecho;
                }
            }

            return true;
        }
    }

    private static int Alturas(Nodo_Arbol t) => t == null ? -1 : t.altura;

    public void LimpiarBusqueda()
    {
        BuscarNodo = false;
        if (Izquierdo != null) Izquierdo.LimpiarBusqueda();
        if (Derecho != null) Derecho.LimpiarBusqueda();
    }

    public int BuscarNivel(int x, int nivelActual, bool colorear = true)
    {
        if (Izquierdo != null) Izquierdo.BuscarNodo = false;
        if (Derecho != null) Derecho.BuscarNodo = false;

        if (x == info)
        {
            if (colorear)
                BuscarNodo = true;
            return nivelActual;
        }
        else if (x < info && Izquierdo != null)
            return Izquierdo.BuscarNivel(x, nivelActual + 1, colorear);
        else if (x > info && Derecho != null)
            return Derecho.BuscarNivel(x, nivelActual + 1, colorear);
        else
            return -1;
    }


    public void PosicionNodo(ref int xmin, int ymin)
    {
        int aux1, aux2;
        CoordenadaY = (int)(ymin + Radio / 2);
        if (Izquierdo != null)
            Izquierdo.PosicionNodo(ref xmin, ymin + Radio + DistanciaV);
        if ((Izquierdo != null) && (Derecho != null))
            xmin += DistanciaH;
        if (Derecho != null)
            Derecho.PosicionNodo(ref xmin, ymin + Radio + DistanciaV);
        if (Izquierdo != null && Derecho != null)
        {
            CoordenadaX = (int)((Izquierdo.CoordenadaX + Derecho.CoordenadaX) / 2);
        }
        else
        {
            if (Izquierdo != null)
            {
                aux1 = Izquierdo.CoordenadaX;
                Izquierdo.CoordenadaX = CoordenadaX - DistanciaH;
                CoordenadaX = aux1;
            }
            else if (Derecho != null)
            {
                aux2 = Derecho.CoordenadaX;
                Derecho.CoordenadaX = CoordenadaX + DistanciaH;
                CoordenadaX = aux2;
            }
            else
            {
                CoordenadaX = (int)(xmin + Radio / 2);
                xmin += Radio;
            }
        }
    }
    public int NivelNodo(int x, int nivelActual = 0)
    {
        if (x == info)
            return nivelActual;
        else if (x < info && Izquierdo != null)
            return Izquierdo.NivelNodo(x, nivelActual + 1);
        else if (x > info && Derecho != null)
            return Derecho.NivelNodo(x, nivelActual + 1);
        else
            return -1;
    }


    public void DibujarRamas(Graphics grafo, Pen Lapiz)
    {
        if (Izquierdo != null)
        {
            grafo.DrawLine(Lapiz, CoordenadaX, CoordenadaY, Izquierdo.CoordenadaX, Izquierdo.CoordenadaY);
            Izquierdo.DibujarRamas(grafo, Lapiz);
        }
        if (Derecho != null)
        {
            grafo.DrawLine(Lapiz, CoordenadaX, CoordenadaY, Derecho.CoordenadaX, Derecho.CoordenadaY);
            Derecho.DibujarRamas(grafo, Lapiz);
        }
    }

    public void DibujarNodo(Graphics grafo, Font fuente, Brush Relleno, Brush RellenoFuente, Pen Lapiz, Brush encuentro)
    {
        Brush rellenoNodo = BuscarNodo ? Brushes.MediumOrchid : Relleno;
        Rectangle rect = new Rectangle((int)(CoordenadaX - Radio / 2), (int)(CoordenadaY - Radio / 2), Radio, Radio);
        grafo.FillEllipse(rellenoNodo, rect);
        grafo.DrawEllipse(Lapiz, rect);

        StringFormat formato = new StringFormat
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center
        };
        grafo.DrawString(info.ToString(), fuente, RellenoFuente, CoordenadaX, CoordenadaY, formato);

        if (Izquierdo != null)
            Izquierdo.DibujarNodo(grafo, fuente, Relleno, RellenoFuente, Lapiz, encuentro);
        if (Derecho != null)
            Derecho.DibujarNodo(grafo, fuente, Relleno, RellenoFuente, Lapiz, encuentro);
    }
    public void colorear(Graphics grafo, Font fuente, Brush Relleno, Brush RellenoFuerte, Pen Lapiz)
    {
        Rectangle rect = new Rectangle((int)(CoordenadaX - Radio / 2), (int)(CoordenadaY - Radio / 2), Radio, Radio);
        grafo.FillEllipse(Relleno, rect);
        grafo.DrawEllipse(Lapiz, rect);

        StringFormat formato = new StringFormat();

        formato.Alignment = StringAlignment.Center;
        formato.LineAlignment = StringAlignment.Center;
        grafo.DrawString(info.ToString(), fuente, RellenoFuerte, CoordenadaX, CoordenadaY, formato);
    }
    public int Altura()
    {
        int alturaIzquierda = Izquierdo != null ? Izquierdo.Altura() : 0;
        int alturaDerecha = Derecho != null ? Derecho.Altura() : 0;

        return 1 + Math.Max(alturaIzquierda, alturaDerecha);
    }

    public int ContarNodos()
    {
        int contarNodos = 1; 
        if (Izquierdo != null)
            contarNodos += Izquierdo.ContarNodos();
        if (Derecho != null)
            contarNodos += Derecho.ContarNodos();

        return contarNodos;
    }

    public int SumarValores()
    {
        int suma = info; // valor de este nodo
        if (Izquierdo != null)
            suma += Izquierdo.SumarValores();
        if (Derecho != null)
            suma += Derecho.SumarValores(); // ← CORREGIDO: se suma, no se resta

        return suma;
    }
}