using System.Diagnostics;
using ESignature.BLL.Service.Interface;
using ESignature.MVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ESignature.MVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly IContractService _contractService;
        private readonly ITemplateService _templateService;

        public HomeController(IContractService contractService, ITemplateService templateService)
        {
            _contractService = contractService;
            _templateService = templateService;
        }

        public async Task<IActionResult> Index()
        {
            if (!User.Identity!.IsAuthenticated)
                return RedirectToAction("Login", "Account");

            var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
            var myContracts = (await _contractService.GetMyContractsAsync(userId)).ToList();
            var templates = (await _templateService.GetAllTemplatesAsync()).ToList();

            ViewData["ContractsCount"] = myContracts.Count;
            ViewData["Templates"] = templates;

            return View(myContracts);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
