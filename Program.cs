
using System;
using System.IO;

namespace ProyectoIntegrador
{
    public class Estudiante
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public double Nota1 { get; set; }
        public double Nota2 { get; set; }
        public double Nota3 { get; set; }

        // Propiedad calculada: Promedio
        public double Promedio
        {
            get { return (Nota1 + Nota2 + Nota3) / 3; }
        }

        // Método para mostrar información del estudiante
        public string MostrarInfo()
        {
            return $"{Id}\t{Nombre}\t{Apellido}\t{Nota1}\t{Nota2}\t{Nota3}\t{Promedio:F2}";
        }

        // Método para guardar en archivo (formato CSV)
        public string ToCSV()
        {
            return $"{Id}|{Nombre}|{Apellido}|{Nota1}|{Nota2}|{Nota3}";
        }
    }

    internal class Program
    {
        // Arreglo de estudiantes (máximo 100)
        static Estudiante[] estudiantes = new Estudiante[100];
        static int cantidadEstudiantes = 0;
        static string archivoDatos = "estudiantes.txt";
        static int contadorId = 1;

        static void Main(string[] args)
        {
            Console.WriteLine("============================================");
            Console.WriteLine("   SISTEMA DE GESTIÓN DE ESTUDIANTES");
            Console.WriteLine("   PROYECTO INTEGRADOR - FUNDAMENTOS DE PROGRAMACIÓN");
            Console.WriteLine("============================================\n");

            // Cargar datos guardados anteriormente
            CargarDatos();

            int opcion;
            do
            {
                MostrarMenu();
                opcion = LeerEntero("Seleccione una opción: ");

                switch (opcion)
                {
                    case 1:
                        AgregarEstudiante();
                        break;
                    case 2:
                        ListarEstudiantes();
                        break;
                    case 3:
                        BuscarEstudiante();
                        break;
                    case 4:
                        ModificarEstudiante();
                        break;
                    case 5:
                        EliminarEstudiante();
                        break;
                    case 6:
                        MostrarEstadisticas();
                        break;
                    case 7:
                        GuardarDatos();
                        Console.WriteLine("¡Hasta luego!");
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Intente de nuevo.");
                        break;
                }
            } while (opcion != 7);
        }
        static void MostrarMenu()
        {
            Console.WriteLine("\n--- MENÚ PRINCIPAL ---");
            Console.WriteLine("1. Agregar estudiante");
            Console.WriteLine("2. Listar todos los estudiantes");
            Console.WriteLine("3. Buscar estudiante por ID");
            Console.WriteLine("4. Modificar notas de un estudiante");
            Console.WriteLine("5. Eliminar estudiante");
            Console.WriteLine("6. Mostrar estadísticas");
            Console.WriteLine("7. Guardar y salir");
        }

        // ========== 1. AGREGAR ESTUDIANTE ==========
        static void AgregarEstudiante()
        {
            Console.WriteLine("\n--- AGREGAR ESTUDIANTE ---");

            if (cantidadEstudiantes >= 100)
            {
                Console.WriteLine("No se pueden agregar más estudiantes. Límite alcanzado.");
                return;
            }

            Estudiante nuevo = new Estudiante();
            nuevo.Id = contadorId;
            contadorId++;

            Console.Write("Ingrese nombre: ");
            nuevo.Nombre = Console.ReadLine();

            Console.Write("Ingrese apellido: ");
            nuevo.Apellido = Console.ReadLine();

            Console.Write("Ingrese nota 1 (0-20): ");
            nuevo.Nota1 = LeerNota();

            Console.Write("Ingrese nota 2 (0-20): ");
            nuevo.Nota2 = LeerNota();

            Console.Write("Ingrese nota 3 (0-20): ");
            nuevo.Nota3 = LeerNota();

            estudiantes[cantidadEstudiantes] = nuevo;
            cantidadEstudiantes++;

            Console.WriteLine($"\nEstudiante agregado correctamente. ID asignado: {nuevo.Id}");
        }

        // ========== 2. LISTAR ESTUDIANTES ==========
        static void ListarEstudiantes()
        {
            Console.WriteLine("\n--- LISTA DE ESTUDIANTES ---");

            if (cantidadEstudiantes == 0)
            {
                Console.WriteLine("No hay estudiantes registrados.");
                return;
            }

            Console.WriteLine("\nID\tNOMBRE\tAPELLIDO\tNOTA1\tNOTA2\tNOTA3\tPROMEDIO");
            Console.WriteLine("------------------------------------------------------------");

            for (int i = 0; i < cantidadEstudiantes; i++)
            {
                Console.WriteLine(estudiantes[i].MostrarInfo());
            }
        }

        // ========== 3. BUSCAR ESTUDIANTE ==========
        static void BuscarEstudiante()
        {
            Console.WriteLine("\n--- BUSCAR ESTUDIANTE ---");

            if (cantidadEstudiantes == 0)
            {
                Console.WriteLine("No hay estudiantes registrados.");
                return;
            }

            int id = LeerEntero("Ingrese ID del estudiante: ");
            int posicion = BuscarPorId(id);

            if (posicion != -1)
            {
                Estudiante e = estudiantes[posicion];
                Console.WriteLine($"\nID: {e.Id}");
                Console.WriteLine($"Nombre: {e.Nombre}");
                Console.WriteLine($"Apellido: {e.Apellido}");
                Console.WriteLine($"Nota 1: {e.Nota1}");
                Console.WriteLine($"Nota 2: {e.Nota2}");
                Console.WriteLine($"Nota 3: {e.Nota3}");
                Console.WriteLine($"Promedio: {e.Promedio:F2}");
            }
            else
            {
                Console.WriteLine($"No se encontró estudiante con ID {id}");
            }
        }

        // ========== 4. MODIFICAR ESTUDIANTE ==========
        static void ModificarEstudiante()
        {
            Console.WriteLine("\n--- MODIFICAR NOTAS DE ESTUDIANTE ---");

            if (cantidadEstudiantes == 0)
            {
                Console.WriteLine("No hay estudiantes registrados.");
                return;
            }

            int id = LeerEntero("Ingrese ID del estudiante: ");
            int posicion = BuscarPorId(id);

            if (posicion != -1)
            {
                Estudiante e = estudiantes[posicion];
                Console.WriteLine($"\nDatos actuales de {e.Nombre} {e.Apellido}:");
                Console.WriteLine($"Nota 1: {e.Nota1}");
                Console.WriteLine($"Nota 2: {e.Nota2}");
                Console.WriteLine($"Nota 3: {e.Nota3}");

                Console.WriteLine("\nIngrese las nuevas notas:");
                Console.Write("Nueva nota 1 (0-20): ");
                e.Nota1 = LeerNota();
                Console.Write("Nueva nota 2 (0-20): ");
                e.Nota2 = LeerNota();
                Console.Write("Nueva nota 3 (0-20): ");
                e.Nota3 = LeerNota();

                Console.WriteLine("\nNotas actualizadas correctamente.");
                Console.WriteLine($"Nuevo promedio: {e.Promedio:F2}");
            }
            else
            {
                Console.WriteLine($"No se encontró estudiante con ID {id}");
            }
        }

        // ========== 5. ELIMINAR ESTUDIANTE ==========
        static void EliminarEstudiante()
        {
            Console.WriteLine("\n--- ELIMINAR ESTUDIANTE ---");

            if (cantidadEstudiantes == 0)
            {
                Console.WriteLine("No hay estudiantes registrados.");
                return;
            }

            int id = LeerEntero("Ingrese ID del estudiante a eliminar: ");
            int posicion = BuscarPorId(id);

            if (posicion != -1)
            {
                Estudiante e = estudiantes[posicion];
                Console.Write($"¿Está seguro de eliminar a {e.Nombre} {e.Apellido}? (s/n): ");
                string confirmacion = Console.ReadLine();
                if (confirmacion.ToLower() == "s")
                {
                    // Mover los elementos siguientes una posición hacia atrás
                    for (int i = posicion; i < cantidadEstudiantes - 1; i++)
                    {
                        estudiantes[i] = estudiantes[i + 1];
                    }
                    cantidadEstudiantes--;
                    Console.WriteLine("Estudiante eliminado correctamente.");
                }
                else
                {
                    Console.WriteLine("Operación cancelada.");
                }
            }
            else
            {
                Console.WriteLine($"No se encontró estudiante con ID {id}");
            }
        }

        // ========== 6. ESTADÍSTICAS ==========
        static void MostrarEstadisticas()
        {
            Console.WriteLine("\n--- ESTADÍSTICAS DEL SISTEMA ---");

            if (cantidadEstudiantes == 0)
            {
                Console.WriteLine("No hay estudiantes registrados.");
                return;
            }

            // Calcular promedio general
            double sumaPromedios = 0;
            for (int i = 0; i < cantidadEstudiantes; i++)
            {
                sumaPromedios += estudiantes[i].Promedio;
            }
            double promedioGeneral = sumaPromedios / cantidadEstudiantes;

            // Encontrar mejor y peor estudiante
            int mejorIndice = 0;
            int peorIndice = 0;
            for (int i = 1; i < cantidadEstudiantes; i++)
            {
                if (estudiantes[i].Promedio > estudiantes[mejorIndice].Promedio)
                    mejorIndice = i;
                if (estudiantes[i].Promedio < estudiantes[peorIndice].Promedio)
                    peorIndice = i;
            }

            // Contar aprobados y desaprobados (promedio >= 10.5)
            int aprobados = 0;
            int desaprobados = 0;
            for (int i = 0; i < cantidadEstudiantes; i++)
            {
                if (estudiantes[i].Promedio >= 10.5)
                    aprobados++;
                else
                    desaprobados++;
            }

            Console.WriteLine($"\nTotal de estudiantes: {cantidadEstudiantes}");
            Console.WriteLine($"Promedio general del curso: {promedioGeneral:F2}");
            Console.WriteLine($"Mejor estudiante: {estudiantes[mejorIndice].Nombre} {estudiantes[mejorIndice].Apellido} (Promedio: {estudiantes[mejorIndice].Promedio:F2})");
            Console.WriteLine($"Peor estudiante: {estudiantes[peorIndice].Nombre} {estudiantes[peorIndice].Apellido} (Promedio: {estudiantes[peorIndice].Promedio:F2})");
            Console.WriteLine($"Aprobados (promedio >= 10.5): {aprobados}");
            Console.WriteLine($"Desaprobados: {desaprobados}");
        }

        // ========== FUNCIÓN AUXILIAR: BUSCAR POR ID ==========
        static int BuscarPorId(int id)
        {
            for (int i = 0; i < cantidadEstudiantes; i++)
            {
                if (estudiantes[i].Id == id)
                    return i;
            }
            return -1;
        }

        // ========== PERSISTENCIA: GUARDAR EN ARCHIVO ==========
        static void GuardarDatos()
        {
            try
            {
                StreamWriter writer = new StreamWriter(archivoDatos);
                for (int i = 0; i < cantidadEstudiantes; i++)
                {
                    writer.WriteLine(estudiantes[i].ToCSV());
                }
                writer.Close();
                Console.WriteLine("Datos guardados correctamente.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al guardar: {ex.Message}");
            }
        }

        // ========== PERSISTENCIA: CARGAR DESDE ARCHIVO ==========
        static void CargarDatos()
        {
            if (!File.Exists(archivoDatos))
            {
                Console.WriteLine("No se encontraron datos previos. Iniciando sistema nuevo.");
                return;
            }

            try
            {
                string[] lineas = File.ReadAllLines(archivoDatos);
                int maxId = 0;
                for (int i = 0; i < lineas.Length; i++)
                {
                    string[] datos = lineas[i].Split('|');
                    Estudiante est = new Estudiante();
                    est.Id = int.Parse(datos[0]);
                    est.Nombre = datos[1];
                    est.Apellido = datos[2];
                    est.Nota1 = double.Parse(datos[3]);
                    est.Nota2 = double.Parse(datos[4]);
                    est.Nota3 = double.Parse(datos[5]);

                    estudiantes[cantidadEstudiantes] = est;
                    cantidadEstudiantes++;

                    if (est.Id > maxId) maxId = est.Id;
                }
                contadorId = maxId + 1;
                Console.WriteLine($"Se cargaron {cantidadEstudiantes} estudiantes.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al cargar: {ex.Message}");
            }
        }

        // ========== FUNCIONES AUXILIARES DE VALIDACIÓN ==========
        static int LeerEntero(string mensaje)
        {
            int resultado;
            Console.Write(mensaje);
            while (!int.TryParse(Console.ReadLine(), out resultado))
            {
                Console.Write("Entrada no válida. Ingrese un número: ");
            }
            return resultado;
        }

        static double LeerNota()
        {
            double nota;
            while (!double.TryParse(Console.ReadLine(), out nota) || nota < 0 || nota > 20)
            {
                Console.Write("Nota no válida. Ingrese un valor entre 0 y 20: ");
            }
            return nota;
        }
    }
}
