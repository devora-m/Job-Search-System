import { inject, Injectable } from '@angular/core';
import { environment } from '../../environments/environment.prod';
import { HttpClient } from '@angular/common/http';
import { UserWithSettings } from '../models/user-with-settings';
import { Observable } from 'rxjs';
import { LoginRequest } from '../models/login-request';

@Injectable({
  providedIn: 'root'
})
export class LoginService {
   apiUrl = `${environment.apiUrl}/users/login`;
   http = inject(HttpClient);

  login(loginData:LoginRequest): Observable<UserWithSettings> {
    return this.http.post<UserWithSettings>(this.apiUrl, loginData);
  }


}
