using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DevoirN2.Models;
using DevoirN2.Models.ViewModels;
using DevoirN2.Data;

namespace DevoirN2.Controllers
{
    public class CompteController : Controller
    {
        private readonly AppDbContext _context;

        public CompteController(AppDbContext context)
        {
            _context = context;
        }

        // 1. Vue de recherche (Page d'accueil demandée)
        public IActionResult Index()
        {
            return View();
        }

        // Action pour traiter la recherche et rediriger vers Details
        [HttpPost]
        public IActionResult Rechercher(string numeroCompte)
        {
            var compte = _context.Comptes.FirstOrDefault(c => c.Numero == numeroCompte);
            if (compte == null)
            {
                ViewBag.Error = "Numéro de compte introuvable.";
                return View("Index");
            }
            return RedirectToAction("Details", new { id = compte.Id });
        }

        // 2. Vue Détails (Identique au PDF)
        public async Task<IActionResult> Details(int id, string filter = "Tous", int page = 1)
        {
            var compte = await _context.Comptes
                .Include(c => c.Transactions)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (compte == null) return NotFound();

            // Filtrage
            var transactionsQuery = compte.Transactions.AsQueryable();
            if (filter == "Dépôt")
                transactionsQuery = transactionsQuery.Where(t => t.Type == "Dépôt");
            else if (filter == "Retrait")
                transactionsQuery = transactionsQuery.Where(t => t.Type == "Retrait");

            // Tri par date décroissante
            transactionsQuery = transactionsQuery.OrderByDescending(t => t.Date);

            // Pagination (5 transactions par page pour tester la pagination avec 15 items)
            int pageSize = 5;
            int totalItems = transactionsQuery.Count();
            var pagedTransactions = transactionsQuery.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            // Calcul Statistiques
            var statsDepot = compte.Transactions.Where(t => t.Type == "Dépôt").Sum(t => t.Montant);
            var statsRetrait = compte.Transactions.Where(t => t.Type == "Retrait").Sum(t => t.Montant);
            var lastDate = compte.Transactions.OrderByDescending(t => t.Date).FirstOrDefault()?.Date.ToString("dd/MM/yyyy") ?? "-";

            var viewModel = new CompteDetailsViewModel
            {
                Compte = compte,
                Transactions = pagedTransactions,
                TotalDepots = statsDepot,
                TotalRetraits = statsRetrait,
                NombreTransactions = compte.Transactions.Count,
                DerniereTransactionDate = lastDate,
                CurrentPage = page,
                TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize),
                CurrentFilter = filter
            };

            return View(viewModel);
        }
    }
}