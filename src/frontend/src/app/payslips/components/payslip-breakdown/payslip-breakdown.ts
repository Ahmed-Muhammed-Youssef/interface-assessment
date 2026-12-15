import { CurrencyPipe, DatePipe, PercentPipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import { Payslip } from '../../models/payslip.models';

@Component({
  selector: 'app-payslip-breakdown',
  imports: [CurrencyPipe, PercentPipe, DatePipe],
  templateUrl: './payslip-breakdown.html',
  styleUrl: './payslip-breakdown.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PayslipBreakdown {
  readonly payslip = input.required<Payslip>();

  protected readonly totalDeductions = computed(() => {
    const p = this.payslip();
    return p.incomeTax + p.socialInsurance + p.totalOtherDeductions;
  });

  protected readonly isInsuranceCapApplied = computed(() => {
    const p = this.payslip();
    if (p.socialInsuranceCap === null) {
      return false;
    }

    const uncapped = p.baseMonthlySalary * p.socialInsuranceRate;
    return uncapped > p.socialInsuranceCap;
  });
}
