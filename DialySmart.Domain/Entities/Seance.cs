using System;
using System.Collections.Generic;
using DialySmart.Domain.Enums;
using DialySmart.Domain.ValueObjects;

namespace DialySmart.Domain.Entities
{
    public class Seance
    {
        public Guid Id { get; set; }
        public Guid PatientId { get; set; }
        public Guid InfirmierId { get; set; }
        public Guid PlanningId { get; set; }
        public Guid GenerateurId { get; set; }
        public DateTime DateHeure { get; set; }
        public int DureeMinutes { get; set; }
        public StatutSeance Statut { get; set; }
        public ParametresPreSeance Parametres { get; set; }
        public ParametresPostSeance Resultats { get; set; }
        public string Notes { get; set; }
        public float KtV { get; set; }
        public bool IncidentSignale { get; set; }

        // Navigation
        public Patient Patient { get; set; }
        public Utilisateur Infirmier { get; set; }
        public Planning Planning { get; set; }
        public Generateur Generateur { get; set; }
        public ICollection<MesureIntradialytique> Mesures { get; set; } = new List<MesureIntradialytique>();
        public ICollection<AdministrationMedicament> Administrations { get; set; } = new List<AdministrationMedicament>();
        public ICollection<PredictionML> Predictions { get; set; } = new List<PredictionML>();

        public void DemarrerSeance()
        {
            Statut = StatutSeance.EnCours;
        }

        public void TerminerSeance()
        {
            Statut = StatutSeance.Terminee;
            KtV = CalculerKtV();
        }

        public float CalculerKtV()
        {
            // Formule de Daugirdas II — à implémenter avec les valeurs d'urée pré/post
            throw new NotImplementedException();
        }

        public string GenererCompteRendu()
        {
            throw new NotImplementedException();
        }
    }
}