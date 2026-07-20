import { Component, inject } from '@angular/core';
import { JobComponent } from '../../features/job/job.component';
import { FiltersComponent } from '../../features/filters/filters.component';
import { Job } from '../../../models/job';
import { JobService } from '../../../services/job.service';
import { FilterSelection } from '../../../models/filterSelection';
import { SessionServiceService } from '../../../services/session-service.service';

@Component({
  selector: 'app-jobs-board',
  imports: [JobComponent, FiltersComponent],
  templateUrl: './jobs-board.component.html',
  styleUrl: './jobs-board.component.css'
})
export class JobsBoardComponent {
  jobService = inject(JobService);
  sessionService = inject(SessionServiceService);
  allJobs: Job[] = [];
  jobs: Job[] = [];

  constructor() {
    this.jobService.getAllJobs().subscribe((data) => {
      this.allJobs = data;
      this.jobs = data;
    
    if(this.sessionService.loginUser) {
       this.filterJobs({
        categoryIds: this.sessionService.currentUser!.userSettings
          .filter(setting => (setting.categoryId ?? 0) > 0)
          .map(setting => setting.categoryId),
        subCategoryIds: this.sessionService.currentUser!.userSettings
          .filter(setting => (setting.categoryId ?? 0) === 0)
          .map(setting => setting.id)
      }); 
    }
  });
  }

  onSearch(filterSelection: FilterSelection) {
    this.filterJobs(filterSelection);
  }

  filterJobs(filterSelection: FilterSelection) {
     const { categoryIds, subCategoryIds } = filterSelection;

    if (!categoryIds.length && !subCategoryIds.length) {
      this.jobs = this.allJobs;
      return;
    }

    this.jobs = this.allJobs.filter(job =>
      job.jobCategories.some(jc => {
        if (subCategoryIds.length)
          return subCategoryIds.includes(jc.subCategoryId);
        return categoryIds.includes(jc.subCategory.categoryId);
      })
    );
  }
}