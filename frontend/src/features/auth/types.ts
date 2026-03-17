export interface LoginRequest {
    email: string;
    password: string;
}

export interface LoginResponse {
    accessToken: string;
    refreshToken: string;
    user: {
        id: string;
        fullName: string;
        email: string;
        role: UserRole;
    };
}

export type UserRole = 'Admin' | 'ProjectManager' | 'SiteEngineer' | 'BillingClerk' | 'Viewer';

export interface User {
    id: string;
    fullName: string;
    email: string;
    role: UserRole;
    isActive: boolean;
    createdAt: string;
}
