using System;
using DialySmart.Domain.Enums;

namespace DialySmart.Domain.Entities
{
    public class MesureIntradialytique
    {
        public Guid Id { get; set; }
        public Guid SeanceId { get; set; }
        public DateTime Horodatage { get; set; }
        public float TASystolique { get; set; }
        public float TADiastolique { get; set; }
        public float Frequence { get; set; }
        public float DebitQb { get; set; }
        public float PFiltration { get; set; }
        public string Notes { get; set; }
        public bool AlerteDeclenchee { get; set; }
        public TypeAlerte? TypeAlerte { get; set; }

        // Navigation
        public Seance Seance { get; set; }
    }
}