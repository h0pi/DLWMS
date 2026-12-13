import { Component, inject } from '@angular/core';
import { FormBuilder } from '@angular/forms';

/**
 * KOSTUR. Forma je povezana s markupom, ali nema validatora, poruka,
 * ucitavanja proizvoda ni slanja na backend.
 */
@Component({
  selector: 'app-product-supply-add',
  standalone: false,
  templateUrl: './product-supply-add.component.html',
  styleUrl: './product-supply-add.component.scss',
})
export class ProductSupplyAddComponent {
  private readonly fb = inject(FormBuilder);

  // TODO (student): ucitati proizvode (GET /ExamProducts/lookup).
  products: any[] = [];
  isSaving = false;

  // TODO (student): dodati validatore i poruke prema tekstu zadatka.
  readonly form = this.fb.group({
    code: [''],
    productId: [null as number | null],
    quantity: [null as number | null],
    unitCost: [null as number | null],
    expectedAtUtc: [''],
  });

  // TODO (student): povratak na listu.
  cancel(): void {}

  // TODO (student): POST /ProductSupplies, toast i tok nakon akcije.
  save(): void {}
}
