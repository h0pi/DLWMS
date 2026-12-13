import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import {
  CreateProductReservationsCommand,
  GetProductReservationByIdQueryDto,
  ListProductReservationsRequest,
  ListProductReservationsResponse, UpdateProductReservationsCommand
} from './product-reservations-api.models';

@Injectable({
  providedIn: 'root'
})
export class ProductReservationsApiService {
  private readonly baseUrl = `${environment.apiUrl}/ProductReservations`;
  private http = inject(HttpClient);

  /**
   * GET /Products
   * List products with optional query parameters.
   */
  list(request?: ListProductReservationsRequest): Observable<ListProductReservationsResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;

    return this.http.get<ListProductReservationsResponse>(this.baseUrl, {
      params,
    });
  }

  /**
   * GET /Products/{id}
   * Get a single product by ID.
   */
  getById(id: number): Observable<GetProductReservationByIdQueryDto> {
    return this.http.get<GetProductReservationByIdQueryDto>(`${this.baseUrl}/${id}`);
  }

  /**
   * POST /Products
   * Create a new product.
   * @returns ID of the newly created product
   */
  create(payload: CreateProductReservationsCommand): Observable<number> {
    return this.http.post<number>(this.baseUrl, payload);
  }

  /**
   * PUT /Products/{id}
   * Update an existing product.
   */
  update(id: number, payload: UpdateProductReservationsCommand): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, payload);
  }

  /**
   * DELETE /Products/{id}
   * Delete a product.
   */
  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
