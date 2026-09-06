import { Component, inject, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { BaseFormComponent } from '../../../../../core/components/base-classes/base-form-component';
import { ProductOfferFormService } from '../services/product-offer-form.service';
import { ProductOffersApiService } from '../../../../../api-services/product-offers/product-offers-api.service';
import { ExamProductsApiService } from '../../../../../api-services/exam-products/exam-products-api.service';
import { ToasterService } from '../../../../../core/services/toaster.service';
import { GetProductOfferByIdQueryDto } from '../../../../../api-services/product-offers/product-offers-api.models';

@Component({
  selector: 'app-product-offer-add',
  standalone: false,
  templateUrl: './product-offer-add.component.html',
  styleUrl: './product-offer-add.component.scss',
  providers: [ProductOfferFormService]
})
export class ProductOfferAddComponent
  extends BaseFormComponent<GetProductOfferByIdQueryDto>
  implements OnInit {

  private api = inject(ProductOffersApiService);
  private examProductsApi = inject(ExamProductsApiService);
  private formService = inject(ProductOfferFormService);
  private router = inject(Router);
  private toaster = inject(ToasterService);

  products: Array<{ id: number; name: string }> = [];

  ngOnInit(): void {
    this.form = this.formService.createProductOfferForm();
    this.initForm(false); // Add mode
    this.loadProducts();
  }

  protected loadData(): void {
    // nije potrebno u Add modu
  }

  private loadProducts(): void {
    this.examProductsApi.lookup().subscribe({
      next: (res) => (this.products = res),
      error: (err) => console.error('Load products error:', err)
    });
  }

  protected save(): void {
    const payload = this.form.value;

    this.api.create(payload).subscribe({
      next: () => {
        this.toaster.success('Ponuda je uspješno kreirana.');
        this.router.navigate(['/admin/product-offers']);
      },
      error: (err) => {
        this.toaster.error(err.error?.message ?? 'Greška prilikom kreiranja ponude.');
      }
    });
  }

  cancel(): void {
    this.router.navigate(['/admin/product-offers']);
  }
}
