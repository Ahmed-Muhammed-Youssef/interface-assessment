import { ChangeDetectionStrategy, Component, OnInit, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { ConfirmDeleteDialog } from '../../components/confirm-delete-dialog/confirm-delete-dialog';
import {
  EmployeeFilterCriteria,
  EmployeeFilters,
} from '../../components/employee-filters/employee-filters';
import {
  EmployeeFormDialog,
  EmployeeFormSubmitEvent,
} from '../../components/employee-form-dialog/employee-form-dialog';
import { EmployeeTable } from '../../components/employee-table/employee-table';
import { Employee } from '../../models/employee.models';
import { EmployeesStore } from '../../services/employees.store';

@Component({
  selector: 'app-employees-page',
  imports: [EmployeeFilters, EmployeeTable, EmployeeFormDialog, ConfirmDeleteDialog],
  templateUrl: './employees-page.html',
  styleUrl: './employees-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class EmployeesPage implements OnInit {
  private readonly router = inject(Router);
  protected readonly store = inject(EmployeesStore);

  protected readonly isFormOpen = signal<boolean>(false);
  protected readonly editingEmployee = signal<Employee | null>(null);
  protected readonly deletingEmployee = signal<Employee | null>(null);

  ngOnInit(): void {
    void this.store.loadEmployees();
  }

  protected openCreateDialog(): void {
    this.store.clearMutationError();
    this.editingEmployee.set(null);
    this.isFormOpen.set(true);
  }

  protected openPayslip(employee: Employee): void {
    void this.router.navigate(['/employees', employee.id, 'payslip']);
  }

  protected openEditDialog(employee: Employee): void {
    this.store.clearMutationError();
    this.editingEmployee.set(employee);
    this.isFormOpen.set(true);
  }

  protected closeFormDialog(): void {
    this.isFormOpen.set(false);
    this.editingEmployee.set(null);
    this.store.clearMutationError();
  }

  protected openDeleteDialog(employee: Employee): void {
    this.store.clearMutationError();
    this.deletingEmployee.set(employee);
  }

  protected closeDeleteDialog(): void {
    this.deletingEmployee.set(null);
    this.store.clearMutationError();
  }

  protected async onFilterChange(patch: Partial<EmployeeFilterCriteria>): Promise<void> {
    await this.store.updateFilters(patch);
  }

  protected async onResetFilters(): Promise<void> {
    await this.store.resetFilters();
  }

  protected async onPageChange(targetPage: number): Promise<void> {
    await this.store.goToPage(targetPage);
  }

  protected async onSaveEmployee(event: EmployeeFormSubmitEvent): Promise<void> {
    const succeeded =
      event.mode === 'create'
        ? await this.store.createEmployee(event.payload)
        : await this.store.updateEmployee(event.id, event.payload);

    if (succeeded) {
      this.closeFormDialog();
    }
  }

  protected async onConfirmDelete(id: string): Promise<void> {
    const succeeded = await this.store.deleteEmployee(id);
    if (succeeded) {
      this.closeDeleteDialog();
    }
  }
}
