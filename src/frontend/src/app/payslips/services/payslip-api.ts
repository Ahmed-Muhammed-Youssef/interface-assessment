import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { Payslip } from '../models/payslip.models';

@Injectable({ providedIn: 'root' })
export class PayslipApi {
  private readonly http = inject(HttpClient);

  getPayslip(employeeId: string, month: string): Observable<Payslip> {
    const params = new HttpParams().set('month', month.trim());
    return this.http.get<Payslip>(
      `/api/employees/${encodeURIComponent(employeeId)}/payslip`,
      { params },
    );
  }
}
