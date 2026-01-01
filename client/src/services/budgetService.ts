import { GenericService, type BaseEntity } from './genericService';
import api from '../lib/axios';

// --- Types ---
export interface ProjectBudget extends BaseEntity {
    projectId: number;
    budgetType: number; // 0: Revenue, 1: Expense, 2: Capex
    budgetYear: number;
    budgetMonth?: number;
    accountId?: number;
    budgetAmount: number;
    actualAmount: number;
    variance: number;
}

export interface CreateProjectBudgetDto {
    projectId: number;
    budgetType: number;
    budgetYear: number;
    budgetMonth?: number;
    accountId?: number;
    budgetAmount: number;
}

export interface UpdateProjectBudgetDto {
    projectId: number;
    budgetType: number;
    budgetYear: number;
    budgetMonth?: number;
    accountId?: number;
    budgetAmount: number;
}

export interface CostAllocation extends BaseEntity {
    allocationCode: string;
    allocationName: string;
    sourceCompanyId: number;
    allocationType: number; // 0: Fixed, 1: Dynamic
    allocationMethod: number; // 0: Percentage, 1: Amount
    totalAmount: number;
    startDate: string;
    endDate?: string;
    allocationStatus: number; // 0: Active, 1: Inactive
}

export interface CreateCostAllocationDto {
    allocationCode: string;
    allocationName: string;
    sourceCompanyId: number;
    allocationType: number;
    allocationMethod: number;
    totalAmount: number;
    startDate: string;
    endDate?: string;
}

export interface UpdateCostAllocationDto extends CreateCostAllocationDto {
    allocationStatus: number;
}

export interface ProjectProvision extends BaseEntity {
    projectId: number;
    provisionType: number; // 0: Warranty, 1: Penalty, 2: Other
    provisionAmount: number;
    provisionDate: string;
    expectedUtilization: string;
    actualUtilization: number;
    description?: string;
}

export interface CreateProjectProvisionDto {
    projectId: number;
    provisionType: number;
    provisionAmount: number;
    provisionDate: string;
    expectedUtilization: string;
    description?: string;
}

export interface UpdateProjectProvisionDto extends CreateProjectProvisionDto {
    actualUtilization: number;
}

// --- Service ---
// Note: BudgetsController handle mixed entites. GenericService<T> strictly usually means 1 entity type.
// I will keep BudgetService mainly focused on Budgets but add other methods or default generic to ProjectBudget.
class BudgetService extends GenericService<ProjectBudget, CreateProjectBudgetDto, UpdateProjectBudgetDto> {
    constructor() {
        super('/Budgets'); // Route: api/Budgets
    }

    // Override standard methods if needed, but GET /Budgets calls aren't standard in controller.
    // Controller: GET projects/{projectId}/budgets, GET project-budgets/{id}

    // Budgets
    getProjectBudgets = async (projectId: number): Promise<ProjectBudget[]> => {
        const response = await api.get<ProjectBudget[]>(`/Budgets/projects/${projectId}/budgets`);
        return response.data;
    }

    getBudgetById = async (id: number): Promise<ProjectBudget> => {
        const response = await api.get<ProjectBudget>(`/Budgets/project-budgets/${id}`);
        return response.data;
    }

    createBudget = async (data: CreateProjectBudgetDto): Promise<ProjectBudget> => {
        const response = await api.post<ProjectBudget>('/Budgets/project-budgets', data);
        return response.data;
    }

    updateBudget = async (id: number, data: UpdateProjectBudgetDto): Promise<void> => {
        await api.put(`/Budgets/project-budgets/${id}`, data);
    }

    deleteBudget = async (id: number): Promise<void> => {
        await api.delete(`/Budgets/project-budgets/${id}`);
    }

    // Allocations
    getAllAllocations = async (): Promise<CostAllocation[]> => {
        const response = await api.get<CostAllocation[]>('/Budgets/allocations');
        return response.data;
    }

    getAllocationById = async (id: number): Promise<CostAllocation> => {
        const response = await api.get<CostAllocation>(`/Budgets/allocations/${id}`);
        return response.data;
    }

    createAllocation = async (data: CreateCostAllocationDto): Promise<CostAllocation> => {
        const response = await api.post<CostAllocation>('/Budgets/allocations', data);
        return response.data;
    }

    updateAllocation = async (id: number, data: UpdateCostAllocationDto): Promise<void> => {
        await api.put(`/Budgets/allocations/${id}`, data);
    }

    deleteAllocation = async (id: number): Promise<void> => {
        await api.delete(`/Budgets/allocations/${id}`);
    }

    // Provisions
    getProvisionsByProject = async (projectId: number): Promise<ProjectProvision[]> => {
        const response = await api.get<ProjectProvision[]>(`/Budgets/provisions/project/${projectId}`);
        return response.data;
    }

    getProvisionById = async (id: number): Promise<ProjectProvision> => {
        const response = await api.get<ProjectProvision>(`/Budgets/provisions/${id}`);
        return response.data;
    }

    createProvision = async (data: CreateProjectProvisionDto): Promise<ProjectProvision> => {
        const response = await api.post<ProjectProvision>('/Budgets/provisions', data);
        return response.data;
    }

    updateProvision = async (id: number, data: UpdateProjectProvisionDto): Promise<void> => {
        await api.put(`/Budgets/provisions/${id}`, data);
    }

    deleteProvision = async (id: number): Promise<void> => {
        await api.delete(`/Budgets/provisions/${id}`);
    }
}

export default new BudgetService();
