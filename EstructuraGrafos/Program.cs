using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstructuraGrafos
{
    //Programa Arbol Binario
    using System;
    using System.Security.Cryptography;

    using System;

    class Nodo
    {
        public int valor;
        public Nodo izquierdo;
        public Nodo derecho;

        public Nodo(int valor)
        {
            this.valor = valor;
            izquierdo = null;
            derecho = null;
        }
    }

    class ArbolBinario
    {
        public Nodo raiz;

        public ArbolBinario()
        {
            raiz = null;
        }

        // ============================================================
        // =============== PARTE 1: CREAR Y CONTAR NODOS ==============
        // ============================================================

        // Inserta nodos según elección del usuario (manual)
        public Nodo InsertarNodo(Nodo nodo, int valor)
        {
            if (nodo == null)
            {
                nodo = new Nodo(valor);
                return nodo;
            }

            Console.Write($"¿Insertar {valor} a la izquierda (I) o derecha (D) de {nodo.valor}? ");
            char opcion = Char.ToUpper(Console.ReadKey().KeyChar);
            Console.WriteLine();

            if (opcion == 'I')
                nodo.izquierdo = InsertarNodo(nodo.izquierdo, valor);
            else
                nodo.derecho = InsertarNodo(nodo.derecho, valor);

            return nodo;
        }

        // Recorrido Preorden (Raíz - Izquierda - Derecha)
        public void Preorden(Nodo nodo)
        {
            if (nodo != null)
            {
                Console.Write(nodo.valor + " ");
                Preorden(nodo.izquierdo);
                Preorden(nodo.derecho);
            }
        }

        // Función recursiva para contar nodos
        public int ContarNodos(Nodo nodo)
        {
            if (nodo == null)
                return 0;
            else
                return 1 + ContarNodos(nodo.izquierdo) + ContarNodos(nodo.derecho);
        }

        // ============================================================
        // =============== PARTE 2: ÁRBOL ESPEJO Y RECORRIDOS =========
        // ============================================================

        // Recorridos clásicos
        public void Inorden(Nodo nodo)
        {
            if (nodo != null)
            {
                Inorden(nodo.izquierdo);
                Console.Write(nodo.valor + " ");
                Inorden(nodo.derecho);
            }
        }

        public void Postorden(Nodo nodo)
        {
            if (nodo != null)
            {
                Postorden(nodo.izquierdo);
                Postorden(nodo.derecho);
                Console.Write(nodo.valor + " ");
            }
        }

        // Genera el árbol espejo (reflejo)
        public Nodo Espejo(Nodo nodo)
        {
            if (nodo == null)
                return null;

            Nodo espejo = new Nodo(nodo.valor);

            // Se invierten los subárboles
            espejo.izquierdo = Espejo(nodo.derecho);
            espejo.derecho = Espejo(nodo.izquierdo);

            return espejo;
        }
    }

    class Program
    {
        static void Main()
        {
            ArbolBinario arbol = new ArbolBinario();

            Console.WriteLine("=========================================");
            Console.WriteLine("=== PARTE 1: CREAR ÁRBOL Y CONTAR NODOS =");
            Console.WriteLine("=========================================\n");

            Console.Write("Ingrese la cantidad de nodos del árbol: ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                Console.Write($"Ingrese el valor del nodo {i + 1}: ");
                int valor = int.Parse(Console.ReadLine());
                arbol.raiz = arbol.InsertarNodo(arbol.raiz, valor);
            }

            Console.WriteLine("\nRecorrido en Preorden del árbol original:");
            arbol.Preorden(arbol.raiz);

            int total = arbol.ContarNodos(arbol.raiz);
            Console.WriteLine($"\n\nNúmero total de nodos del árbol: {total}");

            // ============================================================
            // PARTE 2: Crear espejo e imprimir en tres recorridos
            // ============================================================

            Console.WriteLine("\n\n=========================================");
            Console.WriteLine("=== PARTE 2: ÁRBOL ESPEJO Y RECORRIDOS ===");
            Console.WriteLine("=========================================\n");

            Nodo espejo = arbol.Espejo(arbol.raiz);

            Console.WriteLine("Recorrido Inorden del árbol espejo:");
            arbol.Inorden(espejo);
            Console.WriteLine();

            Console.WriteLine("Recorrido Preorden del árbol espejo:");
            arbol.Preorden(espejo);
            Console.WriteLine();

            Console.WriteLine("Recorrido Postorden del árbol espejo:");
            arbol.Postorden(espejo);
            Console.WriteLine();
        }
    }
}
