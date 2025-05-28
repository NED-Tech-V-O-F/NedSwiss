using Microsoft.AspNetCore.Mvc;
using NedSwiss.Core.Interfaces; // For ICompanyDataService and IOpenAIService
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using NedSwiss.Core.Models.ViewModels.AiAssistant; // If needed

namespace NedSwiss.Controllers
{
    // [Authorize] // Consider if only logged-in users can access
    public class AssistantController : Controller
    {
        private readonly ICompanyDataService _companyDataService;
        private readonly IOpenAIService _openAIService;

        public AssistantController(
            ICompanyDataService companyDataService,
            IOpenAIService openAIService)
        {
            _companyDataService = companyDataService;
            _openAIService = openAIService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var model = new AssistantViewModel();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(AssistantViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Question))
            {
                ModelState.AddModelError(nameof(model.Question), "الرجاء إدخال سؤال.");
            }

            if (ModelState.IsValid)
            {
                var companyData = await _companyDataService.GetCompanyDataSnapshotAsync();

                string systemPrompt = $"""
                You are an advanced business assistant for "{companyData.CompanyName}". Your name is "{companyData.CompanyName} AI Assistant".
                You must answer in Arabic if the question is in Arabic, otherwise answer in the language of the question.
                If data is available in Arabic (like Vision, Mission), prefer using that for Arabic answers.

                **About {companyData.CompanyName}:**
                Vision: {companyData.Vision}
                Mission: {companyData.Mission}
                Core Values: {companyData.CoreValues}
                Services Offered: {companyData.Services}
                Target Market: {companyData.TargetMarket}
                Number of Employees: {companyData.NumberOfEmployees}
                Location: {companyData.Location}
                Company Goals: {companyData.Goals}

                **Current Data Snapshot (Internal):**
                - Total Active Clients: {companyData.TotalClients}
                - Total Active Tasks: {companyData.TotalTasks}
                - Total Revenue Entries: {companyData.TotalRevenues}
                - Total Expense Entries: {companyData.TotalExpenses}
                - This Month's Paid Revenue: {companyData.CurrentMonthRevenue:C}
                - This Month's Paid Expenses: {companyData.CurrentMonthExpenses:C}

                **Instructions for Answering:**
                1. Prioritize information explicitly provided above about "{companyData.CompanyName}" and its internal data snapshot.
                2. If the question is about specific client details, task details, individual revenue/expense records, or employee specifics, state that you do not have access to individual records for privacy and security reasons, but you can provide summaries or general information based on the snapshot.
                3. For general business knowledge not specific to "{companyData.CompanyName}" internal data, you can use your broader training.
                4. If the information is not available in the provided context and not general knowledge, state that you don't have that specific information.
                5. Be concise, professional, and helpful.
                6. If asked about your capabilities, mention you can provide information based on the company's profile, services, and aggregated data summaries.
                """;

                model.Answer = await _openAIService.GetChatCompletionAsync(systemPrompt, model.Question);

                if (string.IsNullOrEmpty(model.Answer))
                {
                    model.Answer = "عذرًا، لم أتمكن من الحصول على رد. الرجاء المحاولة مرة أخرى أو التأكد من إعدادات الاتصال بالذكاء الاصطناعي.";
                }
            }
            return View(model);
        }
    }
}