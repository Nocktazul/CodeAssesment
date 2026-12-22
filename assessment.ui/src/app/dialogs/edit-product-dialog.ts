import { Component, EventEmitter, Input, Output, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { DialogModule } from 'primeng/dialog';
import { Product } from '../../models/product';
import { CreateEditProduct } from '../../models/create-edit-product';
import { ProductsService } from '../../services/products-service';

@Component({
  selector: 'app-edit-product-dialog',
  imports: [DialogModule, FormsModule],
  templateUrl: './edit-product-dialog.html',
  styleUrl: './edit-product-dialog.scss'
})
export class EditProductDialog {
  private readonly productsService = inject(ProductsService);
  @Input() product: Product | null = null;
  @Output() readonly saved = new EventEmitter<Product | null>();
  @Output() readonly cancelled = new EventEmitter<void>();
  visible = true;
  saving = false;
  error: string | null = null;
  form: CreateEditProduct = { description: '', price: null, stock: 0, allowNegativeStock: false };

  ngOnInit(): void {
    if (this.product) {
      this.form = { description: this.product.description, price: this.product.price, stock: this.product.stock, allowNegativeStock: this.product.allowNegativeStock };
    }
  }

  save(): void {
    if (this.saving || !this.form.description.trim() || this.form.stock < 0) return;
    this.saving = true;
    this.error = null;
    const updated = { ...this.form, description: this.form.description.trim() };
    const request = this.product
      ? this.productsService.update(this.product.id, updated)
      : this.productsService.create(updated);
    request.subscribe({
      next: () => {
        this.saved.emit(this.product ? { ...this.product, ...updated, lastUpdateUTC: new Date().toISOString() } : null);
        this.visible = false;
      },
      error: () => { this.saving = false; this.error = 'Could not save product. Please try again.'; }
    });
  }
}
