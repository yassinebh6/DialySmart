using System;
using System.Collections.Generic;
using DialySmart.Domain.Enums;

namespace DialySmart.Domain.ValueObjects
{
    public class RequetePrediction
    {
        public Guid PatientId { get; set; }
        public TypePrediction Type { get; set; }
        public Dictionary<string, float> Features { get; set; } = new Dictionary<string, float>();
        public string ModelVersion { get; set; }

        public static RequetePrediction CreerDepuisPatient(
            Entities.Patient patient,
            Entities.Seance seance)
        {
            throw new NotImplementedException();
        }
    }

    public class ReponsePrediction
    {
        public float Score { get; set; }
        public NiveauRisque Niveau { get; set; }
        public float Confiance { get; set; }
        public List<Entities.FacteurSHAP> Shap { get; set; } = new List<Entities.FacteurSHAP>();
        public string ModelVersion { get; set; }
        public int TempsInferenceMs { get; set; }
    }
}