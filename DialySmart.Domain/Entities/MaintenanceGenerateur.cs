using DialySmart.Domain.Enums;

namespace DialySmart.Domain.Entities
{
    public class MaintenanceGenerateur
    {
        public Guid Id { get; set; }
        public Guid GenerateurId { get; set; }
        public Guid UtilisateurId { get; set; }
        public TypeMaintenance Type { get; set; }
        public DateTime DateIntervention { get; set; }
        public string Description { get; set; }
        public string PiecesRemplacees { get; set; }
        public bool EstComplete { get; set; }
        public DateTime? ProchaineMaintenance { get; set; }
    }
}