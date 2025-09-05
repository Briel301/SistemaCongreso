using CongressSystem.Models;

namespace CongressSystem.ViewModels
{
    public class ReporteVM
    {

        public int? FacultadId { get; set; }
        public int? CarreraId { get; set; }
        public int? JornadaId { get; set; }
        public int? PensumId { get; set; }
        public int? CursoId { get; set; }

        public string? Carrera { get; set; }
        public string? Jornada { get; set; }
        public string? Semestre { get; set; }
        public string? Curso { get; set; }

        public List<DateTime> FechasExpoCarrera { get; set; }
        public List<listaAsistencia> AsistenciaAlumnos { get; set; }
        public List<Persona> Alumnos { get; set; }

    }

    public class listaAsistencia
    {
        public DateTime FechaExposicion { get; set; }
        public int CodigoPersona { get; set; }
        public bool EstadoAsistencia { get; set; }
    }
}
