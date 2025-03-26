using Microsoft.AspNetCore.Mvc;
using Serilog;
using StockManagementSystem.Models;
using StockManagementSystem.Repository;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Serilog;
using StockManagementSystem.Models;
using StockManagementSystem.Repository;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Data;

namespace StockManagementSystem.Controllers
{
    public class RoleClaimController : BaseController
    {
        private readonly IRoleClaimRepository _roleClaimRepository;

        public RoleClaimController(IUserRepository userRepository, IRoleClaimRepository roleClaimRepository, IHttpContextAccessor httpContextAccessor) : base(userRepository, httpContextAccessor)
        {
            _roleClaimRepository = roleClaimRepository;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult GetAllRoles()
        {
            try
            {
                return Ok(_roleClaimRepository.GetAllRoles());
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error occurred in GetAllRoles");
                return StatusCode(500, "Internal server error");
            }
        }
        [HttpPost]
        public IActionResult SetRoleStatus(int roleId, bool isActive)
        {
            try
            {
                _roleClaimRepository.SetRoleStatus(roleId, isActive); // Pass isActive

                return Ok(new { success = true, message = "Role status updated successfully." });
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error occurred in SetRoleStatus", ex);
                return StatusCode(500, new { success = false, message = "Failed to update role status: " + ex.Message });
            }
        }

        [HttpPost]
        public IActionResult AddRole(Role role, string claimIds)
        {
            if (role == null)
            {
                return BadRequest(new { IsAdded = false, Message = "Request payload is empty." });
            }
            try
            {
                int roleId = _roleClaimRepository.AddRole(role, claimIds);

                return roleId switch
                {
                    -1 => BadRequest(new { IsAdded = false, Message = "Role already exists" }),
                    <= 0 => BadRequest(new { IsAdded = false, Message = "Role added failed" }),
                    _ => Ok(new { IsAdded = true, Message = "Role added successfully" })
                };
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error occurred in AddRole", ex); // Include the exception in the log
                return StatusCode(500, new { IsAdded = false, Message = "Error adding role: " + ex.Message });
            }
        }

        [HttpPost]
        public IActionResult EditRole(int Id, string Name, string Description, bool IsActive, string claimIds)
        {
            if (string.IsNullOrEmpty(Name))
            {
                return BadRequest("Role Name is required.");
            }

            try
            {
                bool isUpdated = _roleClaimRepository.EditRole(Id, Name, Description, IsActive, claimIds);
                if (!isUpdated)
                {
                    return StatusCode(500, "Failed to update role.");
                }
                return Ok(new { isUpdated = true, message = "Role updated successfully." });
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error occurred in EditRole", ex); //Include the exception in the log
                return StatusCode(500, "Failed to update role: " + ex.Message);
            }
        }

        [HttpGet]
        public IActionResult GetRoleById(int roleId)
        {
            try
            {
                var role = _roleClaimRepository.GetRoleById(roleId);
                if (role == null)
                {
                    return NotFound(); // Or return an appropriate error
                }
                return Ok(role);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error occurred in GetRoleById", ex); //Include the exception in the log
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }

        [HttpGet]
        public IActionResult GetClaimsForRole(int roleId)
        {
            try
            {
                var claimIds = _roleClaimRepository.GetClaimIdsForRole(roleId);
                return Ok(claimIds.Select(id => new { claimId = id })); //Format as array of objects
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error in GetClaimsForRole", ex);
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }


    }
}