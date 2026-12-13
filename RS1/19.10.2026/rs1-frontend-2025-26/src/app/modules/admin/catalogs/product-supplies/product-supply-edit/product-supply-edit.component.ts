import {Component, inject, OnInit} from '@angular/core';
import {FormBuilder, Validators} from '@angular/forms';
import {ActivatedRoute, Router} from '@angular/router';
import {BaseFormComponent} from '../../../../../core/components/base-classes/base-form-component';
import {GetProductByIdQueryDto} from '../../../../../api-services/products/products-api.models';
import {GetProductSupplyByIdQueryDto} from '../../../../../api-services/product-supplies/product-supplies-api.models';
import {ProductsApiService} from '../../../../../api-services/products/products-api.service';
import {
  ProductCategoriesApiService
} from '../../../../../api-services/product-categories/product-categories-api.service';
import {ProductFormService} from '../../products/services/product-form.service';
import {ExamProductsApiService} from '../../../../../api-services/exam-products/exam-products-api.service';
import {ExamProductLookupItem} from '../../../../../api-services/exam-products/exam-products-api.models';
import {ProductSuppliesApiService} from '../../../../../api-services/product-supplies/product-supplies-api.service';
import {forkJoin} from 'rxjs';
import {largePaging} from '../../../../../core/models/paging/paging-utils';
import {ProductSuppliesFormService} from '../services/product-supplies-form.service';
import {ToasterService} from '../../../../../core/services/toaster.service';
import {
  ListProductCategoriesQueryDto
} from '../../../../../api-services/product-categories/product-categories-api.model';

/**
 * KOSTUR. Forma se ne popunjava podacima postojece nabavke i ne salje izmjenu.
 */
@Component({
  selector: 'app-product-supply-edit',
  standalone: false,
  templateUrl: './product-supply-edit.component.html',
  styleUrl: '../product-supply-add/product-supply-add.component.scss',
  providers: [ProductSuppliesFormService]
})
export class ProductSupplyEditComponent  extends BaseFormComponent<GetProductSupplyByIdQueryDto>
  implements OnInit {

  private api = inject(ProductSuppliesApiService);
  private categoriesApi = inject(ExamProductsApiService);
  private formService = inject(ProductSuppliesFormService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private toaster = inject(ToasterService);

  productId!: number;
  products: ExamProductLookupItem[] = [];

  ngOnInit(): void {
    this.productId = +this.route.snapshot.params['id'];
    this.initForm(true); // Edit mode
  }

  protected loadData(): void {
    this.startLoading();

    forkJoin({
      product: this.api.getById(this.productId),
      categories: this.categoriesApi.lookup()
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
        this.router.navigate(['/admin/product-supplies']);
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
        this.router.navigate(['/admin/product-supplies']);
      },
      error: (err) => {
        this.stopLoading('Failed to update product');
        console.error('Update product error:', err);
      }
    });
  }

  onCancel(): void {
    this.router.navigate(['/admin/product-supplies']);
  }

  getErrorMessage(controlName: string): string {
    return this.formService.getErrorMessage(this.form, controlName);
  }
}
