using System;

namespace GestionLocation.DTO
{
    public class LocataireDTO
    {
        public string PrenomComplet { get; set; }
        public string PrenomSimple { get; set; }
        public string Nom { get; set; }
        public string NomPrenomSimple => $"{PrenomSimple} {Nom}";
        public string NomPrenomComplet => $"{PrenomComplet} {Nom}";
        public string Adresse { get; set; }
        public string CodePostal { get; set; }
        public string Ville { get; set; }
        public string? Email { get; set; }
        public string? Telephone { get; set; }
        public DateTime DateNaissance { get; set; }
        public string LieuNaissance { get; set; }
        public bool Archive { get; set; }
    }
}
