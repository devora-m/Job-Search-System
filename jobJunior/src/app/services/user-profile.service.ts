
import { inject, Injectable } from '@angular/core';
import { environment } from '../../environments/environment';
import { Observable } from 'rxjs/internal/Observable';
import { HttpClient } from '@angular/common/http';
import { User } from '../models/User';
import { UserWithSettings } from '../models/user-with-settings';
import { CreateUserWithSettings } from '../models/create-user-with-settings';
import { UpdateUserWithSettings } from '../models/update-user-with-settings';

@Injectable({
  providedIn: 'root'
})
export class UserProfileService {
  apiUrl = environment.apiUrl + '/users'

  private http = inject(HttpClient);
  
  getUserById(id: number): Observable<UserWithSettings> {
    return this.http.get<UserWithSettings>(this.apiUrl + `/${id}`);
  }

  updateUser(user: User): Observable<User> {
    return this.http.put<User>(this.apiUrl + `/${user.id}`, user);
  }

  updateUserSettings(userId: number, userSettings: any[]): Observable<any> {
    return this.http.put<any>(this.apiUrl + `/${userId}/settings`, userSettings);
  }

  saveUserWithSettings(dto: CreateUserWithSettings): Observable<UserWithSettings> {
    return this.http.post<UserWithSettings>(this.apiUrl, dto);
  }

  updateUserWithSettings(id: number, dto: UpdateUserWithSettings): Observable<UserWithSettings> {
    return this.http.put<UserWithSettings>(`${this.apiUrl}/${id}`, dto);
  }

  getUserWithSettings(id: number): Observable<UserWithSettings> {
    return this.http.get<UserWithSettings>(`${this.apiUrl}/${id}`);
  }

  uploadCv(userId: number, file: File): Observable<{ cvPath: string }> {
    const formData = new FormData();
    formData.append('file', file);
    return this.http.post<{ cvPath: string }>(`${this.apiUrl}/${userId}/cv`, formData);
  }
  constructor() { }
}

