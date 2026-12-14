import {
  ChangeDetectionStrategy,
  Component,
  computed,
  effect,
  inject,
  input,
  output,
} from '@angular/core';
import {
  FormControl,
  FormGroup,
  NonNullableFormBuilder,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import {
  CreateEmployeePayload,
  EMPLOYEE_STATUSES,
  Employee,
  EmployeeStatus,
  UpdateEmployeePayload,
} from '../../models/employee.models';
import {
  greaterThanZeroValidator,
  notFutureDateValidator,
  requiredTrimmedValidator,
  strictEmailValidator,
  todayIsoDate,
} from './employee-validators';

interface EmployeeFormControls {
  readonly fullName: FormControl<string>;
  readonly email: FormControl<string>;
  readonly jobTitle: FormControl<string>;
  readonly department: FormControl<string>;
  readonly hireDate: FormControl<string>;
  readonly baseMonthlySalary: FormControl<number>;
  readonly status: FormControl<EmployeeStatus>;
}

export type EmployeeFormSubmitEvent =
  | { readonly mode: 'create'; readonly payload: CreateEmployeePayload }
  | { readonly mode: 'edit'; readonly id: string; readonly payload: UpdateEmployeePayload };

@Component({
  selector: 'app-employee-form-dialog',
  imports: [ReactiveFormsModule],
  templateUrl: './employee-form-dialog.html',
  styleUrl: './employee-form-dialog.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: {
    '(document:keydown.escape)': 'onEscape()',
  },
})
export class EmployeeFormDialog {
  private readonly fb = inject(NonNullableFormBuilder);

  readonly isOpen = input.required<boolean>();
  readonly employee = input<Employee | null>(null);
  readonly isSaving = input<boolean>(false);
  readonly errorMessage = input<string | null>(null);

  readonly saveEmployee = output<EmployeeFormSubmitEvent>();
  readonly closeDialog = output<void>();

  protected readonly statuses = EMPLOYEE_STATUSES;
  protected readonly maxHireDate = todayIsoDate();
  protected readonly isEditMode = computed(() => this.employee() !== null);

  protected readonly form: FormGroup<EmployeeFormControls> = this.fb.group({
    fullName: ['', [requiredTrimmedValidator, Validators.maxLength(100)]],
    email: ['', [requiredTrimmedValidator, Validators.maxLength(254), strictEmailValidator]],
    jobTitle: ['', [requiredTrimmedValidator, Validators.maxLength(200)]],
    department: ['', [requiredTrimmedValidator, Validators.maxLength(200)]],
    hireDate: [todayIsoDate(), [requiredTrimmedValidator, notFutureDateValidator()]],
    baseMonthlySalary: [0, [Validators.required, greaterThanZeroValidator]],
    status: ['Active' as EmployeeStatus, [Validators.required]],
  });

  constructor() {
    effect(() => {
      const open = this.isOpen();
      const target = this.employee();

      if (!open) {
        return;
      }

      if (target !== null) {
        this.form.reset({
          fullName: target.fullName,
          email: target.email,
          jobTitle: target.jobTitle,
          department: target.department,
          hireDate: target.hireDate,
          baseMonthlySalary: target.baseMonthlySalary,
          status: target.status,
        });
      } else {
        this.form.reset({
          fullName: '',
          email: '',
          jobTitle: '',
          department: '',
          hireDate: todayIsoDate(),
          baseMonthlySalary: 0,
          status: 'Active',
        });
      }
    });
  }

  protected isControlInvalid(controlName: keyof EmployeeFormControls): boolean {
    const control = this.form.controls[controlName];
    return control.invalid && (control.dirty || control.touched);
  }

  protected onEscape(): void {
    if (this.isOpen() && !this.isSaving()) {
      this.closeDialog.emit();
    }
  }

  protected onClose(): void {
    if (!this.isSaving()) {
      this.closeDialog.emit();
    }
  }

  protected onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const raw = this.form.getRawValue();
    const normalizedPayload = {
      fullName: raw.fullName.trim(),
      email: raw.email.trim(),
      jobTitle: raw.jobTitle.trim(),
      department: raw.department.trim(),
      hireDate: raw.hireDate,
      baseMonthlySalary: Number(raw.baseMonthlySalary),
      status: raw.status,
    };

    const existing = this.employee();
    if (existing !== null) {
      this.saveEmployee.emit({
        mode: 'edit',
        id: existing.id,
        payload: normalizedPayload,
      });
      return;
    }

    this.saveEmployee.emit({
      mode: 'create',
      payload: normalizedPayload,
    });
  }
}
