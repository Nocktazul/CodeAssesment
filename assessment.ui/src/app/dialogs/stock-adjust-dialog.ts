import { Component, EventEmitter, Input, Output, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { DialogModule } from 'primeng/dialog';
import { Product } from '../../models/product';
import { ProductsService } from '../../services/products-service';

@Component({
  selector: 'app-stock-adjust-dialog',
  imports: [DialogModule, FormsModule],
  templateUrl: './stock-adjust-dialog.html',
  styleUrl: './stock-adjust-dialog.scss'
})
export class StockAdjustDialog {
  private readonly productsService = inject(ProductsService);
  @Input({ required: true }) product!: Product;
  @Input({ required: true }) action!: 'increment' | 'decrement';
  @Output() readonly saved = new EventEmitter<void>();
  @Output() readonly cancelled = new EventEmitter<void>();

  visible = true;
  quantity = 1;
  saving = false;
  error: string | null = null;

  apply(): void {
    if (this.saving || !Number.isInteger(this.quantity) || this.quantity <= 0) return;
    this.saving = true;
    this.error = null;
    const request = this.action === 'increment'
      ? this.productsService.addToStock(this.product.id, this.quantity)
      : this.productsService.decrementStock(this.product.id, this.quantity);

    request.subscribe({
      next: result => {
        if (!result.success) {
          this.error = result.message || 'Could not update stock.';
          this.saving = false;
          return;
        }
        this.saved.emit();
        this.visible = false;
      },
      error: () => {
        this.error = 'Could not update stock. Please try again.';
        this.saving = false;
      }
    });
  }
}
