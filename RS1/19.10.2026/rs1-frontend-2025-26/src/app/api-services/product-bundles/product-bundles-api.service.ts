import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import {
  ListProductBundlesRequest,
  ListProductBundlesResponse,
} from './product-bundles-api.models';

@Injectable({ providedIn: 'root' })
export class ProductBundlesApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/ProductBundles`;

  list(request: ListProductBundlesRequest): Observable<ListProductBundlesResponse> {
    return this.http.get<ListProductBundlesResponse>(this.baseUrl, {
      params: buildHttpParams(request as any),
    });
  }

  // TODO (student): POST /ProductBundles - slanje paketa sa stavkama.
}
