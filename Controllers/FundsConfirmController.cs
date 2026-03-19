using Microsoft.AspNetCore.Mvc;
using StressTestProject.Interfaces;

namespace StressTestProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FundsConfirmController : Controller
    {
        private readonly IFundsConfirmation _fundsConfirmation;
        private readonly IAuthService _authService;

        public FundsConfirmController(IFundsConfirmation fundsConfirmation, IAuthService authService)
        {
            _fundsConfirmation = fundsConfirmation;
            _authService = authService;
        }

        [HttpGet("GetFundsConfirmationRequest")]
        public async Task<IActionResult> GetFundsConfirmationRequest()
        {
            var transferRequest = await _fundsConfirmation.GetFundsConfirmationRequest();
            return Ok(transferRequest);
        }

        [HttpDelete("DeleteFundsConfirmationRequest")]
        public async Task<IActionResult> DeleteFundsConfirmationRequest()
        {
            var response = await _fundsConfirmation.DeleteFundsConfirmationRequest();
            return Ok(response);
        }

        [HttpPost("CreateFundsConfirmationSubmission")]
        public async Task<IActionResult> CreateFundsConfirmationSubmission()
        {
            var response = await _fundsConfirmation.CreateFundsConfirmationSubmission();
            return Ok(response);
        }
    }
}
