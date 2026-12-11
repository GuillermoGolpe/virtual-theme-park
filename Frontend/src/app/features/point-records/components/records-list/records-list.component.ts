import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { NgbAccordionModule } from '@ng-bootstrap/ng-bootstrap';
import { HasRoleDirective } from '../../../../shared/directives/has-role.directive';
import { PointRecordResponse } from '../../models/records.model';
import { RecordService } from '../../services/point-records.service';

@Component({
  selector: 'app-records-list',
  standalone: true,
  imports: [
    CommonModule,
    HasRoleDirective,
    NgbAccordionModule,
  ],
  templateUrl: './records-list.component.html',
  styleUrl: './records-list.component.css'
})
export class RecordsListComponent implements OnInit {
  recordService = inject(RecordService) 
  records$: Observable<PointRecordResponse[]> | null = null;

  constructor() { }

  ngOnInit(): void {
    this.loadRecords();
  }

  loadRecords(): void {
    this.records$ = this.recordService.getRecords().pipe(
      tap({
        error: (err) => console.error('Error loading records:', err)
      })
    );
  }
}
