import { SubCategory } from './subcategory';

export interface JobCategory {
  jobId: number;
  subCategoryId: number;
  subCategory: SubCategory;
}
