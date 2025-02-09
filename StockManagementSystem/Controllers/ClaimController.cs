using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Serilog;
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

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
        
        [HttpGet]
        public List<Claim> GetAllClaims()
        {
            try
            {
                return _roleClaimRepository.GetAllClaims();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error occured in GetAllClaims");
                return new List<Claim>();
            }
        }

        [HttpPost]
        public void SetClaimStatus(int ClaimId)
        {
            try
            {
                _roleClaimRepository.SetClaimStatus(ClaimId);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error occured in SetClaimStatus");
            }
        }

        [HttpPost]
        public IActionResult AddClaim(Claim claim)
        {
            if (claim == null)
            {
                return BadRequest(new { IsAdded = false, Message = "Request payload is empty." });
            }
            try
            {
                int claimId = _roleClaimRepository.AddClaim(claim);

                return claimId switch
                {
                    -1 => BadRequest(new { IsAdded = false, Message = "Claim already exists" }),
                    <= 0 => BadRequest(new { IsAdded = false, Message = "Claim added failed" }),
                    _ => Ok(new { IsAdded = true, Message = "Claim added successfully" })
                };
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error occured in AddClaim");
                return StatusCode(500, new { IsAdded = false, Message = "Claim added failed" });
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
                Log.Error(ex, "Error occured in GetClaimById");
                return new Claim();
            }
        }
    }
}
