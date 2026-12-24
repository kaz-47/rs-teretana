import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

// === QUERIES (READ) ===

/**
 * Query parameters for GET /MembershipPackages
 * Corresponds to: ListMembershipPackagesQuery.cs
 */
export class ListMembershipPackagesRequest extends BasePagedQuery {
  search?: string | null;
  /** true = active, false = inactive, null = all (null is not sent) */
  onlyEnabled?: boolean | null;
}

/**
 * Response item for GET /MembershipPackages
 * Corresponds to: ListMembershipPackagesQueryDto.cs
 */
export interface ListMembershipPackagesQueryDto {
  id: number;
  name: string;
  durationDays: number;
  /** price in KM (base currency) */
  price: number;
  description: string | null;
  isEnabled: boolean;
}

/**
 * Response for GET /MembershipPackages/{id}
 * Corresponds to: GetMembershipPackageByIdQueryDto.cs
 */
export interface GetMembershipPackageByIdQueryDto {
  id: number;
  name: string;
  durationDays: number;
  price: number;
  description: string | null;
  isEnabled: boolean;
}

/**
 * Paged response for GET /MembershipPackages
 */
export type ListMembershipPackagesResponse = PageResult<ListMembershipPackagesQueryDto>;

// === COMMANDS (WRITE) ===

/**
 * Command for POST /MembershipPackages
 * Corresponds to: CreateMembershipPackageCommand.cs
 */
export interface CreateMembershipPackageCommand {
  name: string;
  durationDays: number;
  price: number;
  description: string | null;
  isEnabled: boolean;
}

/**
 * Command for PUT /MembershipPackages/{id}
 * Corresponds to: UpdateMembershipPackageCommand.cs
 */
export interface UpdateMembershipPackageCommand {
  name: string;
  durationDays: number;
  price: number;
  description: string | null;
  isEnabled: boolean;
}
