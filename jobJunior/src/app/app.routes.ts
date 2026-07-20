import { Routes } from '@angular/router';
import { JobsBoardComponent } from './component/pages/jobs-board/jobs-board.component';
import { UserProfileComponent } from './component/pages/user-profile/user-profile.component';
import { LoginComponent } from './component/pages/login/login.component';

export const routes: Routes = [
  { path: '', redirectTo: '/jobs-board', pathMatch: 'full' },
  { path: 'jobs-board', component: JobsBoardComponent },
  { path: 'register', component: UserProfileComponent },
  {path: 'login', component: LoginComponent},
  { path: '**', redirectTo: '/jobs-board' },
];
