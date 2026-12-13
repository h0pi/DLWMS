import {Component, OnInit} from '@angular/core';
import { FormBuilder } from '@angular/forms';
import { inject } from '@angular/core';
import {BaseFormComponent} from '../../../../../core/components/base-classes/base-form-component';
import {CreateProductCommand, GetProductByIdQueryDto} from '../../../../../api-services/products/products-api.models';
import {ProductsApiService} from '../../../../../api-services/products/products-api.service';
import {
  ProductCategoriesApiService
} from '../../../../../api-services/product-categories/product-categories-api.service';
import {ProductFormService} from '../../products/services/product-form.service';
import {Router} from '@angular/router';
import {ToasterService} from '../../../../../core/services/toaster.service';
import {
  ProductReservationsApiService
} from '../../../../../api-services/product-reservations/product-reservations-api.service';
import {ExamProductsApiService} from '../../../../../api-services/exam-products/exam-products-api.service';
import {ProductReservationsFormService} from '../services/product-reservations-form.service';
import {
  CreateProductReservationsCommand,
  GetProductReservationByIdQueryDto
} from '../../../../../api-services/product-reservations/product-reservations-api.models';
import {ExamProductLookupItem} from '../../../../../api-services/exam-products/exam-products-api.models';

/**
 * KOSTUR. Forma je povezana s markupom, ali nema validatora, poruka,
 * ucitavanja proizvoda ni slanja na backend.
 */
@Component({
  selector: 'app-product-reservation-add',
  standalone: false,
  templateUrl: './product-reservation-add.component.html',
  styleUrl: './product-reservation-add.component.scss',
  providers: [ProductReservationsFormService]
})
export class ProductReservationAddComponent extends BaseFormComponent<GetProductReservationByIdQueryDto>
  implements OnInit {

  private api = inject(ProductReservationsApiService);
  private productsApi = inject(ExamProductsApiService);
  private formService = inject(ProductReservationsFormService);
  private router = inject(Router);
  private toaster = inject(ToasterService);
  private readonly fb = inject(FormBuilder);

  // TODO (student): ucitati proizvode (GET /ExamProducts/lookup).
  products: ExamProductLookupItem[] = [];
  isSaving = false;

  // TODO (student): dodati validatore i poruke prema tekstu zadatka.
  // readonly form = this.fb.group({
  //   code: [''],
  //   productId: [null as number | null],
  //   quantity: [null as number | null],
  //   reservedUntilUtc: [''],
  // });

  ngOnInit(): void {
    this.productsApi.lookup().subscribe({
      next: (response) => {
        this.products = response;
      }, error:(err) => {console.log(err);}
    });
    this.initForm(false); // Add mode
  }

  protected loadData(): void {
    // Not needed in add mode
  }

  // TODO (student): povratak na listu.

  // TODO (student): POST /ProductReservations, toast i tok nakon akcije.
  protected save(): void {
    if (this.form.invalid || this.isLoading) {
      console.log("not working");
      return;

    }
    // console.log("not working");
     this.startLoading();

    const command: CreateProductReservationsCommand = {
      code: this.form.value.code,
      productId: this.form.value.productId,
      quantity: this.form.value.quantity,
      reservedUntilUtc: this.form.value.reservedUntilUtc
    };

    this.api.create(command).subscribe({
      next: (productId) => {
        this.stopLoading();
        this.toaster.success('Product created successfully');
        this.router.navigate(['/admin/product-reservations']);
      },
      error: (err) => {
        this.stopLoading('Failed to create product');
        console.error('Create product error:', err);
      }
    });
  }

  protected override initForm(isEdit: boolean): void {
    super.initForm(isEdit);
    this.form = this.formService.createProductForm();
  }

  cancel(): void {
    this.router.navigate(['/admin/product-reservations']);
  }

  getErrorMessage(controlName: string): string {
    return this.formService.getErrorMessage(this.form, controlName);
  }

}
