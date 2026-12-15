import { Injectable, computed, inject, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { ApiError } from '../../core/http/api-error';
import { Employee } from '../../employees/models/employee.models';
import { EmployeeApi } from '../../employees/services/employee-api';
import { Payslip, currentYearMonth } from '../models/payslip.models';
import { PayslipApi } from './payslip-api';

function resolveErrorMessage(error: unknown): string {
  if (error instanceof ApiError) {
    return error.detail;
  }

  if (error instanceof Error) {
    return error.message;
  }

  return 'An unexpected error occurred while calculating the payslip.';
}

@Injectable({ providedIn: 'root' })
export class PayslipStore {
  private readonly payslipApi = inject(PayslipApi);
  private readonly employeeApi = inject(EmployeeApi);

  private readonly employeeState = signal<Employee | null>(null);
  private readonly payslipState = signal<Payslip | null>(null);
  private readonly selectedMonthState = signal<string>(currentYearMonth());
  private readonly isLoadingState = signal<boolean>(false);
  private readonly errorState = signal<string | null>(null);

  readonly employee = this.employeeState.asReadonly();
  readonly payslip = this.payslipState.asReadonly();
  readonly selectedMonth = this.selectedMonthState.asReadonly();
  readonly isLoading = this.isLoadingState.asReadonly();
  readonly error = this.errorState.asReadonly();

  readonly totalDeductions = computed(() => {
    const current = this.payslipState();
    if (current === null) {
      return 0;
    }

    return current.incomeTax + current.socialInsurance + current.totalOtherDeductions;
  });

  async initialize(employeeId: string, month: string = currentYearMonth()): Promise<void> {
    this.employeeState.set(null);
    this.payslipState.set(null);
    this.errorState.set(null);
    this.selectedMonthState.set(month);
    this.isLoadingState.set(true);

    try {
      const employee = await firstValueFrom(this.employeeApi.getById(employeeId));
      this.employeeState.set(employee);
    } catch (error: unknown) {
      this.errorState.set(resolveErrorMessage(error));
      this.isLoadingState.set(false);
      return;
    }

    await this.loadPayslip(employeeId, month);
  }

  async changeMonth(employeeId: string, month: string): Promise<void> {
    this.selectedMonthState.set(month);
    await this.loadPayslip(employeeId, month);
  }

  async loadPayslip(employeeId: string, month: string = this.selectedMonthState()): Promise<void> {
    this.isLoadingState.set(true);
    this.errorState.set(null);
    this.payslipState.set(null);

    try {
      const result = await firstValueFrom(this.payslipApi.getPayslip(employeeId, month));
      this.payslipState.set(result);
    } catch (error: unknown) {
      this.errorState.set(resolveErrorMessage(error));
    } finally {
      this.isLoadingState.set(false);
    }
  }
}
