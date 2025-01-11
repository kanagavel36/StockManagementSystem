using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StockManagementSystem.Models;
using StockManagementSystem.Repository;
using System.Collections.Generic;
using System.Linq;

namespace StockManagementSystem.Controllers
{
    public class ClaimController : Controller
    {
        private readonly IRoleClaimRepository _roleClaimRepository;

        public ClaimController(IRoleClaimRepository roleClaimRepository)
        {
            _roleClaimRepository = roleClaimRepository;
        }

        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult ListClaimsJson()
        {
            List<Claim> claims = GetAllClaims();
            return Json(claims);
        }
        [HttpGet]
        public IActionResult AddClaimPartial()
        {
            var model = new Claim();
            return PartialView("/Shared/_AddClaimPartial.cshtml", model);
        }

        [HttpGet]
        public IActionResult EditClaimPartial(int claimId)
        {
            var claim = GetClaimById(claimId);
            if (claim == null)
            {
                return NotFound();
            }
            return PartialView("/Shared/_EditClaimPartial.cshtml", claim);
        }

        [HttpPost]
        public IActionResult AddClaim(Claim model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _roleClaimRepository.AddClaim(model);
                    return Json(new { success = true, message = "Claim added successfully." });
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = "Failed to add claim. " + ex.Message });
                }
            }

            return Json(new { success = false, message = "Failed to add claim. Invalid Model" });
        }

        [HttpPost]
        public IActionResult EditClaim(Claim model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _roleClaimRepository.UpdateClaim(model);
                    return Json(new { success = true, message = "Claim updated successfully." });
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = "Failed to update claim. " + ex.Message });
                }
            }
            return Json(new { success = false, message = "Failed to update claim. Invalid model" });
        }
        public List<Claim> GetAllClaims()
        {
            try
            {
                return _roleClaimRepository.GetAllClaims();
            }
            catch (Exception ex)
            {
                return new List<Claim>();
            }
        }
        public Claim GetClaimById(int claimId)
        {
            try
            {
                return _roleClaimRepository.GetClaimById(claimId);
            }
            catch (Exception ex)
            {
                return new Claim();
            }
        }
    }
}