import { Component, inject } from '@angular/core';
import { FormArray, FormBuilder, FormGroup } from '@angular/forms';

/**
 * KOSTUR master-detail forme.
 * Dato: FormArray, genericke add/remove metode i layout.
 * Nije uradjeno: validatori, pravila (najmanje dvije stavke, duplikat proizvoda,
 * popust i broj stavki), pregled iznosa i slanje na backend.
 */
@Component({
  selector: 'app-product-bundle-add',
  standalone: false,
  templateUrl: './product-bundle-add.component.html',
  styleUrl: './product-bundle-add.component.scss',
})
export class ProductBundleAddComponent {
  private readonly fb = inject(FormBuilder);

  // TODO (student): ucitati proizvode (GET /ExamProducts/lookup).
  products: any[] = [];
  isSaving = false;

  // TODO (student): dodati validatore zaglavlja i pravila na nivou forme.
  readonly form = this.fb.group({
    code: [''],
    name: [''],
    discountPercent: [0 as number | null],
    items: this.fb.array<FormGroup>([]),
  });

  constructor() {
    this.addItem();
    this.addItem();
  }

  get items(): FormArray<FormGroup> { return this.form.controls.items; }

  addItem(): void {
    // TODO (student): dodati validatore stavke i reset kolicine pri promjeni proizvoda.
    this.items.push(this.fb.group({
      productId: [null as number | null],
      quantity: [null as number | null],
    }));
  }

  removeItem(index: number): void {
    this.items.removeAt(index);
  }

  // TODO (student): odabrani proizvod reda, za prikaz jedinicne cijene.
  productFor(index: number): any { return undefined; }

  // TODO (student): iznos stavke iz lookup cijene i unesene kolicine.
  lineAmountFor(index: number): number | null { return null; }

  // TODO (student): ukupno bez popusta kada su svi redovi kompletni.
  totalAmount(): number | null { return null; }

  // TODO (student): cijena paketa nakon popusta.
  bundlePrice(): number | null { return null; }

  // TODO (student): povratak na listu.
  cancel(): void {}

  // TODO (student): POST /ProductBundles, toast i tok nakon akcije.
  save(): void {}
}
