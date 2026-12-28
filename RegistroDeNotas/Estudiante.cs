namespace RegistroDeNotas;

public class Estudiante
{
    // Datos personales
    public string Nombre { get; private set; }
    public string Apellido { get; private set; }
    public string Codigo { get; private set; }

    // Calificaciones
    public double Participacion { get; private set; }
    public double Deberes { get; private set; }
    public double Lecciones { get; private set; }
    public double Examen { get; private set; }

    // Control de registro de notas
    public bool TieneNotas { get; private set; }

    // Calculo del promedio
    public double Promedio
    {
        get
        {
            return TieneNotas
                ? (Participacion + Deberes + Lecciones + Examen) / 4
                : 0;
        }
    }

    // Constructor
    public Estudiante(string nombre, string apellido, string codigo)
    {
        Nombre = nombre;
        Apellido = apellido;
        Codigo = codigo;
        TieneNotas = false;
    }

    // Metodo para registrar calificaciones
    public void RegistrarNotas(double participacion,
        double deberes,
        double lecciones,
        double examen)
    {
        Participacion = participacion;
        Deberes = deberes;
        Lecciones = lecciones;
        Examen = examen;

        TieneNotas = true;
    }
}