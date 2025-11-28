using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArbolBinario
{
    public class FuncionArbolB
    {
        public Nodo Raiz;

        public FuncionArbolB()
        {
            Raiz = null;
        }

        // Insertar el dato en el árbol
        public void Insertar(int valor)
        {
            Raiz = InsertarNodo(Raiz, valor);
        }

        private Nodo InsertarNodo(Nodo nodo, int valor)
        {
            if (nodo == null)
                return new Nodo(valor);

            if (valor < nodo.Valor)
                nodo.Izquierdo = InsertarNodo(nodo.Izquierdo, valor);
            else if (valor > nodo.Valor)
                nodo.Derecho = InsertarNodo(nodo.Derecho, valor);

            return nodo;
        }

        // Busca un valor en el árbol
        public bool Buscar(int valor)
        {
            return BuscarNodo(Raiz, valor);
        }

        private bool BuscarNodo(Nodo nodo, int valor)
        {
            if (nodo == null)
                return false;

            if (valor == nodo.Valor)
                return true;
            else if (valor < nodo.Valor)
                return BuscarNodo(nodo.Izquierdo, valor);
            else
                return BuscarNodo(nodo.Derecho, valor);
        }

        // Se realiza la forma de recorrer un arbol con el metodo InOrden
        public string InOrden()
        {
            return InOrdenRec(Raiz);
        }

        private string InOrdenRec(Nodo nodo)
        {
            if (nodo == null)
                return "";

            return InOrdenRec(nodo.Izquierdo) + nodo.Valor + " - " + InOrdenRec(nodo.Derecho);
        }

        // Contar la nodos que estan hojas(ultimos nodos o los que no apuntan a otro nodo)
        public int ContarHojas()
        {
            return ContarHojasRec(Raiz);
        }

        private int ContarHojasRec(Nodo nodo)
        {
            if (nodo == null)
                return 0;

            if (nodo.Izquierdo == null && nodo.Derecho == null)
                return 1;

            return ContarHojasRec(nodo.Izquierdo) + ContarHojasRec(nodo.Derecho);
        }

        // Recorrido de los nodos por niveles usando el metodo de cola
        public string RecorridoPorNiveles()
        {
            if (Raiz == null)
                return "";

            Queue<Nodo> cola = new Queue<Nodo>();
            cola.Enqueue(Raiz);

            string resultado = "";

            while (cola.Count > 0)
            {
                Nodo temp = cola.Dequeue();
                resultado += temp.Valor + " - ";

                if (temp.Izquierdo != null)
                    cola.Enqueue(temp.Izquierdo);

                if (temp.Derecho != null)
                    cola.Enqueue(temp.Derecho);
            }

            return resultado;
        }

        // Calcular altura de los nodos del arbol
        public int Altura()
        {
            return AlturaRec(Raiz);
        }

        private int AlturaRec(Nodo nodo)
        {
            if (nodo == null)
                return 0;

            int alturaIzq = AlturaRec(nodo.Izquierdo);
            int alturaDer = AlturaRec(nodo.Derecho);

            return Math.Max(alturaIzq, alturaDer) + 1;
        }
    }
}