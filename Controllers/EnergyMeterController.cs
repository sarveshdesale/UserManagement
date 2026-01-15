using Backend.DTOs;
using Backend.Models;
using Backend.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    [Route("config")]
    [ApiController]
    public class EnergyMeterController : ControllerBase
    {
        private readonly EnergyMeterService _energyMeterService;

        public EnergyMeterController(EnergyMeterService energyMeterService)
        {
            _energyMeterService = energyMeterService;
        }

        [HttpGet("energy-meters")]
        public async Task<IResult> GetAllEnergyMetersAsync()
        {
            try
            {
                var result = await _energyMeterService.GetAllEnergyMetersAsync();
                return Result.Ok(result);
            }
            catch (Exception ex)
            {
                return Result.UnprocessableEntity(ex.Message);
            }
        }

        [HttpGet("energy-meter/{meterId}")]
        public async Task<IResult> GetSingleEnergyMeterAsync(long meterId)
        {
            try
            {
                var result = await _energyMeterService.GetSingleEnergyMeterAsync(meterId);
                return result != null ? Result.Ok(result) : Result.UnprocessableEntity("Energy meter not found");
            }
            catch (Exception ex)
            {
                return Result.UnprocessableEntity(ex.Message);
            }
        }

        [HttpPost("energy-meter")]
        public async Task<IResult> AddEnergyMeterAsync(EY_EM_CFG_MAS_Energy_Meters_Master meter)
        {
            try
            {
                await _energyMeterService.AddEnergyMeterAsync(meter);
                return Result.Ok("Record Inserted Successfully");
            }
            catch (Exception ex)
            {
                return Result.UnprocessableEntity(ex.Message);
            }
        }

        [HttpPut("energy-meter")]
        public async Task<IResult> UpdateEnergyMeterAsync(EY_EM_CFG_MAS_Energy_Meters_Master meter)
        {
            try
            {
                await _energyMeterService.UpdateEnergyMeterAsync(meter);
                return Result.Ok("Record Updated Successfully");
            }
            catch (Exception ex)
            {
                return Result.UnprocessableEntity(ex.Message);
            }
        }

        [HttpDelete("energy-meter/{meterId}")]
        public async Task<IResult> DeleteEnergyMeterAsync(long meterId)
        {
            try
            {
                await _energyMeterService.DeleteEnergyMeterAsync(meterId);
                return Result.Ok("Record Deleted Successfully");
            }
            catch (Exception ex)
            {
                return Result.UnprocessableEntity(ex.Message);
            }
        }
    }
}
