using Microsoft.EntityFrameworkCore;

using GestionInscriptions.Models;

namespace GestionInscriptions.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        
        public DbSet<Etudiant> Etudiants { get; set; }
        public DbSet<Inscription> Inscriptions { get; set; }
        public DbSet<AnneeScolaire> AnneesScolaires { get; set; }
        public DbSet<Classe> Classes { get; set; }
         protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
{
    if (!optionsBuilder.IsConfigured)
    {
       
        var connectionString = "server=localhost;database=GestionInscriptionsDB;user=root;password=;";
        var serverVersion = new MySqlServerVersion(new Version(8, 0, 36)); 

        optionsBuilder.UseMySql(connectionString, serverVersion);
    }
}
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
           
            modelBuilder.Entity<Etudiant>().HasData(
                new Etudiant { Matricule = "ETU001", Nom = "Diop", Prenom = "Moussa" },
                new Etudiant { Matricule = "ETU002", Nom = "Ndiaye", Prenom = "Fatou" },
                new Etudiant { Matricule = "ETU003", Nom = "Sall", Prenom = "Amadou" },
                new Etudiant { Matricule = "ETU004", Nom = "Fall", Prenom = "Aissatou" }
            );
            
           
           modelBuilder.Entity<Classe>().HasData(
    new Classe { Code = "L1GLRS", Libelle = "Licence 1 Génie Logiciel et Réseaux" },
    new Classe { Code = "L2GLRS", Libelle = "Licence 2 Génie Logiciel et Réseaux" },
    new Classe { Code = "L3GLRS", Libelle = "Licence 3 Génie Logiciel et Réseaux" },
    new Classe { Code = "L1MAIE", Libelle = "Licence 1 Management et Informatique" },
    new Classe { Code = "L2MAIE", Libelle = "Licence 2 Management et Informatique" }
);
          
            modelBuilder.Entity<AnneeScolaire>().HasData(
                new AnneeScolaire { Code = "2024-2025", Libelle = "Année 2024-2025", Statut = StatutAnnee.EN_COURS },
                new AnneeScolaire { Code = "2023-2024", Libelle = "Année 2023-2024", Statut = StatutAnnee.CLOTURER }
            );
        }
    }
}
