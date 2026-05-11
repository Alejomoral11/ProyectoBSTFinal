using System;
using System.Collections.Generic;

namespace ProyectoBST.Models
{
    public class ArbolBinario
    {
        public Nodo Raiz { get; set; }

        public ArbolBinario()
        {
            Raiz = null;
        }

        // INSERTAR
        public bool Insertar(string nombre, bool esCarpeta)
        {
            Nodo nuevo = new Nodo(nombre, esCarpeta);

            if (Raiz == null)
            {
                Raiz = nuevo;
                return true;
            }

            Nodo actual = Raiz;

            while (true)
            {
                int comparacion = string.Compare(
                    nombre,
                    actual.Nombre,
                    StringComparison.OrdinalIgnoreCase
                );

                if (comparacion == 0)
                {
                    return false;
                }

                if (comparacion < 0)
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

        // BUSCAR
        public Nodo Buscar(string nombre, out int comparaciones)
        {
            comparaciones = 0;

            Nodo actual = Raiz;

            while (actual != null)
            {
                comparaciones++;

                int comparacion = string.Compare(
                    nombre,
                    actual.Nombre,
                    StringComparison.OrdinalIgnoreCase
                );

                if (comparacion == 0)
                {
                    return actual;
                }

                if (comparacion < 0)
                {
                    actual = actual.Izquierdo;
                }
                else
                {
                    actual = actual.Derecho;
                }
            }

            return null;
        }

        // INORDEN
        public void Inorden(Nodo nodo, List<string> lista)
        {
            if (nodo != null)
            {
                Inorden(nodo.Izquierdo, lista);

                lista.Add(nodo.Nombre);

                Inorden(nodo.Derecho, lista);
            }
        }

        // PREORDEN
        public void Preorden(Nodo nodo, List<string> lista)
        {
            if (nodo != null)
            {
                lista.Add(nodo.Nombre);

                Preorden(nodo.Izquierdo, lista);

                Preorden(nodo.Derecho, lista);
            }
        }

        // POSTORDEN
        public void Postorden(Nodo nodo, List<string> lista)
        {
            if (nodo != null)
            {
                Postorden(nodo.Izquierdo, lista);

                Postorden(nodo.Derecho, lista);

                lista.Add(nodo.Nombre);
            }
        }

        // POR NIVELES
        public List<string> PorNiveles()
        {
            List<string> resultado = new List<string>();

            if (Raiz == null)
                return resultado;

            Queue<Nodo> cola = new Queue<Nodo>();

            cola.Enqueue(Raiz);

            while (cola.Count > 0)
            {
                Nodo actual = cola.Dequeue();

                resultado.Add(actual.Nombre);

                if (actual.Izquierdo != null)
                    cola.Enqueue(actual.Izquierdo);

                if (actual.Derecho != null)
                    cola.Enqueue(actual.Derecho);
            }

            return resultado;
        }

        // ALTURA
        public int Altura(Nodo nodo)
        {
            if (nodo == null)
                return 0;

            int izquierda = Altura(nodo.Izquierdo);
            int derecha = Altura(nodo.Derecho);

            return Math.Max(izquierda, derecha) + 1;
        }

        // ELIMINAR
        public Nodo Eliminar(Nodo nodo, string nombre)
        {
            if (nodo == null)
                return null;

            int comparacion = string.Compare(
                nombre,
                nodo.Nombre,
                StringComparison.OrdinalIgnoreCase
            );

            if (comparacion < 0)
            {
                nodo.Izquierdo = Eliminar(nodo.Izquierdo, nombre);
            }
            else if (comparacion > 0)
            {
                nodo.Derecho = Eliminar(nodo.Derecho, nombre);
            }
            else
            {
                // Caso hoja
                if (nodo.Izquierdo == null && nodo.Derecho == null)
                {
                    return null;
                }

                // Caso un hijo
                if (nodo.Izquierdo == null)
                {
                    return nodo.Derecho;
                }

                if (nodo.Derecho == null)
                {
                    return nodo.Izquierdo;
                }

                // Caso dos hijos
                Nodo sucesor = ObtenerMinimo(nodo.Derecho);

                nodo.Nombre = sucesor.Nombre;
                nodo.EsCarpeta = sucesor.EsCarpeta;

                nodo.Derecho = Eliminar(nodo.Derecho, sucesor.Nombre);
            }

            return nodo;
        }

        // OBTENER MINIMO
        private Nodo ObtenerMinimo(Nodo nodo)
        {
            while (nodo.Izquierdo != null)
            {
                nodo = nodo.Izquierdo;
            }

            return nodo;
        }

        // ELIMINAR PUBLICO
        public void Eliminar(string nombre)
        {
            Raiz = Eliminar(Raiz, nombre);
        }

        // ACTUALIZAR
        public bool Actualizar(string viejo, string nuevo)
        {
            int comparaciones;

            Nodo encontrado = Buscar(viejo, out comparaciones);

            if (encontrado == null)
                return false;

            bool esCarpeta = encontrado.EsCarpeta;

            Eliminar(viejo);

            return Insertar(nuevo, esCarpeta);
        }
    }
}