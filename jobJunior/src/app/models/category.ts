import { SubCategory } from './subcategory';

export interface Category {
  id: number;
  categoryName: string;
  subCategories?: SubCategory[];
}
