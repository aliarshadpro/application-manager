import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideStore } from '@ngxs/store';
import { EMPTY } from 'rxjs';
import {
  CreateTenantUseCase,
  DeleteTenantUseCase,
  GetTenantsUseCase,
  GetTenantUseCase,
  UpdateTenantUseCase,
} from '../../core/usecases/tenants';
import { GetUserProfileUseCase } from '../../core/usecases/users';
import { GlobalState } from '../state/global';
import { TenantState } from '../state/tenant';
import { MessageService } from 'primeng/api';
import { TenantsComponent } from './tenants.component';

describe('TenantsComponent', () => {
  let component: TenantsComponent;
  let fixture: ComponentFixture<TenantsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TenantsComponent],
      providers: [
        provideStore([GlobalState, TenantState]),
        // Use cases emit nothing, so the state keeps its defaults
        ...[
          GetTenantsUseCase,
          GetTenantUseCase,
          CreateTenantUseCase,
          UpdateTenantUseCase,
          DeleteTenantUseCase,
          GetUserProfileUseCase,
        ].map((useCase) => ({
          provide: useCase,
          useValue: { execute: () => EMPTY },
        })),
        provideRouter([]),
        MessageService,
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(TenantsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
