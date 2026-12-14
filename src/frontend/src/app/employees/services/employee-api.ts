import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import {
  CreateEmployeePayload,
  Employee,
  EmployeeListFilters,
  PagedResponse,
  UpdateEmployeePayload,
} from '../models/employee.models';

@Injectable({ providedIn: 'root' })
export class EmployeeApi {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = '/api/employees';

  list(filters: EmployeeListFilters): Observable<PagedResponse<Employee>> {
    let params = new HttpParams()
      .set('page', filters.page.toString())
      .set('pageSize', filters.pageSize.toString());

    const trimmedSearch = filters.search.trim();
    if (trimmedSearch.length > 0) {
      params = params.set('search', trimmedSearch);
    }

    if (filters.status !== '') {
      params = params.set('status', filters.status);
    }

    const trimmedDepartment = filters.department.trim();
    if (trimmedDepartment.length > 0) {
      params = params.set('department', trimmedDepartment);
    }

    return this.http.get<PagedResponse<Employee>>(this.baseUrl, { params });
  }

  getById(id: string): Observable<Employee> {
    return this.http.get<Employee>(`${this.baseUrl}/${encodeURIComponent(id)}`);
  }

  create(payload: CreateEmployeePayload): Observable<Employee> {
    return this.http.post<Employee>(this.baseUrl, payload);
  }

  update(id: string, payload: UpdateEmployeePayload): Observable<Employee> {
    return this.http.put<Employee>(`${this.baseUrl}/${encodeURIComponent(id)}`, payload);
  }

  delete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${encodeURIComponent(id)}`);
  }
}
