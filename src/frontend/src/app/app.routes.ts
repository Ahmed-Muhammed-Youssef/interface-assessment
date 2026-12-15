import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: '',
    pathMatch: 'full',
    redirectTo: 'employees',
  },
  {
    path: 'employees/:id/payslip',
    loadChildren: () =>
      import('./payslips/payslips.routes').then((m) => m.PAYSLIP_ROUTES),
  },
  {
    path: 'employees',
    loadChildren: () =>
      import('./employees/employees.routes').then((m) => m.EMPLOYEE_ROUTES),
  },
  {
    path: '**',
    redirectTo: 'employees',
  },
];
