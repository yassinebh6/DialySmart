using DialySmart.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DialySmart.Domain.Entities
{
    internal class AlerteBiologique
    {
        public Guid Id { get; set; }
        public Guid BilanId { get; set; }
        public string Marqueur { get; set; }
        public float Valeur { get; set; }
        public float? ValeurMax { get; set; }
        public float? ValeurMin { get; set; }
        public NiveauAlerte Niveau { get; set; }
        public string Message { get; set; }
        public bool EstTraitee { get; set; }
        public DateTime? DateAlerte { get; set; }
    }
}
