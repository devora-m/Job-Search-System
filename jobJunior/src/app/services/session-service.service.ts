import { Injectable } from '@angular/core';
import { UserWithSettings } from '../models/user-with-settings';

@Injectable({
  providedIn: 'root'
})
export class SessionServiceService {

 loginUser: boolean = false;
 currentUser: UserWithSettings | null = null;
 
}
