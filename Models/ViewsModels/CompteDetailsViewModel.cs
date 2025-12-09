using System.Collections.Generic;

namespace DevoirN2.Models.ViewModels
{
    public class CompteDetailsViewModel
    {
        public Compte Compte { get; set; }
        public List<Transaction> Transactions { get; set; }
        
        // Statistiques
        public decimal TotalDepots { get; set; }
        public decimal TotalRetraits { get; set; }
        public int NombreTransactions { get; set; }
        public string DerniereTransactionDate { get; set; }

        // Pagination et Filtres
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public string CurrentFilter { get; set; } 
    }
}