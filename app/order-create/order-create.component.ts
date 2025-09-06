import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  ReactiveFormsModule,
  UntypedFormArray,
  UntypedFormBuilder,
  UntypedFormGroup,
  Validators
} from '@angular/forms';

import { ItemsService } from '../Servicios/items.service';
import { PersonsService } from '../Servicios/persons.service';
import { OrdersService } from '../Servicios/orders.service';

import { Item, Person } from '../Modelos/models';

@Component({
  selector: 'app-order-create',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './order-create.component.html',
  styleUrls: ['./order-create.component.css']
})
export class OrderCreateComponent {
  loading = signal(false);
  persons = signal<Person[]>([]);
  items = signal<Item[]>([]);
  message = signal<string | null>(null);

  form: UntypedFormGroup;

  constructor(
    private fb: UntypedFormBuilder,
    private personsSvc: PersonsService,
    private itemsSvc: ItemsService,
    private ordersSvc: OrdersService
  ) {
    this.form = this.fb.group({
      personId: [null, Validators.required],
      details: this.fb.array([]) as UntypedFormArray
    });

    this.addRow();
    this.loadData();
  }

  get details(): UntypedFormArray {
    return this.form.get('details') as UntypedFormArray;
  }

  private newDetailRow(): UntypedFormGroup {
    return this.fb.group({
      itemId: [null, Validators.required],
      quantity: [1, [Validators.required, Validators.min(1)]],
      unitPrice: [0, [Validators.required, Validators.min(0)]],
      lineTotal: [0]
    });
  }

  addRow(): void {
    this.details.push(this.newDetailRow());
  }

  removeRow(i: number): void {
    this.details.removeAt(i);
  }

  onItemChange(i: number): void {
    const row = this.details.at(i) as UntypedFormGroup;
    const itemId = row.get('itemId')!.value as number | null;
    if (!itemId) return;

    const it = this.items().find(x => x.id === itemId);
    if (!it) return;

    row.get('unitPrice')!.setValue(it.price);
    this.updateLineTotal(i);
  }

  onQtyChange(i: number): void {
    this.updateLineTotal(i);
  }

  private updateLineTotal(i: number): void {
    const row = this.details.at(i) as UntypedFormGroup;
    const qty = Number(row.get('quantity')!.value) || 0;
    const price = Number(row.get('unitPrice')!.value) || 0;
    row.get('lineTotal')!.setValue(Number((qty * price).toFixed(2)));
  }

  /** Total siempre actualizado (sin signals/computed) */
  getGrandTotal(): number {
    return this.details.controls.reduce((acc, ctrl) => {
      const v = Number((ctrl as UntypedFormGroup).get('lineTotal')!.value) || 0;
      return acc + v;
    }, 0);
  }

  private loadData(): void {
    this.loading.set(true);

    this.personsSvc.getAll().subscribe({
      next: ps => this.persons.set(ps),
      error: () => this.message.set('Error cargando personas')
    });

    this.itemsSvc.getAll().subscribe({
      next: it => this.items.set(it),
      error: () => this.message.set('Error cargando ítems'),
      complete: () => this.loading.set(false)
    });
  }

  submit(): void {
    if (this.form.invalid || this.details.length === 0) {
      this.message.set('Completa los datos de la orden.');
      return;
    }

    const raw = this.form.getRawValue();
    const details = raw.details.map((d: any) => ({
      itemId: d.itemId,
      quantity: Number(d.quantity),
      unitPrice: Number(d.unitPrice)
    }));

    // Enviamos ambas claves para ser compatibles con distintos backends
    const apiPayload = {
      personId: raw.personId,
      details,
      orderDetails: details
    };

    this.loading.set(true);
    this.ordersSvc.create(apiPayload as any).subscribe({
      next: (order: any) => {
        // Si el backend no calcula / devuelve total, usamos el del front
        const fromApi = typeof order?.total === 'number' ? order.total : NaN;
        const finalTotal = fromApi > 0 ? fromApi : this.getGrandTotal();

        this.message.set(`✅ Orden #${order?.id ?? '—'} creada por Q ${Number(finalTotal).toFixed(2)}`);

        // Refrescar items para ver stock actualizado en el combo
        this.itemsSvc.getAll().subscribe(it => this.items.set(it));

        // Reset del form
        this.form.reset();
        this.details.clear();
        this.addRow();
      },
      error: () => this.message.set('Error al crear la orden'),
      complete: () => this.loading.set(false)
    });
  }
}
