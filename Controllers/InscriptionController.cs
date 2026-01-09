using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GestionInscriptions.Data;
using GestionInscriptions.Models;
using GestionInscriptions.ViewModels;

namespace GestionInscriptions.Controllers
{
    public class InscriptionsController : Controller
    {
        private readonly ApplicationDbContext _context;
        
        public InscriptionsController(ApplicationDbContext context)
        {
            _context = context;
        }
        
       
       
public IActionResult Create()
{
   
    var etudiantsData = _context.Etudiants
        .Select(e => new {
            Matricule = e.Matricule,
            DescriptionComplete = $"{e.Nom} {e.Prenom} ({e.Matricule})"
        }).ToList();

    ViewBag.Etudiants = new SelectList(etudiantsData, "Matricule", "DescriptionComplete");
    
    ViewBag.Classes = new SelectList(_context.Classes, "Code", "Libelle");
    ViewBag.AnneesScolaires = new SelectList(
        _context.AnneesScolaires.Where(a => a.Statut == StatutAnnee.EN_COURS),
        "Code",
        "Libelle"
    );
    
    return View();
}

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Create(InscriptionViewModel model)
{
    if (ModelState.IsValid)
    {
        var inscription = new Inscription
        {
            Date = model.Date,
            Montant = model.Montant,
            EtudiantMatricule = model.EtudiantMatricule,
            ClasseCode = model.ClasseCode,
            AnneeScolaireCode = model.AnneeScolaireCode
        };
        
        _context.Inscriptions.Add(inscription);
        await _context.SaveChangesAsync();
        
        TempData["SuccessMessage"] = "Inscription créée avec succès!";
        return RedirectToAction(nameof(Create));
    }
    
   
    var etudiantsData = _context.Etudiants
        .Select(e => new {
            Matricule = e.Matricule,
            DescriptionComplete = $"{e.Nom} {e.Prenom} ({e.Matricule})"
        }).ToList();

    ViewBag.Etudiants = new SelectList(etudiantsData, "Matricule", "DescriptionComplete");
    ViewBag.Classes = new SelectList(_context.Classes, "Code", "Libelle");
    ViewBag.AnneesScolaires = new SelectList(
        _context.AnneesScolaires.Where(a => a.Statut == StatutAnnee.EN_COURS),
        "Code",
        "Libelle"
    );
    
    return View(model);
}
       
        public IActionResult ListByClasse()
        {
            ViewBag.Classes = new SelectList(_context.Classes, "Code", "Libelle");
            return View(new List<Inscription>());
        }
        
       
        [HttpPost]
        public async Task<IActionResult> ListByClasse(string classeCode)
        {
            ViewBag.Classes = new SelectList(_context.Classes, "Code", "Libelle", classeCode);
            
            if (string.IsNullOrEmpty(classeCode))
            {
                return View(new List<Inscription>());
            }
            
            var inscriptions = await _context.Inscriptions
                .Include(i => i.Etudiant)
                .Include(i => i.Classe)
                .Include(i => i.AnneeScolaire)
                .Where(i => i.ClasseCode == classeCode)
                .OrderByDescending(i => i.Date)
                .ToListAsync();
            
            ViewBag.SelectedClasse = await _context.Classes.FindAsync(classeCode);
            
            return View(inscriptions);
        }
    }
}
