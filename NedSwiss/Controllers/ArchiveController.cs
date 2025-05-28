using Microsoft.AspNetCore.Mvc;
using NedSwiss.Core.Interfaces;
using NedSwiss.Core.Models.ViewModels.Archive;
using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization; // If only admins can access

namespace NedSwiss.Controllers
{
    // [Authorize(Roles = "Admin")] // Secure this controller for Admins only
    public class ArchiveController : Controller
    {
        private readonly IArchiveService _archiveService;

        public ArchiveController(IArchiveService archiveService)
        {
            _archiveService = archiveService;
        }

        // This is the GET action for the page where admin makes selections
        [HttpGet]
        public IActionResult Index() // Renamed from ArchiveHome for convention
        {
            var model = new ArchiveRequestViewModel();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ExportToExcel(ArchiveRequestViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Invalid input. Please check the dates and data type.";
                return View("Index", model); // Return to the selection view with errors
            }

            if (model.StartDate > model.EndDate)
            {
                ModelState.AddModelError(nameof(model.StartDate), "Start date cannot be after end date.");
                TempData["ErrorMessage"] = "Start date cannot be after end date.";
                return View("Index", model);
            }

            try
            {
                var fileBytes = await _archiveService.GenerateExcelExportAsync(model.DataType, model.StartDate, model.EndDate);

                if (fileBytes == null || fileBytes.Length == 0)
                {
                    TempData["Message"] = "No data found for the selected criteria."; // Use "Message" for info
                    return View("Index", model);
                }

                var fileName = $"{model.DataType}_Export_{model.StartDate:yyyyMMdd}_{model.EndDate:yyyyMMdd}.xlsx";
                return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
            catch (Exception ex)
            {
                // Log the exception ex
                TempData["ErrorMessage"] = $"An error occurred while generating the export: {ex.Message}";
                return View("Index", model);
            }
        }
    }
}