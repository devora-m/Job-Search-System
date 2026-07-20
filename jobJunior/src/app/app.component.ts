import { Component, inject } from '@angular/core';
import { RouterLink, RouterOutlet } from '@angular/router';
import { LoginComponent } from './component/pages/login/login.component';
import { UserProfileComponent } from './component/pages/user-profile/user-profile.component';
import { JobComponent } from './component/features/job/job.component';
import { JobsBoardComponent } from './component/pages/jobs-board/jobs-board.component';
import { FiltersComponent } from './component/features/filters/filters.component';
import { AuthButtonsComponent } from './component/features/auth-buttons/auth-buttons.component';
import { UserConnectedComponent } from './component/features/user-connected/user-connected.component';
import { SessionServiceService } from './services/session-service.service';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, CommonModule, RouterLink, LoginComponent, UserProfileComponent, JobComponent, JobsBoardComponent, FiltersComponent, AuthButtonsComponent, UserConnectedComponent],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css'
})
export class AppComponent {
  title = 'JobJunior';
  sessionService = inject(SessionServiceService);
}
