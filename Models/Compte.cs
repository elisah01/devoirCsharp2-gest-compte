using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DevoirN2.Models
{
    public class Compte
    {
        [Key]
        public int Id { get; set; }
        public string Numero { get; set; } 
        public string NomClient { get; set; } 
        public string Type { get; set; } 
        public decimal Solde { get; set; }
        public DateTime DateCreation { get; set; }
        public string Statut { get; set; } 
        public DateTime? DateDeblocage { get; set; }

        public virtual ICollection<Transaction> Transactions { get; set; }
    }
}