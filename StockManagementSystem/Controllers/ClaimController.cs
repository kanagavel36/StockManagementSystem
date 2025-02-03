using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StockManagementSystem.Models;
using StockManagementSystem.Repository;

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
            List<Claim> claims = GetAllClaims();
            return View(claims);
        }
        public IActionResult AddClaimPartial()
        {
            var model = new Claim(); // Empty model for Add claim
            return PartialView("_AddClaimPartial", model);
        }

        // Action to render the Edit Claim Partial View
        public IActionResult EditClaimPartial(int claimId)
        {


            var claim = GetClaimById(claimId);
            if (claim == null)
            {
                return NotFound();
            }
            return PartialView("_EditClaimPartial", claim);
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
