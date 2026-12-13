import { PageResult } from '../../core/models/paging/page-result';
import { BasePagedQuery } from '../../core/models/paging/base-paged-query';

// Dato u starteru: izvedeni status nabavke i njegovi nazivi za prikaz.
// Ostale modele (list request/response, details, create/update) pise student,
// prema nazivima polja propisanim u tekstu zadatka.

export enum SupplyStateType {
  NaCekanju = 1,
  Kasni = 2,
  Primljena = 3,
}

export const SUPPLY_STATE_LABELS: Record<SupplyStateType, string> = {
  [SupplyStateType.NaCekanju]: 'Na čekanju',
  [SupplyStateType.Kasni]: 'Kasni',
  [SupplyStateType.Primljena]: 'Primljena',
};



// === QUERIES (READ) ===

/**
 * Query parameters for GET /Products
 * Corresponds to: ListProductsQuery.cs
 */
export class ListProductSuppliesRequest extends BasePagedQuery {
  // search?: string | null;
  // Future filters: categoryId?, isEnabled?, priceMin?, priceMax?
//   public int? productId { get; set; }
// public bool? onlyLate { get; set; } = false;
  productId?: number | null;
  onlyLate?: boolean = false;
}

/**
 * Response item for GET /Products
 * Corresponds to: ListProductsQueryDto.cs
 */
export interface ListProductSuppliesQueryDto {
  id: number;
  code: string;
  productId: number;
  productName: string|null;
  unitCost: number;
  quantity: number;
  supplyValue: string;
  excpectedAtUtc: string;
  isReceived: boolean;
  state: SupplyStateType;
}

/**
 * Response for GET /Products/{id}
 * Corresponds to: GetProductByIdQueryDto.cs
 */
export interface GetProductSupplyByIdQueryDto {
  id: number;
  code: string;
  productId: number;
  productName?: string | null;
  unitCost: number;
  quantity: number;
  excpectedAtUtc: string;
  isReceived: boolean;
}

/**
 * Paged response for GET /Products
 */
export type ListProductSuppliesResponse = PageResult<ListProductSuppliesQueryDto>;

// === COMMANDS (WRITE) ===

/**
 * Command for POST /Products
 * Corresponds to: CreateProductCommand.cs
 */
export interface CreateProductSuppliesCommand {
  code: string;
  productId: number;
  productName?: string | null;
  unitCost: number;
  quantity: number;
  excpectedAtUtc: string;
  isReceived: boolean;
}

/**
 * Command for PUT /Products/{id}
 * Corresponds to: UpdateProductCommand.cs
 */
export interface UpdateProductSuppliesCommand {
  id: number;
  code: string;
  productId: number;
  productName?: string | null;
  unitCost: number;
  quantity: number;
  excpectedAtUtc: string;
  isReceived: boolean;
}
