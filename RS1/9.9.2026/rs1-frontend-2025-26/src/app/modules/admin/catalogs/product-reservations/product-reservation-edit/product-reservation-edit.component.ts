import {Component, inject, OnInit} from '@angular/core';
import { FormBuilder } from '@angular/forms';
import {ActivatedRoute, Router} from '@angular/router';
import {BaseFormComponent} from '../../../../../core/components/base-classes/base-form-component';
import {GetProductByIdQueryDto} from '../../../../../api-services/products/products-api.models';
import {ProductsApiService} from '../../../../../api-services/products/products-api.service';
import {
  ProductCategoriesApiService
} from '../../../../../api-services/product-categories/product-categories-api.service';
import {ProductFormService} from '../../products/services/product-form.service';
import {ToasterService} from '../../../../../core/services/toaster.service';
import {ExamProductsApiService} from '../../../../../api-services/exam-products/exam-products-api.service';
import {ProductReservationsFormService} from '../services/product-reservations-form.service';
import {ExamProductLookupItem} from '../../../../../api-services/exam-products/exam-products-api.models';
import {forkJoin} from 'rxjs';
import {largePaging} from '../../../../../core/models/paging/paging-utils';
import {
  ProductReservationsApiService
} from '../../../../../api-services/product-reservations/product-reservations-api.service';
import {
  GetProductReservationByIdQueryDto
} from '../../../../../api-services/product-reservations/product-reservations-api.models';

/**
 * KOSTUR. Forma se ne popunjava podacima postojece rezervacije i ne salje izmjenu.
 */
@Component({
  selector: 'app-product-reservation-edit',
  standalone: false,
  templateUrl: './product-reservation-edit.component.html',
  styleUrl: '../product-reservation-add/product-reservation-add.component.scss',
  providers: [ProductReservationsFormService]
})
export class ProductReservationEditComponent extends BaseFormComponent<GetProductReservationByIdQueryDto>
  implements OnInit {

  private api = inject(ProductReservationsApiService);
  private productsApi = inject(ExamProductsApiService);
  private formService = inject(ProductReservationsFormService);
  private router = inject(Router);
  private toaster = inject(ToasterService);
  private readonly fb = inject(FormBuilder);
  private readonly route = inject(ActivatedRoute);
  protected readonly id = Number(this.route.snapshot.paramMap.get('id'));

  // TODO (student): ucitati proizvode (GET /ExamProducts/lookup).
  products: ExamProductLookupItem[] = [];
  isSaving = false;
  productId!: number;
  // isLoading = false;

  // TODO (student): dodati validatore i poruke prema tekstu zadatka.
  // readonly form = this.fb.group({
  //   code: [''],
  //   productId: [null as number | null],
  //   quantity: [null as number | null],
  //   reservedUntilUtc: [''],
  //   isCancelled: [false],
  // });

  ngOnInit(): void {
    this.productId = +this.route.snapshot.params['id'];
    this.initForm(true); // Edit mode
  }

  protected loadData(): void {
    this.startLoading();

    // Load product and categories in parallel
    forkJoin({
      product: this.api.getById(this.productId),
      categories: this.productsApi.lookup()
    }).subscribe({
      next: ({ product, categories }) => {
        this.model = product;
        this.products = categories;
        this.form = this.formService.createProductForm(product);
        this.stopLoading();
      },
      error: (err) => {
        this.stopLoading('Failed to load product');
        this.toaster.error('Product not found');
        console.error('Load product error:', err);
        this.router.navigate(['/admin/product-reservations']);
      }
    });
  }

  protected save(): void {
    if (this.form.invalid || this.isLoading) {
      return;
    }

    this.startLoading();

    const payload = this.form.getRawValue();

    this.api.update(this.productId, payload).subscribe({
      next: () => {
        this.stopLoading();
        this.toaster.success('Product updated successfully');
        this.router.navigate(['/admin/product-reservations']);
      },
      error: (err) => {
        this.stopLoading('Failed to update product');
        console.error('Update product error:', err);
      }
    });
  }

  cancel(): void {
    this.router.navigate(['/admin/product-reservations']);
  }

  getErrorMessage(controlName: string): string {
    return this.formService.getErrorMessage(this.form, controlName);
  }
  // TODO (student): GET /ProductReservations/{id} i popunjavanje forme.

  // TODO (student): povratak na listu.
  // TODO (student): PUT /ProductReservations/{id}, toast i tok nakon akcije.
}
