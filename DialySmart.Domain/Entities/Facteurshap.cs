using System;

namespace DialySmart.Domain.Entities
{
    public class FacteurSHAP
    {
        public Guid Id { get; set; }
        public Guid PredictionMLId { get; set; }
        public string Feature { get; set; }
        public float Valeur { get; set; }
        public float ShapValue { get; set; }
        public string Interpretation { get; set; }
        public int Rang { get; set; }

        // Navigation
        public PredictionML Prediction { get; set; }
    }
}