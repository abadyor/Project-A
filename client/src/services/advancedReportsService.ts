import axios from '../lib/axios';

// Financial Analysis DTOs
export interface CashConversionCycleDto {
  companyId: number;
  companyName: string;
  daysInventoryOutstanding: number;
  daysSalesOutstanding: number;
  daysPayablesOutstanding: number;
  cashConversionCycle: number;
  analysisDate: string;
}

export interface WorkingCapitalAnalysisDto {
  companyId: number;
  companyName: string;
  currentAssets: number;
  currentLiabilities: number;
  workingCapital: number;
  workingCapitalRatio: number;
  analysisDate: string;
}

export interface RatioAnalysisDto {
  companyId: number;
  companyName: string;
  currentRatio: number;
  quickRatio: number;
  debtToEquityRatio: number;
  returnOnAssets: number;
  returnOnEquity: number;
  grossProfitMargin: number;
  netProfitMargin: number;
  analysisDate: string;
}

// Supplier Analysis DTOs
export interface SupplierPerformanceReportDto {
  supplierId: number;
  supplierName: string;
  totalInvoices: number;
  totalAmount: number;
  averagePaymentDays: number;
  onTimePayments: number;
  onTimePaymentRate: number;
  periodStart: string;
  periodEnd: string;
}

// Customer Analysis DTOs
export interface CustomerProfitabilityReportDto {
  customerId: number;
  customerName: string;
  totalRevenue: number;
  totalCost: number;
  grossProfit: number;
  profitMargin: number;
  totalOrders: number;
  averageOrderValue: number;
  periodStart: string;
  periodEnd: string;
}

export interface CustomerMetricsDto {
  customerId: number;
  customerName: string;
  totalOrders: number;
  totalRevenue: number;
  averageOrderValue: number;
  lastOrderDate: string;
  daysSinceLastOrder: number;
}

// Project Analysis DTOs
export interface ProjectProfitabilityMatrixDto {
  projectId: number;
  projectName: string;
  projectNameAR: string;
  totalRevenue: number;
  totalCost: number;
  grossProfit: number;
  profitMargin: number;
  budgetVariance: number;
  projectStartDate: string;
  projectEndDate?: string;
}

// Employee Analysis DTOs
export interface EmployeeProductivityDto {
  employeeId: number;
  employeeName: string;
  completedTasks: number;
  productivityScore: number;
  efficiencyRating: number;
  analysisDate: string;
}

export interface PayrollCostAnalysisDto {
  companyId: number;
  companyName: string;
  totalPayrollCost: number;
  baseSalaryCost: number;
  overtimeCost: number;
  benefitsCost: number;
  otherCosts: number;
  totalEmployees: number;
  averageCostPerEmployee: number;
  periodStart: string;
  periodEnd: string;
}

// Banking Analysis DTOs
export interface CashPositionReportDto {
  companyId: number;
  companyName: string;
  totalCashBalance: number;
  bankAccounts: number;
  cashOnHand: number;
  pettyCash: number;
  reportDate: string;
}

// Risk Analysis DTOs
export interface RiskAssessmentReportDto {
  companyId: number;
  companyName: string;
  overallRiskScore: number;
  riskLevel: string;
  riskFactors: RiskFactorDto[];
  assessmentDate: string;
}

export interface RiskFactorDto {
  riskCategory: string;
  riskDescription: string;
  riskScore: number;
  impactLevel: string;
  mitigationStrategy: string;
}

// Advanced Reports Service
class AdvancedReportsService {
  // Financial Analysis Reports
  async getCashConversionCycle(companyId: number, analysisDate: string): Promise<CashConversionCycleDto> {
    const response = await axios.get(`/api/advancedreports/cash-conversion-cycle/${companyId}`, {
      params: { analysisDate }
    });
    return response.data;
  }

  async getWorkingCapitalAnalysis(companyId: number, analysisDate: string): Promise<WorkingCapitalAnalysisDto> {
    const response = await axios.get(`/api/advancedreports/working-capital-analysis/${companyId}`, {
      params: { analysisDate }
    });
    return response.data;
  }

  async getRatioAnalysis(companyId: number, analysisDate: string): Promise<RatioAnalysisDto> {
    const response = await axios.get(`/api/advancedreports/ratio-analysis/${companyId}`, {
      params: { analysisDate }
    });
    return response.data;
  }

  // Supplier Analysis Reports
  async getSupplierPerformanceReport(companyId: number, startDate: string, endDate: string): Promise<SupplierPerformanceReportDto[]> {
    const response = await axios.get(`/api/advancedreports/supplier-performance/${companyId}`, {
      params: { startDate, endDate }
    });
    return response.data;
  }

  // Customer Analysis Reports
  async getCustomerProfitabilityReport(companyId: number, startDate: string, endDate: string): Promise<CustomerProfitabilityReportDto[]> {
    const response = await axios.get(`/api/advancedreports/customer-profitability/${companyId}`, {
      params: { startDate, endDate }
    });
    return response.data;
  }

  async getCustomerMetrics(companyId: number): Promise<CustomerMetricsDto[]> {
    const response = await axios.get(`/api/advancedreports/customer-metrics/${companyId}`);
    return response.data;
  }

  // Project Analysis Reports
  async getProjectProfitabilityMatrix(companyId: number): Promise<ProjectProfitabilityMatrixDto[]> {
    const response = await axios.get(`/api/advancedreports/project-profitability/${companyId}`);
    return response.data;
  }

  // Employee Analysis Reports
  async getEmployeeProductivity(companyId: number, analysisDate: string): Promise<EmployeeProductivityDto[]> {
    const response = await axios.get(`/api/advancedreports/employee-productivity/${companyId}`, {
      params: { analysisDate }
    });
    return response.data;
  }

  async getPayrollCostAnalysis(companyId: number, startDate: string, endDate: string): Promise<PayrollCostAnalysisDto> {
    const response = await axios.get(`/api/advancedreports/payroll-cost-analysis/${companyId}`, {
      params: { startDate, endDate }
    });
    return response.data;
  }

  // Banking Analysis Reports
  async getCashPositionReport(companyId: number, reportDate: string): Promise<CashPositionReportDto> {
    const response = await axios.get(`/api/advancedreports/cash-position/${companyId}`, {
      params: { reportDate }
    });
    return response.data;
  }

  // Risk Analysis Reports
  async getRiskAssessmentReport(companyId: number, assessmentDate: string): Promise<RiskAssessmentReportDto> {
    const response = await axios.get(`/api/advancedreports/risk-assessment/${companyId}`, {
      params: { assessmentDate }
    });
    return response.data;
  }
}

export const advancedReportsService = new AdvancedReportsService();
