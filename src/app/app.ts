
import { Component, OnInit, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { Pnl } from './services/pnl-api.service';
import { FormsModule } from '@angular/forms';
import { PnlSignalRService } from './services/pnl-signalr.service';
import { inject } from '@angular/core';

@Component({
  imports: [FormsModule],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App implements OnInit {

  validatedRecords = signal<any[]>([]);
  excludedRecords = signal<any[]>([]);
  totalRecords = signal(0);
  selectedFile: File | null = null;
  uploadMessage = '';
  uploadSuccess = false;
  selectedReportType = 'Valid';
  private pnlService = inject(Pnl);
  private pnlSignalR = inject(PnlSignalRService);
  pageNumber = 1;
  pageNumber_E =1
  pageSize = 5;
  totalPages = 0;
  totalPages_E = 0;
  totalCount = 0;
  totalCount_E=0;

  ngOnInit(): void {
    this.refreshDashboard();
    this.pnlSignalR.startConnection(() => {
  this.refreshDashboard();
})
.catch(error => console.error('SignalR connection error:', error));
  }
 private refreshDashboard(): void {
     this.loadValidatedRecords();
  this.loadExcludedRecords();
  this.loadSummary();
  }
  
loadValidatedRecords(): void {
  this.pnlService
    .getValidatedRecords(this.pageNumber, this.pageSize)
    .subscribe({
      next: (data) => {
        console.log(data.pnLRecords);
        this.validatedRecords.set(data.pnLRecords ?? []);
        this.totalPages = Math.ceil(data.totalCount / this.pageSize);
        this.totalCount =data.totalCount;
      },
      error: (error) => console.error(error)
    });
}

  loadExcludedRecords(): void {
    this.pnlService
    .getExcludedRecords(this.pageNumber_E, this.pageSize)
    .subscribe({
     next: (data) => {
        console.log(data.pnLRecords);
        this.excludedRecords.set(data.pnLRecords ?? []);
        this.totalPages_E = Math.ceil(data.totalCount / this.pageSize);
        this.totalCount_E =data.totalCount;
      },
      error: (error) => console.error(error)
    });
  }


  loadSummary(): void {
    this.pnlService.getSummary().subscribe({
      next: (data) => this.totalRecords.set(data.totalRecords),
      error: (error) => console.error('Summary API Error:', error)
    });
  }

  onFileSelected(event: Event): void {
  const input = event.target as HTMLInputElement;

  if (input.files && input.files.length > 0) {
    this.selectedFile = input.files[0];
    this.uploadMessage = '';
  }
}

uploadCsv(): void {
  if (!this.selectedFile) {
    return;
  }

  this.pnlService.uploadCsv(this.selectedFile).subscribe({
    next: (response) => {
  this.uploadSuccess = true;
  this.uploadMessage = response.message;

  this.selectedFile = null;

  this.refreshDashboard();
},
    error: (error) => {
  this.uploadSuccess = false;
  this.uploadMessage = 'CSV upload failed';
  console.error(error);
}
  });
}


downloadReport(reportType: string): void {
  this.pnlService.downloadPnLReport(reportType).subscribe({
    next: (blob) => {
      const url = window.URL.createObjectURL(blob);

      const link = document.createElement('a');
      link.href = url;
      link.download = `${reportType}PnLReport.csv`;
      link.click();

      window.URL.revokeObjectURL(url);
    },
    error: (error) => {
      console.error('Report download failed:', error);
    }
  });
}

nextPage(): void {
  if (this.pageNumber < this.totalPages) {
    this.pageNumber++;
    this.loadValidatedRecords();
  }
}

previousPage(): void {
  if (this.pageNumber > 1) {
    this.pageNumber--;
    this.loadValidatedRecords();
  }
}

nextPage_E(): void {
  if (this.pageNumber_E < this.totalPages_E) {
    this.pageNumber_E++;
    this.loadExcludedRecords();
  }
}

previousPage_E(): void {
  if (this.pageNumber_E > 1) {
    this.pageNumber_E--;
    this.loadExcludedRecords();
  }
}


}
