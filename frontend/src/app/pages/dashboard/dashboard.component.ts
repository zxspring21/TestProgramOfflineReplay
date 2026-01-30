import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import {
  ApiService,
  LotSummary,
  ProductSummary,
  WaferSummary,
  TestSuiteSummary,
  TestItemSummary,
  CompanySummary,
  YieldAnalysis,
  TestItemStats,
  WaferToWaferPoint,
  StdfImportResult
} from '../../core/api.service';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.css']
})
export class DashboardComponent implements OnInit {
  lots: LotSummary[] = [];
  products: ProductSummary[] = [];
  companies: CompanySummary[] = [];
  expandedLotId: number | null = null;
  wafersByLot: Map<number, WaferSummary[]> = new Map();
  expandedWaferId: number | null = null;
  testSuitesByWafer: Map<number, TestSuiteSummary[]> = new Map();
  expandedSuiteId: number | null = null;
  testItemsBySuite: Map<number, TestItemSummary[]> = new Map();

  selectedProductId: number | null = null;
  selectedFile: File | null = null;
  uploadMessage = '';
  uploadError = '';
  loading = false;

  yieldResult: YieldAnalysis | null = null;
  testItemStatsResult: TestItemStats | null = null;
  waferToWaferResult: WaferToWaferPoint[] = [];

  constructor(private api: ApiService) {}

  ngOnInit(): void {
    this.loadLots();
    this.loadProducts();
    this.loadCompanies();
  }

  loadCompanies(): void {
    this.api.getCompanies().subscribe((list) => {
      this.companies = list;
    });
  }

  loadLots(): void {
    this.api.getLots().subscribe((list) => {
      this.lots = list;
    });
  }

  loadProducts(): void {
    this.api.getProducts().subscribe((list) => {
      this.products = list;
    });
  }

  toggleLot(lotId: number): void {
    if (this.expandedLotId === lotId) {
      this.expandedLotId = null;
      return;
    }
    this.expandedLotId = lotId;
    if (!this.wafersByLot.has(lotId)) {
      this.api.getWafersByLot(lotId).subscribe((wafers) => {
        this.wafersByLot.set(lotId, wafers);
      });
    }
  }

  toggleWafer(waferId: number): void {
    if (this.expandedWaferId === waferId) {
      this.expandedWaferId = null;
      this.expandedSuiteId = null;
      return;
    }
    this.expandedWaferId = waferId;
    this.expandedSuiteId = null;
    if (!this.testSuitesByWafer.has(waferId)) {
      this.api.getTestSuitesByWafer(waferId).subscribe((suites) => {
        this.testSuitesByWafer.set(waferId, suites);
      });
    }
  }

  toggleSuite(suiteId: number): void {
    if (this.expandedSuiteId === suiteId) {
      this.expandedSuiteId = null;
      return;
    }
    this.expandedSuiteId = suiteId;
    if (!this.testItemsBySuite.has(suiteId)) {
      this.api.getTestItems(suiteId).subscribe((r) => {
        this.testItemsBySuite.set(suiteId, r.items);
      });
    }
  }

  onFileChange(event: Event): void {
    const input = event.target as HTMLInputElement;
    this.selectedFile = input.files?.[0] ?? null;
    this.uploadMessage = '';
    this.uploadError = '';
  }

  uploadStdf(): void {
    if (!this.selectedFile) {
      this.uploadError = '請選擇 STDF 檔案';
      return;
    }
    this.loading = true;
    this.uploadMessage = '';
    this.uploadError = '';
    const productId = this.selectedProductId ?? undefined;
    this.api.uploadStdf(this.selectedFile, productId).subscribe({
      next: (result: StdfImportResult) => {
        this.loading = false;
        const success = result.lotId > 0;
        if (success) {
          this.uploadMessage = `匯入成功：Lot #${result.lotId}，${result.waferCount} 片 Wafer，${result.dieCount} Dies，${result.testSuiteCount} TestSuites。`;
          if (result.errors?.length) {
            this.uploadMessage += ' （註：' + result.errors.join('；') + '）';
          }
          this.uploadError = '';
          this.loadLots();
          this.loadProducts();
          this.selectedFile = null;
          (document.querySelector('input[type="file"]') as HTMLInputElement).value = '';
        } else {
          this.uploadError = result.errors?.length ? result.errors.join('；') : '匯入失敗';
        }
      },
      error: (err) => {
        this.loading = false;
        const msg = err.error?.errors?.join('；') || err.error?.detail || err.message || '上傳失敗';
        this.uploadError = msg;
      }
    });
  }

  getWafers(lotId: number): WaferSummary[] {
    return this.wafersByLot.get(lotId) ?? [];
  }

  getTestSuites(waferId: number): TestSuiteSummary[] {
    return this.testSuitesByWafer.get(waferId) ?? [];
  }

  getTestItems(suiteId: number): TestItemSummary[] {
    return this.testItemsBySuite.get(suiteId) ?? [];
  }

  runYieldByWafer(waferId: number): void {
    this.waferToWaferResult = [];
    this.testItemStatsResult = null;
    this.api.getYield(waferId, undefined).subscribe((r) => {
      this.yieldResult = r ?? null;
    });
  }

  runYieldBySuite(testSuiteId: number): void {
    this.waferToWaferResult = [];
    this.testItemStatsResult = null;
    this.api.getYield(undefined, testSuiteId).subscribe((r) => {
      this.yieldResult = r ?? null;
    });
  }

  runTestItemStats(item: TestItemSummary, waferId: number): void {
    this.yieldResult = null;
    this.waferToWaferResult = [];
    this.api.getTestItemStats(item.id, waferId).subscribe((r) => {
      this.testItemStatsResult = r ?? null;
    });
  }

  runWaferToWafer(lotId: number, testItemId: number): void {
    this.yieldResult = null;
    this.testItemStatsResult = null;
    this.api.getWaferToWafer(lotId, testItemId).subscribe((list) => {
      this.waferToWaferResult = list;
    });
  }
}
