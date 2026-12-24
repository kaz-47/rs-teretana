import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  ListMembershipPackagesRequest,
  ListMembershipPackagesResponse,
  GetMembershipPackageByIdQueryDto,
  CreateMembershipPackageCommand,
  UpdateMembershipPackageCommand
} from './membership-packages-api.model';
import { buildHttpParams } from '../../core/models/build-http-params';
import { CreatedResponse } from '../../core/models/created-response';

@Injectable({
  providedIn: 'root',
})
export class MembershipPackagesApiService {
  private readonly baseUrl = `${environment.apiUrl}/MembershipPackages`;
  private http = inject(HttpClient);

  /**
   * GET /MembershipPackages
   * List packages with optional query parameters (search, onlyEnabled, paging).
   */
  list(request?: ListMembershipPackagesRequest): Observable<ListMembershipPackagesResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;

    return this.http.get<ListMembershipPackagesResponse>(this.baseUrl, {
      params,
    });
  }

  /**
   * GET /MembershipPackages/{id}
   * Get a single package by ID.
   */
  getById(id: number): Observable<GetMembershipPackageByIdQueryDto> {
    return this.http.get<GetMembershipPackageByIdQueryDto>(`${this.baseUrl}/${id}`);
  }

  /**
   * POST /MembershipPackages (owner only)
   * Create a new package.
   * @returns { id } of the newly created package
   */
  create(payload: CreateMembershipPackageCommand): Observable<CreatedResponse> {
    return this.http.post<CreatedResponse>(this.baseUrl, payload);
  }

  /**
   * PUT /MembershipPackages/{id} (owner only)
   * Update an existing package.
   */
  update(id: number, payload: UpdateMembershipPackageCommand): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, payload);
  }

  /**
   * DELETE /MembershipPackages/{id} (owner only)
   * Delete a package.
   */
  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
