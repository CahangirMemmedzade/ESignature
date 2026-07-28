using ESignature.BLL.DTOs;
using ESignature.BLL.Service.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ESignature.MVC.Controllers
{
    [Authorize]
    public class DocumentController : Controller
    {
        private readonly IDocumentService _documentService;
        private readonly IContractService _contractService;

        public DocumentController(IDocumentService documentService, IContractService contractService)
        {
            _documentService = documentService;
            _contractService = contractService;
        }

        public async Task<IActionResult> View(int contractId)
        {
            var contract = await _contractService.GetByIdAsync(contractId);
            if (contract == null)
                return NotFound();

            var document = await _documentService.GetByContractIdAsync(contractId);
            if (document == null)
                return NotFound();

            ViewData["Contract"] = contract;
            return View(document);
        }

        [HttpGet]
        public async Task<IActionResult> Upload(int contractId)
        {
            var contract = await _contractService.GetByIdAsync(contractId);
            if (contract == null)
                return NotFound();

            ViewData["ContractId"] = contractId;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Upload(int contractId, IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                ModelState.AddModelError(string.Empty, "Zəhmət olmasa fayl seçin");
                ViewData["ContractId"] = contractId;
                return View();
            }

            try
            {
                var contract = await _contractService.GetByIdAsync(contractId);
                if (contract == null)
                    return NotFound();

                // Calculate file hash
                string hash;
                using (var sha256 = System.Security.Cryptography.SHA256.Create())
                {
                    using (var stream = file.OpenReadStream())
                    {
                        var hashBytes = sha256.ComputeHash(stream);
                        hash = Convert.ToBase64String(hashBytes);
                    }
                }

                // Save file
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "documents");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                var documentDto = new DocumentDto
                {
                    ContractId = contractId,
                    FileUrl = $"/uploads/documents/{uniqueFileName}",
                    Hash = hash
                };

                await _documentService.AddAsync(documentDto);

                return RedirectToAction("Details", "Contract", new { id = contractId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Fayl yüklənməsi sırasında xəta baş verdi: " + ex.Message);
                ViewData["ContractId"] = contractId;
                return View();
            }
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id, int contractId)
        {
            try
            {
                await _documentService.DeleteAsync(id);
                return RedirectToAction("Details", "Contract", new { id = contractId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Sənəd silinməsi sırasında xəta baş verdi: " + ex.Message);
                return RedirectToAction("Details", "Contract", new { id = contractId });
            }
        }
    }
}
