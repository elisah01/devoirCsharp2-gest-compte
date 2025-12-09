using System;
using System.ComponentModel.DataAnnotations;

namespace DevoirN2.Models
{
    public class Transaction
    {
        [Key]
        public int Id { get; set; }
        public string TransactionId { get; set; } 
        public DateTime Date { get; set; }
        public string Type { get; set; } // Dépôt ou Retrait
        public decimal Montant { get; set; }
        public decimal SoldeApres { get; set; }
        public string Description { get; set; }

        public int CompteId { get; set; }
        public virtual Compte Compte { get; set; }
    }
}