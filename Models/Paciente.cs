using System;

namespace DARIX_MEDICAL.Models
{
    public class Paciente
    {
        // Atributos privados (encapsulamiento)
        private string cedula;
        private string nombres;
        private int edad;
        private bool prioritario;

        // Constructor
        public Paciente(string cedula, string nombres,
                        int edad, bool prioritario)
        {
            this.cedula = cedula;
            this.nombres = nombres;
            this.edad = edad;
            this.prioritario = prioritario;
        }

        // Propiedades públicas
        public string Cedula => cedula;
        public string Nombres => nombres;
        public int Edad => edad;
        public bool Prioritario => prioritario;
    }
}