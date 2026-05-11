using System;
using System.Collections.Generic;
using ProyectoBST.Models;

namespace ProyectoBST.Views
{
    public class ArbolView
    {
        public void MostrarMensaje(string mensaje)
        {
            Console.WriteLine(mensaje);
        }

        public void MostrarLista(string titulo, List<string> lista)
        {
            Console.WriteLine("\n" + titulo);

            foreach (var item in lista)
            {
                Console.Write(item + " ");
            }

            Console.WriteLine();
        }

        public void ImprimirArbol(
            Nodo nodo,
            string prefijo = "",
            bool esIzquierdo = true
        )
        {
            if (nodo == null)
                return;

            Console.WriteLine(
                prefijo +
                (esIzquierdo ? "├── " : "└── ") +
                nodo.Nombre
            );

            ImprimirArbol(
                nodo.Izquierdo,
                prefijo + (esIzquierdo ? "│   " : "    "),
                true
            );

            ImprimirArbol(
                nodo.Derecho,
                prefijo + (esIzquierdo ? "│   " : "    "),
                false
            );
        }
    }
}