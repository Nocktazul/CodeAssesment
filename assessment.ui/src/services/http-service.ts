import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { OperationResult } from '../models/operation-result';

@Injectable({ providedIn: 'root' })
export abstract class HttpService<TData, TCreateEditData> {
    protected readonly http = inject(HttpClient);
    protected apiUrl = '/api';

    constructor(apiEndpoint: string) {
        this.apiUrl += `/${apiEndpoint}`;
    }

    get(): Observable<TData[]> {
        return this.http.get<TData[]>(this.apiUrl);
    }

    getById(id: number): Observable<OperationResult<TData>> {
        return this.http.get<OperationResult<TData>>(`${this.apiUrl}/${id}`);
    }

    create(model: TCreateEditData): Observable<OperationResult> {
        return this.http.post<OperationResult>(this.apiUrl, model);
    }

    update(id: number, model: TCreateEditData): Observable<OperationResult> {
        return this.http.put<OperationResult>(`${this.apiUrl}/${id}`, model);
    }

    delete(id: number): Observable<OperationResult> {
        return this.http.delete<OperationResult>(`${this.apiUrl}/${id}`);
    }
}
