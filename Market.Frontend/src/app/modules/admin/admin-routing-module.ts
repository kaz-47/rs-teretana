import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { AdminLayoutComponent } from './admin-layout/admin-layout.component';
import { ProductsComponent } from './catalogs/products/products.component';
import { ProductsAddComponent } from './catalogs/products/products-add/products-add.component';
import { ProductsEditComponent } from './catalogs/products/products-edit/products-edit.component';
import { ProductCategoriesComponent } from './catalogs/product-categories/product-categories.component';
import { MembershipPackagesComponent } from './memberships/membership-packages/membership-packages.component';
import {MyProfileComponent} from '../account/my-profile/my-profile.component';
import {AdminSettingsComponent} from './admin-settings/admin-settings.component';
import {ExchangeRatesComponent} from './finance/exchange-rates/exchange-rates.component';
import {myAuthData, myAuthGuard} from '../../core/guards/my-auth-guard';

/**
 * The whole /admin part is open to staff (see app-routing-module.ts).
 * Routes with ...ownerOnly are additionally limited to the owner; the receptionist is sent to /admin.
 */
const ownerOnly = {
  canActivate: [myAuthGuard],
  data: myAuthData({ requireAdmin: true })
};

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
        ...ownerOnly,
      },
      {
        path: 'products/:id/edit',
        component: ProductsEditComponent,
        ...ownerOnly,
      },

      // PRODUCT CATEGORIES
      {
        path: 'product-categories',
        component: ProductCategoriesComponent,
        ...ownerOnly,
      },

      // MEMBERSHIPS
      // open to the receptionist too, but only the owner gets the buttons for changes
      {
        path: 'membership-packages',
        component: MembershipPackagesComponent,
      },

      // FINANCE
      {
        path: 'exchange-rates',
        component: ExchangeRatesComponent,
        ...ownerOnly,
      },

      // POSTAVKE APLIKACIJE (prazna stranica – ovdje idu postavke vaše aplikacije)
      {
        path: 'settings',
        component: AdminSettingsComponent,
        ...ownerOnly,
      },

      // MOJ PROFIL (deklarisan u AccountModule)
      {
        path: 'profile',
        component: MyProfileComponent,
      },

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
