using DialySmart.Domain.Enums;

namespace DialySmart.Domain.Entities
{
    public class Generateur
    {
        public Guid Id { get; set; }
        public Guid CentreDialyseId { get; set; }
        public string Marque { get; set; }
        public string Modele { get; set; }
        public DateTime DateMiseEnService { get; set; }
        public EtatGenerateur Etat { get; set; }
        public DateTime? ProchaineMaintenance { get; set; }
        public List<MaintenanceGenerateur>Historique { get; set; }
        public int NombreSeancesDepuisDessinfection { get; set; }
    }
}