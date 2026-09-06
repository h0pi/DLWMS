import {Component, inject, OnInit} from '@angular/core';
import { Router } from '@angular/router';
import {
  ListProductOffersQueryDto,
  ListProductOffersRequest,
  ProductOfferStateType
} from '../../../../api-services/product-offers/product-offers-api.models';
import {BaseListPagedComponent} from '../../../../core/components/base-classes/base-list-paged-component';
import {ListProductsQueryDto, ListProductsRequest} from '../../../../api-services/products/products-api.models';
import {ProductsApiService} from '../../../../api-services/products/products-api.service';
import {ToasterService} from '../../../../core/services/toaster.service';
import {DialogHelperService} from '../../../shared/services/dialog-helper.service';
import {DialogButton} from '../../../shared/models/dialog-config.model';
import {ProductOffersApiService} from '../../../../api-services/product-offers/product-offers-api.service';
import {ExamProductsApiService} from '../../../../api-services/exam-products/exam-products-api.service';

@Component({
  selector: 'app-product-offers',
  standalone: false,
  templateUrl: './product-offers.component.html',
  styleUrl: './product-offers.component.scss',
})
export class ProductOffersComponent extends BaseListPagedComponent<ListProductOffersQueryDto, ListProductOffersRequest>
implements OnInit {
  private api = inject(ProductOffersApiService);
  private router = inject(Router);
  private toaster = inject(ToasterService);
  private dialogHelper = inject(DialogHelperService);

  readonly displayedColumns = ['code', 'productName', 'price', 'discountPercemt', 'disqountedPrice', 'validUntilUtc', 'stateType', 'actions'];
  products: Array<{ id: number; name: string }> = [];
  private examProductsApi = inject(ExamProductsApiService);
  onlyActive = false;

  // Ispitni zadatak: zamijeniti demo redove rezultatom API poziva.
  //add(): void { this.router.navigate(['/admin/product-offers/add']); }
 // edit(id: number): void { this.router.navigate(['/admin/product-offers/edit', id]); }
  //delete(id: number): void { void id; /* TODO: student implementira potvrdu i brisanje. */ }
  //filtersChanged(): void { /* TODO: student implementira filtere i povratak na prvu stranicu. */ }



  status(state:ProductOfferStateType) {
    if (state===ProductOfferStateType.Aktivna) return 'Aktivna';
    if (state===ProductOfferStateType.Iskljucena) return 'Iskljucena';
    if (state===ProductOfferStateType.Istekla) return 'Istekla';
    return '';
  }

  constructor() {
    super();
    this.request = new ListProductOffersRequest();
    this.request.paging.pageSize = 5;
  }

  ngOnInit(): void {
    this.initList();
    this.loadProducts();
  }

  protected loadPagedData(): void {
    this.startLoading();

    this.api.list(this.request).subscribe({
      next: (response) => {
        this.handlePageResult(response);
        this.stopLoading();
      },
      error: (err) => {
        this.stopLoading('Failed to load products');
        console.error('Load products error:', err);
      }
    });
  }

  // === UI Actions ===

  onCreate(): void {
    this.router.navigate(['/admin/product-offers/add']);
  }

  onEdit(product: ListProductOffersQueryDto): void {
    this.router.navigate(['/admin/product-offers/edit', product.id]);
  }

  onDelete(product: ListProductOffersQueryDto): void {
    this.dialogHelper.product.confirmDelete(product.code).subscribe(result => {
      if (result && result.button === DialogButton.DELETE) {
        this.performDelete(product);
      }
    });
  }

  private performDelete(product: ListProductOffersQueryDto): void {
    this.startLoading();

    this.api.delete(product.id).subscribe({
      next: () => {
        this.dialogHelper.product.showDeleteSuccess().subscribe();
        this.loadPagedData();
      },
      error: (err) => {
        this.stopLoading();

        this.dialogHelper.showError(
          'DIALOGS.TITLES.ERROR',
          'PRODUCTS.DIALOGS.ERROR_DELETE'
        ).subscribe();

        console.error('Delete product error:', err);
      }
    });
  }

  onSearch(): void {
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  private loadProducts(): void {
    this.examProductsApi.lookup().subscribe({
      next: (res) => (this.products = res),
      error: (err) => console.error('Load products lookup error:', err)
    });
  }

  onStatusFilterChange(): void {
    this.loadPagedData();
  }
  onOnlyActiveChange(checked:boolean): void {
    this.onlyActive = checked;
    this.request.onlyActive = checked;
    this.loadPagedData();
  }
}
