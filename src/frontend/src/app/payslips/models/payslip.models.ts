import { PayComponentItem } from '../../employees/models/employee.models';

export interface TaxBracketBreakdownItem {
  readonly lowerBound: number;
  readonly upperBound: number | null;
  readonly rate: number;
  readonly taxableAmount: number;
  readonly taxAmount: number;
}

export interface Payslip {
  readonly id: string;
  readonly employeeId: string;
  readonly fullName: string;
  readonly email: string;
  readonly department: string;
  readonly jobTitle: string;
  readonly month: string;
  readonly baseMonthlySalary: number;
  readonly allowances: readonly PayComponentItem[];
  readonly totalAllowances: number;
  readonly grossSalary: number;
  readonly taxBreakdown: readonly TaxBracketBreakdownItem[];
  readonly incomeTax: number;
  readonly socialInsuranceRate: number;
  readonly socialInsuranceCap: number | null;
  readonly socialInsurance: number;
  readonly otherDeductions: readonly PayComponentItem[];
  readonly totalOtherDeductions: number;
  readonly netSalary: number;
  readonly generatedAtUtc: string;
}

export function currentYearMonth(): string {
  const now = new Date();
  const year = now.getFullYear();
  const month = String(now.getMonth() + 1).padStart(2, '0');
  return `${year}-${month}`;
}
