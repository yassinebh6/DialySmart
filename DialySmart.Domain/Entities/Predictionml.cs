using System;
using System.Collections.Generic;
using DialySmart.Domain.Enums;

namespace DialySmart.Domain.Entities
{
    public class PredictionML
    {
        public Guid Id { get; set; }
        public Guid PatientId { get; set; }
        public Guid SeanceId { get; set; }
        public TypePrediction Type { get; set; }
        public float Score { get; set; }
        public NiveauRisque NiveauRisque { get; set; }
        public float Confiance { get; set; }
        public DateTime DatePrediction { get; set; }
        public string ModelVersion { get; set; }
        public bool EstAcquittee { get; set; }
        public Guid? AcquitteeParId { get; set; }

        // Navigation
        public Patient Patient { get; set; }
        public Seance Seance { get; set; }
        public Utilisateur AcquitteePar { get; set; }
        public ICollection<FacteurSHAP> Explicabilite { get; set; } = new List<FacteurSHAP>();
    }
}