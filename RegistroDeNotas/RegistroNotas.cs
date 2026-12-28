using System;
using System.Collections.Generic;

namespace RegistroDeNotas;

public class RegistroNotas
{
    private readonly List<Estudiante> estudiantes = new();

    public IReadOnlyList<Estudiante> Estudiantes =>
        estudiantes.AsReadOnly();

    public bool MatricularEstudiante(
        string nombre, string apellido, string codigo)
    {
        if (BuscarEstudiante(codigo) != null)
            return false;

        estudiantes.Add(new Estudiante(nombre, apellido, codigo));
        return true;
    }

    public Estudiante? BuscarEstudiante(string codigo)
    {
        return estudiantes.Find(e =>
            e.Codigo.Equals(codigo,
                StringComparison.OrdinalIgnoreCase));
    }

    public bool RegistrarNotas(
        string codigo,
        double participacion,
        double deberes,
        double lecciones,
        double examen)
    {
        Estudiante? estudiante = BuscarEstudiante(codigo);

        if (estudiante == null)
            return false;

        estudiante.RegistrarNotas(
            participacion, deberes, lecciones, examen);

        return true;
    }
}