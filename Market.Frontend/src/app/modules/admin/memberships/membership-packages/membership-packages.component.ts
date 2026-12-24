import { Component, inject, OnInit } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { TranslateService } from '@ngx-translate/core';
import { BaseListPagedComponent } from '../../../../core/components/base-classes/base-list-paged-component';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';
import { AuthFacadeService } from '../../../../core/services/auth/auth-facade.service';
import { MembershipPackagesApiService } from '../../../../api-services/membership-packages/membership-packages-api.service';
import {
  ListMembershipPackagesQueryDto,
  ListMembershipPackagesRequest,
} from '../../../../api-services/membership-packages/membership-packages-api.model';
import { DialogHelperService } from '../../../shared/services/dialog-helper.service';
import { DialogButton } from '../../../shared/models/dialog-config.model';
import {
  MembershipPackageDialogData,
  MembershipPackageUpsertComponent,
} from './membership-package-upsert/membership-package-upsert.component';

@Component({
  selector: 'app-membership-packages',
  standalone: false,
  templateUrl: './membership-packages.component.html',
  styleUrl: './membership-packages.component.scss',
})
export class MembershipPackagesComponent
  extends BaseListPagedComponent<ListMembershipPackagesQueryDto, ListMembershipPackagesRequest>
  implements OnInit
{
  private api = inject(MembershipPackagesApiService);
  private dialog = inject(MatDialog);
  private dialogHelper = inject(DialogHelperService);
  private translate = inject(TranslateService);
  protected auth = inject(AuthFacadeService);

  displayedColumns: string[] = [
    'name',
    'durationDays',
    'price',
    'isEnabled',
    // only the owner adds, edits and deletes packages
    ...(this.auth.isAdmin() ? ['actions'] : []),
  ];

  constructor() {
    super();
    this.request = new ListMembershipPackagesRequest();
    this.request.onlyEnabled = null; // all packages
  }

  ngOnInit(): void {
    this.initList();
  }

  protected loadPagedData(): void {
    this.startLoading();

    this.api.list(this.request).subscribe({
      next: (response) => {
        this.handlePageResult(response);
        this.stopLoading();
      },
      error: (err) => {
        this.stopLoading(this.translate.instant('MEMBERSHIP_PACKAGES.DIALOGS.ERROR_LOAD_LIST'));
        console.error('Load membership packages error:', err);
      },
    });
  }

  /** Called when the search text or the status filter changes. */
  onFilterChange(): void {
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  // === CRUD Actions ===

  onCreate(): void {
    this.openDialog({ mode: 'create' }).subscribe((success) => {
      if (success) {
        this.dialogHelper.membershipPackage.showCreateSuccess().subscribe();
        this.loadPagedData();
      }
    });
  }

  onEdit(pkg: ListMembershipPackagesQueryDto): void {
    this.openDialog({ mode: 'edit', packageId: pkg.id }).subscribe((success) => {
      if (success) {
        this.dialogHelper.membershipPackage.showUpdateSuccess().subscribe();
        this.loadPagedData();
      }
    });
  }

  private openDialog(data: MembershipPackageDialogData) {
    return this.dialog
      .open(MembershipPackageUpsertComponent, {
        width: '560px',
        maxWidth: '90vw',
        panelClass: 'membership-package-dialog',
        data,
      })
      .afterClosed();
  }

  onDelete(pkg: ListMembershipPackagesQueryDto): void {
    this.dialogHelper.membershipPackage.confirmDelete(pkg.name).subscribe((result) => {
      if (result && result.button === DialogButton.DELETE) {
        this.performDelete(pkg);
      }
    });
  }

  private performDelete(pkg: ListMembershipPackagesQueryDto): void {
    this.startLoading();

    this.api.delete(pkg.id).subscribe({
      next: () => {
        this.dialogHelper.membershipPackage.showDeleteSuccess().subscribe();
        this.loadPagedData();
      },
      error: (err) => {
        this.stopLoading();
        this.dialogHelper.showError('DIALOGS.TITLES.ERROR', getErrorMessage(err)).subscribe();
        console.error('Delete membership package error:', err);
      },
    });
  }
}
