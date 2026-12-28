
using System;
using System.Globalization;
using RegistroDeNotas;

RegistroNotas registro = new RegistroNotas();

bool continuar = true;

while (continuar)
{
    Console.WriteLine("\n================================");
    Console.WriteLine("       REGISTRO DE NOTAS");
    Console.WriteLine("================================");
    Console.WriteLine("1. Matricular estudiante");
    Console.WriteLine("2. Registrar notas");
    Console.WriteLine("3. Imprimir notas");
    Console.WriteLine("4. Salir");
    Console.WriteLine("================================");
    Console.Write("Seleccione una opcion: ");

    string opcion = Console.ReadLine() ?? "";

    switch (opcion)
    {
        case "1":
            Matricular();
            break;

        case "2":
            Registrar();
            break;

        case "3":
            Imprimir();
            break;

        case "4":
            continuar = false;
            Console.WriteLine("\nGracias por utilizar el sistema.");
            break;

        default:
            Console.WriteLine("\nOpcion no valida.");
            break;
    }
}

// ======================================
// MATRICULAR ESTUDIANTE
// ======================================

void Matricular()
{
    Console.WriteLine("\n--- MATRICULAR ESTUDIANTE ---");

    string nombre = LeerTexto("Ingrese el nombre: ");
    string apellido = LeerTexto("Ingrese el apellido: ");
    string codigo = LeerTexto("Ingrese codigo del estudiante: ");

    bool resultado = registro.MatricularEstudiante(
        nombre, apellido, codigo);

    if (resultado)
        Console.WriteLine("\nEstudiante matriculado correctamente.");
    else
        Console.WriteLine("\nError: El codigo ya esta registrado.");
}

// ======================================
// REGISTRAR NOTAS
// ======================================

void Registrar()
{
    Console.WriteLine("\n--- REGISTRAR NOTAS ---");

    string codigo = LeerTexto("Ingrese el codigo del estudiante: ");

    Estudiante? estudiante = registro.BuscarEstudiante(codigo);

    if (estudiante == null)
    {
        Console.WriteLine("\nNo existe un estudiante con ese codigo.");
        return;
    }

    Console.WriteLine($"\nEstudiante: {estudiante.Nombre} {estudiante.Apellido}");

    double participacion = LeerNota("Participacion en clase: ");
    double deberes = LeerNota("Deberes: ");
    double lecciones = LeerNota("Lecciones: ");
    double examen = LeerNota("Examen: ");

    registro.RegistrarNotas(
        codigo,
        participacion,
        deberes,
        lecciones,
        examen);

    Console.WriteLine("\nNotas registradas correctamente.");
    Console.WriteLine($"Promedio: {estudiante.Promedio:F2}");
}

// ======================================
// IMPRIMIR NOTAS
// ======================================

void Imprimir()
{
    Console.WriteLine("\n==================== REGISTRO DE NOTAS ====================");

    if (registro.Estudiantes.Count == 0)
    {
        Console.WriteLine("No existen estudiantes matriculados.");
        return;
    }

    Console.WriteLine(
        "{0,-22} {1,6} {2,6} {3,6} {4,6} {5,8}",
        "ESTUDIANTE", "PART", "DEB", "LEC", "EXA", "PROM");

    Console.WriteLine(new string('-', 65));

    foreach (Estudiante estudiante in registro.Estudiantes)
    {
        if (estudiante.TieneNotas)
        {
            Console.WriteLine(
                "{0,-22} {1,6:F2} {2,6:F2} {3,6:F2} {4,6:F2} {5,8:F2}",
                (estudiante.Nombre + " " + estudiante.Apellido),
                estudiante.Participacion,
                estudiante.Deberes,
                estudiante.Lecciones,
                estudiante.Examen,
                estudiante.Promedio);
        }
        else
        {
            Console.WriteLine(
                "{0,-22} {1,6} {2,6} {3,6} {4,6} {5,8}",
                (estudiante.Nombre + " " + estudiante.Apellido),
                "-", "-", "-", "-", "Pend.");
        }
    }

    Console.WriteLine(new string('-', 65));
}

// ======================================
// VALIDAR TEXTOS
// ======================================

string LeerTexto(string mensaje)
{
    string valor;

    do
    {
        Console.Write(mensaje);
        valor = (Console.ReadLine() ?? "").Trim();

        if (string.IsNullOrWhiteSpace(valor))
            Console.WriteLine("Este campo no puede estar vacio.");

    } while (string.IsNullOrWhiteSpace(valor));

    return valor;
}

// ======================================
// VALIDAR NOTAS ENTRE 0 Y 10
// ======================================

double LeerNota(string mensaje)
{
    double nota;

    while (true)
    {
        Console.Write(mensaje);

        string entrada = (Console.ReadLine() ?? "").Trim();

        bool valido = double.TryParse(
            entrada,
            NumberStyles.Float,
            CultureInfo.CurrentCulture,
            out nota);

        if (!valido)
        {
            valido = double.TryParse(
                entrada.Replace(',', '.'),
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out nota);
        }

        if (valido && !double.IsNaN(nota) &&
            !double.IsInfinity(nota) && nota >= 0 && nota <= 10)
        {
            return nota;
        }

        Console.WriteLine("Error: Ingrese una nota numerica entre 0 y 10.");
    }
}
