import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { environment } from '../../environments/environment';
import { Observable } from 'rxjs/internal/Observable';
import { Job } from '../models/job';

@Injectable({
  providedIn: 'root'
})
export class JobService {
  apiUrl = `${environment.apiUrl}/jobs`;
  http = inject(HttpClient);
  getAllJobs():Observable<Job[]> {
    return this.http.get<Job[]>(this.apiUrl);
  }
  constructor() { }
}
