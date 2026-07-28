using ESignature.BLL.DTOs;
using ESignature.BLL.Service.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ESignature.MVC.Controllers
{
    [Authorize]
    public class SignatureController : Controller
    {
        private readonly ISignatureService _signatureService;
        private readonly IContractService _contractService;

        public SignatureController(ISignatureService signatureService, IContractService contractService)
        {
            _signatureService = signatureService;
            _contractService = contractService;
        }

        [HttpGet]
        public async Task<IActionResult> Sign(int contractId)
        {
            var contract = await _contractService.GetByIdAsync(contractId);
            if (contract == null)
                return NotFound();

            ViewData["Contract"] = contract;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Sign(int contractId, string signatureType)
        {
            try
            {
                var contract = await _contractService.GetByIdAsync(contractId);
                if (contract == null)
                    return NotFound();

                var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");

                var signatureDto = new SignatureDto
                {
                    ContractId = contractId,
                    UserId = userId,
                    SignatureType = signatureType ?? "Digital",
                    Timestamp = DateTime.UtcNow,
                    IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown"
                };

                await _signatureService.AddAsync(signatureDto);

                return RedirectToAction("Details", "Contract", new { id = contractId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "İmzalama sırasında xəta baş verdi: " + ex.Message);
                ViewData["Contract"] = await _contractService.GetByIdAsync(contractId);
                return View();
            }
        }

        public async Task<IActionResult> List(int contractId)
        {
            var contract = await _contractService.GetByIdAsync(contractId);
            if (contract == null)
                return NotFound();

            var signatures = await _signatureService.GetAllByContractIdAsync(contractId);
            ViewData["Contract"] = contract;
            return View(signatures);
        }
    }
}
