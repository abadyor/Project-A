import { GenericService, type BaseEntity } from './genericService';

export const ProjectStatus = {
    Pending: 0,
    Planning: 1,
    Active: 2,
    OnHold: 3,
    Completed: 4,
    Cancelled: 5,
    Suspended: 6
} as const;

export type ProjectStatusNum = typeof ProjectStatus[keyof typeof ProjectStatus];

export interface Project extends BaseEntity {
    projectCode: string;
    projectName: string;
    projectNameAR: string;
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
