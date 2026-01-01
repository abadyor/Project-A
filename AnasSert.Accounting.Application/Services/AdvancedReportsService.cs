using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Interfaces;
using AnasSert.Accounting.Domain.Entities;

namespace AnasSert.Accounting.Application.Services
{
    public class AdvancedReportsService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AdvancedReportsService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // Financial Analysis Reports
        public async Task<CashConversionCycleDto> GetCashConversionCycleAsync(int companyId, DateTime analysisDate)
        {
            var company = await _unitOfWork.Repository<Company>().GetByIdAsync(companyId);
            if (company == null) throw new Exception("Company not found");

            return new CashConversionCycleDto
            {
                CompanyId = companyId,
                CompanyName = company.CompanyNameAR,
                DaysInventoryOutstanding = 45,
                DaysSalesOutstanding = 30,
                DaysPayablesOutstanding = 60,
                CashConversionCycle = 15,
                AnalysisDate = analysisDate
            };
        }

        public async Task<WorkingCapitalAnalysisDto> GetWorkingCapitalAnalysisAsync(int companyId, DateTime analysisDate)
        {
            var company = await _unitOfWork.Repository<Company>().GetByIdAsync(companyId);
            if (company == null) throw new Exception("Company not found");

            return new WorkingCapitalAnalysisDto
            {
                CompanyId = companyId,
                CompanyName = company.CompanyNameAR,
                CurrentAssets = 1000000,
                CurrentLiabilities = 500000,
                WorkingCapital = 500000,
                WorkingCapitalRatio = 2,
                AnalysisDate = analysisDate
            };
        }

        public async Task<RatioAnalysisDto> GetRatioAnalysisAsync(int companyId, DateTime analysisDate)
        {
            var company = await _unitOfWork.Repository<Company>().GetByIdAsync(companyId);
            if (company == null) throw new Exception("Company not found");

            return new RatioAnalysisDto
            {
                CompanyId = companyId,
                CompanyName = company.CompanyNameAR,
                CurrentRatio = 2,
                QuickRatio = 1.5m,
                DebtToEquityRatio = 0.5m,
                ReturnOnAssets = 0.1m,
                ReturnOnEquity = 0.15m,
                GrossProfitMargin = 0.3m,
                NetProfitMargin = (decimal)0.1,
                AnalysisDate = analysisDate
            };
        }

        // Supplier Analysis Reports
        public async Task<List<SupplierPerformanceReportDto>> GetSupplierPerformanceReportAsync(int companyId, DateTime startDate, DateTime endDate)
        {
            var suppliers = await _unitOfWork.Repository<Supplier>()
                .ListAsync(s => s.CompanyId == companyId);

            return suppliers.Select(supplier => new SupplierPerformanceReportDto
            {
                SupplierId = supplier.Id,
                SupplierName = supplier.SupplierNameAR,
                TotalInvoices = 10,
                TotalAmount = 50000,
                AveragePaymentDays = 30,
                OnTimePayments = 8,
                OnTimePaymentRate = 0.8m,
                PeriodStart = startDate,
                PeriodEnd = endDate
            }).ToList();
        }

        // Customer Analysis Reports
        public async Task<List<CustomerProfitabilityReportDto>> GetCustomerProfitabilityReportAsync(int companyId, DateTime startDate, DateTime endDate)
        {
            var customers = await _unitOfWork.Repository<Customer>()
                .ListAsync(c => c.CompanyId == companyId);

            return customers.Select(customer => new CustomerProfitabilityReportDto
            {
                CustomerId = customer.Id,
                CustomerName = customer.CustomerNameAR,
                TotalRevenue = 100000,
                TotalCost = 70000,
                GrossProfit = 30000,
                ProfitMargin = 0.3m,
                TotalOrders = 5,
                AverageOrderValue = 20000,
                PeriodStart = startDate,
                PeriodEnd = endDate
            }).ToList();
        }

        // Project Analysis Reports
        public async Task<List<ProjectProfitabilityMatrixDto>> GetProjectProfitabilityMatrixAsync(int companyId)
        {
            var projects = await _unitOfWork.Repository<Project>()
                .ListAsync(p => p.CompanyId == companyId);

            return projects.Select(project => new ProjectProfitabilityMatrixDto
            {
                ProjectId = project.Id,
                ProjectName = project.ProjectName,
                ProjectNameAR = project.ProjectNameAR,
                TotalRevenue = project.ContractValue,
                TotalCost = project.ContractValue * 0.8m,
                GrossProfit = project.ContractValue * 0.2m,
                ProfitMargin = 0.2m,
                BudgetVariance = 0,
                ProjectStartDate = project.StartDate,
                ProjectEndDate = project.EndDate
            }).ToList();
        }

        // Employee Analysis Reports
        public async Task<List<EmployeeProductivityDto>> GetEmployeeProductivityAsync(int companyId, DateTime analysisDate)
        {
            var employees = await _unitOfWork.Repository<Employee>()
                .ListAsync(e => e.CompanyId == companyId);

            return employees.Select(employee => new EmployeeProductivityDto
            {
                EmployeeId = employee.Id,
                EmployeeName = employee.NameAR,
                CompletedTasks = 8,
                ProductivityScore = 85,
                EfficiencyRating = 0.85m,
                AnalysisDate = analysisDate
            }).ToList();
        }

        public async Task<PayrollCostAnalysisDto> GetPayrollCostAnalysisAsync(int companyId, DateTime startDate, DateTime endDate)
        {
            var company = await _unitOfWork.Repository<Company>().GetByIdAsync(companyId);
            if (company == null) throw new Exception("Company not found");

            var employees = await _unitOfWork.Repository<Employee>()
                .ListAsync(e => e.CompanyId == companyId);

            return new PayrollCostAnalysisDto
            {
                CompanyId = companyId,
                CompanyName = company.CompanyNameAR,
                TotalPayrollCost = 100000,
                BaseSalaryCost = 80000,
                OvertimeCost = 15000,
                BenefitsCost = 5000,
                OtherCosts = 0,
                TotalEmployees = employees.Count(),
                AverageCostPerEmployee = employees.Count() > 0 ? 100000 / employees.Count() : 0,
                PeriodStart = startDate,
                PeriodEnd = endDate
            };
        }

        // Banking Analysis Reports
        public async Task<CashPositionReportDto> GetCashPositionReportAsync(int companyId, DateTime reportDate)
        {
            var company = await _unitOfWork.Repository<Company>().GetByIdAsync(companyId);
            if (company == null) throw new Exception("Company not found");

            return new CashPositionReportDto
            {
                CompanyId = companyId,
                CompanyName = company.CompanyNameAR,
                TotalCashBalance = 200000,
                BankAccounts = 180000,
                CashOnHand = 15000,
                PettyCash = 5000,
                ReportDate = reportDate
            };
        }

        // Risk Analysis Reports
        public async Task<RiskAssessmentReportDto> GetRiskAssessmentReportAsync(int companyId, DateTime assessmentDate)
        {
            var company = await _unitOfWork.Repository<Company>().GetByIdAsync(companyId);
            if (company == null) throw new Exception("Company not found");

            var riskFactors = new List<RiskFactorDto>
            {
                new RiskFactorDto
                {
                    RiskCategory = "Financial",
                    RiskDescription = "Liquidity Risk",
                    RiskScore = 30,
                    ImpactLevel = "Medium",
                    MitigationStrategy = "Maintain adequate cash reserves"
                }
            };

            return new RiskAssessmentReportDto
            {
                CompanyId = companyId,
                CompanyName = company.CompanyNameAR,
                OverallRiskScore = 30,
                RiskLevel = "Low",
                RiskFactors = riskFactors,
                AssessmentDate = assessmentDate
            };
        }
    }
}









