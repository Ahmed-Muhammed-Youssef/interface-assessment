import { CurrencyPipe, DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { Employee } from '../../models/employee.models';

@Component({
  selector: 'app-employee-table',
  imports: [CurrencyPipe, DatePipe],
  templateUrl: './employee-table.html',
  styleUrl: './employee-table.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class EmployeeTable {
  readonly employees = input.required<readonly Employee[]>();
  readonly page = input.required<number>();
  readonly totalPages = input.required<number>();
  readonly totalCount = input.required<number>();
  readonly isLoading = input<boolean>(false);
  readonly hasPreviousPage = input<boolean>(false);
  readonly hasNextPage = input<boolean>(false);

  readonly viewPayslip = output<Employee>();
  readonly editEmployee = output<Employee>();
  readonly deleteEmployee = output<Employee>();
  readonly pageChange = output<number>();

  protected onViewPayslip(employee: Employee): void {
    this.viewPayslip.emit(employee);
  }

  protected onEdit(employee: Employee): void {
    this.editEmployee.emit(employee);
  }

  protected onDelete(employee: Employee): void {
    this.deleteEmployee.emit(employee);
  }

  protected onPreviousPage(): void {
    if (this.hasPreviousPage()) {
      this.pageChange.emit(this.page() - 1);
    }
  }

  protected onNextPage(): void {
    if (this.hasNextPage()) {
      this.pageChange.emit(this.page() + 1);
    }
  }
}
