using System;

namespace DARIX_MEDICAL.Models
{
    public struct Turno
    {
        public Paciente Paciente { get; set; }
        public string Especialidad { get; set; }
        public char CodigoEspecialidad { get; set; }
        public int Dia { get; set; }
        public int Horario { get; set; }
        public decimal ValorConsulta { get; set; }
        public bool Ocupado { get; set; }
    }
}