using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SEMANA_12
{
    class Libreria
    {
            // Arreglos paralelos: uno para nombres y otro para precios
            string[] nombres = new string[0];
            decimal[] precios = new decimal[0];

            // Método para registrar libros
            public void Registrar()
            {
                Console.WriteLine("\n=== REGISTRAR LIBRO ===");

                Console.Write("Ingrese el nombre del libro: ");
                string nombre = Console.ReadLine();

                if (string.IsNullOrEmpty(nombre))
                {
                    Console.WriteLine(" El nombre no puede estar vacío.");
                    return;
                }

                // Verificar si el libro ya existe
                for (int i = 0; i < nombres.Length; i++)
                {
                    if (nombres[i].ToLower() == nombre.ToLower())
                    {
                        Console.WriteLine(" Ese libro ya fue registrado.");
                        return;
                    }
                }

                Console.Write("Ingrese el precio del libro: ");
                string textoPrecio = Console.ReadLine();
                decimal precio;
                bool esNumero = decimal.TryParse(textoPrecio, out precio);

                if (!esNumero)
                {
                    Console.WriteLine(" El precio debe ser un número.");
                    return;
                }

                if (precio < 0 || precio > 1000)
                {
                    Console.WriteLine(" El precio debe ser positivo y menor o igual a 1000.");
                    return;
                }

                // Aumentar el tamaño de los arreglos
                int nuevoTamaño = nombres.Length + 1;
                Array.Resize(ref nombres, nuevoTamaño);
                Array.Resize(ref precios, nuevoTamaño);

                // Guardar los nuevos datos
                nombres[nombres.Length - 1] = nombre;
                precios[precios.Length - 1] = precio;

                Console.WriteLine(" Libro registrado correctamente.");
            }

            // Mostrar todos los libros
            public void Mostrar()
            {
                Console.WriteLine("\n=== LISTA DE LIBROS ===");

                if (nombres.Length == 0)
                {
                    Console.WriteLine("No hay libros registrados.");
                    return;
                }

                for (int i = 0; i < nombres.Length; i++)
                {
                    Console.WriteLine($"{i + 1}. {nombres[i]} - S/. {precios[i]}");
                }
            }

            // Modificar libro
            public void Modificar()
            {
                Console.WriteLine("\n=== MODIFICAR LIBRO ===");
                Console.Write("Ingrese el nombre del libro a modificar: ");
                string nombre = Console.ReadLine();

                int posicion = -1;

                // Buscar el libro
                for (int i = 0; i < nombres.Length; i++)
                {
                    if (nombres[i].ToLower() == nombre.ToLower())
                    {
                        posicion = i;
                        break;
                    }
                }

                if (posicion == -1)
                {
                    Console.WriteLine(" Libro no encontrado.");
                    return;
                }

                Console.Write("Nuevo nombre: ");
                string nuevoNombre = Console.ReadLine();

                if (string.IsNullOrEmpty(nuevoNombre))
                {
                    Console.WriteLine(" El nombre no puede estar vacío.");
                    return;
                }

                // Verificar que no exista otro libro con ese nuevo nombre
                for (int i = 0; i < nombres.Length; i++)
                {
                    if (i != posicion && nombres[i].ToLower() == nuevoNombre.ToLower())
                    {
                        Console.WriteLine(" Ya existe un libro con ese nombre.");
                        return;
                    }
                }

                Console.Write("Nuevo precio: ");
                string textoPrecio = Console.ReadLine();
                decimal nuevoPrecio;
                bool esNumero = decimal.TryParse(textoPrecio, out nuevoPrecio);

                if (!esNumero || nuevoPrecio < 0 || nuevoPrecio > 1000)
                {
                    Console.WriteLine(" Precio inválido.");
                    return;
                }

                // Actualizar los datos
                nombres[posicion] = nuevoNombre;
                precios[posicion] = nuevoPrecio;

                Console.WriteLine(" Libro modificado correctamente.");
            }

            // Eliminar libro
            public void Eliminar()
            {
                Console.WriteLine("\n=== ELIMINAR LIBRO ===");
                Console.Write("Ingrese el nombre del libro a eliminar: ");
                string nombre = Console.ReadLine();

                int posicion = -1;

                for (int i = 0; i < nombres.Length; i++)
                {
                    if (nombres[i].ToLower() == nombre.ToLower())
                    {
                        posicion = i;
                        break;
                    }
                }

                if (posicion == -1)
                {
                    Console.WriteLine(" Libro no encontrado.");
                    return;
                }

                // Mover los elementos hacia atrás para eliminar el libro
                for (int i = posicion; i < nombres.Length - 1; i++)
                {
                    nombres[i] = nombres[i + 1];
                    precios[i] = precios[i + 1];
                }

                // Reducir tamaño de los arreglos
                Array.Resize(ref nombres, nombres.Length - 1);
                Array.Resize(ref precios, precios.Length - 1);

                Console.WriteLine(" Libro eliminado correctamente.");
            }
        }

        class Program
        {
            static void Main()
            {
                Libreria libreria = new Libreria();
                int opcion = 0;

                do
                {
                    Console.WriteLine("\n===== MENÚ PRINCIPAL =====");
                    Console.WriteLine("1. Registrar libro");
                    Console.WriteLine("2. Mostrar libros");
                    Console.WriteLine("3. Modificar libro");
                    Console.WriteLine("4. Eliminar libro");
                    Console.WriteLine("5. Salir");
                    Console.Write("Ingrese una opción: ");

                    string textoOpcion = Console.ReadLine();
                    int.TryParse(textoOpcion, out opcion);

                    if (opcion == 1) libreria.Registrar();
                    else if (opcion == 2) libreria.Mostrar();
                    else if (opcion == 3) libreria.Modificar();
                    else if (opcion == 4) libreria.Eliminar();
                    else if (opcion == 5) Console.WriteLine(" Saliendo del sistema...");
                    else Console.WriteLine(" Opción no válida.");

                } while (opcion != 5);
            }
        }
    }


