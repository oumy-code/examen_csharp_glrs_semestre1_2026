using System.ComponentModel.DataAnnotations;

namespace GestionInscriptions.Models
{
    public class Classe
    {
        [Key]
        [MaxLength(100)]
        public string Code { get; set; }
        
        [Required]
        public string Libelle { get; set; }
        
        public virtual ICollection<Inscription> Inscriptions { get; set; }
    }
}
