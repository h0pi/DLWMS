import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

import { buildHttpParams } from '../../core/models/build-http-params';
import {
  CreateProductSuppliesCommand, GetProductSupplyByIdQueryDto,
  ListProductSuppliesRequest, ListProductSuppliesResponse,
  UpdateProductSuppliesCommand
} from './product-supplies-api.models';

@Injectable({
  providedIn: 'root'
})
export class ProductSuppliesApiService {
  private readonly baseUrl = `${environment.apiUrl}/ProductSupplies`;
  private http = inject(HttpClient);

  /**
   * GET /Products
   * List products with optional query parameters.
   */
  list(request?: ListProductSuppliesRequest): Observable<ListProductSuppliesResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;

    return this.http.get<ListProductSuppliesResponse>(this.baseUrl, {
      params,
    });
  }

  /**
   * GET /Products/{id}
   * Get a single product by ID.
   */
  getById(id: number): Observable<GetProductSupplyByIdQueryDto> {
    return this.http.get<GetProductSupplyByIdQueryDto>(`${this.baseUrl}/${id}`);
  }

  /**
   * POST /Products
   * Create a new product.
   * @returns ID of the newly created product
   */
  create(payload: CreateProductSuppliesCommand): Observable<number> {
    return this.http.post<number>(this.baseUrl, payload);
  }

  /**
   * PUT /Products/{id}
   * Update an existing product.
   */
  update(id: number, payload: UpdateProductSuppliesCommand): Observable<void> {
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
