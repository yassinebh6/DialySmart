using DialySmart.Domain.Enums;

namespace DialySmart.Domain.Entities
{
    public class Utilisateur
    {
        public Guid Id { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Email { get; set; }
        public string MotDePasse { get; set; }
        public RoleUtilisateur Role { get; set; }
        public bool MFAActive { get; set; }
        public DateTime DateCreation { get; set; }
        public bool EstActif { get; set; }
    }
}