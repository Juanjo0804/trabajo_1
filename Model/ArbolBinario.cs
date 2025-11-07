using System;
using System.Collections.Generic;

namespace trabajo_1.Model
{
    public class ArbolBinario
    {
        public Nodo Raiz { get; private set; }

        public bool Insertar(string nombre, bool esCarpeta, out int comparaciones)
        {
            comparaciones = 0;
            Nodo nuevo = new Nodo(nombre, esCarpeta);
            if (Raiz == null)
            {
                Raiz = nuevo;
                return true;
            }
            Nodo actual = Raiz;
            while (true)
            {
                comparaciones++;
                int cmp = string.Compare(nombre, actual.Nombre, StringComparison.OrdinalIgnoreCase);
                if (cmp == 0)
                    return false;
                if (cmp < 0)
                {
                    if (actual.Izquierdo == null)
                    {
                        actual.Izquierdo = nuevo;
                        return true;
                    }
                    actual = actual.Izquierdo;
                }
                else
                {
                    if (actual.Derecho == null)
                    {
                        actual.Derecho = nuevo;
                        return true;
                    }
                    actual = actual.Derecho;
                }
            }
        }

        public Nodo Buscar(string nombre, out int comparaciones)
        {
            comparaciones = 0;
            Nodo actual = Raiz;
            while (actual != null)
            {
                comparaciones++;
                int cmp = string.Compare(nombre, actual.Nombre, StringComparison.OrdinalIgnoreCase);
                if (cmp == 0)
                    return actual;
                actual = cmp < 0 ? actual.Izquierdo : actual.Derecho;
            }
            return null;
        }

        public bool Eliminar(string nombre)
        {
            Raiz = EliminarRec(Raiz, nombre);
            return true;
        }

        private Nodo EliminarRec(Nodo raiz, string nombre)
        {
            if (raiz == null) return null;
            int cmp = string.Compare(nombre, raiz.Nombre, StringComparison.OrdinalIgnoreCase);
            if (cmp < 0)
                raiz.Izquierdo = EliminarRec(raiz.Izquierdo, nombre);
            else if (cmp > 0)
                raiz.Derecho = EliminarRec(raiz.Derecho, nombre);
            else
            {
                if (raiz.Izquierdo == null)
                    return raiz.Derecho;
                else if (raiz.Derecho == null)
                    return raiz.Izquierdo;
                Nodo sucesor = Minimo(raiz.Derecho);
                raiz.Nombre = sucesor.Nombre;
                raiz.EsCarpeta = sucesor.EsCarpeta;
                raiz.Derecho = EliminarRec(raiz.Derecho, sucesor.Nombre);
            }
            return raiz;
        }

        private Nodo Minimo(Nodo nodo)
        {
            while (nodo.Izquierdo != null)
                nodo = nodo.Izquierdo;
            return nodo;
        }

        public void Actualizar(string antiguo, string nuevo)
        {
            if (Buscar(nuevo, out _) != null) return;
            Nodo nodo = Buscar(antiguo, out _);
            if (nodo == null) return;
            bool esCarpeta = nodo.EsCarpeta;
            Eliminar(antiguo);
            Insertar(nuevo, esCarpeta, out _);
        }

        public void Preorden(Nodo nodo, List<string> lista)
        {
            if (nodo == null) return;
            lista.Add(nodo.Nombre);
            Preorden(nodo.Izquierdo, lista);
            Preorden(nodo.Derecho, lista);
        }

        public void Inorden(Nodo nodo, List<string> lista)
        {
            if (nodo == null) return;
            Inorden(nodo.Izquierdo, lista);
            lista.Add(nodo.Nombre);
            Inorden(nodo.Derecho, lista);
        }

        public void Postorden(Nodo nodo, List<string> lista)
        {
            if (nodo == null) return;
            Postorden(nodo.Izquierdo, lista);
            Postorden(nodo.Derecho, lista);
            lista.Add(nodo.Nombre);
        }

        public void PorNiveles(List<string> lista)
        {
            if (Raiz == null) return;
            Queue<Nodo> cola = new Queue<Nodo>();
            cola.Enqueue(Raiz);
            while (cola.Count > 0)
            {
                Nodo actual = cola.Dequeue();
                lista.Add(actual.Nombre);
                if (actual.Izquierdo != null) cola.Enqueue(actual.Izquierdo);
                if (actual.Derecho != null) cola.Enqueue(actual.Derecho);
            }
        }

        public int Altura(Nodo nodo)
        {
            if (nodo == null) return 0;
            return 1 + Math.Max(Altura(nodo.Izquierdo), Altura(nodo.Derecho));
        }
    }
}
