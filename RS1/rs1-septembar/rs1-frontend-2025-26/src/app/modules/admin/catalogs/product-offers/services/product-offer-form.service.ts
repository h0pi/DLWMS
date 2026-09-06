import { Injectable, inject } from '@angular/core';
import { FormBuilder, Validators, FormGroup } from '@angular/forms';
import {GetProductOfferByIdQueryDto} from '../../../../../api-services/product-offers/product-offers-api.models';

/**
 * Service for creating and managing product forms.
 * Provides reusable form creation with validation for Add and Edit components.
 */
@Injectable()
export class ProductOfferFormService {
  private fb = inject(FormBuilder);

  /**
   * Create a product form with validation.
   * If product data is provided, form is pre-filled (edit mode).
   */
  createProductOfferForm(product?: GetProductOfferByIdQueryDto): FormGroup {
    return this.fb.group({
      code: [
        product?.code ?? '',
        [
          Validators.required,
          Validators.minLength(5),
          Validators.maxLength(20),
          Validators.pattern(/^OFF-.+$/)
        ]
      ],
      productId: [
        product?.productId ?? null,
        [Validators.required, Validators.min(1)]
      ],
      discountPercent: [
        product?.discountPercent ?? null,
        [
          Validators.required,
          Validators.min(0.01),
          Validators.max(50),
          Validators.pattern(/^\d+(\.\d{1,2})?$/)
        ]
      ],
      validUntilUtc: [
        product?.validUntilUtc ? new Date(product.validUntilUtc) : null,
        [Validators.required]
      ],
      isEnabled: [product?.isEnabled ?? true]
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
