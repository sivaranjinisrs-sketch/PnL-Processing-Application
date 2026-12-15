import { TestBed } from '@angular/core/testing';
import { Pnl } from './pnl-api.service';

describe('Pnl', () => {
  let service: Pnl;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(Pnl);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
