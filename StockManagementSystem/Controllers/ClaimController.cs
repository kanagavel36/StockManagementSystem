using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Serilog;
using StockManagementSystem.Models;
using StockManagementSystem.Repository;

namespace StockManagementSystem.Controllers
{
    public class ClaimController : BaseController
    {

        private readonly IRoleClaimRepository _roleClaimRepository;


        public ClaimController(IRoleClaimRepository roleClaimRepository, IHttpContextAccessor httpContextAccessor, IUserRepository userRepository) : base(userRepository, httpContextAccessor)
        {
            _roleClaimRepository = roleClaimRepository;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult GetAllClaims(bool excludeInActive = false)
        {
            try
            {
                var claims = _roleClaimRepository.GetAllClaims(excludeInActive);
                return Ok(claims);  // Return an OkObjectResult with the claims
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error occured in GetAllClaims");
                return StatusCode(500, new { Message = "Failed to retrieve All claims." }); // Return 500 on error.
            }
        }

        [HttpPost]
        public IActionResult SetClaimStatus(int claimId)
        {
            try
            {
                string LastUpdatedBy = CurrentUserDetails?.Email;
                _roleClaimRepository.SetClaimStatus(claimId, LastUpdatedBy);
                return Ok(new { Message = "Claim status updated successfully." }); // Return success.
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error occured in SetClaimStatus");
                return StatusCode(500, new { Message = "Failed to update claim status." });  // Return 500 on error.
            }
        }

        [HttpPost]
        public IActionResult AddClaim(Claim claim)
        {
            if (claim == null)
            {
                return BadRequest(new { isAdded = false, message = "Request payload is empty." });
            }
            try
            {
                claim.LastUpdatedBy = CurrentUserDetails?.Email;
                int claimId = _roleClaimRepository.AddClaim(claim);

                return claimId switch
                {
                    -1 => BadRequest(new { isAdded = false, message = "Claim already exists.",IsExists = true }),
                    <= 0 => BadRequest(new { isAdded = false, message = "Claim added failed." }),
                    _ => Ok(new { isAdded = true, message = "Claim Added successfully!." })
                };
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error occured in AddClaim");
                return StatusCode(500, new { isAdded = false, message = "Claim added failed." });
            }
        }

        [HttpGet]
        public IActionResult GetClaimById(int claimId)
        {
            try
            {
                var claim = _roleClaimRepository.GetClaimById(claimId);
                if (claim == null)
                {
                    return NotFound(new { message = "Claim not found." }); // Return 404 if not found.
                }
                return Ok(claim); // Return the claim.
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error occured in GetClaimById");
                return StatusCode(500, new { message = "Failed to retrieve claim." }); // Return 500 on error.
            }
        }

        [HttpPost]
        public IActionResult EditClaim(Claim claim)
        {
            if (claim == null)
            {
                return BadRequest(new { isUpdated = false, message = "Request payload is empty." });
            }

            try
            {
                claim.LastUpdatedBy = CurrentUserDetails?.Email;
                int result = _roleClaimRepository.EditClaim(claim);

                if (result > 0)
                {
                    return Ok(new { isUpdated = true, message = "Claim updated successfully", ClaimId = claim.Id }); // Return success.
                }
                else if (result == -1)
                {
                    return NotFound(new { isUpdated = false, message = "Claim not found",result=-1 });  // Return 404 if not found.
                }
                else if (result == -2)
                {
                    return BadRequest(new { isUpdated = false, message = "The claim name you've entered already exists. Please modify it.",result=-2 }); // Return 400 if name exists.
                }
                else
                {
                    return StatusCode(500, new { isUpdated = false, message = "Failed to update claim." });  // Return 500 on error.
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error occurred in EditClaim");
                return StatusCode(500, new { isUpdated = false, message = "Failed to update claim." }); // Return 500 on error.
            }
        }
    }
}