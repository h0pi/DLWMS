import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

export class ListProductBundlesRequest extends BasePagedQuery {}

export interface ListProductBundlesQueryDto {
  id: number;
  code: string;
  name: string;
  discountPercent: number;
  itemsCount: number;
  totalAmount: number;
  bundlePrice: number;
  createdAtUtc: string;
}

export type ListProductBundlesResponse = PageResult<ListProductBundlesQueryDto>;

export interface CreateProductBundleItemRequest {
  productId: number;
  quantity: number;
}

export interface CreateProductBundleRequest {
  code: string;
  name: string;
  discountPercent: number;
  items: CreateProductBundleItemRequest[];
}
