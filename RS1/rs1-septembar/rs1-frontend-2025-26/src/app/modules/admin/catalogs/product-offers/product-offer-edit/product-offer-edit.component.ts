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
import {
  ListProductCategoriesQueryDto
} from '../../../../../api-services/product-categories/product-categories-api.model';
import {forkJoin} from 'rxjs';
import {largePaging} from '../../../../../core/models/paging/paging-utils';
import {ExamProductsApiService} from '../../../../../api-services/exam-products/exam-products-api.service';
import {ProductOffersApiService} from '../../../../../api-services/product-offers/product-offers-api.service';
import {ProductOfferFormService} from '../services/product-offer-form.service';
import {
  GetProductOfferByIdQueryDto,
  ListProductOffersQueryDto
} from '../../../../../api-services/product-offers/product-offers-api.models';

@Component({
  selector: 'app-product-offer-edit',
  standalone: false,
  templateUrl: './product-offer-edit.component.html',
  styleUrl: '../product-offer-add/product-offer-add.component.scss',
  providers: [ProductOfferFormService] })
export class ProductOfferEditComponent extends BaseFormComponent<GetProductOfferByIdQueryDto>
  implements OnInit {

  private api = inject(ProductOffersApiService);
  private productsApi = inject(ExamProductsApiService);
  private formService = inject(ProductOfferFormService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private toaster = inject(ToasterService);

  productId!: number;
  products: Array<{ id: number; name: string }> = [];

  ngOnInit(): void {
    this.productId = +this.route.snapshot.params['id'];
    this.initForm(true); // Edit mode
  }

  protected loadData(): void {
    this.startLoading();

    // Load product and categories in parallel
    forkJoin({
      product: this.api.getById(this.productId),
      products: this.productsApi.lookup()
    }).subscribe({
      next: ({ product, products }) => {
        this.model = product;
        this.products = products;
        this.form = this.formService.createProductOfferForm(product);
        this.stopLoading();
      },
      error: (err) => {
        this.stopLoading('Failed to load product');
        this.toaster.error('Product not found');
        console.error('Load product error:', err);
        this.router.navigate(['/admin/product-offers']);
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
        this.router.navigate(['/admin/product-offers']);
      },
      error: (err) => {
        this.stopLoading('Failed to update product');
        console.error('Update product error:', err);
      }
    });
  }

  cancel(): void {
    this.router.navigate(['/admin/product-offers']);
  }

  getErrorMessage(controlName: string): string {
    return this.formService.getErrorMessage(this.form, controlName);
  }
}
