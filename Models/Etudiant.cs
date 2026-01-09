using System.ComponentModel.DataAnnotations;

namespace GestionInscriptions.Models
{
    public class Etudiant
    {
        [Key]
        [MaxLength(100)]
        public string Matricule { get; set; }
        
        [Required]
        public string Nom { get; set; }
        
        [Required]
        public string Prenom { get; set; }
        
        public virtual ICollection<Inscription> Inscriptions { get; set; }
    }
}