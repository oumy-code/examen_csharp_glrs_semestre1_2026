using System.ComponentModel.DataAnnotations;

namespace GestionInscriptions.ViewModels
{
    public class InscriptionViewModel
    {
        [Required(ErrorMessage = "Veuillez sélectionner un étudiant")]
        [Display(Name = "Étudiant")]
        public string EtudiantMatricule { get; set; }
        
        [Required(ErrorMessage = "Veuillez sélectionner une classe")]
        [Display(Name = "Classe")]
        public string ClasseCode { get; set; }
        
        [Required(ErrorMessage = "Veuillez sélectionner une année scolaire")]
        [Display(Name = "Année Scolaire")]
        public string AnneeScolaireCode { get; set; }
        
        [Required(ErrorMessage = "Le montant est requis ")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Le montant doit être supérieur à 0")]
        [Display(Name = "Montant")]
        public decimal Montant { get; set; }
        
        [Display(Name = "Date d'inscription")]
        public DateTime Date { get; set; } =DateTime.Now;
    }
}