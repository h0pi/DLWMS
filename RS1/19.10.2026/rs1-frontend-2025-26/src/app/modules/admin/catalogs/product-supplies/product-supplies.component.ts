import {Component, inject, OnInit} from '@angular/core';
import {
  ListProductSuppliesQueryDto,
  ListProductSuppliesRequest,
  SUPPLY_STATE_LABELS,
  SupplyStateType,
} from '../../../../api-services/product-supplies/product-supplies-api.models';
import {BaseListPagedComponent} from '../../../../core/components/base-classes/base-list-paged-component';
import {ListProductsQueryDto, ListProductsRequest} from '../../../../api-services/products/products-api.models';
import {ProductsApiService} from '../../../../api-services/products/products-api.service';
import {Router} from '@angular/router';
import {ToasterService} from '../../../../core/services/toaster.service';
import {DialogHelperService} from '../../../shared/services/dialog-helper.service';
import {ProductSuppliesApiService} from '../../../../api-services/product-supplies/product-supplies-api.service';
import {ExamProductsApiService} from '../../../../api-services/exam-products/exam-products-api.service';
import {largePaging} from '../../../../core/models/paging/paging-utils';
import {ExamProductLookupItem} from '../../../../api-services/exam-products/exam-products-api.models';
import {DialogButton} from '../../../shared/models/dialog-config.model';

/**
 * KOSTUR. Redovi ispod su DEMO podaci i moraju se zamijeniti podacima
 * s API-ja (GET /ProductSupplies). Filteri, paginacija, brisanje i
 * navigacija nisu implementirani.
 */
@Component({
  selector: 'app-product-supplies',
  standalone: false,
  templateUrl: './product-supplies.component.html',
  styleUrl: './product-supplies.component.scss',
})
export class ProductSuppliesComponent extends BaseListPagedComponent<ListProductSuppliesQueryDto, ListProductSuppliesRequest>
  implements OnInit {

  private api = inject(ProductSuppliesApiService);
  private productsApi = inject(ExamProductsApiService);
  private router = inject(Router);
  private toaster = inject(ToasterService);
  private dialogHelper = inject(DialogHelperService);



  readonly displayedColumns = ['code', 'product', 'unitCost', 'quantity', 'value', 'expectedAt', 'state', 'actions'];
  readonly stateLabels = SUPPLY_STATE_LABELS;
  readonly stateType = SupplyStateType;

  // TODO (student): lookup proizvoda za filter (GET /ExamProducts/lookup).
  products: ExamProductLookupItem[] = [];

  // TODO (student): zamijeniti DEMO redove odgovorom API-ja.
  // rows: any[] = [
  //   {
  //     id: 0, code: 'DEMO-0001', productId: 0, productName: 'Demo proizvod',
  //     unitCost: 5, quantity: 2, supplyValue: 10,
  //     expectedAtUtc: '2026-01-01T00:00:00Z', isReceived: false,
  //     state: SupplyStateType.NaCekanju,
  //   },
  //   {
  //     id: 0, code: 'DEMO-0002', productId: 0, productName: 'Demo proizvod',
  //     unitCost: 5, quantity: 1, supplyValue: 5,
  //     expectedAtUtc: '2026-01-01T00:00:00Z', isReceived: true,
  //     state: SupplyStateType.Primljena,
  //   }
  // ];
  //
  // totalItems = 0;
  // isLoading = false;

  constructor() {
    super();
    this.request = new ListProductSuppliesRequest();
    this.request.paging.pageSize=5;
    this.request.productId=null;
    this.request.onlyLate=false;
  }

  ngOnInit(): void {
    this.productsApi.lookup().subscribe({
      next: (response) => {
        this.products = response;
      },
      error: (err) => {
        this.toaster.error('Failed to load categories');
        console.error('Load categories error:', err);
      }
    });
    this.initList();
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


  stateLabel(state: SupplyStateType): string {
    return this.stateLabels[state];
  }

  // TODO (student): ucitavanje liste s filterima i paginacijom.
  load(): void {}

  // TODO (student): promjena filtera vraca na prvu stranicu i ponovo ucitava.
  filtersChanged(): void {
    this.loadPagedData();
    this.request.paging.page = 1;
  }

  // TODO (student): reagovati na promjenu stranice/velicine stranice.
  pageChanged(event: any): void {}

  onCreate(): void {
    this.router.navigate(['/admin/product-supplies/add']);
  }

  onEdit(product: ListProductSuppliesQueryDto): void {
    this.router.navigate(['/admin/product-supplies/edit', product.id]);
  }

  // TODO (student): potvrda u modalu, poziv DELETE i osvjezavanje liste.
  onDelete(product: ListProductSuppliesQueryDto): void {
    this.dialogHelper.product.confirmDelete(product.code).subscribe(result => {
      if (result && result.button === DialogButton.DELETE) {
        this.performDelete(product);
      }
    });
  }

  private performDelete(product: ListProductSuppliesQueryDto): void {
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
}
