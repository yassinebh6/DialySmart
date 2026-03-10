using System;
using DialySmart.Domain.Enums;

namespace DialySmart.Domain.Entities
{
    public class AbsenceSeance
    {
        public Guid Id { get; set; }
        public Guid PlanningId { get; set; }
        public DateTime DateAbsence { get; set; }
        public MotifAbsence Motif { get; set; }
        public string Details { get; set; }
        public bool EstJustifiee { get; set; }

        // Navigation
        public Planning Planning { get; set; }
    }
}