import { HttpErrorResponse } from '@angular/common/http';

export interface ProblemDetailsPayload {
  readonly title?: string;
  readonly detail?: string;
  readonly status?: number;
  readonly instance?: string;
  readonly errorCode?: string;
}

export class ApiError extends Error {
  readonly status: number;
  readonly title: string;
  readonly detail: string;
  readonly errorCode: string | null;

  constructor(params: {
    readonly status: number;
    readonly title: string;
    readonly detail: string;
    readonly errorCode?: string | null;
  }) {
    super(params.detail);
    this.name = 'ApiError';
    this.status = params.status;
    this.title = params.title;
    this.detail = params.detail;
    this.errorCode = params.errorCode ?? null;
  }
}

function isRecord(value: unknown): value is Record<string, unknown> {
  return typeof value === 'object' && value !== null;
}

function readOptionalString(record: Record<string, unknown>, key: string): string | undefined {
  const raw = record[key];
  return typeof raw === 'string' && raw.trim().length > 0 ? raw : undefined;
}

export function extractProblemDetails(payload: unknown): ProblemDetailsPayload | null {
  if (!isRecord(payload)) {
    return null;
  }

  const title = readOptionalString(payload, 'title');
  const detail = readOptionalString(payload, 'detail');
  const instance = readOptionalString(payload, 'instance');
  const errorCode = readOptionalString(payload, 'errorCode');
  const rawStatus = payload['status'];
  const status = typeof rawStatus === 'number' ? rawStatus : undefined;

  return {
    ...(title !== undefined ? { title } : {}),
    ...(detail !== undefined ? { detail } : {}),
    ...(status !== undefined ? { status } : {}),
    ...(instance !== undefined ? { instance } : {}),
    ...(errorCode !== undefined ? { errorCode } : {}),
  };
}

export function toApiError(httpError: HttpErrorResponse): ApiError {
  const payload: unknown = httpError.error;
  const problem = extractProblemDetails(payload);

  if (httpError.status === 0) {
    return new ApiError({
      status: 0,
      title: 'Network error',
      detail: 'Unable to reach the Payroll API. Ensure the backend server is running.',
    });
  }

  return new ApiError({
    status: problem?.status ?? httpError.status,
    title: problem?.title ?? 'Request failed',
    detail: problem?.detail ?? (httpError.message || 'An unexpected server error occurred.'),
    errorCode: problem?.errorCode ?? null,
  });
}
