using System;
using System.Collections.Generic;
using System.Text;

namespace DialySmart.Domain.Entities
{
    internal class AuditLog
    {
        public Guid Id { get; set; }
        public Guid UtilisateurId { get; set; }
        public string Action { get; set; }
        public string Entite { get; set; }
        public string AnciennesValeur { get; set; }
        public string NouvellesValeur { get; set; }
        public DateTime Horodatage { get; set; }
        public string AdresseIP { get; set; }
        public string UserAgent { get; set; }
        public bool Critique { get; set; }
    }
}
