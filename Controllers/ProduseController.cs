using Microsoft.AspNetCore.Mvc;
using CatalogSupermarket.Models;
using CatalogSupermarket.Services;
using CatalogSupermarket.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CatalogSupermarket.Controllers
{
    [Authorize]
    public class ProduseController : Controller
    {
        private readonly IProdusService _produsService;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ProduseController(IProdusService produsService, ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _produsService = produsService;
            _context = context;
            _userManager = userManager;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var produse = await _produsService.GetToateAsync();
            return View(produse);
        }

        [AllowAnonymous]
        public async Task<IActionResult> Raion(int id)
        {
            var toateProdusele = await _produsService.GetToateAsync();
            var produseFiltrate = toateProdusele.Where(p => p.CategorieId == id).ToList();

            ViewBag.TitluRaion = id switch
            {
                1 => "Fructe și Legume",
                2 => "Măcelărie",
                3 => "Lactate și Brânzeturi",
                _ => "Produse"
            };

            return View(produseFiltrate);
        }

        [HttpPost]
        public async Task<IActionResult> SalveazaComanda([FromBody] Comanda model)
        {
            if (model == null) return BadRequest();

            try
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null) return Unauthorized();

                int puncteNoi = (int)(model.Total / 10);

                model.NumeUtilizator = user.UserName;
                model.DataComanda = DateTime.Now;
                model.PuncteAcumulate = puncteNoi;
                model.Status = "Finalizată";

                _context.Comenzi.Add(model);

                // Actualizăm punctele în SQL
                user.PuncteFidelitate += puncteNoi;
                var updateResult = await _userManager.UpdateAsync(user);

                if (!updateResult.Succeeded)
                    throw new Exception("Eroare la actualizarea punctelor.");

                if (model.VoucherFolositId.HasValue && model.VoucherFolositId.Value > 0)
                {
                    var voucher = await _context.Vouchere.FindAsync(model.VoucherFolositId.Value);
                    if (voucher != null)
                    {
                        voucher.EsteFolosit = true;
                        _context.Vouchere.Update(voucher);
                    }
                }

                await _context.SaveChangesAsync();

                return Json(new
                {
                    success = true,
                    puncteComanda = puncteNoi,
                    totalPuncteSql = user.PuncteFidelitate
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Eroare: " + ex.Message });
            }
        }

        [HttpGet]
        public async Task<JsonResult> GetIstoricComenzi()
        {
            var currentUser = User.Identity?.Name ?? "";
            var istoric = await _context.Comenzi
                .Where(c => c.NumeUtilizator == currentUser)
                .OrderByDescending(c => c.DataComanda)
                .ToListAsync();
            return Json(istoric);
        }

        [HttpPost]
        public async Task<IActionResult> CumparaVoucher([FromQuery] string categorie)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            // VERIFICARE: Are utilizatorul destule puncte?
            if (user.PuncteFidelitate < 100)
            {
                return BadRequest(new { message = "Nu ai suficiente puncte (minim 100)." });
            }

            // 1. Scădem punctele în SQL
            user.PuncteFidelitate -= 100;
            var updateResult = await _userManager.UpdateAsync(user);

            if (!updateResult.Succeeded)
                return StatusCode(500, "Eroare la actualizarea punctelor în baza de date.");

            // 2. Creăm voucherul în tabelul Vouchere
            var voucher = new Voucher
            {
                TipReducere = categorie ?? "General",
                NumeUtilizator = user.UserName ?? "Anonim",
                ProcentReducere = 30,
                EsteFolosit = false,
                DataAchizitie = DateTime.Now
            };

            _context.Vouchere.Add(voucher);
            await _context.SaveChangesAsync();

            // Returnăm succes și punctele rămase pentru a sincroniza interfața imediat
            return Json(new
            {
                success = true,
                mesaj = $"Voucher {categorie} activat!",
                puncteRamase = user.PuncteFidelitate
            });
        }

        [HttpGet]
        public async Task<JsonResult> GetVouchereActive()
        {
            var currentUser = User.Identity?.Name ?? "";
            var vouchere = await _context.Vouchere
                .Where(v => v.NumeUtilizator == currentUser && !v.EsteFolosit)
                .ToListAsync();
            return Json(vouchere);
        }

        [HttpPost]
        public async Task<IActionResult> TrimiteRecenzie([FromBody] Recenzie model)
        {
            if (model == null || string.IsNullOrEmpty(model.Comentariu))
                return BadRequest(new { message = "Comentariul este obligatoriu." });

            model.NumeUtilizator = User.Identity?.Name ?? "Anonim";
            _context.Recenzii.Add(model);
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<JsonResult> GetToateRecenziile()
        {
            var recenzii = await _context.Recenzii.OrderByDescending(r => r.Id).ToListAsync();
            return Json(recenzii);
        }

        // Metodă pentru sugestii search (dacă ai nevoie de ea)
        [HttpGet]
        [AllowAnonymous]
        public async Task<JsonResult> GetSugestii(string term)
        {
            if (string.IsNullOrEmpty(term)) return Json(new List<string>());
            var toate = await _produsService.GetToateAsync();
            var sugestii = toate
                .Where(p => p.Nume.Contains(term, StringComparison.OrdinalIgnoreCase))
                .Select(p => p.Nume)
                .Take(5)
                .ToList();
            return Json(sugestii);
        }
    }
}