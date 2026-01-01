import { GenericService, type BaseEntity } from './genericService';

export const ProjectStatus = {
    Active: 0,
    Completed: 1,
    OnHold: 2,
    Cancelled: 3
} as const;

export type ProjectStatusNum = typeof ProjectStatus[keyof typeof ProjectStatus];

export interface Project extends BaseEntity {
    projectCode: string;
    projectName: string;
    projectDescription?: string;
    contractNumber: string;
    contractValue: number;
    contractDate?: string;
    startDate: string;
    endDate?: string;
    actualEndDate?: string;
    status: ProjectStatusNum;
    totalBudget: number;
    actualCost: number;
    customerId: number;
    customerName: string;
    companyId: number;
}

export interface CreateProjectDto {
    projectCode: string;
    projectName: string;
    projectDescription?: string;
    contractNumber: string;
    contractValue: number;
    contractDate: string;
    startDate: string;
    endDate: string;
    totalBudget: number;
    customerId: number;
    companyId: number;
}

export interface UpdateProjectDto extends CreateProjectDto {
    id: number;
    status: ProjectStatusNum;
    actualEndDate?: string;
}

class ProjectService extends GenericService<Project, CreateProjectDto, UpdateProjectDto> {
    constructor() {
        super('/Projects');
    }
}

export default new ProjectService();
