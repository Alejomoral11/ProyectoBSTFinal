using System;
using System.Collections.Generic;
using ProyectoBST.Models;
using ProyectoBST.Views;

namespace ProyectoBST.Controllers
{
    public class ArbolController
    {
        private ArbolBinario arbol;
        private ArbolView vista;

        public ArbolController()
        {
            arbol = new ArbolBinario();
            vista = new ArbolView();
        }

        public void Ejecutar()
        {
            InsertarDatos();

            vista.MostrarMensaje("\n===== ÁRBOL INICIAL =====");

            vista.ImprimirArbol(arbol.Raiz);

            RealizarBusquedas();

            Actualizaciones();

            Eliminaciones();

            MostrarRecorridos();

            vista.MostrarMensaje(
                "\nAltura del árbol: " +
                arbol.Altura(arbol.Raiz)
            );
        }

        private void InsertarDatos()
        {
            arbol.Insertar("Documentos", true);
            arbol.Insertar("Fotos", true);
            arbol.Insertar("Videos", true);
            arbol.Insertar("Musica", true);
            arbol.Insertar("Tareas", true);
            arbol.Insertar("Proyecto", true);
            arbol.Insertar("Excel", false);
            arbol.Insertar("Word", false);
            arbol.Insertar("PDF", false);
            arbol.Insertar("Imagen", false);
            arbol.Insertar("Backup", true);
            arbol.Insertar("Sistema", true);
            arbol.Insertar("Codigo", false);
            arbol.Insertar("Notas", false);
        }

        private void RealizarBusquedas()
        {
            vista.MostrarMensaje("\n===== BÚSQUEDAS =====");

            Buscar("Fotos");
            Buscar("Musica");
            Buscar("Videos");
            Buscar("PDF");
            Buscar("Inexistente1");
            Buscar("Inexistente2");
        }

        private void Buscar(string nombre)
        {
            int comparaciones;

            Nodo encontrado = arbol.Buscar(
                nombre,
                out comparaciones
            );

            if (encontrado != null)
            {
                vista.MostrarMensaje(
                    nombre +
                    " encontrado | Comparaciones: " +
                    comparaciones
                );
            }
            else
            {
                vista.MostrarMensaje(
                    nombre +
                    " NO encontrado | Comparaciones: " +
                    comparaciones
                );
            }
        }

        private void Actualizaciones()
        {
            vista.MostrarMensaje("\n===== ACTUALIZACIONES =====");

            arbol.Actualizar("PDF", "PDF_Nuevo");

            vista.ImprimirArbol(arbol.Raiz);

            arbol.Actualizar("Proyecto", "Proyecto_Final");

            vista.ImprimirArbol(arbol.Raiz);

            arbol.Actualizar("Documentos", "Documentos2026");

            vista.ImprimirArbol(arbol.Raiz);
        }

        private void Eliminaciones()
        {
            vista.MostrarMensaje("\n===== ELIMINACIONES =====");

            arbol.Eliminar("Imagen");

            vista.ImprimirArbol(arbol.Raiz);

            arbol.Eliminar("Backup");

            vista.ImprimirArbol(arbol.Raiz);

            arbol.Eliminar("Documentos2026");

            vista.ImprimirArbol(arbol.Raiz);
        }

        private void MostrarRecorridos()
        {
            List<string> lista = new List<string>();

            arbol.Preorden(arbol.Raiz, lista);

            vista.MostrarLista("PREORDEN", lista);

            lista = new List<string>();

            arbol.Inorden(arbol.Raiz, lista);

            vista.MostrarLista("INORDEN", lista);

            lista = new List<string>();

            arbol.Postorden(arbol.Raiz, lista);

            vista.MostrarLista("POSTORDEN", lista);

            vista.MostrarLista(
                "POR NIVELES",
                arbol.PorNiveles()
            );
        }
    }
}