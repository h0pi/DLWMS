import { PageResult } from '../../core/models/paging/page-result';
import { BasePagedQuery } from '../../core/models/paging/base-paged-query';




export enum ProductOfferStateType {
  Aktivna = 1,
  Istekla = 2,
  Iskljucena = 3,
}

export const PRODUCT_OFFER_STATE_LABELS: Record<ProductOfferStateType, string> = {
  [ProductOfferStateType.Aktivna]: 'Aktivna',
  [ProductOfferStateType.Istekla]: 'Istekla',
  [ProductOfferStateType.Iskljucena]: 'Iskljucena',
};



// === QUERIES (READ) ===

/**
 * Query parameters for GET /Products
 * Corresponds to: ListProductsQuery.cs
 */
export class ListProductOffersRequest extends BasePagedQuery {
  productId?: number;
  onlyActive?: boolean;
  // Future filters: categoryId?, isEnabled?, priceMin?, priceMax?
}

/**
 * Response item for GET /Products
 * Corresponds to: ListProductsQueryDto.cs
 */
export interface ListProductOffersQueryDto {
  id: number;
  code: string;
  productName: string;
  price: number;
  discountPercent: number;
  disqountedPrice: number;
  validUntilUtc: string;
  stateType: string;
}

/**
 * Response for GET /Products/{id}
 * Corresponds to: GetProductByIdQueryDto.cs
 */
export interface GetProductOfferByIdQueryDto {
  id: number;
  code: string;
  productId: number;
  discountPercent: number;
  validUntilUtc: string;
  isEnabled?: boolean;
}

/**
 * Paged response for GET /Products
 */
export type ListProductOffersResponse = PageResult<ListProductOffersQueryDto>;

// === COMMANDS (WRITE) ===

/**
 * Command for POST /Products
 * Corresponds to: CreateProductCommand.cs
 */
export interface CreateProductOfferCommand {
  code: string;
  productId: number;
  discountPercent: number;
  validUntilUtc: string;
}

/**
 * Command for PUT /Products/{id}
 * Corresponds to: UpdateProductCommand.cs
 */
export interface UpdateProductOfferCommand {
  code: string;
  productId: number;
  discountPercent: number;
  validUntilUtc: string;
  isEnabled: boolean;
}
