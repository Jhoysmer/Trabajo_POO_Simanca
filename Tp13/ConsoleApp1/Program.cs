using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    namespace CentroAdopcionMascotas
    {
        public class Animal
        {
            public string Nombre { get; }
            public string Raza { get; }

            protected Animal(string nombre, string raza)
            {
                Nombre = nombre;
                Raza = raza;
            }

            public virtual string HacerSonido()
            {
                return "Sonido de animal";
            }
        }

        public class Perro : Animal
        {
            public Perro(string nombre, string raza) : base(nombre, raza) { }

            public override string HacerSonido()
            {
                return "Ladra";
            }
        }

        public class Gato : Animal
        {
            public Gato(string nombre, string raza) : base(nombre, raza) { }

            public override string HacerSonido()
            {
                return "Maulla";
            }
        }

        public class Persona
        {
            public string Nombre { get; }
            public string Dni { get; }

            private List<Animal> _mascotasAdoptadas;

            public IReadOnlyList<Animal> MascotasAdoptadas => _mascotasAdoptadas.AsReadOnly();

            public Persona(string nombre, string dni)
            {
                Nombre = nombre;
                Dni = dni;
                _mascotasAdoptadas = new List<Animal>();
            }

            public void AdoptarAnimal(Animal animal)
            {
                if (animal != null)
                {
                    _mascotasAdoptadas.Add(animal);
                }
            }
        }

        public class Refugio
        {
            public List<Animal> AnimalesDisponibles { get; } = new List<Animal>();
            public List<Persona> PersonasRegistradas { get; } = new List<Persona>();

            public Refugio()
            {
                PrecargarDatos();
            }

            private void PrecargarDatos()
            {
                AnimalesDisponibles.Add(new Perro("Rocco", "Pastor Aleman"));
                AnimalesDisponibles.Add(new Gato("Luna", "Siamés"));
                AnimalesDisponibles.Add(new Perro("Toby", "Poodle"));

                PersonasRegistradas.Add(new Persona("Juan Pérez", "12345678"));
                PersonasRegistradas.Add(new Persona("María López", "87654321"));
            }
        }

        class Program
        {
            static Refugio refugio = new Refugio();

            static void Main(string[] args)
            {
                bool salir = false;
                while (!salir)
                {
                    Console.Clear();
                    Console.WriteLine("========================================");
                    Console.WriteLine("   SISTEMA DE CENTRO DE ADOPCIÓN   ");
                    Console.WriteLine("========================================");
                    Console.WriteLine("1. Mostrar animales disponibles");
                    Console.WriteLine("2. Registrar nueva persona");
                    Console.WriteLine("3. Adoptar una mascota");
                    Console.WriteLine("4. Mostrar adoptantes y sus mascotas");
                    Console.WriteLine("5. Salir");
                    Console.WriteLine("----------------------------------------");
                    Console.Write("Seleccione una opción: ");

                    string opcion = Console.ReadLine();

                    switch (opcion)
                    {
                        case "1":
                            MostrarAnimales();
                            break;
                        case "2":
                            RegistrarPersona();
                            break;
                        case "3":
                            ProcesarAdopcion();
                            break;
                        case "4":
                            MostrarAdoptantes();
                            break;
                        case "5":
                            salir = true;
                            Console.WriteLine("\n¡Gracias por visitar el centro de adopción! Adopta, no compres.");
                            break;
                        default:
                            Console.WriteLine("\nOpción inválida. Presione cualquier tecla para reintentar.");
                            Console.ReadKey();
                            break;
                    }
                }
            }

            static void MostrarAnimales()
            {
                Console.Clear();
                Console.WriteLine("=== ANIMALES DISPONIBLES EN EL REFUGIO ===");

                if (refugio.AnimalesDisponibles.Count == 0)
                {
                    Console.WriteLine("No hay animales disponibles en este momento. ¡Todos fueron adoptados! ");
                }
                else
                {
                    for (int i = 0; i < refugio.AnimalesDisponibles.Count; i++)
                    {
                        var animal = refugio.AnimalesDisponibles[i];
                        Console.WriteLine($"[{i + 1}] Tipo: {animal.GetType().Name} | Nombre: {animal.Nombre} | Raza: {animal.Raza} | Sonido: {animal.HacerSonido()}");
                    }
                }

                Console.WriteLine("\nPresione cualquier tecla para volver al menú.");
                Console.ReadKey();
            }

            static void RegistrarPersona()
            {
                Console.Clear();
                Console.WriteLine("=== REGISTRAR NUEVO ADOPTANTE ===");

                Console.Write("Ingrese el nombre completo: ");
                string nombre = Console.ReadLine();

                Console.Write("Ingrese el DNI: ");
                string dni = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(dni))
                {
                    Console.WriteLine("\nError: El nombre y el DNI no pueden estar vacíos.");
                }
                else if (refugio.PersonasRegistradas.Exists(p => p.Dni == dni))
                {
                    Console.WriteLine("\nError: Ya existe una persona registrada con ese DNI.");
                }
                else
                {
                    refugio.PersonasRegistradas.Add(new Persona(nombre, dni));
                    Console.WriteLine("\n¡Persona registrada con éxito!");
                }

                Console.WriteLine("\nPresione cualquier tecla para volver al menú.");
                Console.ReadKey();
            }

            static void ProcesarAdopcion()
            {
                Console.Clear();
                Console.WriteLine("=== PROCESAR ADOPCIÓN ===");

                if (refugio.AnimalesDisponibles.Count == 0)
                {
                    Console.WriteLine("No hay animales disponibles para adoptar.");
                    Console.ReadKey();
                    return;
                }

                if (refugio.PersonasRegistradas.Count == 0)
                {
                    Console.WriteLine("No hay personas registradas en el sistema para realizar la adopción.");
                    Console.ReadKey();
                    return;
                }

                Console.Write("Ingrese el DNI de la persona que va a adoptar: ");
                string dniBuscar = Console.ReadLine();

                Persona adoptante = refugio.PersonasRegistradas.Find(p => p.Dni == dniBuscar);

                if (adoptante == null)
                {
                    Console.WriteLine("\nError: La persona con ese DNI no se encuentra registrada.");
                    Console.WriteLine("\nPresione cualquier tecla para volver.");
                    Console.ReadKey();
                    return;
                }

                Console.WriteLine($"\nPerfecto, {adoptante.Nombre}. Elige el número del animal a adoptar:");
                for (int i = 0; i < refugio.AnimalesDisponibles.Count; i++)
                {
                    var a = refugio.AnimalesDisponibles[i];
                    Console.WriteLine($"[{i + 1}] {a.Nombre} ({a.GetType().Name} - {a.Raza})");
                }

                Console.Write("\nSeleccione el número: ");
                if (int.TryParse(Console.ReadLine(), out int indice) && indice > 0 && indice <= refugio.AnimalesDisponibles.Count)
                {
                    Animal animalSeleccionado = refugio.AnimalesDisponibles[indice - 1];

                    adoptante.AdoptarAnimal(animalSeleccionado);
                    refugio.AnimalesDisponibles.Remove(animalSeleccionado);

                    Console.WriteLine($"\n¡Felicidades! {adoptante.Nombre} ha adoptado a {animalSeleccionado.Nombre}.");
                }
                else
                {
                    Console.WriteLine("\nError: Selección de animal inválida.");
                }

                Console.WriteLine("\nPresione cualquier tecla para volver al menú.");
                Console.ReadKey();
            }

            static void ShowAdoptantes()
            {
                MostrarAdoptantes();
            }

            static void MouseAdoptantes()
            {
                MostrarAdoptantes();
            }

            static void MostrarAdoptantes()
            {
                Console.Clear();
                Console.WriteLine("=== HISTORIAL DE ADOPTANTES Y SUS MASCOTAS ===");

                if (refugio.PersonasRegistradas.Count == 0)
                {
                    Console.WriteLine("No hay personas registradas.");
                }
                else
                {
                    foreach (var persona in refugio.PersonasRegistradas)
                    {
                        Console.WriteLine($"\nAdoptante: {persona.Nombre} (DNI: {persona.Dni})");

                        if (persona.MascotasAdoptadas.Count == 0)
                        {
                            Console.WriteLine("   ↳ Aún no ha adoptado ninguna mascota.");
                        }
                        else
                        {
                            foreach (var mascota in persona.MascotasAdoptadas)
                            {
                                Console.WriteLine($"   ↳ Mascota: {mascota.Nombre} | Tipo: {mascota.GetType().Name} | Raza: {mascota.Raza}");
                            }
                        }
                    }
                }

                Console.WriteLine("\nPresione cualquier tecla para volver al menú.");
                Console.ReadKey();
            }
        }
    }
}