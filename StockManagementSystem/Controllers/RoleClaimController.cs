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
        public IActionResult SetRoleStatus(int roleId)
        {
            try
            {
                string LastUpdatedBy = CurrentUserDetails?.Email;
                _roleClaimRepository.SetRoleStatus(roleId, LastUpdatedBy); // Pass isActive

                return Ok(new { success = true, message = "Role status updated successfully." });
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error occurred in SetRoleStatus", ex);
                return StatusCode(500, new { success = false, message = "Failed to update role status: " + ex.Message });
            }
        }

        [HttpPost]
        public IActionResult AddRole(Role role)
        {
            if (role == null)
            {
                return BadRequest(new { isAdded = false, Message = "Request payload is empty." });
            }
            try
            {
                role.LastUpdatedBy = CurrentUserDetails?.Email;
                int roleId = _roleClaimRepository.AddRole(role);

                return roleId switch
                {
                    -1 => BadRequest(new { isAdded = false, Message = "Role already exists.", IsExists = true }),
                    <= 0 => BadRequest(new { isAdded = false, Message = "Role added failed." }),
                    _ => Ok(new { isAdded = true, Message = "Role added successfully!." })
                };
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error occurred in AddRole");
                return StatusCode(500, new { isAdded = false, Message = "Role added failed." });
            }
        }

        [HttpPost]
        public IActionResult EditRole(Role role)
        {
            if (role == null)
            {
                return BadRequest(new { isUpdated = false, Message = "Request payload is empty." });
            }
            try
            {
                role.LastUpdatedBy = CurrentUserDetails?.Email;
                int result = _roleClaimRepository.EditRole(role);

                if (result > 0)
                {
                    return Ok(new { isUpdated = true, message = "Role updated successfully", RoleId = role.Id }); // Return success.
                }
                else if (result == -1)
                {
                    return NotFound(new { isUpdated = false, message = "Role not found", result = -1 });  // Return 404 if not found.
                }
                else if (result == -2)
                {
                    return BadRequest(new { isUpdated = false, message = "The Role name you've entered already exists. Please modify it.", result = -2 }); // Return 400 if name exists.
                }
                else
                {
                    return StatusCode(500, new { isUpdated = false, message = "Failed to update Role." });  // Return 500 on error.
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error occurred in EditRole"); 
                return StatusCode(500, new { isUpdated = false, Message = "Failed to update Role." });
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