import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

const EMAIL_PATTERN = /^[^@\s]+@[^@\s]+\.[^@\s]+$/;

export function todayIsoDate(): string {
  const now = new Date();
  const year = now.getFullYear();
  const month = String(now.getMonth() + 1).padStart(2, '0');
  const day = String(now.getDate()).padStart(2, '0');
  return `${year}-${month}-${day}`;
}

export const requiredTrimmedValidator: ValidatorFn = (
  control: AbstractControl,
): ValidationErrors | null => {
  const raw: unknown = control.value;
  if (typeof raw !== 'string' || raw.trim().length === 0) {
    return { required: true };
  }

  return null;
};

export const strictEmailValidator: ValidatorFn = (
  control: AbstractControl,
): ValidationErrors | null => {
  const raw: unknown = control.value;
  if (typeof raw !== 'string' || raw.trim().length === 0) {
    return null;
  }

  return EMAIL_PATTERN.test(raw.trim()) ? null : { email: true };
};

export function notFutureDateValidator(referenceTodayProvider: () => string = todayIsoDate): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const raw: unknown = control.value;
    if (typeof raw !== 'string' || raw.trim().length === 0) {
      return null;
    }

    return raw.trim() > referenceTodayProvider() ? { futureDate: true } : null;
  };
}

export const greaterThanZeroValidator: ValidatorFn = (
  control: AbstractControl,
): ValidationErrors | null => {
  const raw: unknown = control.value;
  const numericValue = typeof raw === 'number' ? raw : Number(raw);

  if (Number.isNaN(numericValue) || numericValue <= 0) {
    return { greaterThanZero: true };
  }

  return null;
};
