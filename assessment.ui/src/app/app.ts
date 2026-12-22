import { Component, DestroyRef, inject, OnInit, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { MenuItem } from 'primeng/api';
import { MenuModule } from 'primeng/menu';
import { TableModule } from 'primeng/table';
import { EMPTY, Observable, Subject, forkJoin } from 'rxjs';
import { catchError, debounceTime, map, switchMap } from 'rxjs/operators';
import { Product } from '../models/product';
import { ProductsService } from '../services/products-service';
import { EditProductDialog } from './dialogs/edit-product-dialog';
import { StockAdjustDialog } from './dialogs/stock-adjust-dialog';

@Component({
  selector: 'app-root',
  imports: [TableModule, MenuModule, EditProductDialog, StockAdjustDialog],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class App implements OnInit {
  private readonly productsService = inject(ProductsService);
  private readonly destroyRef = inject(DestroyRef);

  readonly products$$ = signal<Product[]>([]);
  readonly totalProducts$$ = signal<number>(0);
  readonly loadError$$ = signal<string | null>(null);
  readonly editingProduct$$ = signal<Product | null>(null);
  readonly productDialogOpen$$ = signal(false);
  readonly stockAdjustment$$ = signal<{ product: Product; action: 'increment' | 'decrement' } | null>(null);
  protected searchTerm = '';
  protected stockMin: number | null = null;
  protected stockMax: number | null = null;
  private readonly filtersChanged$ = new Subject<void>();
  private activeMenuProduct: Product | null = null;

  protected readonly productMenuItems: MenuItem[] = [
    { label: 'Edit', icon: 'bi bi-pencil', command: () => {
      if (this.activeMenuProduct) {
        this.editingProduct$$.set(this.activeMenuProduct);
        this.productDialogOpen$$.set(true);
      }
    } },
    { label: 'Increment stock', icon: 'bi bi-plus-circle', command: () => this.openStockDialog('increment') },
    { label: 'Decrement stock', icon: 'bi bi-dash-circle', command: () => this.openStockDialog('decrement') },
    { separator: true },
    { label: 'Delete', icon: 'bi bi-trash' }
  ];

  protected toggleProductMenu(product: Product, event: Event, menu: { toggle: (event: Event) => void }): void {
    this.activeMenuProduct = product;
    menu.toggle(event);
  }

  protected openCreateProductDialog(): void {
    this.editingProduct$$.set(null);
    this.productDialogOpen$$.set(true);
  }

  protected openStockDialog(action: 'increment' | 'decrement'): void {
    if (this.activeMenuProduct) this.stockAdjustment$$.set({ product: this.activeMenuProduct, action });
  }

  protected onStockSaved(): void {
    this.stockAdjustment$$.set(null);
    this.productsService.get().pipe(takeUntilDestroyed(this.destroyRef)).subscribe(products => {
      this.products$$.set(products);
      this.totalProducts$$.set(products.length);
    });
  }

  protected onProductSaved(product: Product | null): void {
    if (product) {
      this.products$$.update(products => products.map(item => item.id === product.id ? product : item));
    } else {
      this.productsService.get().pipe(takeUntilDestroyed(this.destroyRef)).subscribe(products => {
        this.products$$.set(products);
        this.totalProducts$$.set(products.length);
      });
    }
    this.editingProduct$$.set(null);
    this.productDialogOpen$$.set(false);
  }

  ngOnInit(): void {
    this.loadProducts();
    this.filtersChanged$.pipe(
      debounceTime(250),
      switchMap(() => this.getFilteredProducts().pipe(catchError(() => {
        this.loadError$$.set('Could not search products. Check that the API is running and try again.');
        return EMPTY;
      }))),
      takeUntilDestroyed(this.destroyRef)
    ).subscribe(products => {
      this.products$$.set(products);
      this.loadError$$.set(null);
    });
  }

  protected onSearchChange(value: string): void {
    this.searchTerm = value;
    this.filtersChanged$.next();
  }

  protected onStockLevelChange(minValue: string, maxValue: string): void {
    this.stockMin = minValue === '' ? null : Number(minValue);
    this.stockMax = maxValue === '' ? null : Number(maxValue);
    this.filtersChanged$.next();
  }

  private getFilteredProducts(): Observable<Product[]> {
    const term = this.searchTerm.trim();
    const hasStockRange = this.stockMin !== null && this.stockMax !== null;
    const hasNameFilter = term.length > 0;

    if (hasNameFilter && hasStockRange) {
      return forkJoin([
        this.productsService.search(term),
        this.productsService.getProductsByStockLevel(this.stockMin!, this.stockMax!)
      ]).pipe(map(([nameMatches, stockMatches]) => {
        const stockIds = new Set(stockMatches.map(product => product.id));
        return nameMatches.filter(product => stockIds.has(product.id));
      }));
    }
    if (hasNameFilter) return this.productsService.search(term);
    if (hasStockRange) return this.productsService.getProductsByStockLevel(this.stockMin!, this.stockMax!);
    return this.productsService.get();
  }

  private loadProducts(): void {
    this.productsService.get().pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: products => {
        this.products$$.set(products);
        this.totalProducts$$.set(products.length);
      },
      error: () => this.loadError$$.set('Could not load products. Check that the API is running and try again.')
    });
  }

  protected formatPrice(price: number | null): string {
    return price === null ? '—' : new Intl.NumberFormat('en-GB', { style: 'currency', currency: 'EUR' }).format(price);
  }

  protected productInitials(description: string): string {
    return description.trim().slice(0, 2).toUpperCase();
  }

  protected stockState(stock: number): string {
    if (stock <= 0) return 'Out of stock';
    if (stock < 10) return 'Low stock';
    return 'In stock';
  }

  protected formatDate(value: string): string {
    return new Intl.DateTimeFormat('en-GB', { dateStyle: 'medium' }).format(new Date(value));
  }
}
