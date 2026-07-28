using ESignature.BLL.DTOs;
using ESignature.BLL.Service.Interface;
using ESignature.DAL.Entities.Enum;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ESignature.MVC.Controllers
{
    [Authorize]
    public class ContractController : Controller
    {
        private readonly IContractService _contractService;
        private readonly ITemplateService _templateService;
        private readonly IDocumentService _documentService;
        private readonly ISignatureService _signatureService;

        public ContractController(
            IContractService contractService,
            ITemplateService templateService,
            IDocumentService documentService,
            ISignatureService signatureService)
        {
            _contractService = contractService;
            _templateService = templateService;
            _documentService = documentService;
            _signatureService = signatureService;
        }

        public async Task<IActionResult> MyContracts()
        {
            var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
            var contracts = await _contractService.GetMyContractsAsync(userId);
            return View(contracts);
        }

        public async Task<IActionResult> Details(int id)
        {
            var contract = await _contractService.GetByIdAsync(id);
            if (contract == null)
                return NotFound();

            var document = await _documentService.GetByContractIdAsync(id);
            var signatures = await _signatureService.GetAllByContractIdAsync(id);

            ViewData["Document"] = document;
            ViewData["Signatures"] = signatures;

            return View(contract);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var templates = await _templateService.GetAllTemplatesAsync();
            ViewData["Templates"] = templates;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(ContractDto contractDto)
        {
            if (!ModelState.IsValid)
            {
                var templates = await _templateService.GetAllTemplatesAsync();
                ViewData["Templates"] = templates;
                return View(contractDto);
            }

            try
            {
                var contractId = await _contractService.AddAsync(contractDto);
                return RedirectToAction(nameof(Details), new { id = contractId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Müqavilə yaratma sırasında xəta baş verdi: " + ex.Message);
                var templates = await _templateService.GetAllTemplatesAsync();
                ViewData["Templates"] = templates;
                return View(contractDto);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var contract = await _contractService.GetByIdAsync(id);
            if (contract == null)
                return NotFound();

            var templates = await _templateService.GetAllTemplatesAsync();
            ViewData["Templates"] = templates;
            return View(contract);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, ContractDto contractDto)
        {
            if (id != contractDto.Id)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                var templates = await _templateService.GetAllTemplatesAsync();
                ViewData["Templates"] = templates;
                return View(contractDto);
            }

            try
            {
                var result = await _contractService.UpdateAsync(contractDto);
                if (!result)
                    return NotFound();

                return RedirectToAction(nameof(Details), new { id = id });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Müqavilə redaktə edilməsi sırasında xəta baş verdi: " + ex.Message);
                var templates = await _templateService.GetAllTemplatesAsync();
                ViewData["Templates"] = templates;
                return View(contractDto);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _contractService.DeleteAsync(id);
            if (!result)
                return NotFound();

            return RedirectToAction(nameof(MyContracts));
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int id, ContractStatus status)
        {
            var result = await _contractService.UpdateStatusAsync(id, status);
            if (!result)
                return NotFound();

            return RedirectToAction(nameof(Details), new { id = id });
        }
    }
}
