import { HttpInterceptorFn } from '@angular/common/http';

export function resolveBrowserTimeZone(): string | null {
  try {
    const tz = Intl.DateTimeFormat().resolvedOptions().timeZone;
    return typeof tz === 'string' && tz.trim().length > 0 ? tz.trim() : null;
  } catch {
    return null;
  }
}

export const clientTimeZoneInterceptor: HttpInterceptorFn = (request, next) => {
  const timeZone = resolveBrowserTimeZone();
  if (timeZone === null || request.headers.has('X-Time-Zone')) {
    return next(request);
  }

  return next(
    request.clone({
      setHeaders: {
        'X-Time-Zone': timeZone,
      },
    }),
  );
};
