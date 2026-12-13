import { Component } from '@angular/core';

/**
 * KOSTUR. Redovi ispod su DEMO podaci. Backend lista i paging su gotovi
 * (GET /ProductBundles) i pozivaju se preko ProductBundlesApiService.list().
 * Povezivanje liste i paginatora je studentov posao.
 */
@Component({
  selector: 'app-product-bundles',
  standalone: false,
  templateUrl: './product-bundles.component.html',
  styleUrl: './product-bundles.component.scss',
})
export class ProductBundlesComponent {
  readonly displayedColumns = ['code', 'name', 'createdAtUtc', 'itemsCount', 'totalAmount', 'discountPercent', 'bundlePrice'];

  // TODO (student): zamijeniti DEMO redove odgovorom API-ja.
  rows: any[] = [
    { id: 0, code: 'DEMO-0001', name: 'Demo paket', discountPercent: 10, itemsCount: 2, totalAmount: 100, bundlePrice: 90, createdAtUtc: '2026-01-01T00:00:00Z' },
    { id: 0, code: 'DEMO-0002', name: 'Demo paket', discountPercent: 25, itemsCount: 3, totalAmount: 200, bundlePrice: 150, createdAtUtc: '2026-01-01T00:00:00Z' },
  ];

  totalItems = 0;
  isLoading = false;

  // TODO (student): ucitavanje liste s paginacijom.
  load(): void {}

  // TODO (student): reagovati na promjenu stranice/velicine stranice.
  pageChanged(event: any): void {}

  // TODO (student): navigacija na formu za dodavanje.
  add(): void {}
}
