using System;

namespace DialySmart.Domain.ValueObjects
{
    public class ParametresPreSeance
    {
        public float TensionArtSystolique { get; set; }
        public float TensionArtDiastolique { get; set; }
        public float Poids { get; set; }
        public float PoidsSecCible { get; set; }
        public float UltraFiltrationPrevue { get; set; }
        public float DebitQb { get; set; }
        public float Temperature { get; set; }
        public string AccesVasculaire { get; set; }
        public string AspectAcces { get; set; }
        public string TraitementEnCours { get; set; }
    }

    public class ParametresPostSeance
    {
        public float TensionArtSystolique { get; set; }
        public float TensionArtDiastolique { get; set; }
        public float Poids { get; set; }
        public float PoidsPerdu { get; set; }
        public float UltraFiltrationReelle { get; set; }
        public float KtV { get; set; }
        public float URR { get; set; }
        public string EtatGeneral { get; set; }
        public string Incidents { get; set; }
        public DateTime HeureDebranchement { get; set; }
    }
}