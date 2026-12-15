import { DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { PayslipBreakdown } from '../../components/payslip-breakdown/payslip-breakdown';
import { currentYearMonth } from '../../models/payslip.models';
import { PayslipStore } from '../../services/payslip.store';

@Component({
  selector: 'app-payslip-page',
  imports: [RouterLink, DatePipe, PayslipBreakdown],
  templateUrl: './payslip-page.html',
  styleUrl: './payslip-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PayslipPage implements OnInit {
  private readonly route = inject(ActivatedRoute);
  protected readonly store = inject(PayslipStore);

  protected readonly employeeId = signal<string>('');
  protected readonly monthInput = signal<string>(currentYearMonth());

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id') ?? '';
    const queryMonth = this.route.snapshot.queryParamMap.get('month');
    const initialMonth =
      queryMonth !== null && queryMonth.trim().length > 0
        ? queryMonth.trim()
        : currentYearMonth();

    this.employeeId.set(id);
    this.monthInput.set(initialMonth);

    if (id.length > 0) {
      void this.store.initialize(id, initialMonth);
    }
  }

  protected async onMonthChange(event: Event): Promise<void> {
    const target = event.target;
    if (!(target instanceof HTMLInputElement)) {
      return;
    }

    const nextMonth = target.value.trim();
    this.monthInput.set(nextMonth);

    const id = this.employeeId();
    if (id.length > 0 && nextMonth.length > 0) {
      await this.store.changeMonth(id, nextMonth);
    }
  }

  protected async onRecalculate(): Promise<void> {
    const id = this.employeeId();
    if (id.length > 0) {
      await this.store.changeMonth(id, this.monthInput());
    }
  }
}
