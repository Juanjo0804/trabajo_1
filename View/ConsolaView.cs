using System;
using System.Collections.Generic;
using trabajo_1.Model;

namespace trabajo_1.View
{
    public class ConsolaView
    {
        public void MostrarInsercion(string nombre, bool exito, int comparaciones)
        {
            Console.WriteLine($"Insertar '{nombre}': {(exito ? "OK" : "Duplicado")} ({comparaciones} comparaciones)");
        }

        public void MostrarBusqueda(string nombre, Nodo resultado, int comparaciones)
        {
            Console.WriteLine($"Buscar '{nombre}': {(resultado != null ? "Encontrado" : "No encontrado")} ({comparaciones} comparaciones)");
        }

        public void MostrarArbol(Nodo nodo, string prefijo = "", bool esIzq = true)
        {
            if (nodo == null) return;
            Console.WriteLine(prefijo + (esIzq ? "+-- " : "+-- ") + nodo.Nombre);
            MostrarArbol(nodo.Izquierdo, prefijo + (esIzq ? "¦   " : "    "), true);
            MostrarArbol(nodo.Derecho, prefijo + (esIzq ? "¦   " : "    "), false);
        }

        public void MostrarLista(string titulo, List<string> lista)
        {
            Console.WriteLine($"\n{titulo}: " + string.Join(", ", lista));
        }

        public void MostrarAltura(int altura)
        {
            Console.WriteLine($"\nAltura final del árbol: {altura}");
        }
    }
}
