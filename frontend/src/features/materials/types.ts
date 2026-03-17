export type MaterialCategory = 'Cement' | 'Steel' | 'Aggregate' | 'Electrical' | 'Plumbing' | 'Finishing' | 'Misc';

export interface Material {
    id: string;
    code: string;
    name: string;
    category: MaterialCategory | string;
    unit: string;
    hsnCode?: string;
    reorderLevel: number;
    description?: string;
    createdAt: string;
}

export interface PagedResult<T> {
    items: T[];
    totalCount: number;
    page: number;
    pageSize: number;
    totalPages: number;
}

export interface CreateMaterialRequest {
    code: string;
    name: string;
    category: MaterialCategory | string;
    unit: string;
    hsnCode?: string;
    reorderLevel: number;
    description?: string;
}

export interface UpdateMaterialRequest extends CreateMaterialRequest {
    id: string;
}
