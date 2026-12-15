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
  FormArray,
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
  PayComponentItem,
  UpdateEmployeePayload,
} from '../../models/employee.models';
import {
  greaterThanZeroValidator,
  notFutureDateValidator,
  requiredTrimmedValidator,
  strictEmailValidator,
  todayIsoDate,
  uniqueComponentNamesValidator,
} from './employee-validators';

interface PayComponentFormControls {
  readonly name: FormControl<string>;
  readonly amount: FormControl<number>;
}

interface EmployeeFormControls {
  readonly fullName: FormControl<string>;
  readonly email: FormControl<string>;
  readonly jobTitle: FormControl<string>;
  readonly department: FormControl<string>;
  readonly hireDate: FormControl<string>;
  readonly baseMonthlySalary: FormControl<number>;
  readonly status: FormControl<EmployeeStatus>;
  readonly allowances: FormArray<FormGroup<PayComponentFormControls>>;
  readonly deductions: FormArray<FormGroup<PayComponentFormControls>>;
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
    allowances: this.fb.array<FormGroup<PayComponentFormControls>>(
      [],
      [uniqueComponentNamesValidator],
    ),
    deductions: this.fb.array<FormGroup<PayComponentFormControls>>(
      [],
      [uniqueComponentNamesValidator],
    ),
  });

  constructor() {
    effect(() => {
      const open = this.isOpen();
      const target = this.employee();

      if (!open) {
        return;
      }

      this.form.controls.allowances.clear();
      this.form.controls.deductions.clear();

      if (target !== null) {
        for (const item of target.allowances) {
          this.form.controls.allowances.push(this.createComponentGroup(item));
        }

        for (const item of target.deductions) {
          this.form.controls.deductions.push(this.createComponentGroup(item));
        }

        this.form.patchValue({
          fullName: target.fullName,
          email: target.email,
          jobTitle: target.jobTitle,
          department: target.department,
          hireDate: target.hireDate,
          baseMonthlySalary: target.baseMonthlySalary,
          status: target.status,
        });
        this.form.markAsPristine();
        this.form.markAsUntouched();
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

  protected get allowanceGroups(): readonly FormGroup<PayComponentFormControls>[] {
    return this.form.controls.allowances.controls;
  }

  protected get deductionGroups(): readonly FormGroup<PayComponentFormControls>[] {
    return this.form.controls.deductions.controls;
  }

  protected addAllowance(): void {
    this.form.controls.allowances.push(this.createComponentGroup());
  }

  protected removeAllowance(index: number): void {
    this.form.controls.allowances.removeAt(index);
  }

  protected addDeduction(): void {
    this.form.controls.deductions.push(this.createComponentGroup());
  }

  protected removeDeduction(index: number): void {
    this.form.controls.deductions.removeAt(index);
  }

  protected isControlInvalid(
    controlName: Exclude<keyof EmployeeFormControls, 'allowances' | 'deductions'>,
  ): boolean {
    const control = this.form.controls[controlName];
    return control.invalid && (control.dirty || control.touched);
  }

  protected isComponentFieldInvalid(
    group: FormGroup<PayComponentFormControls>,
    field: keyof PayComponentFormControls,
  ): boolean {
    const control = group.controls[field];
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
      allowances: raw.allowances.map(
        (item): PayComponentItem => ({
          name: item.name.trim(),
          amount: Number(item.amount),
        }),
      ),
      deductions: raw.deductions.map(
        (item): PayComponentItem => ({
          name: item.name.trim(),
          amount: Number(item.amount),
        }),
      ),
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

  private createComponentGroup(initial?: PayComponentItem): FormGroup<PayComponentFormControls> {
    return this.fb.group({
      name: [
        initial?.name ?? '',
        [requiredTrimmedValidator, Validators.maxLength(100)],
      ],
      amount: [
        initial?.amount ?? 0,
        [Validators.required, greaterThanZeroValidator],
      ],
    });
  }
}
