using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CyberGuard.API.DTOs;
using CyberGuard.API.Interfaces;
using System.Security.Claims;

namespace CyberGuard.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ScanController : ControllerBase
    {
        private readonly IScanService _scanService;

        public ScanController(IScanService scanService)
        {
            _scanService = scanService;
        }

        [HttpGet]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<ScanDto>))]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetScans()
        {
            var scans = await _scanService.GetAllScansAsync();
            return Ok(scans);
        }

        [HttpGet("{id}")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ScanDto))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetScan(int id)
        {
            var scan = await _scanService.GetScanByIdAsync(id);
            if (scan == null)
            {
                return NotFound(new { message = $"Scan with ID {id} not found." });
            }

            return Ok(scan);
        }

        [HttpGet("{id}/vulnerabilities")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<VulnerabilityDto>))]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetScanVulnerabilities(int id)
        {
            var vulnerabilities = await _scanService.GetVulnerabilitiesByScanIdAsync(id);
            return Ok(vulnerabilities);
        }

        [HttpPost("trigger")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(ScanDto))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> TriggerScan([FromBody] CreateScanDto scanDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var email = User.FindFirst(ClaimTypes.Name)?.Value ?? User.FindFirst(ClaimTypes.Email)?.Value ?? "system@cyberguard.local";
            var created = await _scanService.TriggerScanAsync(scanDto, email);
            
            return CreatedAtAction(nameof(GetScan), new { id = created.Id }, created);
        }

        [HttpPost("results")]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> SubmitScanResult([FromBody] ScanResultDto resultDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var success = await _scanService.SubmitScanResultAsync(resultDto);
            if (!success)
            {
                return NotFound(new { message = $"Scan with ID {resultDto.ScanId} not found." });
            }

            return Ok(new { message = "Scan results submitted successfully." });
        }
    }
}