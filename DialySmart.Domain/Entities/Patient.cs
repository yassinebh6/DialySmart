using System;
using System.Collections.Generic;
using DialySmart.Domain.Enums;

namespace DialySmart.Domain.Entities
{
    public class Patient
    {
        public Guid Id { get; set; }
        public string CIN { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public DateTime DateNaissance { get; set; }
        public Sexe Sexe { get; set; }
        public string Telephone { get; set; }
        public string GroupeSanguin { get; set; }
        public StatutPatient Statut { get; set; }
        public DateTime DateDebutDialyse { get; set; }
        public TypeAccesVasculaire AccesVasculaire { get; set; }
        public float PoidsSecCible { get; set; }
        public string Allergies { get; set; }
        public string Antecedents { get; set; }
        public Guid CentreId { get; set; }

        // Navigation
        public CentreDialyse Centre { get; set; }
        public ICollection<Seance> Seances { get; set; } = new List<Seance>();
        public ICollection<BilanBiologique> Bilans { get; set; } = new List<BilanBiologique>();
        public ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();
        public ICollection<Planning> Plannings { get; set; } = new List<Planning>();
        public ICollection<PredictionML> Predictions { get; set; } = new List<PredictionML>();

        public int CalculerAge()
        {
            var aujourd = DateTime.Today;
            var age = aujourd.Year - DateNaissance.Year;
            if (DateNaissance.Date > aujourd.AddYears(-age)) age--;
            return age;
        }

        public BilanBiologique ObtenirDernierBilan()
        {
            throw new NotImplementedException();
        }

        public Seance ObtenirProchaineSéance()
        {
            throw new NotImplementedException();
        }

        public byte[] ExporterDossierPDF()
        {
            throw new NotImplementedException();
        }
    }
}