using Backend.DTOs;
using Backend.Models;
using Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    [Route("config")]
    [ApiController]
    [AllowAnonymous]

    public class UserMasterController : ControllerBase
    {
        private readonly UserMasterService _userMasterService;

        public UserMasterController(UserMasterService userMasterService)
        {
            _userMasterService = userMasterService;
        }
        
        [HttpGet("user-masters")]
        public async Task<IResult> GetAllUserMastersAsync()
        {
            try
            {
                var result = await _userMasterService.GetAllUserMastersAsync();
                return Result.Ok(result);
            }
            catch (Exception ex)
            {
                return Result.UnprocessableEntity(ex.Message);
            }
        }

        [HttpGet("user-master/{id}")]
        public async Task<IResult> GetSingleUserMasterAsync(long id)
        {
            try
            {
                var result = await _userMasterService.GetSingleUserMasterAsync(id);
                return result != null ? Result.Ok(result) : Result.UnprocessableEntity("User not found");
            }
            catch (Exception ex)
            {
                return Result.UnprocessableEntity(ex.Message);
            }
        }

        [HttpPost("user-master")]
        public async Task<IResult> AddUserMasterAsync(EY_COM_MAS_User_Master user)
        {
            try
            {
                await _userMasterService.AddUserMasterAsync(user);
                return Result.Ok("Record Inserted Successfully");
            }
            catch (Exception ex)
            {
                return Result.UnprocessableEntity(ex.Message);
            }
        }

        [HttpPut("user-master")]
        public async Task<IResult> UpdateUserMasterAsync(EY_COM_MAS_User_Master user)
        {
            try
            {
                await _userMasterService.UpdateUserMasterAsync(user);
                return Result.Ok("Record Updated Successfully");
            }
            catch (Exception ex)
            {
                return Result.UnprocessableEntity(ex.Message);
            }
        }

        [HttpDelete("user-master/{id}")]
        public async Task<IResult> DeleteUserMasterAsync(long id)
        {
            try
            {
                await _userMasterService.DeleteUserMasterAsync(id);
                return Result.Ok("Record Deleted Successfully");
            }
            catch (Exception ex)
            {
                return Result.UnprocessableEntity(ex.Message);
            }
        }
    }
}
