using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionInscriptions.Models
{
    public class Inscription
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public DateTime Date { get; set; }
        
        [Required]
        public decimal Montant { get; set; }
        
        [Required]
        public string EtudiantMatricule { get; set; }
        
        [ForeignKey("EtudiantMatricule")]
        public virtual Etudiant Etudiant { get; set; }
        
        [Required]
        public string AnneeScolaireCode { get; set; }
        
        [ForeignKey("AnneeScolaireCode")]
        public virtual AnneeScolaire AnneeScolaire { get; set; }
        
        [Required]
        public string ClasseCode { get; set; }
        
        [ForeignKey("ClasseCode")]
        public virtual Classe Classe { get; set; }
    }
}