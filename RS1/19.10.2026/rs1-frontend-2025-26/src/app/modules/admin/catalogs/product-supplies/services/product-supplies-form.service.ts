import { Injectable, inject } from '@angular/core';
import { FormBuilder, Validators, FormGroup } from '@angular/forms';
import {GetProductByIdQueryDto} from '../../../../../api-services/products/products-api.models';
import {GetProductSupplyByIdQueryDto} from '../../../../../api-services/product-supplies/product-supplies-api.models';

/**
 * Service for creating and managing product forms.
 * Provides reusable form creation with validation for Add and Edit components.
 */
@Injectable()
export class ProductSuppliesFormService {
  private fb = inject(FormBuilder);

  /**
   * Create a product form with validation.
   * If product data is provided, form is pre-filled (edit mode).
   */
  createProductForm(product?: GetProductSupplyByIdQueryDto): FormGroup {
    return this.fb.group({
      code: [
        product?.code ?? '',
        [
          Validators.required,
          Validators.minLength(5),
          Validators.maxLength(20),
          Validators.pattern(/^NAB-*/),
        ]
      ],
      productId: [
        product?.productId ?? '',
        [ Validators.required,]
      ],
      quantity: [
        product?.quantity ?? 0,
        [
          Validators.required,
          Validators.min(1),
          Validators.max(1000)
        ]
      ],
      unitCost: [
        product?.unitCost ?? null,
        [Validators.required]
      ],
      excpectedAtUtc: [
        product?.excpectedAtUtc ?? null,
        [Validators.required]
      ],
      isReceived: [
        product?.isReceived ?? null,
      ]
    });
  }

  /**
   * Get validation error message for a form control.
   */
  getErrorMessage(form: FormGroup, controlName: string): string {
    const control = form.get(controlName);
    if (!control || !control.errors || !control.touched) {
      return '';
    }

    const errors = control.errors;

    if (errors['required']) {
      return 'This field is required';
    }
    if (errors['minlength']) {
      return `Minimum ${errors['minlength'].requiredLength} characters required`;
    }
    if (errors['maxlength']) {
      return `Maximum ${errors['maxlength'].requiredLength} characters allowed`;
    }
    if (errors['min']) {
      return `Minimum value is ${errors['min'].min}`;
    }
    if (errors['max']) {
      return `Maximum value is ${errors['max'].max}`;
    }
    if (errors['email']) {
      return 'Invalid email format';
    }

    return 'Invalid value';
  }
}
