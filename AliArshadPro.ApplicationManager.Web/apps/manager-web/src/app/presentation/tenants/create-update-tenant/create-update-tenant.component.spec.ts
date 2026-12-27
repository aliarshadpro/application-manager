import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideStore } from '@ngxs/store';
import { EMPTY } from 'rxjs';
import {
  CreateTenantUseCase,
  DeleteTenantUseCase,
  GetTenantsUseCase,
  GetTenantUseCase,
  UpdateTenantUseCase,
} from '../../../core/usecases/tenants';
import { TenantState } from '../../state/tenant';
import { MessageService } from 'primeng/api';
import { DynamicDialogRef } from 'primeng/dynamicdialog';
import { CreateUpdateTenantComponent } from './create-update-tenant.component';

describe('CreateUpdateTenantComponent', () => {
  let component: CreateUpdateTenantComponent;
  let fixture: ComponentFixture<CreateUpdateTenantComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CreateUpdateTenantComponent],
      providers: [
        provideStore([TenantState]),
        // Use cases emit nothing, so the state keeps its defaults
        ...[
          GetTenantsUseCase,
          GetTenantUseCase,
          CreateTenantUseCase,
          UpdateTenantUseCase,
          DeleteTenantUseCase,
        ].map((useCase) => ({
          provide: useCase,
          useValue: { execute: () => EMPTY },
        })),
        MessageService,
        { provide: DynamicDialogRef, useValue: { close: vi.fn() } },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(CreateUpdateTenantComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
