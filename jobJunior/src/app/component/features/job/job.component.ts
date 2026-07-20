import { CommonModule } from '@angular/common';
import { Component, inject, Input, input    } from '@angular/core';
import { JobService } from '../../../services/job.service';
import { Job } from '../../../models/job';

@Component({
  selector: 'app-job',
  imports: [CommonModule],
  templateUrl: './job.component.html',
  styleUrl: './job.component.css'
})
export class JobComponent {
  showDetails = false;
  @Input() jobData!: Job;
  
  toggleDetails() {
    this.showDetails = !this.showDetails;
  }

  applyForJob() {
    // Implement the logic to apply for the job, e.g., open a modal or redirect to an application page.
    console.log(`Applying for job: ${this.jobData.title}`);
    
  }
} 


