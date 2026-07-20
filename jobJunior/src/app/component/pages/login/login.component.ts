import { Component, inject } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { LoginService } from '../../../services/login.service';
import { SessionServiceService } from '../../../services/session-service.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [ReactiveFormsModule],
  templateUrl: './login.component.html',
  styleUrl: './login.component.css'
})
export class LoginComponent {
  loginService = inject(LoginService);
  sessionService = inject(SessionServiceService);
  router = inject(Router);
login = new FormGroup({
  name: new FormControl('', [Validators.required, Validators.minLength(3)]),
  password: new FormControl('' ,[Validators.required, Validators.minLength(6)]),
  email: new FormControl('', [Validators.required, Validators.email])
});

onSubmit() {
  this.loginService.login({
    password: this.login.get('password')?.value ?? '',
    email: this.login.get('email')?.value ?? ''
  }).subscribe({
    next: (next) => {
      console.log('Login successful', next);
      this.sessionService.loginUser = true;
      this.sessionService.currentUser = next;
      this.router.navigate(['/jobs-board']);
    },
    error: (error) => {
      console.error('Login failed', error);
    }
});
}

}