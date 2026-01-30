import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, of } from 'rxjs';
import { catchError } from 'rxjs/operators';

/** 後端 API 位址（與 launchSettings 一致） */
const API_BASE = 'http://127.0.0.1:5000';

export interface LotSummary {
  id: number;
  lotId: string;
  productId: number;
  productName: string;
  waferCount: number;
  createdAt: string;
}

export interface ProductSummary {
  id: number;
  name: string;
  partNumber: string | null;
  lotCount: number;
}

export interface WaferSummary {
  id: number;
  waferId: string;
  waferIndex: number;
  lotId: number;
  testSuiteCount: number;
  dieCount: number;
}

export interface TestSuiteSummary {
  id: number;
  name: string;
  sequence: number;
  testItemCount: number;
}

export interface StdfImportResult {
  lotId: number;
  waferCount: number;
  dieCount: number;
  testSuiteCount: number;
  testItemCount: number;
  testItemResultCount: number;
  errors: string[];
}

export interface CompanySummary {
  id: number;
  name: string;
  code: string | null;
  productCount: number;
}

export interface TestItemSummary {
  id: number;
  testSuiteId: number;
  testNumber: number;
  name: string;
  units: string | null;
  lowLimit: number | null;
  highLimit: number | null;
}

export interface YieldAnalysis {
  scope: string;
  id: number;
  total: number;
  pass: number;
  fail: number;
  yieldPct: number;
}

export interface TestItemStats {
  testItemId: number;
  testItemName: string | null;
  waferId: number | null;
  sampleCount: number;
  passCount: number;
  failCount: number;
  mean: number;
  stdDev: number;
  min: number;
  max: number;
  lowLimit: number | null;
  highLimit: number | null;
}

export interface WaferToWaferPoint {
  waferId: number;
  waferIndex: number;
  waferIdName: string;
  sampleCount: number;
  mean: number;
  stdDev: number;
  min: number;
  max: number;
}

@Injectable({ providedIn: 'root' })
export class ApiService {
  constructor(private http: HttpClient) {}

  private url(path: string): string {
    return `${API_BASE}${path.startsWith('/') ? path : '/' + path}`;
  }

  getLots(): Observable<LotSummary[]> {
    return this.http.get<LotSummary[]>(this.url('/api/lots')).pipe(
      catchError(() => of([]))
    );
  }

  getProducts(): Observable<ProductSummary[]> {
    return this.http.get<ProductSummary[]>(this.url('/api/products')).pipe(
      catchError(() => of([]))
    );
  }

  getWafersByLot(lotId: number): Observable<WaferSummary[]> {
    return this.http.get<WaferSummary[]>(this.url('/api/wafers'), {
      params: new HttpParams().set('lotId', lotId.toString())
    }).pipe(
      catchError(() => of([]))
    );
  }

  getTestSuitesByWafer(waferId: number): Observable<TestSuiteSummary[]> {
    return this.http.get<TestSuiteSummary[]>(this.url('/api/testsuites'), {
      params: new HttpParams().set('waferId', waferId.toString())
    }).pipe(
      catchError(() => of([]))
    );
  }

  getCompanies(): Observable<CompanySummary[]> {
    return this.http.get<CompanySummary[]>(this.url('/api/companies')).pipe(
      catchError(() => of([]))
    );
  }

  getTestItems(suiteId: number, page = 1, pageSize = 100): Observable<{ items: TestItemSummary[]; totalCount: number }> {
    return this.http.get<{ items: TestItemSummary[]; totalCount: number }>(
      this.url(`/api/testsuites/${suiteId}/testitems`),
      { params: new HttpParams().set('page', page.toString()).set('pageSize', pageSize.toString()) }
    ).pipe(
      catchError(() => of({ items: [], totalCount: 0 }))
    );
  }

  getYield(waferId?: number, testSuiteId?: number): Observable<YieldAnalysis | null> {
    let params = new HttpParams();
    if (waferId != null) params = params.set('waferId', waferId.toString());
    if (testSuiteId != null) params = params.set('testSuiteId', testSuiteId.toString());
    return this.http.get<YieldAnalysis>(this.url('/api/analysis/yield'), { params }).pipe(
      catchError(() => of(null))
    );
  }

  getTestItemStats(testItemId: number, waferId?: number): Observable<TestItemStats | null> {
    let params = new HttpParams().set('testItemId', testItemId.toString());
    if (waferId != null) params = params.set('waferId', waferId.toString());
    return this.http.get<TestItemStats>(this.url('/api/analysis/testitem-stats'), { params }).pipe(
      catchError(() => of(null))
    );
  }

  getWaferToWafer(lotId: number, testItemId: number): Observable<WaferToWaferPoint[]> {
    return this.http.get<WaferToWaferPoint[]>(this.url('/api/analysis/wafer-to-wafer'), {
      params: new HttpParams().set('lotId', lotId.toString()).set('testItemId', testItemId.toString())
    }).pipe(
      catchError(() => of([]))
    );
  }

  uploadStdf(file: File, productId?: number): Observable<StdfImportResult> {
    const form = new FormData();
    form.append('file', file);
    let params = new HttpParams();
    if (productId != null) {
      params = params.set('productId', productId.toString());
    }
    return this.http.post<StdfImportResult>(this.url('/api/import/stdf'), form, {
      params: params.keys().length ? params : undefined
    });
  }
}
