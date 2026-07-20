import { Component, inject } from '@angular/core';
import { Router } from '@angular/router';
import { SessionServiceService } from '../../../services/session-service.service';
import { CommonModule } from '@angular/common';


@Component({
  selector: 'app-auth-buttons',
  imports: [CommonModule],
  templateUrl: './auth-buttons.component.html',
  styleUrl: './auth-buttons.component.css'
})
export class AuthButtonsComponent {
  router = inject(Router);
  sessionService = inject(SessionServiceService);
  

  loginClick() {
    this.router.navigate(['/login']);
  }

  registerClick() {
    this.router.navigate(['/register']);
  }
  
  logoutClick() {
    // Clear session data and navigate to login page
    this.sessionService.loginUser = false;
    this.sessionService.currentUser = null;
    this.router.navigate(['/jobs-board']);
  }
}
