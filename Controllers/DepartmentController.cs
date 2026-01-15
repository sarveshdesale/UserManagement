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
    public class DepartmentController : ControllerBase
    {
        private readonly DepartmentService _departmentService;

        public DepartmentController(DepartmentService departmentService)
        {
            _departmentService = departmentService;
        }
        
        [HttpGet("departments")]
        public async Task<IResult> GetAllDepartmentsAsync()
        {
            try
            {
                var result = await _departmentService.GetAllDepartmentsAsync();
                return Result.Ok(result);
            }
            catch (Exception ex)
            {
                return Result.UnprocessableEntity(ex.Message);
            }
        }

        [HttpPost("department")]
        [AllowAnonymous]
        public async Task<IResult> AddDepartmentAsync(Department department)
        {
            try
            {
                await _departmentService.AddDepartmentAsync(department);
                return Result.Ok("Department Added Successfully");
            }
            catch (Exception ex)
            {
                return Result.UnprocessableEntity(ex.Message);
            }
            }

        [HttpDelete("department/{id}")]
        [AllowAnonymous]
        public async Task<IResult> DeleteDepartmentAsync(int id)
        {
            try
            {
                await _departmentService.DeleteDepartmentAsync(id);
                return Result.Ok("Department Deleted Successfully");
            }
            catch (Exception ex)
            {
                return Result.UnprocessableEntity(ex.Message);
            }
        }
    }
    }
