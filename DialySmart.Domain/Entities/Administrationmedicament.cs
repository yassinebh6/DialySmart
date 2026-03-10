using System;


namespace DialySmart.Domain.Entities
{
    public class AdministrationMedicament
    {
        public Guid Id { get; set; }
        public Guid PrescriptionId { get; set; }
        public Guid SeanceId { get; set; }
        public Guid InfirmierId { get; set; }
        public DateTime DateHeure { get; set; }
        public float DoseAdministree { get; set; }
        public string Notes { get; set; }
        public bool EstAdministree { get; set; }

        // Navigation
        public Prescription Prescription { get; set; }
        public Seance Seance { get; set; }
        public Utilisateur Infirmier { get; set; }
    }
}