using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;
using CyberGuard.API.DTOs;
using CyberGuard.API.Interfaces;
using CyberGuard.API.Models;

namespace CyberGuard.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class SchedulesController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<SchedulesController> _logger;

        public SchedulesController(IUnitOfWork unitOfWork, ILogger<SchedulesController> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetSchedules([FromQuery] int? assetId)
        {
            IEnumerable<ScanSchedule> schedules;
            if (assetId.HasValue)
            {
                schedules = await _unitOfWork.ScanSchedules.GetByAssetIdAsync(assetId.Value);
            }
            else
            {
                schedules = await _unitOfWork.ScanSchedules.GetActiveSchedulesAsync();
            }

            var dtos = schedules.Select(s => new ScanScheduleDto
            {
                Id = s.Id,
                AssetId = s.AssetId,
                TargetHost = s.Asset?.TargetHost ?? string.Empty,
                Label = s.Asset?.Label ?? string.Empty,
                ScanType = s.ScanType,
                ScheduleType = s.ScheduleType,
                ScheduledTime = s.ScheduledTime,
                IntervalMinutes = s.IntervalMinutes,
                IsActive = s.IsActive,
                LastRunTime = s.LastRunTime,
                CreatedAt = s.CreatedAt,
                AdditionalConfig = s.AdditionalConfig
            });

            return Ok(dtos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetSchedule(int id)
        {
            var s = await _unitOfWork.ScanSchedules.GetByIdAsync(id);
            if (s == null) return NotFound(new { message = $"Schedule with ID {id} not found." });

            var asset = await _unitOfWork.Assets.GetByIdAsync(s.AssetId);

            var dto = new ScanScheduleDto
            {
                Id = s.Id,
                AssetId = s.AssetId,
                TargetHost = asset?.TargetHost ?? string.Empty,
                Label = asset?.Label ?? string.Empty,
                ScanType = s.ScanType,
                ScheduleType = s.ScheduleType,
                ScheduledTime = s.ScheduledTime,
                IntervalMinutes = s.IntervalMinutes,
                IsActive = s.IsActive,
                LastRunTime = s.LastRunTime,
                CreatedAt = s.CreatedAt,
                AdditionalConfig = s.AdditionalConfig
            };

            return Ok(dto);
        }

        [HttpPost]
        public async Task<IActionResult> CreateSchedule([FromBody] CreateScanScheduleDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var asset = await _unitOfWork.Assets.GetByIdAsync(dto.AssetId);
            if (asset == null) return NotFound(new { message = $"Asset with ID {dto.AssetId} not found." });

            var schedule = new ScanSchedule
            {
                AssetId = dto.AssetId,
                ScanType = dto.ScanType,
                ScheduleType = dto.ScheduleType,
                ScheduledTime = dto.ScheduledTime.ToUniversalTime(),
                IntervalMinutes = dto.IntervalMinutes,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                AdditionalConfig = dto.AdditionalConfig
            };

            await _unitOfWork.ScanSchedules.AddAsync(schedule);
            await _unitOfWork.CompleteAsync();

            _logger.LogInformation("Successfully created ScanSchedule ID {ScheduleId} (Type: {Type}) for Asset ID {AssetId}",
                schedule.Id, schedule.ScanType, schedule.AssetId);

            var returnDto = new ScanScheduleDto
            {
                Id = schedule.Id,
                AssetId = schedule.AssetId,
                TargetHost = asset.TargetHost,
                Label = asset.Label,
                ScanType = schedule.ScanType,
                ScheduleType = schedule.ScheduleType,
                ScheduledTime = schedule.ScheduledTime,
                IntervalMinutes = schedule.IntervalMinutes,
                IsActive = schedule.IsActive,
                CreatedAt = schedule.CreatedAt,
                AdditionalConfig = schedule.AdditionalConfig
            };

            return CreatedAtAction(nameof(GetSchedule), new { id = schedule.Id }, returnDto);
        }

        [HttpPut("{id}/toggle")]
        public async Task<IActionResult> ToggleSchedule(int id)
        {
            var schedule = await _unitOfWork.ScanSchedules.GetByIdAsync(id);
            if (schedule == null) return NotFound(new { message = $"Schedule with ID {id} not found." });

            schedule.IsActive = !schedule.IsActive;
            _unitOfWork.ScanSchedules.Update(schedule);
            await _unitOfWork.CompleteAsync();

            _logger.LogInformation("Toggled active status of ScanSchedule ID {ScheduleId} to {IsActive}", id, schedule.IsActive);
            return Ok(new { id = schedule.Id, isActive = schedule.IsActive });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSchedule(int id)
        {
            var schedule = await _unitOfWork.ScanSchedules.GetByIdAsync(id);
            if (schedule == null) return NotFound(new { message = $"Schedule with ID {id} not found." });

            _unitOfWork.ScanSchedules.Remove(schedule);
            await _unitOfWork.CompleteAsync();

            _logger.LogInformation("Deleted ScanSchedule ID {ScheduleId}", id);
            return Ok(new { message = $"Schedule with ID {id} was successfully deleted." });
        }
    }
}
