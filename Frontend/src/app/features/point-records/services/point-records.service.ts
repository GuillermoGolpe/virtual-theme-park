import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';
import { PointRecordResponse } from '../models/records.model';

@Injectable({
  providedIn: 'root'
})
export class RecordService {
  http = inject(HttpClient);
  private apiUrl = environment.apiUrl;

  constructor() { }

  getRecords(): Observable<PointRecordResponse[]> {
    return this.http.get<PointRecordResponse[]>(`${this.apiUrl}/records`);
  }
}

