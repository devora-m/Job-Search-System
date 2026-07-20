import { Component, inject, Input, OnInit } from '@angular/core';
import { FormGroup, FormControl, Validators, ReactiveFormsModule, FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { SessionServiceService } from '../../../services/session-service.service';
import { Router } from '@angular/router';
import { CategoryService } from '../../../services/category.service';
import { Category } from '../../../models/category';
import { SubCategory } from '../../../models/subcategory';
import { UserProfileService } from '../../../services/user-profile.service';
import { CreateUserWithSettings } from '../../../models/create-user-with-settings';
import { UserSetting } from '../../../models/user-setting';
import { UpdateUserWithSettings } from '../../../models/update-user-with-settings';

@Component({
  selector: 'app-user-profile',
  imports: [ReactiveFormsModule, FormsModule, CommonModule],
  templateUrl: './user-profile.component.html',
  styleUrl: './user-profile.component.css'
})
export class UserProfileComponent implements OnInit {
  
  categories: Category[] = [];
  selectedCategoryIds: number[] = [];
  selectedSubCategoryIds: number[] = [];
  
  categoryService = inject(CategoryService);
  userProfileService = inject(UserProfileService);
  sessionService = inject(SessionServiceService);
  router = inject(Router);
  domainSearch = '';
  roleSearch = '';
  domainOpen = false;
  roleOpen = false;

  userProfile = new FormGroup({
    name: new FormControl('', [Validators.required, Validators.minLength(3)]),
    email: new FormControl('', [Validators.required, Validators.email]),
    password: new FormControl('', [Validators.required, Validators.minLength(6)]),
  });

  cvFile: File | null = null;

  constructor() {}

  ngOnInit(): void {
    this.loadCategories();
      if (this.sessionService.loginUser) {
    // הורד נתונים קיימים ומלא את הטופס
    this.userProfileService.getUserWithSettings(this.sessionService.currentUser!.user.id).subscribe(user => {
      this.userProfile.patchValue({
        name: user.user.name,
        email: user.user.email,
      });
      this.selectedCategoryIds = user.userSettings
        .filter(setting => (setting.categoryId ?? 0) > 0)
        .map(setting => setting.categoryId);
      this.selectedSubCategoryIds = user.userSettings
        .filter(setting => (setting.categoryId ?? 0) === 0)
        .map(setting => setting.id);
      this.cvFile = user.user.cvPath ? new File([], user.user.cvPath) : null;
      // הסר Validators.required מ-password
      this.userProfile.get('password')?.clearValidators();
      this.userProfile.get('password')?.updateValueAndValidity();
    });
  }
 
  }

  get filteredCategories(): Category[] {
    const q = this.domainSearch.toLowerCase();
    return q
      ? this.categories.filter(category => category.categoryName.toLowerCase().includes(q))
      : this.categories;
  }

  get availableSubCategories(): SubCategory[] {
    if (!this.selectedCategoryIds.length) {
      return [];
    }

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
    const q = this.roleSearch.toLowerCase();
    const available = this.availableSubCategories;
    return q ? available.filter(sub => sub.subCategoryName.toLowerCase().includes(q)) : available;
  }

  get selectedCategoryNames(): string[] {
    return this.categories
      .filter(category => this.selectedCategoryIds.includes(category.id))
      .map(category => category.categoryName);
  }

  get selectedSubCategoryNames(): string[] {
    return this.availableSubCategories
      .filter(sub => this.selectedSubCategoryIds.includes(sub.id))
      .map(sub => sub.subCategoryName);
  }

  loadCategories(): void {
    this.categoryService.getCategories().subscribe(categories => {
      this.categories = categories;
    });
  }

  onCvSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.files?.length) this.cvFile = input.files[0];
  }

  removeCv(event: MouseEvent): void {
    event.preventDefault();
    this.cvFile = null;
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

  onSubmit(): void {
    if (this.userProfile.invalid) return;
    switch (this.sessionService.loginUser ? 'update' : 'register') {
      case 'register':
        this.registerUser();
        break;
      case 'update':
        this.updateUser();
        break;
    }
  }

  registerUser(): void {
    const userSettings: UserSetting[] = this.selectedCategoryIds.map(id => ({
      id: 0, userId: 0, categoryId: id
    }));

    const dto: CreateUserWithSettings = {
      name: this.userProfile.value.name!,
      password: this.userProfile.value.password!,
      email: this.userProfile.value.email!,
      cvPath: this.cvFile?.name,
      userSettings
    };

    this.userProfileService.saveUserWithSettings(dto).subscribe({
      next: (user) => {
        console.log('User registered successfully');
        alert('User registered successfully');
        this.sessionService.loginUser = true;
        this.sessionService.currentUser = user; 
        this.router.navigate(['/jobs-board']);
      },
      error: () => {
        console.error('Error registering user');
        alert('Error registering user');
      }
    });
  }

  updateUser(): void {
    if (this.sessionService.currentUser?.user.id === undefined) {
      console.error('userId is required for update');
      return;
    }

    const userSettings: UserSetting[] = this.selectedCategoryIds.map(id => ({
      id: 0, userId: 0, categoryId: id
    }));

    const dto: UpdateUserWithSettings = {
      name: this.userProfile.value.name!,
      email: this.userProfile.value.email!,
      newPassword: this.userProfile.value.password || undefined,
      cvPath: this.cvFile?.size ? this.cvFile.name : undefined,
      userSettings
    };

    this.userProfileService.updateUserWithSettings(this.sessionService.currentUser?.user.id!, dto).subscribe({
      next: (user) => {
        console.log('User updated successfully');
        this.sessionService.currentUser = user;
        this.router.navigate(['/jobs-board']); 
        alert('User updated successfully');
      },
      error: (err) => {
        console.error('Error updating user:', err);
        alert('Error updating user');
      }
    });
  }
}
