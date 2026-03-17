export const ProjectStatus = {
    Active: 0,
    OnHold: 1,
    Completed: 2,
    Cancelled: 3
} as const;

export type ProjectStatus = typeof ProjectStatus[keyof typeof ProjectStatus];

export interface Project {
    id: string;
    name: string;
    clientName: string;
    clientContact?: string;
    location?: string;
    startDate: string;
    endDate?: string;
    contractValue: number;
    description?: string;
    status: ProjectStatus;
    isBOQLocked: boolean;
    code?: string;
    createdAt: string;
    updatedAt: string;
}

export interface CreateProjectRequest {
    name: string;
    clientName: string;
    clientContact?: string;
    location?: string;
    startDate: string;
    endDate?: string;
    contractValue: number;
    description?: string;
    code?: string;
}

export interface UpdateProjectRequest extends CreateProjectRequest {
    status: ProjectStatus;
}

export interface ProjectStock {
    materialId: string;
    materialCode: string;
    materialName: string;
    category: string;
    unit: string;
    openingStock: number;
    currentStock: number;
    reorderLevel: number;
    lastMovementDate?: string;
}
