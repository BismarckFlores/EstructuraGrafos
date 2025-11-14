using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstructuraGrafos
{
    // ============================================================
    // CLASE NODO
    // ============================================================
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

    // ============================================================
    // CLASE PADRE: MÉTODOS COMUNES
    // ============================================================
    class ProgramArbolBinario
    {
        public Nodo raiz;

        public ProgramArbolBinario()
        {
            raiz = null;
        }

        // Recorrido Inorden
        public void Inorden(Nodo nodo)
        {
            if (nodo != null)
            {
                Inorden(nodo.izquierdo);
                Console.Write(nodo.valor + " ");
                Inorden(nodo.derecho);
            }
        }

        // Recorrido Preorden
        public void Preorden(Nodo nodo)
        {
            if (nodo != null)
            {
                Console.Write(nodo.valor + " ");
                Preorden(nodo.izquierdo);
                Preorden(nodo.derecho);
            }
        }

        // Recorrido Postorden
        public void Postorden(Nodo nodo)
        {
            if (nodo != null)
            {
                Postorden(nodo.izquierdo);
                Postorden(nodo.derecho);
                Console.Write(nodo.valor + " ");
            }
        }

        // ============================================================
        // IMPRESIÓN VISUAL DEL ÁRBOL
        // ============================================================

        public void ImprimirVisual(Nodo nodo)
        {
            Console.WriteLine();
            if (nodo == null) return;
            ImprimirVisualAux(nodo, "", true);
        }

        private void ImprimirVisualAux(Nodo nodo, string prefijo, bool esUltimo)
        {
            if (nodo == null)
                return;

            Console.Write(prefijo);
            if (esUltimo)
            {
                Console.Write("└── ");
                prefijo += "    ";
            }
            else
            {
                Console.Write("├── ");
                prefijo += "|   ";
            }
            Console.WriteLine(nodo.valor);

            // Recorrer el hijo derecho (no es el último)
            ImprimirVisualAux(nodo.derecho, prefijo, false);

            // Recorrer el hijo izquierdo (es el último)
            ImprimirVisualAux(nodo.izquierdo, prefijo, true);
        }
    }

    // ============================================================
    // CLASE HIJA: ÁRBOL BINARIO (Manual)
    // ============================================================
    class ArbolBinario : ProgramArbolBinario
    {

        // ============================================================
        // PARTE 1: CREAR Y CONTAR NODOS
        // ============================================================

        public Nodo InsertarNodo(Nodo nodo, int valor)
        {
            if (nodo == null)
            {
                nodo = new Nodo(valor);
                return nodo;
            }

            Console.Write($"¿Insertar {valor} a la izquierda (I) o derecha (D) de {nodo.valor}? ");

            char opcion;
            ConsoleKeyInfo keyInfo;
            do
            {
                keyInfo = Console.ReadKey(true);
                opcion = Char.ToUpper(keyInfo.KeyChar);

                if (opcion == 'I' || opcion == 'D')
                {
                    Console.WriteLine(opcion);
                    break;
                }

                // Limpia la línea y pide de nuevo si es inválido
                Console.Write("\r" + new string(' ', Console.WindowWidth - 1) + "\r");
                Console.Write($"Opción no válida. Ingrese 'I' para Izquierda o 'D' para Derecha: ");

            } while (true);

            Console.WriteLine();

            if (opcion == 'I')
                nodo.izquierdo = InsertarNodo(nodo.izquierdo, valor);
            else
                nodo.derecho = InsertarNodo(nodo.derecho, valor);

            return nodo;
        }

        public int ContarNodos(Nodo nodo)
        {
            if (nodo == null)
                return 0;
            else
                return 1 + ContarNodos(nodo.izquierdo) + ContarNodos(nodo.derecho);
        }

        // ============================================================
        // PARTE 2: ÁRBOL ESPEJO
        // ============================================================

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

    // ============================================================
    // CLASE HIJA: ÁRBOL BINARIO DE BÚSQUEDA (BST)
    // ============================================================
    class ArbolBusquedaBinario : ProgramArbolBinario
    {
        public void Insertar(int valor)
        {
            raiz = InsertarNodoBTS(raiz, valor);
        }

        public Nodo InsertarNodoBTS(Nodo nodo, int valor)
        {
            if (nodo == null)
            {
                return new Nodo(valor);
            }

            if (valor < nodo.valor)
            {
                nodo.izquierdo = InsertarNodoBTS(nodo.izquierdo, valor);
            }
            else if (valor > nodo.valor)
            {
                nodo.derecho = InsertarNodoBTS(nodo.derecho, valor);
            }
            // Ignorar duplicados

            return nodo;
        }

        public int SumarValores(Nodo nodo)
        {
            if (nodo == null)
            {
                return 0;
            }
            else
            {
                return nodo.valor + SumarValores(nodo.izquierdo) + SumarValores(nodo.derecho);
            }
        }

        public void ContarParImpar(Nodo nodo, out int pares, out int impares)
        {
            pares = 0;
            impares = 0;

            if (nodo != null)
            {
                ContarParImparAux(nodo, ref pares, ref impares);
            }
        }

        private void ContarParImparAux(Nodo nodo, ref int pares, ref int impares)
        {
            if (nodo == null)
                return;

            if (nodo.valor % 2 == 0)
                pares++;
            else
                impares++;

            ContarParImparAux(nodo.izquierdo, ref pares, ref impares);
            ContarParImparAux(nodo.derecho, ref pares, ref impares);
        }
    }

    // ============================================================
    // CLASE GRAFO (Para la Actividad 4)
    // ============================================================
    class Grafo
    {
        private int numVertices;
        // Almacena las conexiones para la Matriz de Adyacencia
        private List<int>[] listaAdyacencia;
        // Almacena las aristas para la Matriz de Incidencia
        private List<(int v, int w)> listaAristas;

        public Grafo(int V)
        {
            numVertices = V;
            listaAdyacencia = new List<int>[V];
            listaAristas = new List<(int, int)>(); // Inicializa la lista de aristas

            for (int i = 0; i < V; ++i)
                listaAdyacencia[i] = new List<int>();
        }

        // Añade una arista (v, w)
        public void AgregarArista(int v, int w)
        {
            // Grafos no dirigidos: añadir arista en ambas direcciones
            listaAdyacencia[v].Add(w);
            listaAdyacencia[w].Add(v);

            // IMPORTANTE para la Matriz de Incidencia: registrar la arista una sola vez
            // Se normaliza la arista (v, w) para evitar duplicados si se llama a AgregarArista(w, v)
            if (v < w)
                listaAristas.Add((v, w));
            else
                listaAristas.Add((w, v));
        }

        // Calcula la matriz de adyacencia (V x V)
        public int[,] CalcularMatrizAdyacencia()
        {
            int[,] matriz = new int[numVertices, numVertices];
            for (int i = 0; i < numVertices; i++)
            {
                foreach (int vecino in listaAdyacencia[i])
                {
                    matriz[i, vecino] = 1;
                }
            }
            return matriz;
        }

        // Calcula la matriz de incidencia (V x A)
        public int[,] CalcularMatrizIncidencia()
        {
            int numAristas = listaAristas.Count;
            // Dimensiones: numVertices x numAristas
            int[,] matriz = new int[numVertices, numAristas];

            for (int j = 0; j < numAristas; j++) // Recorrer aristas (columnas)
            {
                var arista = listaAristas[j];
                int v1 = arista.v;
                int v2 = arista.w;

                // Para grafos no dirigidos, el 1 se coloca en las filas de los dos vértices
                matriz[v1, j] = 1;
                matriz[v2, j] = 1;
            }

            return matriz;
        }

        // Imprime la matriz de adyacencia
        public void ImprimirMatrizAdyacencia(int[,] matriz)
        {
            Console.Write("V\t");
            for (int i = 0; i < numVertices; i++)
            {
                Console.Write($"{i}\t");
            }
            Console.WriteLine("\n-------------------------------------------------");

            for (int i = 0; i < numVertices; i++)
            {
                Console.Write($"{i}|\t");
                for (int j = 0; j < numVertices; j++)
                {
                    Console.Write($"{matriz[i, j]}\t");
                }
                Console.WriteLine();
            }
        }

        // Imprime la matriz de incidencia
        public void ImprimirMatrizIncidencia(int[,] matriz)
        {
            int numAristas = listaAristas.Count;

            // Imprimir encabezado de las aristas
            Console.Write("V/A\t");
            for (int j = 0; j < numAristas; j++)
            {
                Console.Write($"A{j + 1}\t");
            }
            Console.WriteLine("\n-------------------------------------------------");

            // Imprimir contenido de la matriz
            for (int i = 0; i < numVertices; i++)
            {
                Console.Write($"{i}|\t");
                for (int j = 0; j < numAristas; j++)
                {
                    Console.Write($"{matriz[i, j]}\t");
                }
                Console.WriteLine();
            }
        }

        // Imprime el grado de cada vértice para verificación
        public void ImprimirGrados()
        {
            Console.WriteLine("Grado de los vértices:");
            for (int i = 0; i < numVertices; i++)
            {
                Console.WriteLine($"Vértice {i}: Grado {listaAdyacencia[i].Count}");
            }
        }
    }

    // ============================================================
    // CLASE PRINCIPAL: EJECUCIÓN
    // ============================================================
    class Program
    {
        static void Main()
        {
            // ============================================================
            // PARTE 1: CREAR ÁRBOL BINARIO MANUAL
            // ============================================================
            ArbolBinario arbol = new ArbolBinario();

            Console.WriteLine("=========================================");
            Console.WriteLine("=== PARTE 1: CREAR ÁRBOL BINARIO MANUAL =");
            Console.WriteLine("=========================================\n");

            int n;
            bool nValido = false;
            // Validación robusta para la cantidad de nodos
            do
            {
                Console.Write("Ingrese la cantidad de nodos del árbol (entero no negativo): ");
                if (int.TryParse(Console.ReadLine(), out n) && n >= 0)
                {
                    nValido = true;
                }
                else
                {
                    Console.WriteLine("Error: Debe ingresar un valor numérico entero no negativo.");
                }
            } while (!nValido);

            for (int i = 0; i < n; i++)
            {
                int valor;
                bool entradaValida = false;

                // Validación para valor numérico
                do
                {
                    Console.Write($"Ingrese el valor numérico del nodo {i + 1}: ");
                    string input = Console.ReadLine();
                    if (int.TryParse(input, out valor))
                    {
                        entradaValida = true;
                    }
                    else
                    {
                        Console.WriteLine("Error: Debe ingresar un valor numérico entero.");
                    }
                } while (!entradaValida);

                arbol.raiz = arbol.InsertarNodo(arbol.raiz, valor);
            }

            Console.WriteLine("\n--- Representación Visual del Árbol Original ---");
            arbol.ImprimirVisual(arbol.raiz);
            Console.WriteLine();

            Console.WriteLine("\nRecorrido en Preorden del árbol original:");
            arbol.Preorden(arbol.raiz);

            int total = arbol.ContarNodos(arbol.raiz);
            Console.WriteLine($"\n\nNúmero total de nodos del árbol: {total}");

            // ============================================================
            // PARTE 2: ÁRBOL ESPEJO
            // ============================================================

            Console.WriteLine("\n\n=========================================");
            Console.WriteLine("=== PARTE 2: ÁRBOL ESPEJO Y RECORRIDOS ===");
            Console.WriteLine("=========================================\n");

            Nodo espejo = arbol.Espejo(arbol.raiz);

            Console.WriteLine("--- Representación Visual del Árbol Espejo ---");
            arbol.ImprimirVisual(espejo);
            Console.WriteLine();

            Console.WriteLine("\nRecorrido Inorden del árbol espejo:");
            arbol.Inorden(espejo);
            Console.WriteLine();

            Console.WriteLine("Recorrido Preorden del árbol espejo:");
            arbol.Preorden(espejo);
            Console.WriteLine();

            Console.WriteLine("Recorrido Postorden del árbol espejo:");
            arbol.Postorden(espejo);
            Console.WriteLine();

            // ============================================================
            // PARTE 3: ÁRBOL DE BÚSQUEDA (BST)
            // ============================================================

            Console.WriteLine("\n\n=========================================");
            Console.WriteLine("=== PARTE 3: ÁRBOL DE BÚSQUEDA (BST) ===");
            Console.WriteLine("=========================================\n");

            var bst = new ArbolBusquedaBinario();

            // Validación robusta para la cantidad de nodos del BST
            nValido = false;
            int n_bst;
            do
            {
                Console.Write("Ingrese la cantidad de nodos para el BST (entero positivo): ");
                if (int.TryParse(Console.ReadLine(), out n_bst) && n_bst > 0)
                {
                    nValido = true;
                }
                else
                {
                    Console.WriteLine("Error: Debe ingresar un valor numérico entero positivo.");
                }
            } while (!nValido);


            for (int i = 0; i < n_bst; i++)
            {
                int valor;
                bool entradaValida = false;

                // Validación para valor numérico en BST
                do
                {
                    Console.Write($"Ingrese el valor numérico del nodo {i + 1} para el BST: ");
                    string input = Console.ReadLine();
                    if (int.TryParse(input, out valor))
                    {
                        entradaValida = true;
                    }
                    else
                    {
                        Console.WriteLine("Error: Debe ingresar un valor numérico entero.");
                    }
                } while (!entradaValida);

                bst.Insertar(valor);
            }

            Console.WriteLine("\n--- Representación Visual del Árbol de Búsqueda ---");
            bst.ImprimirVisual(bst.raiz);
            Console.WriteLine();

            // Suma de valores
            int sumaTotal = bst.SumarValores(bst.raiz);
            Console.WriteLine($"\nSuma total de los valores del BST: {sumaTotal}");

            // Conteo de pares e impares
            int pares, impares;
            bst.ContarParImpar(bst.raiz, out pares, out impares);
            Console.WriteLine($"Nodos con números pares en el BST: {pares}");
            Console.WriteLine($"Nodos con números impares en el BST: {impares}");

            // Imprimir en recorrido Postorden
            Console.WriteLine("\nRecorrido Postorden del BST (Requisito 3):");
            bst.Postorden(bst.raiz);
            Console.WriteLine();

            // ============================================================
            // PARTE 4: GRAFOS (Matriz de Adyacencia y de Incidencia)
            // ============================================================
            Console.WriteLine("\n\n=========================================");
            Console.WriteLine("=== PARTE 4: GRAFOS Y REPRESENTACIONES ===");
            Console.WriteLine("=========================================\n");

            // 1. Dibujar un grafo no dirigido con 6 vértices (V0 a V5), conexo, con grado 1 y grado 4.
            Grafo grafo = new Grafo(6); // 6 vértices (0 a 5)

            // Aristas para garantizar la conexión y el grado 4 (en V0)
            grafo.AgregarArista(0, 1);
            grafo.AgregarArista(0, 2);
            grafo.AgregarArista(0, 3);
            grafo.AgregarArista(0, 4); // V0 ahora tiene grado 4

            // Aristas adicionales para garantizar la conexión y el grado 1 (en V5)
            grafo.AgregarArista(4, 5); // V5 ahora tiene grado 1

            // Todas las condiciones se cumplen:
            // - Vértices: 6
            // - Conexo: Sí 
            // - Grado 1: V5
            // - Grado 4: V0

            Console.WriteLine("--- Diseño del Grafo ---");
            Console.WriteLine("Vértices: 0, 1, 2, 3, 4, 5");
            Console.WriteLine("Aristas: (0,1), (0,2), (0,3), (0,4), (4,5)");
            grafo.ImprimirGrados();

            // 2. Matriz de Adyacencia
            Console.WriteLine("\n--- Matriz de Adyacencia (V x V) ---");
            int[,] matrizAdyacencia = grafo.CalcularMatrizAdyacencia();
            grafo.ImprimirMatrizAdyacencia(matrizAdyacencia);

            // 2. Matriz de Incidencia
            Console.WriteLine("\n--- Matriz de Incidencia (V x A) ---");
            int[,] matrizIncidencia = grafo.CalcularMatrizIncidencia();
            grafo.ImprimirMatrizIncidencia(matrizIncidencia);

        }
    }
}