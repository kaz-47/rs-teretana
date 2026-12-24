import { Injectable } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { GetMembershipPackageByIdQueryDto } from '../../../../../api-services/membership-packages/membership-packages-api.model';
import { AppValidators } from '../../../../../core/forms/validators';

/** Typed package form (same shape for create and edit). */
export interface MembershipPackageForm {
  name: FormControl<string>;
  durationDays: FormControl<number | null>;
  price: FormControl<number | null>;
  description: FormControl<string>;
  isEnabled: FormControl<boolean>;
}

/**
 * Service for creating and managing membership package forms.
 * Used in modal dialog for both create and edit operations.
 * Error messages are shown by <app-fit-field-error> (core/forms/validation-messages.ts).
 */
@Injectable()
export class MembershipPackageFormService {
  /** same as MembershipPackageEntity.Constraints on the backend */
  readonly nameMaxLength = 100;
  readonly descriptionMaxLength = 500;
  readonly durationDaysMin = 1;
  readonly durationDaysMax = 366;
  readonly priceMaxDecimals = 2;

  /**
   * Create a package form with validation.
   * If package data is provided, form is pre-filled (edit mode).
   */
  createPackageForm(pkg?: GetMembershipPackageByIdQueryDto): FormGroup<MembershipPackageForm> {
    return new FormGroup<MembershipPackageForm>({
      name: new FormControl(pkg?.name ?? '', {
        nonNullable: true,
        validators: [Validators.required, Validators.maxLength(this.nameMaxLength)]
      }),
      durationDays: new FormControl<number | null>(pkg?.durationDays ?? null, [
        Validators.required,
        Validators.min(this.durationDaysMin),
        Validators.max(this.durationDaysMax),
        AppValidators.integer
      ]),
      price: new FormControl<number | null>(pkg?.price ?? null, [
        Validators.required,
        Validators.min(0.01),
        AppValidators.maxDecimals(this.priceMaxDecimals)
      ]),
      description: new FormControl(pkg?.description ?? '', {
        nonNullable: true,
        validators: [Validators.maxLength(this.descriptionMaxLength)]
      }),
      isEnabled: new FormControl(pkg?.isEnabled ?? true, { nonNullable: true })
    });
  }
}
