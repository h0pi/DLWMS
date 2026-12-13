import {Component, inject, OnInit} from '@angular/core';
import {
  ListProductReservationsQueryDto, ListProductReservationsRequest,
  RESERVATION_STATE_LABELS,
  ReservationStateType,
} from '../../../../api-services/product-reservations/product-reservations-api.models';
import {ExamProductLookupItem} from '../../../../api-services/exam-products/exam-products-api.models';
import {BaseListPagedComponent} from '../../../../core/components/base-classes/base-list-paged-component';
import {ListProductsQueryDto, ListProductsRequest} from '../../../../api-services/products/products-api.models';
import {ProductsApiService} from '../../../../api-services/products/products-api.service';
import {Router} from '@angular/router';
import {ToasterService} from '../../../../core/services/toaster.service';
import {DialogHelperService} from '../../../shared/services/dialog-helper.service';
import {
  ProductReservationsApiService
} from '../../../../api-services/product-reservations/product-reservations-api.service';
import {ExamProductsApiService} from '../../../../api-services/exam-products/exam-products-api.service';
import {DialogButton} from '../../../shared/models/dialog-config.model';

/**
 * KOSTUR. Redovi ispod su DEMO podaci i moraju se zamijeniti podacima
 * s API-ja (GET /ProductReservations). Filteri, paginacija, brisanje i
 * navigacija nisu implementirani.
 */
@Component({
  selector: 'app-product-reservations',
  standalone: false,
  templateUrl: './product-reservations.component.html',
  styleUrl: './product-reservations.component.scss',
})
export class ProductReservationsComponent extends BaseListPagedComponent<ListProductReservationsQueryDto, ListProductReservationsRequest>
  implements OnInit {


  private api = inject(ProductReservationsApiService);
  private productsApi = inject(ExamProductsApiService);
  private router = inject(Router);
  private toaster = inject(ToasterService);
  private dialogHelper = inject(DialogHelperService);


  readonly displayedColumns = ['code', 'product', 'price', 'quantity', 'value', 'reservedUntil', 'state', 'actions'];
  readonly stateLabels = RESERVATION_STATE_LABELS;
  readonly stateType = ReservationStateType;

  products: ExamProductLookupItem[] = [];


  // totalItems = 0;
  // isLoading = false;

  stateLabel(state: ReservationStateType): string {
    return this.stateLabels[state];
  }

  constructor() {
    super();
    this.request = new ListProductReservationsRequest();
  }

  ngOnInit(): void {
    this.productsApi.lookup().subscribe({
      next: (response) => {
      this.products = response;
    }, error:(err) => {console.log(err);}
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

  // === UI Actions ===

  add(): void {
    this.router.navigate(['/admin/product-reservations/add']);
  }

  edit(product: ListProductReservationsQueryDto): void {
    this.router.navigate(['/admin/product-reservations/edit', product.id, ]);
  }

  delete(product: ListProductReservationsQueryDto): void {
    this.dialogHelper.product.confirmDelete(product.code).subscribe(result => {
      if (result && result.button === DialogButton.DELETE) {
        this.performDelete(product);
      }
    });
  }

  private performDelete(product: ListProductReservationsQueryDto): void {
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


  // TODO (student): ucitavanje liste s filterima i paginacijom.
  load(): void {}

  // TODO (student): promjena filtera vraca na prvu stranicu i ponovo ucitava.
  filtersChanged(): void {
    this.loadPagedData();
    this.request.paging.page = 1;
  }

  // TODO (student): reagovati na promjenu stranice/velicine stranice.
  pageChanged(event: any): void {}

  // TODO (student): navigacija na formu za dodavanje.
  // add(): void {}
  //
  // // TODO (student): navigacija na formu za izmjenu.
  // edit(id: number): void {}
  //
  // // TODO (student): potvrda u modalu, poziv DELETE i osvjezavanje liste.
  // delete(row: any): void {}
}
