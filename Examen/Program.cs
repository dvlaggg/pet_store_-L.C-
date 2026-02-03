using System;
using System.Collections.Generic;
using Examen.Application;
using Examen.Domain;

public class Program
{
    public static void Main(string[] args)
    {
        // 1. Crear datos de ejemplo
        var dueños = new List<Dueño>
        {
            new Dueño
            {
                Nombre = "Juan Perez",
                Direccion = "Calle Falsa 123",
                Telefono = "555-1111",
                Mascotas = new List<Mascota>
                {
                    new Mascota { Nombre = "Fido", Tipo = TipoMascota.Perro, Edad = 5, Genero = Genero.Niño },
                    new Mascota { Nombre = "Rex", Tipo = TipoMascota.Perro, Edad = 2, Genero = Genero.Niño }
                }
            },
            new Dueño
            {
                Nombre = "Ana Gomez",
                Direccion = "Avenida Siempreviva 742",
                Telefono = "555-2222",
                Mascotas = new List<Mascota>
                {
                    new Mascota { Nombre = "Mishu", Tipo = TipoMascota.Gato, Edad = 3, Genero = Genero.Niña },
                    new Mascota { Nombre = "Pajarito", Tipo = TipoMascota.Ave, Edad = 1, Genero = Genero.Niño }
                }
            },
            new Dueño
            {
                Nombre = "Carlos Ruiz",
                Direccion = "Boulevard de los Sueños Rotos 45",
                Telefono = "555-3333",
                Mascotas = new List<Mascota>
                {
                    new Mascota { Nombre = "Garfield", Tipo = TipoMascota.Gato, Edad = 7, Genero = Genero.Niño }
                }
            },
            new Dueño
            {
                Nombre = "Sofia Marin",
                Direccion = "Plaza Central 1",
                Telefono = "555-4444"
            }
        };

        var mascotaService = new MascotaService(dueños);

        // 2. Bucle del menú interactivo
        while (true)
        {
            Console.Clear();
            Console.WriteLine("--- MENÚ DE CONSULTAS DE MASCOTAS ---");
            Console.WriteLine("1. Consultar todos los dueños");
            Console.WriteLine("2. Consultar todas las mascotas");
            Console.WriteLine("3. Consultar solo las mascotas que son gatos");
            Console.WriteLine("4. Consultar los dueños que solo tienen perros");
            Console.WriteLine("5. Salir");
            Console.Write("\nSeleccione una opción: ");

            string opcion = Console.ReadLine();

            Console.Clear();
            Console.WriteLine("--- RESULTADOS ---");

            switch (opcion)
            {
                case "1":
                    Console.WriteLine("\n>> TODOS LOS DUEÑOS:");
                    var todosLosDueños = mascotaService.ConsultarTodosLosDueños();
                    if (todosLosDueños.Count == 0) Console.WriteLine("No hay dueños para mostrar.");
                    foreach (var dueño in todosLosDueños)
                    {
                        Console.WriteLine($"- Nombre: {dueño.Nombre}, Teléfono: {dueño.Telefono}, Mascotas: {dueño.Mascotas.Count}");
                    }
                    break;

                case "2":
                    Console.WriteLine("\n>> TODAS LAS MASCOTAS:");
                    var todasLasMascotas = mascotaService.ConsultarTodasLasMascotas();
                    if (todasLasMascotas.Count == 0) Console.WriteLine("No hay mascotas para mostrar.");
                    foreach (var mascota in todasLasMascotas)
                    {
                        Console.WriteLine($"- Nombre: {mascota.Nombre}, Tipo: {mascota.Tipo}, Edad: {mascota.Edad}");
                    }
                    break;

                case "3":
                    Console.WriteLine("\n>> MASCOTAS QUE SON GATOS:");
                    var soloGatos = mascotaService.ConsultarMascotasGatos();
                     if (soloGatos.Count == 0) Console.WriteLine("No hay gatos para mostrar.");
                    foreach (var gato in soloGatos)
                    {
                        Console.WriteLine($"- Nombre: {gato.Nombre}, Edad: {gato.Edad}, Género: {gato.Genero}");
                    }
                    break;

                case "4":
                    Console.WriteLine("\n>> DUEÑOS QUE SOLO TIENEN PERROS:");
                    var dueñosConSoloPerros = mascotaService.ConsultarDueñosConSoloPerros();
                    if (dueñosConSoloPerros.Count == 0) Console.WriteLine("No hay dueños que solo tengan perros.");
                    foreach (var dueño in dueñosConSoloPerros)
                    {
                        Console.WriteLine($"- Nombre: {dueño.Nombre}, Dirección: {dueño.Direccion}");
                        foreach (var perro in dueño.Mascotas)
                        {
                            Console.WriteLine($"    -> Mascota: {perro.Nombre} (Perro)");
                        }
                    }
                    break;

                case "5":
                    Console.WriteLine("Saliendo del programa...");
                    return;

                default:
                    Console.WriteLine("Opción no válida. Por favor, intente de nuevo.");
                    break;
            }

            Console.WriteLine("\n--- Presione cualquier tecla para volver al menú ---");
            Console.ReadKey();
        }
    }
}
