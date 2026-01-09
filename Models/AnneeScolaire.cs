using System.ComponentModel.DataAnnotations;

namespace GestionInscriptions.Models
{
    public class AnneeScolaire
    {
        [Key]
        [MaxLength(100)]
        public string Code { get; set; }
        
        [Required]
        public string Libelle { get; set; }
        
        [Required]
        public StatutAnnee Statut { get; set; }
        
        public virtual ICollection<Inscription> Inscriptions { get; set; }
    }
    
    public enum StatutAnnee
    {
        EN_COURS,
        CLOTURER
    }
}