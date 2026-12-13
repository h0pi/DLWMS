// Dato u starteru: izvedeni status rezervacije i njegovi nazivi za prikaz.
// Ostale modele (list request/response, details, create/update) pise student,
// prema nazivima polja propisanim u tekstu zadatka.

export enum ReservationStateType {
  Aktivna = 1,
  Istekla = 2,
  Otkazana = 3,
}

export const RESERVATION_STATE_LABELS: Record<ReservationStateType, string> = {
  [ReservationStateType.Aktivna]: 'Aktivna',
  [ReservationStateType.Istekla]: 'Istekla',
  [ReservationStateType.Otkazana]: 'Otkazana',
};


import { PageResult } from '../../core/models/paging/page-result';
import { BasePagedQuery } from '../../core/models/paging/base-paged-query';

// === QUERIES (READ) ===

/**
 * Query parameters for GET /Products
 * Corresponds to: ListProductsQuery.cs
 */
export class ListProductReservationsRequest extends BasePagedQuery {
  productId?:number|null;
  onlyActive?: boolean = false;
  // Future filters: categoryId?, isEnabled?, priceMin?, priceMax?
}

/**
 * Response item for GET /Products
 * Corresponds to: ListProductsQueryDto.cs
 */
export interface ListProductReservationsQueryDto {
  id:number;
  code:string;
  productName:string;
  productPrice:number;
  quantity:number;
  reservationValue:number;
  reservedUntilUtc:string;
  isCancelled?: boolean;
  state?:ReservationStateType;

}

/**
 * Response for GET /Products/{id}
 * Corresponds to: GetProductByIdQueryDto.cs
 */
export interface GetProductReservationByIdQueryDto {
  id:number;
  code:string;
  productName:string;
  productId: number;
  productPrice:number;
  quantity:number;
  reservationValue:number;
  reservedUntilUtc:string;
  isCancelled?: boolean;
  state?:ReservationStateType;
}

/**
 * Paged response for GET /Products
 */
export type ListProductReservationsResponse = PageResult<ListProductReservationsQueryDto>;

// === COMMANDS (WRITE) ===

/**
 * Command for POST /Products
 * Corresponds to: CreateProductCommand.cs
 */
export interface CreateProductReservationsCommand {
  code:string;
  productId:number;
  quantity:number;
  reservedUntilUtc:string;
  isCancelled?: boolean;
//   public required string Code { get; init; }
// public required int ProductId { get; set; }
// public required int Quantity { get; set; }
// public required DateTime ReservedUntilUtc { get; set; }
// public required bool IsCancelled { get; init; }
}

/**
 * Command for PUT /Products/{id}
 * Corresponds to: UpdateProductCommand.cs
 */
export interface UpdateProductReservationsCommand {
  id:number;
  code:string;
  productId:number;
  quantity:number;
  reservedUntilUtc:string;
  isCancelled?: boolean;
}
