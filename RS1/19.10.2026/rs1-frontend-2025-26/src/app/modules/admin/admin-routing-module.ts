import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { AdminLayoutComponent } from './admin-layout/admin-layout.component';
import { ProductsComponent } from './catalogs/products/products.component';
import { ProductsAddComponent } from './catalogs/products/products-add/products-add.component';
import { ProductsEditComponent } from './catalogs/products/products-edit/products-edit.component';
import { ProductCategoriesComponent } from './catalogs/product-categories/product-categories.component';
import {AdminOrdersComponent} from './orders/admin-orders.component';
import {OrderEditComponent} from './orders/order-edit/order-edit.component';
import {AdminSettingsComponent} from './admin-settings/admin-settings.component';
import {ProductCategories2Component} from './catalogs/product-categories-2/product-categories-2.component';
import {
  ProductCategoriesEditComponent
} from './catalogs/product-categories-2/product-categories-edit/product-categories-edit.component';
import {
  ProductCategoriesAddComponent
} from './catalogs/product-categories-2/product-categories-add/product-categories-add.component';
import { ProductSuppliesComponent } from './catalogs/product-supplies/product-supplies.component';
import { ProductSupplyAddComponent } from './catalogs/product-supplies/product-supply-add/product-supply-add.component';
import { ProductSupplyEditComponent } from './catalogs/product-supplies/product-supply-edit/product-supply-edit.component';
import { ProductBundlesComponent } from './catalogs/product-bundles/product-bundles.component';
import { ProductBundleAddComponent } from './catalogs/product-bundles/product-bundle-add/product-bundle-add.component';

const routes: Routes = [
  {
    path: '',
    component: AdminLayoutComponent,
    children: [
      // PRODUCTS
      {
        path: 'products',
        component: ProductsComponent,
      },
      {
        path: 'products/add',
        component: ProductsAddComponent,
      },
      {
        path: 'products/:id/edit',
        component: ProductsEditComponent,
      },

      // PRODUCT CATEGORIES
      {
        path: 'product-categories',
        component: ProductCategoriesComponent,
      },

      {
        path: 'product-categories-2',
        component: ProductCategories2Component,
      },
      {
        path: 'product-categories-2/add',
        component: ProductCategoriesAddComponent,
      },
      {
        path: 'product-categories-2/edit/:abc',
        component: ProductCategoriesEditComponent,
      },

      // ORDERS
      {
        path: 'orders',
        component: AdminOrdersComponent,
      },
      {
        path: 'orders/:id/edit',
        component: OrderEditComponent,
      },

      // SETTINGS
      {
        path: 'settings',
        component: AdminSettingsComponent,
      },

      { path: 'product-supplies', component: ProductSuppliesComponent },
      { path: 'product-supplies/add', component: ProductSupplyAddComponent },
      { path: 'product-supplies/edit/:id', component: ProductSupplyEditComponent },
      { path: 'product-bundles', component: ProductBundlesComponent },
      { path: 'product-bundles/add', component: ProductBundleAddComponent },


      // default admin route → /admin/products
      {
        path: '',
        redirectTo: 'products',
        pathMatch: 'full',
      },
    ],
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class AdminRoutingModule {}
