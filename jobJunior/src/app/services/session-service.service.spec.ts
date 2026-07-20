import { TestBed } from '@angular/core/testing';

import { EssionServiceService } from './session-service.service';

describe('EssionServiceService', () => {
  let service: EssionServiceService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(EssionServiceService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
