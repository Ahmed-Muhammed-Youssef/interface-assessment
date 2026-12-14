import { ChangeDetectionStrategy, Component, computed, input, output } from '@angular/core';
import {
  EMPLOYEE_STATUSES,
  EmployeeListFilters,
  EmployeeStatus,
} from '../../models/employee.models';

export interface EmployeeFilterCriteria {
  readonly search: string;
  readonly status: EmployeeStatus | '';
  readonly department: string;
}

@Component({
  selector: 'app-employee-filters',
  imports: [],
  templateUrl: './employee-filters.html',
  styleUrl: './employee-filters.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class EmployeeFilters {
  readonly filters = input.required<EmployeeListFilters>();
  readonly disabled = input<boolean>(false);

  readonly filterChange = output<Partial<EmployeeFilterCriteria>>();
  readonly resetFilters = output<void>();

  protected readonly statuses = EMPLOYEE_STATUSES;

  protected readonly hasActiveFilters = computed(() => {
    const current = this.filters();
    return (
      current.search.trim().length > 0 ||
      current.status !== '' ||
      current.department.trim().length > 0
    );
  });

  protected onSearchInput(event: Event): void {
    const target = event.target;
    if (target instanceof HTMLInputElement) {
      this.filterChange.emit({ search: target.value });
    }
  }

  protected onStatusChange(event: Event): void {
    const target = event.target;
    if (target instanceof HTMLSelectElement) {
      const raw = target.value;
      const status: EmployeeStatus | '' =
        raw === 'Active' || raw === 'Inactive' ? raw : '';
      this.filterChange.emit({ status });
    }
  }

  protected onDepartmentInput(event: Event): void {
    const target = event.target;
    if (target instanceof HTMLInputElement) {
      this.filterChange.emit({ department: target.value });
    }
  }

  protected onReset(): void {
    this.resetFilters.emit();
  }
}
