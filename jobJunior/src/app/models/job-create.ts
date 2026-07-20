import { JobStatus } from './job';

export interface JobCreate {
  employerId: number;
  title: string;
  description: string;
  additionalDescription?: string;
  status: JobStatus;
  subCategoryIds: number[];
}
