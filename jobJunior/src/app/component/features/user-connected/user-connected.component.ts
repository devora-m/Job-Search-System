import { Component, inject } from '@angular/core';
import { SessionServiceService } from '../../../services/session-service.service';

@Component({
  selector: 'app-user-connected',
  imports: [],
  templateUrl: './user-connected.component.html',
  styleUrl: './user-connected.component.css'
})
export class UserConnectedComponent {

  sessionService = inject(SessionServiceService);
  userName = this.sessionService.currentUser?.user.name ?? '';
}
