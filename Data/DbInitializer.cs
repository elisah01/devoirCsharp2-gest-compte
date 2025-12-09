using System;
using System.Linq;
using DevoirN2.Models;

namespace DevoirN2.Data
{
    public static class DbInitializer
    {
        public static void Initialize(AppDbContext context)
        {
            context.Database.EnsureCreated();

            // S'il y a déjà des comptes, on ne fait rien
            if (context.Comptes.Any()) return;

            var random = new Random();
            string[] types = { "Epargne", "Courant", "Joint" };
            string[] statuts = { "Actif", "Bloqué (301)", "En attente" };

            // Création de 5 comptes
            for (int i = 1; i <= 5; i++)
            {
                var compte = new Compte
                {
                    Numero = $"C0012345{i}",
                    NomClient = i == 1 ? "Amadou Diallo" : $"Client {i}", 
                    Type = types[random.Next(types.Length)],
                    Solde = 0, 
                    DateCreation = DateTime.Now.AddMonths(-random.Next(1, 24)),
                    Statut = statuts[random.Next(statuts.Length)],
                    DateDeblocage = DateTime.Now.AddMonths(1)
                };

                context.Comptes.Add(compte);
                context.SaveChanges(); 

                decimal soldeCourant = 100000; 

                for (int j = 0; j < 15; j++)
                {
                    bool isDepot = random.NextDouble() > 0.4; 
                    decimal montant = random.Next(10, 500) * 1000;
                    
                    if (!isDepot && soldeCourant < montant) isDepot = true; 

                    if (isDepot) soldeCourant += montant;
                    else soldeCourant -= montant;

                    var trans = new Transaction
                    {
                        TransactionId = $"T{random.Next(10000, 99999)}",
                        Date = DateTime.Now.AddDays(-random.Next(0, 60)),
                        Type = isDepot ? "Dépôt" : "Retrait",
                        Montant = montant,
                        SoldeApres = soldeCourant,
                        Description = isDepot ? "Virement / Dépôt" : "Paiement / Retrait",
                        CompteId = compte.Id
                    };
                    context.Transactions.Add(trans);
                }
                
                compte.Solde = soldeCourant;
            }
            context.SaveChanges();
        }
    }
}