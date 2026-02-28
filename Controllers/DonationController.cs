using JWTAuthDotNet9.Entitites;
using JWTAuthDotNet9.Models;
using JWTAuthDotNet9.Servicies;
using Microsoft.AspNetCore.Mvc;

namespace JWTAuthDotNet9.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DonationController(IDonationService donationService) : ControllerBase
    {
        [HttpPost("Donate")]
        public async Task<ActionResult<DonationRecord>> RecordDonation(DonationDTO request)
        {
            var record  = await donationService.RecordDonation(request);
            if(record is null)
            {
                return BadRequest("Failed to record donation");
            }
            return Ok(record);
        }
    }
}
