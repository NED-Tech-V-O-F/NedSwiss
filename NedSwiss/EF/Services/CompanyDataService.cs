using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using NedSwiss.Core.DTOs;
using NedSwiss.Core.Interfaces;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace NedSwiss.EF.Services
{
    public class CompanyDataService : ICompanyDataService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration;

        public CompanyDataService(IUnitOfWork unitOfWork, IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _configuration = configuration;
        }

        public async Task<CompanyDataSnapshotDto> GetCompanyDataSnapshotAsync()
        {
            // --- Fetch Counts from Database ---
            var totalClients = await _unitOfWork.Clients.GetQueryable(null).CountAsync();
            var totalTasks = await _unitOfWork.Tasks.GetQueryable(null).CountAsync();
            var totalRevenues = await _unitOfWork.Revenues.GetQueryable(null).CountAsync();
            var totalExpenses = await _unitOfWork.Expenses.GetQueryable(null).CountAsync();

            // --- Fetch Company Info from Configuration ---
            var companyInfoSection = _configuration.GetSection("CompanyInformation");
            var companyName = companyInfoSection["CompanyName"] ?? "NED Swiss (Default)";
            var vision = companyInfoSection["Vision"] ?? "N/A";
            var mission = companyInfoSection["Mission"] ?? "N/A";
            var coreValues = companyInfoSection["CoreValues"] ?? "N/A"; // Matched new key
            var services = companyInfoSection["Services"] ?? "N/A";
            var targetMarket = companyInfoSection["TargetMarket"] ?? "N/A";
            var numberOfEmployees = companyInfoSection["NumberOfEmployees"] ?? "N/A";
            var location = companyInfoSection["Location"] ?? "N/A";
            var goals = companyInfoSection["Goals"] ?? "N/A";


            // --- Optional: Fetch Summary Financial Data ---
            var today = DateTime.Today;
            var firstDayOfMonth = new DateTime(today.Year, today.Month, 1);
            var currentMonthRevenue = await _unitOfWork.Revenues
                .GetQueryable(r => r.Date >= firstDayOfMonth && r.Status == Core.Enums.FinanceStatus.Paid)
                .SumAsync(r => (decimal?)r.Amount) ?? 0;
            var currentMonthExpenses = await _unitOfWork.Expenses
                .GetQueryable(e => e.Date >= firstDayOfMonth && e.Status == Core.Enums.FinanceStatus.Paid)
                .SumAsync(e => (decimal?)e.Amount) ?? 0;


            return new CompanyDataSnapshotDto
            {
                CompanyName = companyName,
                Vision = vision,
                Mission = mission,
                CoreValues = coreValues,
                Services = services,
                TargetMarket = targetMarket,
                NumberOfEmployees = numberOfEmployees,
                Location = location,
                Goals = goals,

                TotalClients = totalClients,
                TotalTasks = totalTasks,
                TotalRevenues = totalRevenues,
                TotalExpenses = totalExpenses,

                CurrentMonthRevenue = currentMonthRevenue,
                CurrentMonthExpenses = currentMonthExpenses
            };
        }
    }
}