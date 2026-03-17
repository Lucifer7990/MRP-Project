import { useState } from 'react';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { apiClient } from '@/lib/axiosClient';
import type { User } from '@/features/auth/types';
import type { UserRole } from '@/features/auth/types';
import { toast } from '@/lib/toast';

interface UsersResponse {
    data: User[];
    meta: { page: number; pageSize: number; totalCount: number };
}

interface CreateUserForm {
    fullName: string;
    email: string;
    password: string;
    role: UserRole;
}

export function UserManagementPage() {
    const [showCreate, setShowCreate] = useState(false);
    const [search, setSearch] = useState('');
    const [form, setForm] = useState<CreateUserForm>({
        fullName: '',
        email: '',
        password: '',
        role: 'Viewer',
    });

    const queryClient = useQueryClient();

    const { data, isLoading } = useQuery({
        queryKey: ['users', search],
        queryFn: async () => {
            const res = await apiClient.get<UsersResponse>(`/api/v1/users?search=${search}`);
            return res.data;
        },
    });

    const createMutation = useMutation({
        mutationFn: (data: CreateUserForm) =>
            apiClient.post('/api/v1/users', data),
        onSuccess: () => {
            toast.success('User created successfully');
            setShowCreate(false);
            setForm({ fullName: '', email: '', password: '', role: 'Viewer' });
            void queryClient.invalidateQueries({ queryKey: ['users'] });
        },
    });

    const deactivateMutation = useMutation({
        mutationFn: (user: User) =>
            apiClient.put(`/api/v1/users/${user.id}`, {
                fullName: user.fullName,
                role: user.role,
                isActive: !user.isActive,
            }),
        onSuccess: () => {
            toast.success('User updated');
            void queryClient.invalidateQueries({ queryKey: ['users'] });
        },
    });

    const roleColors: Record<UserRole, string> = {
        Admin: 'bg-purple-900 text-purple-300',
        ProjectManager: 'bg-blue-900 text-blue-300',
        SiteEngineer: 'bg-green-900 text-green-300',
        BillingClerk: 'bg-amber-900 text-amber-300',
        Viewer: 'bg-slate-700 text-slate-300',
    };

    return (
        <div className="space-y-6 fade-in">
            {/* Header */}
            <div className="flex items-center justify-between">
                <div>
                    <h1 className="text-2xl font-bold text-white">User Management</h1>
                    <p className="text-slate-400 text-sm mt-1">Manage system users and project access</p>
                </div>
                <button onClick={() => setShowCreate(true)} className="btn-primary flex items-center gap-2">
                    <svg className="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                        <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M12 4v16m8-8H4" />
                    </svg>
                    Add User
                </button>
            </div>

            {/* Search */}
            <div className="glass-card p-4">
                <input
                    type="text"
                    className="input-dark"
                    placeholder="Search by name or email..."
                    value={search}
                    onChange={(e) => setSearch(e.target.value)}
                />
            </div>

            {/* Users Table */}
            <div className="glass-card overflow-hidden">
                <div className="overflow-x-auto">
                    <table className="w-full">
                        <thead>
                            <tr className="border-b border-slate-700">
                                <th className="px-6 py-4 text-left text-xs font-medium text-slate-400 uppercase tracking-wider">User</th>
                                <th className="px-6 py-4 text-left text-xs font-medium text-slate-400 uppercase tracking-wider">Role</th>
                                <th className="px-6 py-4 text-left text-xs font-medium text-slate-400 uppercase tracking-wider">Status</th>
                                <th className="px-6 py-4 text-left text-xs font-medium text-slate-400 uppercase tracking-wider">Created</th>
                                <th className="px-6 py-4 text-right text-xs font-medium text-slate-400 uppercase tracking-wider">Actions</th>
                            </tr>
                        </thead>
                        <tbody className="divide-y divide-slate-800">
                            {isLoading ? (
                                <tr>
                                    <td colSpan={5} className="px-6 py-8 text-center text-slate-400 text-sm">
                                        Loading users...
                                    </td>
                                </tr>
                            ) : data?.data?.length === 0 ? (
                                <tr>
                                    <td colSpan={5} className="px-6 py-8 text-center text-slate-400 text-sm">
                                        No users found
                                    </td>
                                </tr>
                            ) : (
                                data?.data?.map((user) => (
                                    <tr key={user.id} className="hover:bg-slate-800/50 transition-colors">
                                        <td className="px-6 py-4">
                                            <div className="flex items-center gap-3">
                                                <div className="w-9 h-9 bg-gradient-to-br from-blue-500 to-indigo-600 rounded-full flex items-center justify-center text-sm font-bold text-white flex-shrink-0">
                                                    {user.fullName.charAt(0)}
                                                </div>
                                                <div>
                                                    <div className="text-sm font-medium text-white">{user.fullName}</div>
                                                    <div className="text-xs text-slate-400">{user.email}</div>
                                                </div>
                                            </div>
                                        </td>
                                        <td className="px-6 py-4">
                                            <span className={`inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium ${roleColors[user.role]}`}>
                                                {user.role}
                                            </span>
                                        </td>
                                        <td className="px-6 py-4">
                                            <span className={`inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium ${user.isActive ? 'bg-green-900 text-green-300' : 'bg-slate-700 text-slate-400'}`}>
                                                {user.isActive ? 'Active' : 'Inactive'}
                                            </span>
                                        </td>
                                        <td className="px-6 py-4 text-sm text-slate-400">
                                            {new Date(user.createdAt).toLocaleDateString('en-IN')}
                                        </td>
                                        <td className="px-6 py-4 text-right">
                                            <button
                                                onClick={() => deactivateMutation.mutate(user)}
                                                className={`text-xs px-3 py-1 rounded-lg transition-colors ${user.isActive
                                                        ? 'text-red-400 hover:bg-red-900/30'
                                                        : 'text-green-400 hover:bg-green-900/30'
                                                    }`}
                                            >
                                                {user.isActive ? 'Deactivate' : 'Activate'}
                                            </button>
                                        </td>
                                    </tr>
                                ))
                            )}
                        </tbody>
                    </table>
                </div>
            </div>

            {/* Create User Modal */}
            {showCreate && (
                <div className="fixed inset-0 bg-black/70 backdrop-blur-sm flex items-center justify-center z-50 p-4">
                    <div className="glass-card p-6 w-full max-w-md fade-in">
                        <div className="flex items-center justify-between mb-6">
                            <h2 className="text-lg font-semibold text-white">Create New User</h2>
                            <button onClick={() => setShowCreate(false)} className="text-slate-400 hover:text-white">
                                <svg className="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                                    <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M6 18L18 6M6 6l12 12" />
                                </svg>
                            </button>
                        </div>

                        <div className="space-y-4">
                            <div>
                                <label className="label-dark">Full Name</label>
                                <input
                                    className="input-dark"
                                    value={form.fullName}
                                    onChange={(e) => setForm({ ...form, fullName: e.target.value })}
                                    placeholder="John Doe"
                                />
                            </div>
                            <div>
                                <label className="label-dark">Email</label>
                                <input
                                    type="email"
                                    className="input-dark"
                                    value={form.email}
                                    onChange={(e) => setForm({ ...form, email: e.target.value })}
                                    placeholder="user@company.com"
                                />
                            </div>
                            <div>
                                <label className="label-dark">Password</label>
                                <input
                                    type="password"
                                    className="input-dark"
                                    value={form.password}
                                    onChange={(e) => setForm({ ...form, password: e.target.value })}
                                    placeholder="Min 8 chars, uppercase, digit, symbol"
                                />
                            </div>
                            <div>
                                <label className="label-dark">Role</label>
                                <select
                                    className="input-dark"
                                    value={form.role}
                                    onChange={(e) => setForm({ ...form, role: e.target.value as UserRole })}
                                >
                                    <option value="Admin">Admin</option>
                                    <option value="ProjectManager">Project Manager</option>
                                    <option value="SiteEngineer">Site Engineer</option>
                                    <option value="BillingClerk">Billing Clerk</option>
                                    <option value="Viewer">Viewer</option>
                                </select>
                            </div>

                            <div className="flex gap-3 pt-2">
                                <button
                                    onClick={() => createMutation.mutate(form)}
                                    disabled={createMutation.isPending}
                                    className="btn-primary flex-1"
                                >
                                    {createMutation.isPending ? 'Creating...' : 'Create User'}
                                </button>
                                <button onClick={() => setShowCreate(false)} className="btn-secondary flex-1">
                                    Cancel
                                </button>
                            </div>
                        </div>
                    </div>
                </div>
            )}
        </div>
    );
}
