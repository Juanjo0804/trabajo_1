using System;
using System.Collections.Generic;
using trabajo_1.Model;
using trabajo_1.View;

namespace trabajo_1.Controller
{
    public class ArbolController
    {
        private readonly ArbolBinario _arbol;
        private readonly ConsolaView _vista;

        public ArbolController()
        {
            _arbol = new ArbolBinario();
            _vista = new ConsolaView();
        }

        public void Ejecutar()
        {
            string[] nombres = {
                "Documentos", "Fotos", "Videos", "Proyectos", "Tareas.txt", "Musica", 
                "Informes", "Reportes", "Notas.docx", "Libros", "Archivos", "Backup", 
                "Zips", "Temporal"
            };
            bool[] esCarpeta = {
                true, true, true, true, false, true,
                true, true, false, true, true, true,
                true, true
            };

            for (int i = 0; i < nombres.Length; i++)
            {
                bool exito = _arbol.Insertar(nombres[i], esCarpeta[i], out int comp);
                _vista.MostrarInsercion(nombres[i], exito, comp);
            }

            Console.WriteLine("\nÁrbol inicial:\n");
            _vista.MostrarArbol(_arbol.Raiz, "", false);

            string[] busquedas = { "Fotos", "Musica", "Backup", "Reportes", "XYZ", "Inexistente" };
            foreach (var b in busquedas)
            {
                var nodo = _arbol.Buscar(b, out int c);
                _vista.MostrarBusqueda(b, nodo, c);
            }

            _arbol.Actualizar("Tareas.txt", "TareasFinales.txt");
            Console.WriteLine("\nTras actualizar hoja (Tareas.txt -> TareasFinales.txt):");
            _vista.MostrarArbol(_arbol.Raiz, "", false);

            _arbol.Actualizar("Reportes", "ReportesNuevos");
            Console.WriteLine("\nTras actualizar nodo con un hijo (Reportes -> ReportesNuevos):");
            _vista.MostrarArbol(_arbol.Raiz, "", false);

            _arbol.Actualizar("Documentos", "DocsActualizados");
            Console.WriteLine("\nTras actualizar raíz (Documentos -> DocsActualizados):");
            _vista.MostrarArbol(_arbol.Raiz, "", false);

            _arbol.Eliminar("Notas.docx");
            Console.WriteLine("\nTras eliminar hoja (Notas.docx):");
            _vista.MostrarArbol(_arbol.Raiz, "", false);

            _arbol.Eliminar("Backup");
            Console.WriteLine("\nTras eliminar nodo con un hijo (Backup):");
            _vista.MostrarArbol(_arbol.Raiz, "", false);

            _arbol.Eliminar("DocsActualizados");
            Console.WriteLine("\nTras eliminar raíz (DocsActualizados):");
            _vista.MostrarArbol(_arbol.Raiz, "", false);

            var pre = new List<string>();
            var inor = new List<string>();
            var post = new List<string>();
            var niveles = new List<string>();

            _arbol.Preorden(_arbol.Raiz, pre);
            _arbol.Inorden(_arbol.Raiz, inor);
            _arbol.Postorden(_arbol.Raiz, post);
            _arbol.PorNiveles(niveles);

            _vista.MostrarLista("Preorden", pre);
            _vista.MostrarLista("Inorden", inor);
            _vista.MostrarLista("Postorden", post);
            _vista.MostrarLista("Por niveles", niveles);

            _vista.MostrarAltura(_arbol.Altura(_arbol.Raiz));
        }
    }
}
