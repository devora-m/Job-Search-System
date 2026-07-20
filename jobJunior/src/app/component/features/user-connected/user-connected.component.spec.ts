import { ComponentFixture, TestBed } from '@angular/core/testing';

import { UserConnectedComponent } from './user-connected.component';

describe('UserConnectedComponent', () => {
  let component: UserConnectedComponent;
  let fixture: ComponentFixture<UserConnectedComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [UserConnectedComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(UserConnectedComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
