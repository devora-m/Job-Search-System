import { Component, OnInit, Output, EventEmitter, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { CategoryService } from '../../../services/category.service';
import { Category } from '../../../models/category';
import { SubCategory } from '../../../models/subcategory';
import { FilterSelection } from '../../../models/filterSelection';

@Component({
  selector: 'app-filters',
  imports: [CommonModule],
  templateUrl: './filters.component.html',
  styleUrl: './filters.component.css'
})
export class FiltersComponent implements OnInit {
  categories: Category[] = [];
  selectedCategoryIds: number[] = [];
  selectedSubCategoryIds: number[] = [];
  isLoadingCategories = false;
  categoriesLoadError = false;
  categoryService = inject(CategoryService);
  
  ngOnInit(): void {
    this.loadCategories();
  }

  get filteredCategories(): Category[] {
    return this.categories;
  }

  get selectedCategoryNames(): string[] {
    return this.categories
      .filter(category => this.selectedCategoryIds.includes(category.id))
      .map(category => category.categoryName);
  }

  get availableSubCategories(): SubCategory[] {
    return Array.from(
      new Map(
        this.categories
          .filter(category => this.selectedCategoryIds.includes(category.id))
          .flatMap(category => category.subCategories ?? [])
          .map(sub => [sub.id, sub])
      ).values()
    );
  }

  get filteredSubCategories(): SubCategory[] {
    return this.availableSubCategories;
  }

  get selectedSubCategoryNames(): string[] {
    return this.availableSubCategories
      .filter(sub => this.selectedSubCategoryIds.includes(sub.id))
      .map(sub => sub.subCategoryName);
  }

  get hasNoCategories(): boolean {
    return !this.isLoadingCategories && !this.categories.length;
  }
  @Output() search = new EventEmitter<FilterSelection>();
  SearchClick(): void {
    this.search.emit({
      categoryIds: this.selectedCategoryIds,
      subCategoryIds: this.selectedSubCategoryIds
    });
  }
  loadCategories(): void {
    this.isLoadingCategories = true;
    this.categoriesLoadError = false;

    this.categoryService.getCategories().subscribe({
      next: categories => {
        this.categories = categories;
      },
      error: error => {
        console.error('Failed to load categories', error);
        this.categories = [];
        this.categoriesLoadError = true;
      },
      complete: () => {
        this.isLoadingCategories = false;
      }
    });
  }

  toggleDomain(categoryId: number): void {
    const index = this.selectedCategoryIds.indexOf(categoryId);
    if (index === -1) {
      this.selectedCategoryIds.push(categoryId);
    } else {
      this.selectedCategoryIds.splice(index, 1);
    }
    this.selectedSubCategoryIds = this.selectedSubCategoryIds.filter(id =>
      this.availableSubCategories.some(sub => sub.id === id)
    );
  }

  toggleSubCategory(subCategoryId: number): void {
    const index = this.selectedSubCategoryIds.indexOf(subCategoryId);
    if (index === -1) {
      this.selectedSubCategoryIds.push(subCategoryId);
    } else {
      this.selectedSubCategoryIds.splice(index, 1);
    }
  }

  clearDomains(): void {
    this.selectedCategoryIds = [];
    this.selectedSubCategoryIds = [];
  }

  clearRoles(): void {
    this.selectedSubCategoryIds = [];
  }

}
