import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { FormGroup } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { MembershipPackagesApiService } from '../../../../../api-services/membership-packages/membership-packages-api.service';
import { CreateMembershipPackageCommand } from '../../../../../api-services/membership-packages/membership-packages-api.model';
import { ToasterService } from '../../../../../core/services/toaster.service';
import { applyServerErrors } from '../../../../../core/forms/server-errors';
import { MembershipPackageForm, MembershipPackageFormService } from '../services/membership-package-form.service';

export interface MembershipPackageDialogData {
  mode: 'create' | 'edit';
  packageId?: number;
}

@Component({
  selector: 'app-membership-package-upsert',
  standalone: false,
  templateUrl: './membership-package-upsert.component.html',
  styleUrl: './membership-package-upsert.component.scss',
  providers: [MembershipPackageFormService]
})
export class MembershipPackageUpsertComponent implements OnInit {
  private dialogRef = inject(MatDialogRef<MembershipPackageUpsertComponent>);
  private data = inject<MembershipPackageDialogData>(MAT_DIALOG_DATA);
  private api = inject(MembershipPackagesApiService);
  protected formService = inject(MembershipPackageFormService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);

  form?: FormGroup<MembershipPackageForm>;
  isLoading = false;
  /** general error message from the backend (shown above the fields) */
  errorMessage: string | null = null;
  isEditMode = false;

  ngOnInit(): void {
    this.isEditMode = this.data.mode === 'edit';

    if (this.isEditMode && this.data.packageId) {
      this.loadPackage(this.data.packageId);
    } else {
      this.form = this.formService.createPackageForm();
    }
  }

  private loadPackage(id: number): void {
    this.isLoading = true;

    this.api.getById(id).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: (pkg) => {
        this.form = this.formService.createPackageForm(pkg);
        this.isLoading = false;
      },
      error: (err) => {
        this.toaster.error(this.translate.instant('MEMBERSHIP_PACKAGES.DIALOGS.ERROR_LOAD'));
        console.error('Load membership package error:', err);
        this.dialogRef.close(false);
      }
    });
  }

  onSubmit(): void {
    if (!this.form || this.isLoading) {
      return;
    }
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.isLoading = true;
    this.errorMessage = null;

    if (this.isEditMode && this.data.packageId) {
      this.updatePackage(this.form, this.data.packageId);
    } else {
      this.createPackage(this.form);
    }
  }

  private createPackage(form: FormGroup<MembershipPackageForm>): void {
    this.api.create(this.toCommand(form)).subscribe({
      next: () => {
        this.dialogRef.close(true); // Signal success (the list shows the message)
      },
      error: (err) => {
        this.isLoading = false;
        // field errors go to mat-error, the general message above the form; the dialog stays open
        this.errorMessage = applyServerErrors(form, err);
        console.error('Create membership package error:', err);
      }
    });
  }

  private updatePackage(form: FormGroup<MembershipPackageForm>, id: number): void {
    this.api.update(id, this.toCommand(form)).subscribe({
      next: () => {
        this.dialogRef.close(true); // Signal success (the list shows the message)
      },
      error: (err) => {
        this.isLoading = false;
        this.errorMessage = applyServerErrors(form, err);
        console.error('Update membership package error:', err);
      }
    });
  }

  /** The create and update commands have the same fields. */
  private toCommand(form: FormGroup<MembershipPackageForm>): CreateMembershipPackageCommand {
    const value = form.getRawValue();

    return {
      name: value.name.trim(),
      // the form is valid here, so the required numbers are not null
      durationDays: value.durationDays!,
      price: value.price!,
      description: value.description.trim() || null,
      isEnabled: value.isEnabled
    };
  }

  onCancel(): void {
    this.dialogRef.close(false);
  }
}
