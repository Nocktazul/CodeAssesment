import { HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateEditProduct } from '../models/create-edit-product';
import { OperationResult } from '../models/operation-result';
import { Product } from '../models/product';
import { HttpService } from './http-service';

@Injectable({ providedIn: 'root' })
export class ProductsService extends HttpService<Product, CreateEditProduct> {

  constructor() {
    super('products');
  }

  search(name: string): Observable<Product[]> {
    const params = new HttpParams().set('name', name);
    return this.http.get<Product[]>(`${this.apiUrl}/search`, { params });
  }

  getProductsByStockLevel(min: number, max: number): Observable<Product[]> {
    const params = new HttpParams().set('min', min).set('max', max);
    return this.http.get<Product[]>(`${this.apiUrl}/stock-level`, { params });
  }

  decrementStock(id: number, quantity: number): Observable<OperationResult> {
    return this.http.post<OperationResult>(`${this.apiUrl}/${id}/decrement-stock/${quantity}`, null);
  }

  addToStock(id: number, quantity: number): Observable<OperationResult> {
    return this.http.post<OperationResult>(`${this.apiUrl}/${id}/add-to-stock/${quantity}`, null);
  }
}
