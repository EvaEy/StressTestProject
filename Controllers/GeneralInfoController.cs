using Microsoft.AspNetCore.Mvc;
using StressTestProject.Interfaces;
using StressTestProject.Services;

namespace StressTestProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GeneralInfoController : Controller
    {
        private readonly IGeneralInfo _generalInfo;

        public GeneralInfoController(IGeneralInfo generalInfo)
        {
            _generalInfo = generalInfo;
        }

        [HttpGet("GetBankBranches")]
        public async Task<IActionResult> GetBankBranches()
        {
            var bankBranches = await _generalInfo.GetBankBranches();
            return Ok(bankBranches);
        }
        [HttpGet("GetATMs")]
        public async Task<IActionResult> GetATMs()
        {
            var atms = await _generalInfo.GetATMs();
            return Ok(atms);
        }
        [HttpGet("GetAKPs")]
        public async Task<IActionResult> GetAKPs()
        {
            var akps = await _generalInfo.GetAKPs();
            return Ok(akps);
        }
        [HttpGet("GetRates")]
        public async Task<IActionResult> GetRates()
        {
            var rates = await _generalInfo.GetRates();
            return Ok(rates);
        }
    }
}
