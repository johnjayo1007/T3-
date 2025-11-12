using System;
using System.Collections.Generic;

namespace Funda_T3
{
    class Program
    {
        class Docente
        {
            public string Nombre { get; set; }
            public string DNI { get; set; }
        }

        class Estudiante
        {
            public string Nombre { get; set; }
            public string DNI { get; set; }
        }

        class Curso
        {
            public string Codigo { get; set; }
            public string Nombre { get; set; }
            public decimal Precio { get; set; }
        }


        static List<Docente> docentes = new List<Docente>();
        static List<Estudiante> estudiantes = new List<Estudiante>();
        static List<Curso> cursos = new List<Curso>();


        static string[] menuPrincipal = { "REGISTRAR", "ASISTENCIA", "REPORTES", "SALIR" };

        static void Main(string[] args)
        {
            bool salir = false;
            while (!salir)
            {
                int opcion = MostrarMenuPrincipal();

                switch (opcion)
                {
                    case 0: 
                        SubmenuRegistrar();
                        break;

                    case 1: //Pendiente
                        Console.Clear();
                        Console.WriteLine("ASISTENCIA . . . ");
                        Console.ReadKey(true);
                        break;

                    case 2: 
                        SubmenuReportes();
                        break;

                    case 3: 
                        salir = true;
                        break;
                }
            }
            Console.Clear();
            Console.WriteLine("Programa finalizado. Gracias.");
        }
        static int MostrarMenuPrincipal()
        {
            int pos = 0;
            ConsoleKey tecla;

            do
            {
                Console.Clear();
                Console.BackgroundColor = ConsoleColor.Green;
                Console.ForegroundColor = ConsoleColor.Black;
                Console.WriteLine("-----------------------------------------------------------------");
                Console.WriteLine("--             SISTEMA DE GESTION DE ASISTENCIA                --");
                Console.WriteLine("-----------------------------------------------------------------");


                Console.ResetColor();

                for (int i = 0; i < menuPrincipal.Length; i++)
                {
                    if (i == pos)
                    {
                        Console.BackgroundColor = ConsoleColor.Gray;
                        Console.ForegroundColor = ConsoleColor.Black;
                    }
                    Console.Write($" {menuPrincipal[i]} ");
                    Console.ResetColor();
                    Console.Write("   ");
                }

                tecla = Console.ReadKey(true).Key;
                if(tecla == ConsoleKey.RightArrow)
                    pos = (pos + 1) % menuPrincipal.Length;
                else if(tecla == ConsoleKey.LeftArrow)
                    pos = (pos - 1 + menuPrincipal.Length) % menuPrincipal.Length;

            } while (tecla != ConsoleKey.Enter);

            return pos;
        }

        static void SubmenuRegistrar()
        {
            int opcion = 0;
            string[] opciones = { "DOCENTE", "ESTUDIANTE", "CURSO", "VOLVER" };
            ConsoleKey tecla;

            do
            {
                Console.Clear();
                Console.BackgroundColor = ConsoleColor.Green;
                Console.ForegroundColor = ConsoleColor.Black;
                Console.WriteLine("-------------------");
                Console.WriteLine("-    REGISTRAR    -");
                Console.WriteLine("-------------------");
                Console.ResetColor();
                for (int i = 0; i < opciones.Length; i++)
               {
                   if (i == opcion) Console.WriteLine($"> {opciones[i]}");
                   else Console.WriteLine($"  {opciones[i]}");
               }

                tecla = Console.ReadKey(true).Key;

                if (tecla == ConsoleKey.DownArrow)
                    opcion = (opcion + 1) % opciones.Length;
                else if (tecla == ConsoleKey.UpArrow)
                    opcion = (opcion - 1 + opciones.Length) % opciones.Length;
                else if (tecla == ConsoleKey.Enter)
                {
                    if (opciones[opcion] == "DOCENTE") RegistrarDocente();
                    else if (opciones[opcion] == "ESTUDIANTE") RegistrarEstudiante();
                    else if (opciones[opcion] == "CURSO") RegistrarCurso();
                    else if (opciones[opcion] == "VOLVER") break;
                }

            } while (tecla != ConsoleKey.Escape);
        }


        static void RegistrarDocente()
        {
            string nombre;
            Console.Clear();
            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.WriteLine("--------------------------");
            Console.WriteLine("-    Registrar DOCENTE   -");
            Console.WriteLine("--------------------------");
            Console.ResetColor();

            while (true)
            {
                Console.Write("Nombre: ");
                nombre = Console.ReadLine().Trim();
                if (nombre == "")
                {
                    Console.WriteLine("ERROR. El nombre no debe estar vacio");
                    continue;
                }

                break;
            }
                bool dniValido = false;
                string dni;
                do
                {
                    Console.Write("DNI (8 dígitos): ");
                    dni = Console.ReadLine().Trim();

                    if (dni.Length != 8)
                    {
                        Console.WriteLine("ERROR: El DNI debe tener exactamente 8 dígitos numéricos.");
                        continue;
                    }
                    bool esNumero = true;
                    for (int i = 0; i < dni.Length; i++)
                    {
                        if (dni[i] < '0' || dni[i] > '9')
                        {
                            esNumero = false;
                            break;
                        }
                    }
                    if (!esNumero)
                    {
                        Console.WriteLine("ERROR: El DNI solo debe contener números.");
                        continue;
                    }
                    bool repetido = false;
                    for (int i = 0; i < docentes.Count; i++)
                    {
                        if (docentes[i].DNI == dni)
                        {
                            repetido = true;
                            break;
                        }
                    }
                    if (repetido)
                    {
                        Console.WriteLine("ERROR: Este DNI ya esta registrado. Intente otro.");
                        continue;
                    }
                    dniValido = true;

                } while (!dniValido);
               
            

           docentes.Add(new Docente { Nombre = nombre, DNI = dni });
           Console.WriteLine("Docente registrado correctamente.");
           Console.WriteLine("\nPresione cualquier tecla para salir.");
           Console.ReadKey(true);
            
        }


        static void RegistrarEstudiante()
        {
            string nombre;
            Console.Clear();
            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.WriteLine("-----------------------------");
            Console.WriteLine("-   Registrar ESTUDIANTE    -");
            Console.WriteLine("-----------------------------");
            Console.ResetColor();

            while (true)
            {
                Console.Write("Nombre: ");
                nombre = Console.ReadLine().Trim();
                if (nombre == "")
                {
                    Console.WriteLine("ERROR. El nombre no debe estar vacio");
                    continue;
                }
                break;
            }

            bool dniValido = false;
            string dni;
            do
            {
                Console.Write("DNI (8 dígitos): ");
                dni = Console.ReadLine().Trim();

                if (dni.Length != 8)
                {
                    Console.WriteLine("ERROR: El DNI debe tener exactamente 8 dígitos numéricos.");
                    continue;
                }
                bool esNumero = true;
                for (int i = 0; i < dni.Length; i++)
                {
                    if (dni[i] < '0' || dni[i] > '9')
                    {
                        esNumero = false;
                        break;
                    }
                }
                if (!esNumero)
                {
                    Console.WriteLine("ERROR: El DNI solo debe contener números.");
                    continue;
                }
                bool repetido = false;
                for (int i = 0; i < estudiantes.Count; i++)
                {
                    if (estudiantes[i].DNI == dni)
                    {
                        repetido = true;
                        break;
                    }
                }
                if (repetido)
                {
                    Console.WriteLine("ERROR: Este DNI ya esta registrado. Intente otro.");
                    continue;
                }
                dniValido = true;

            } while (!dniValido);

            estudiantes.Add (new Estudiante { Nombre = nombre, DNI = dni });
            Console.WriteLine("Estudiante registrado correctamente.");
            Console.WriteLine("\nPresione cualquier tecla para salir.");
            Console.ReadKey(true);
        }

        static void RegistrarCurso()
        {
            Console.Clear();
            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.WriteLine("-----------------------------");
            Console.WriteLine("-      Registrar CURSO      -");
            Console.WriteLine("-----------------------------");
            Console.ResetColor();

            string codigo;
            
            while (true)
            {
                Console.Write("Código del curso (6 dígitos): ");
                codigo = Console.ReadLine().Trim();

                if (codigo.Length != 6)
                {
                   Console.WriteLine("ERROR: El código debe tener 6 dígitos.");
                   continue;
                }

                bool esNumero = true;
                for (int i = 0; i < codigo.Length; i++)
                {
                   if (codigo[i] < '0' || codigo[i] > '9')
                   {
                      esNumero = false;
                      break;
                   }
                }

                if (!esNumero)
                {
                   Console.WriteLine("ERROR: El código solo debe contener números.");
                   continue;
                }

                bool repetido = false;

                for (int i = 0; i < cursos.Count; i++)
                {
                   if (cursos[i].Codigo == codigo)
                   {
                        repetido = true;
                        break;
                   }
                }

                if (repetido)
                {
                    Console.WriteLine("ERROR: Este código ya está registrado.");
                    continue;
                }

                break; 
            }

            string nombre;
            while(true)
            {
                Console.Write("Nombre del curso: ");
                nombre = Console.ReadLine().Trim();
                if (nombre == " ")
                {
                    Console.WriteLine("ERROR. El nombre no de ser vacio");
                    continue;
                }

                bool repetido = false;

                for (int i = 0; i < cursos.Count; i++)
                {
                    if (cursos[i].Nombre == nombre)
                    {
                        repetido = true;
                        break;
                    }
                }

                if (repetido)
                {
                    Console.WriteLine("ERROR: Este nombre ya está registrado.");
                    continue;
                }

                break;

            }

            decimal precio;
            while (true)
            {
                Console.Write("Precio del curso: ");
                if (!decimal.TryParse(Console.ReadLine(), out precio) || precio < 0)
                {
                    Console.WriteLine("ERROR: Precio inválido.");
                    continue;
                }
                break; 
            }


            cursos.Add(new Curso { Codigo = codigo, Nombre = nombre, Precio = precio });
            Console.WriteLine("Curso registrado correctamente.");
            Console.WriteLine("\nPresione cualquier tecla para salir.");
            Console.ReadKey();
        }

        static void SubmenuReportes()
        {
            int opcion = 0;
            string[] opciones = { "DOCENTE", "ESTUDIANTE", "CURSO", "VOLVER" };
            ConsoleKey tecla;

            do
            {
                Console.Clear();
                Console.BackgroundColor = ConsoleColor.Green;
                Console.ForegroundColor = ConsoleColor.Black;
                Console.WriteLine("-----------------------------");
                Console.WriteLine("-          REPORTES         -");
                Console.WriteLine("-----------------------------\n");
                Console.ResetColor();

                for (int i = 0; i < opciones.Length; i++)
                {
                    if (i == opcion) Console.WriteLine($"> {opciones[i]}");
                    else Console.WriteLine($"  {opciones[i]}");
                }

                tecla = Console.ReadKey(true).Key;

                if (tecla == ConsoleKey.DownArrow)
                    opcion = (opcion + 1) % opciones.Length;
                else if (tecla == ConsoleKey.UpArrow)
                    opcion = (opcion - 1 + opciones.Length) % opciones.Length;
                else if (tecla == ConsoleKey.Enter)
                {
                    if (opciones[opcion] == "DOCENTE") ListarDocentes();
                    else if (opciones[opcion] == "ESTUDIANTE") ListarEstudiantes();
                    else if (opciones[opcion] == "CURSO") ListarCursos();
                    else if (opciones[opcion] == "VOLVER") break;
                }

            } while (tecla != ConsoleKey.Escape);
        }

        static void ListarDocentes()
        {
            Console.Clear();
            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.WriteLine("-----------------------------");
            Console.WriteLine("-     LISTA DE DOCENTES     -");
            Console.WriteLine("-----------------------------");
            Console.ResetColor();

            if (docentes.Count == 0)
            {
                Console.WriteLine("No hay ningun docente registrado.");
            }
            else
            {
                for (int i = 0; i < docentes.Count; i++)
                {
                    Console.WriteLine("Nombre: " + docentes[i].Nombre + " | DNI: " + docentes[i].DNI);

                }
            }
            Console.WriteLine("\nPreione cualquier tecla para salir.");
            Console.ReadKey(true);

        }

        static void ListarEstudiantes()
        {
            Console.Clear();
            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.WriteLine("-----------------------------");
            Console.WriteLine("-    LISTA DE ESTUDIANTES   -");
            Console.WriteLine("-----------------------------");
            Console.ResetColor();

            if (estudiantes.Count == 0)
            {
                Console.WriteLine("No hay ningun Estudiante registrado.");
            }
            else
            {
                for (int i = 0; i < estudiantes.Count; i++)
                {
                    Console.WriteLine("Nombre: " + estudiantes[i].Nombre + " | DNI: " + estudiantes[i].DNI);
                }
            }
            Console.WriteLine("\nPreione cualquier tecla para salir.");
            Console.ReadKey(true);
        }

        static void ListarCursos()
        {
            Console.Clear();
            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.Black;   
            Console.WriteLine("-----------------------------");
            Console.WriteLine("-      LISTA DE CURSOS      -");
            Console.WriteLine("-----------------------------");
            Console.ResetColor();

            if (cursos.Count == 0)
            {
                Console.WriteLine("No hay ningun Curso registrado.");
            }
            else
            {
                for (int i = 0; i < cursos.Count; i++)
                {
                    Console.WriteLine("Nombre: " + cursos[i].Nombre + " | Codigo: " + cursos[i].Codigo + " | Precio: " + cursos[i].Precio);
                }
            }
            Console.WriteLine("\nPreione cualquier tecla para salir.");
            Console.ReadKey(true);
        }
    }
}

