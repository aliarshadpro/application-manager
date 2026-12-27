import {
  Component,
  computed,
  input,
  OnInit,
  ChangeDetectionStrategy,
  effect,
} from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  FormControl,
  ReactiveFormsModule,
  ValidationErrors,
} from '@angular/forms';
import { Checkbox } from 'primeng/checkbox';
import { Message } from 'primeng/message';
import { createDispatchMap, createSelectMap } from '@ngxs/store';
import { GetRolesLookup, LookupState } from '../../state/lookup';

@Component({
  changeDetection: ChangeDetectionStrategy.OnPush,
  selector: 'app-role-checkbox-selector',
  imports: [CommonModule, ReactiveFormsModule, Checkbox, Message],
  templateUrl: './role-checkbox-selector.component.html',
  styles: `
    :host {
      display: block;
    }
  `,
})
export class RoleCheckboxSelectorComponent implements OnInit {
  // Inputs
  control = input.required<FormControl<string[]>>();
  label = input<string>('Roles');
  disabled = input<boolean>(false);
  showValidationErrors = input<boolean>(true);
  styleClass = input<string | null>(null);

  // State selectors
  selectors = createSelectMap({
    roles: LookupState.roles,
    loading: LookupState.loading,
  });

  // Actions
  actions = createDispatchMap({
    getRoles: GetRolesLookup,
  });

  // Computed properties
  isControlInvalid = computed(() => {
    const control = this.control();
    return control.invalid && control.touched;
  });

  validationErrors = computed((): ValidationErrors | null => {
    const control = this.control();
    if (!control.invalid || !control.touched) {
      return null;
    }
    return control.errors;
  });

  private readonly syncDisabled = effect(() => {
    const control = this.control();
    const shouldDisable = this.disabled();

    if (shouldDisable && !control.disabled) {
      control.disable({ emitEvent: false });
    } else if (!shouldDisable && control.disabled) {
      control.enable({ emitEvent: false });
    }
  });

  ngOnInit() {
    // Load roles when component initializes
    this.actions.getRoles();
  }

  generateCheckboxId(roleName: string, index: number): string {
    return `role-${roleName.replace(/\s+/g, '-').toLowerCase()}-${index + 1}`;
  }
}
