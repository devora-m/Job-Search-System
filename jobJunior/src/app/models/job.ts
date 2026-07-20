import { Employer } from './employer';
import { JobCategory } from './job-category';

export enum JobStatus {
  Draft = 'Draft',
  Open = 'Open',
  Closed = 'Closed'
}

export interface Job {
  id: number;
  employerId: number;
  title: string;
  description: string;
  uploadDate: string | Date;
  additionalDescription?: string;
  status: JobStatus;
  employer: Employer;
  jobCategories: JobCategory[];
}
