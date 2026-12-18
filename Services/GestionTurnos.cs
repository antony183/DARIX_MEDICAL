using System;
using DARIX_MEDICAL.Models;

namespace DARIX_MEDICAL.Services
{
    public class GestionTurnos
    {
        // Vector de estructuras
        private readonly Turno[] turnos = new Turno[40];

        // Matriz de disponibilidad: 5 dias y 8 horarios
        private readonly bool[,] disponibilidad = new bool[5, 8];

        private int cantidad = 0;

        public int Cantidad => cantidad;

        // Registrar un turno
        public void RegistrarTurno(Turno turno)
        {
            if (cantidad >= turnos.Length)
                throw new InvalidOperationException(
                    "No hay espacio para mas turnos.");

            if (turno.Paciente == null)
                throw new ArgumentException("Paciente no valido.");

            if (turno.Paciente.Cedula.Length != 10 ||
                !long.TryParse(turno.Paciente.Cedula, out _))
                throw new ArgumentException(
                    "La cedula debe contener 10 digitos.");

            if (string.IsNullOrWhiteSpace(turno.Paciente.Nombres))
                throw new ArgumentException(
                    "Ingrese los nombres del paciente.");

            if (turno.Paciente.Edad < 0 ||
                turno.Paciente.Edad > 120)
                throw new ArgumentException("Edad no valida.");

            if (string.IsNullOrWhiteSpace(turno.Especialidad))
                throw new ArgumentException(
                    "Seleccione una especialidad.");

            if (turno.ValorConsulta <= 0)
                throw new ArgumentException(
                    "El valor debe ser mayor que cero.");

            if (turno.Dia < 0 || turno.Dia >= 5 ||
                turno.Horario < 0 || turno.Horario >= 8)
                throw new ArgumentException(
                    "Dia u horario no valido.");

            if (disponibilidad[turno.Dia, turno.Horario])
                throw new InvalidOperationException(
                    "El horario seleccionado ya esta ocupado.");

            turno.Ocupado = true;

            turnos[cantidad] = turno;

            disponibilidad[turno.Dia, turno.Horario] = true;

            cantidad++;
        }

        // Visualizar todos los turnos
        public Turno[] ObtenerTurnos()
        {
            Turno[] resultado = new Turno[cantidad];

            Array.Copy(turnos, resultado, cantidad);

            return resultado;
        }

        // Consultar turnos por cedula
        public Turno[] BuscarPorCedula(string cedula)
        {
            Turno[] resultado = new Turno[cantidad];

            int encontrados = 0;

            for (int i = 0; i < cantidad; i++)
            {
                if (turnos[i].Paciente.Cedula == cedula)
                {
                    resultado[encontrados] = turnos[i];
                    encontrados++;
                }
            }

            Array.Resize(ref resultado, encontrados);

            return resultado;
        }

        // Obtener matriz de disponibilidad
        public bool[,] ObtenerDisponibilidad()
        {
            return (bool[,])disponibilidad.Clone();
        }

        // Calcular ingresos totales
        public decimal ObtenerIngresos()
        {
            decimal total = 0;

            for (int i = 0; i < cantidad; i++)
            {
                total += turnos[i].ValorConsulta;
            }

            return total;
        }

        // Contar pacientes prioritarios
        public int ObtenerPrioritarios()
        {
            int total = 0;

            for (int i = 0; i < cantidad; i++)
            {
                if (turnos[i].Paciente.Prioritario)
                    total++;
            }

            return total;
        }

        // Calcular turnos disponibles
        public int ObtenerDisponibles()
        {
            return disponibilidad.Length - cantidad;
        }
    }
}