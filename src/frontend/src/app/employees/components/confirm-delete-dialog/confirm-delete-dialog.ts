import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { Employee } from '../../models/employee.models';

@Component({
  selector: 'app-confirm-delete-dialog',
  imports: [],
  templateUrl: './confirm-delete-dialog.html',
  styleUrl: './confirm-delete-dialog.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: {
    '(document:keydown.escape)': 'onEscape()',
  },
})
export class ConfirmDeleteDialog {
  readonly employee = input<Employee | null>(null);
  readonly isSaving = input<boolean>(false);
  readonly errorMessage = input<string | null>(null);

  readonly confirmDelete = output<string>();
  readonly cancelDelete = output<void>();

  protected onEscape(): void {
    if (this.employee() !== null && !this.isSaving()) {
      this.cancelDelete.emit();
    }
  }

  protected onConfirm(): void {
    const target = this.employee();
    if (target !== null) {
      this.confirmDelete.emit(target.id);
    }
  }

  protected onCancel(): void {
    if (!this.isSaving()) {
      this.cancelDelete.emit();
    }
  }
}
