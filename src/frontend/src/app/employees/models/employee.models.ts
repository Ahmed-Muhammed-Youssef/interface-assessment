export type EmployeeStatus = 'Active' | 'Inactive';

export const EMPLOYEE_STATUSES: readonly EmployeeStatus[] = ['Active', 'Inactive'] as const;

export interface PayComponentItem {
  readonly name: string;
  readonly amount: number;
}

export interface Employee {
  readonly id: string;
  readonly fullName: string;
  readonly email: string;
  readonly jobTitle: string;
  readonly department: string;
  readonly hireDate: string;
  readonly baseMonthlySalary: number;
  readonly status: EmployeeStatus;
  readonly allowances: readonly PayComponentItem[];
  readonly deductions: readonly PayComponentItem[];
  readonly createdAtUtc: string;
  readonly updatedAtUtc: string | null;
}

export interface PagedResponse<T> {
  readonly items: readonly T[];
  readonly page: number;
  readonly pageSize: number;
  readonly totalCount: number;
  readonly totalPages: number;
}

export interface CreateEmployeePayload {
  readonly fullName: string;
  readonly email: string;
  readonly jobTitle: string;
  readonly department: string;
  readonly hireDate: string;
  readonly baseMonthlySalary: number;
  readonly status: EmployeeStatus;
  readonly allowances: readonly PayComponentItem[];
  readonly deductions: readonly PayComponentItem[];
}

export interface UpdateEmployeePayload {
  readonly fullName: string;
  readonly email: string;
  readonly jobTitle: string;
  readonly department: string;
  readonly hireDate: string;
  readonly baseMonthlySalary: number;
  readonly status: EmployeeStatus;
  readonly allowances: readonly PayComponentItem[];
  readonly deductions: readonly PayComponentItem[];
}

export interface EmployeeListFilters {
  readonly page: number;
  readonly pageSize: number;
  readonly search: string;
  readonly status: EmployeeStatus | '';
  readonly department: string;
}

export const DEFAULT_EMPLOYEE_FILTERS: EmployeeListFilters = {
  page: 1,
  pageSize: 10,
  search: '',
  status: '',
  department: '',
};
