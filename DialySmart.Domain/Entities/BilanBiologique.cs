using System;
using System.Collections.Generic;
using System.Text;
using DialySmart.Domain.Enums;
using DialySmart.Domain.ValueObjects;

namespace DialySmart.Domain.Entities
{
    internal class BilanBiologique
    {
        public Guid Id { get; set; }
        public Guid PatientId { get; set; }
        public Guid MedecinId { get; set; }
        public DateTime DatePrelevement { get; set; }
        public DateTime? DateSaisie { get; set; }
        public string Laboratoire { get; set; }
        public SourceImport Source { get; set; }
        public MarqueursBiologiques Marqueurs { get; set; }
        public float KtV { get; set; }
        public float URR { get; set; }
        public bool ContientAnomalies { get; set; }
        public List<AlerteBiologique>Alertes { get; set; }
    }
}
