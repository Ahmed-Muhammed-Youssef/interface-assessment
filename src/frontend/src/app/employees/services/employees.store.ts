import { Injectable, computed, inject, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { ApiError } from '../../core/http/api-error';
import {
  CreateEmployeePayload,
  DEFAULT_EMPLOYEE_FILTERS,
  Employee,
  EmployeeListFilters,
  UpdateEmployeePayload,
} from '../models/employee.models';
import { EmployeeApi } from './employee-api';

function resolveErrorMessage(error: unknown): string {
  if (error instanceof ApiError) {
    return error.detail;
  }

  if (error instanceof Error) {
    return error.message;
  }

  return 'An unexpected error occurred.';
}

@Injectable({ providedIn: 'root' })
export class EmployeesStore {
  private readonly api = inject(EmployeeApi);

  private readonly employeesState = signal<readonly Employee[]>([]);
  private readonly filtersState = signal<EmployeeListFilters>(DEFAULT_EMPLOYEE_FILTERS);
  private readonly totalCountState = signal<number>(0);
  private readonly totalPagesState = signal<number>(0);
  private readonly isLoadingState = signal<boolean>(false);
  private readonly isSavingState = signal<boolean>(false);
  private readonly listErrorState = signal<string | null>(null);
  private readonly mutationErrorState = signal<string | null>(null);

  readonly employees = this.employeesState.asReadonly();
  readonly filters = this.filtersState.asReadonly();
  readonly totalCount = this.totalCountState.asReadonly();
  readonly totalPages = this.totalPagesState.asReadonly();
  readonly isLoading = this.isLoadingState.asReadonly();
  readonly isSaving = this.isSavingState.asReadonly();
  readonly listError = this.listErrorState.asReadonly();
  readonly mutationError = this.mutationErrorState.asReadonly();

  readonly page = computed(() => this.filtersState().page);
  readonly pageSize = computed(() => this.filtersState().pageSize);
  readonly hasEmployees = computed(() => this.employeesState().length > 0);
  readonly hasPreviousPage = computed(() => this.page() > 1);
  readonly hasNextPage = computed(() => this.page() < this.totalPagesState());

  async loadEmployees(): Promise<void> {
    this.isLoadingState.set(true);
    this.listErrorState.set(null);

    try {
      const response = await firstValueFrom(this.api.list(this.filtersState()));
      this.employeesState.set(response.items);
      this.totalCountState.set(response.totalCount);
      this.totalPagesState.set(response.totalPages);
    } catch (error: unknown) {
      this.listErrorState.set(resolveErrorMessage(error));
    } finally {
      this.isLoadingState.set(false);
    }
  }

  async updateFilters(patch: Partial<Omit<EmployeeListFilters, 'page'>>): Promise<void> {
    this.filtersState.update((current) => ({
      ...current,
      ...patch,
      page: 1,
    }));
    await this.loadEmployees();
  }

  async resetFilters(): Promise<void> {
    this.filtersState.set(DEFAULT_EMPLOYEE_FILTERS);
    await this.loadEmployees();
  }

  async goToPage(targetPage: number): Promise<void> {
    const maxPage = Math.max(1, this.totalPagesState());
    const clampedPage = Math.min(Math.max(1, targetPage), maxPage);

    if (clampedPage === this.filtersState().page) {
      return;
    }

    this.filtersState.update((current) => ({
      ...current,
      page: clampedPage,
    }));
    await this.loadEmployees();
  }

  async createEmployee(payload: CreateEmployeePayload): Promise<boolean> {
    this.isSavingState.set(true);
    this.mutationErrorState.set(null);

    try {
      await firstValueFrom(this.api.create(payload));
      this.filtersState.update((current) => ({ ...current, page: 1 }));
      await this.loadEmployees();
      return true;
    } catch (error: unknown) {
      this.mutationErrorState.set(resolveErrorMessage(error));
      return false;
    } finally {
      this.isSavingState.set(false);
    }
  }

  async updateEmployee(id: string, payload: UpdateEmployeePayload): Promise<boolean> {
    this.isSavingState.set(true);
    this.mutationErrorState.set(null);

    try {
      await firstValueFrom(this.api.update(id, payload));
      await this.loadEmployees();
      return true;
    } catch (error: unknown) {
      this.mutationErrorState.set(resolveErrorMessage(error));
      return false;
    } finally {
      this.isSavingState.set(false);
    }
  }

  async deleteEmployee(id: string): Promise<boolean> {
    this.isSavingState.set(true);
    this.mutationErrorState.set(null);

    try {
      await firstValueFrom(this.api.delete(id));

      const wasLastItemOnPage =
        this.employeesState().length === 1 && this.filtersState().page > 1;

      if (wasLastItemOnPage) {
        this.filtersState.update((current) => ({
          ...current,
          page: current.page - 1,
        }));
      }

      await this.loadEmployees();
      return true;
    } catch (error: unknown) {
      this.mutationErrorState.set(resolveErrorMessage(error));
      return false;
    } finally {
      this.isSavingState.set(false);
    }
  }

  clearMutationError(): void {
    this.mutationErrorState.set(null);
  }
}
