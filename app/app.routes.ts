import { Routes } from '@angular/router';
import { OrderCreateComponent } from './order-create/order-create.component';

export const routes: Routes = [
  { path: '', redirectTo: 'order/new', pathMatch: 'full' },
  { path: 'order/new', component: OrderCreateComponent }
];
