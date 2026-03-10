using System;
using System.Collections.Generic;
using System.Text;
using DialySmart.Domain.Enums;

namespace DialySmart.Domain.Entities
{
    internal class Prescription
    {
        public Guid Id { get; set; }
        public Guid PatientId { get; set; }
        public Guid MedecinId { get; set; }
        public string Medicament { get; set; }
        public TypeMedicament Type { get; set; }
        public float Dosage { get; set; }
        public string Unite { get; set; }
        public string TypeDialyse { get; set; }
        public string Frequence { get; set; }
        public string Duree { get; set; }
        public DateTime DateDebut { get; set; }
        public DateTime? DateFin { get; set; }
    }
}
