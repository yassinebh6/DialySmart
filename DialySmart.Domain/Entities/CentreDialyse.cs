using System;
using System.Collections.Generic;
using System.Text;

namespace DialySmart.Domain.Entities
{
    internal class CentreDialyse
    {
        public Guid Id { get; set; }
        public string Nom { get; set; }
        public string Adresse { get; set; }
        public string Ville { get; set; }
        public string Telephone { get; set; }
        public DateTime DateCreation { get; set; }
        public string NumeroAgrement { get; set; }
        public List<Utilisateur>Equipe { get; set; }
        public List<Generateur>Equipements { get; set; }

    }
}
