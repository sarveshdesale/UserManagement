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

    public class DepartmentMasterController : ControllerBase    
    {
        private readonly DepartmentMasterService _departmentMasterService;

        public DepartmentMasterController(DepartmentMasterService departmentMasterService)
        {
            _departmentMasterService = departmentMasterService;
        }
        
        //[HttpGet("departments")]
        //public async Task<IResult> GetAllDepartmentsAsync()
        //{
        //    try
        //    {
        //        var result = await _departmentMasterService.GetAllDepartmentsAsync();
        //        return Result.Ok(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Result.UnprocessableEntity(ex.Message);
        //    }
        //}

        //[HttpGet("department/{id}")]
        //public async Task<IResult> GetSingleDepartmentAsync(int id)
        //{
        //    try
        //    {
        //        var result = await _departmentMasterService.GetSingleDepartmentAsync(id);
        //        return result != null ? Result.Ok(result) : Result.UnprocessableEntity("Department not found");
        //    }
        //    catch (Exception ex)
        //    {
        //        return Result.UnprocessableEntity(ex.Message);
        //    }
        //}

        //[HttpPost("department")]
        //public async Task<IResult> AddDepartmentAsync(EY_COM_MAS_Department_Master department)
        //{
        //    try
        //    {
        //        await _departmentMasterService.AddDepartmentAsync(department);
        //        return Result.Ok("Department Added Successfully");
        //    }
        //    catch (Exception ex)
        //    {
        //        return Result.UnprocessableEntity(ex.Message);
        //    }
        //}

        //[HttpPut("department")]
        //public async Task<IResult> UpdateDepartmentAsync(EY_COM_MAS_Department_Master department)
        //{
        //    try
        //    {
        //        await _departmentMasterService.UpdateDepartmentAsync(department);
        //        return Result.Ok("Department Updated Successfully");
        //    }
        //    catch (Exception ex)
        //    {
        //        return Result.UnprocessableEntity(ex.Message);
        //    }
        //}

        //[HttpDelete("department/{id}")]
        //public async Task<IResult> DeleteDepartmentAsync(int id)
        //{
        //    try
        //    {
        //        await _departmentMasterService.DeleteDepartmentAsync(id);
        //        return Result.Ok("Department Deleted Successfully");
        //    }
        //    catch (Exception ex)
        //    {
        //        return Result.UnprocessableEntity(ex.Message);
        //    }
        //}
    }
}
