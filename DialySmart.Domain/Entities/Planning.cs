using System;
using System.Collections.Generic;
using DialySmart.Domain.Enums;

namespace DialySmart.Domain.Entities
{
    public class Planning
    {
        public Guid Id { get; set; }
        public Guid CentreId { get; set; }
        public Guid PatientId { get; set; }
        public JourSemaine Jour { get; set; }
        public int NumeroShift { get; set; }
        public int NumeroPoste { get; set; }
        public DateTime DateDebut { get; set; }
        public DateTime? DateFin { get; set; }
        public bool EstActif { get; set; }

        // Navigation
        public Patient Patient { get; set; }
        public CentreDialyse Centre { get; set; }
        public ICollection<AbsenceSeance> Absences { get; set; } = new List<AbsenceSeance>();

        public void AffecterPoste(int numeroPoste)
        {
            throw new NotImplementedException();
        }

        public void SignalerAbsence(DateTime date, string motif)
        {
            throw new NotImplementedException();
        }

        public DateTime ObtenirProchaineSeance()
        {
            throw new NotImplementedException();
        }
    }
}