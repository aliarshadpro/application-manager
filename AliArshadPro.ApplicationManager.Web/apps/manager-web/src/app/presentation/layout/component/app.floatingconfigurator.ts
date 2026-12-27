import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { ButtonModule } from 'primeng/button';
import { StyleClassModule } from 'primeng/styleclass';
import { AppConfigurator } from './app.configurator';
import { createSelectMap, Store } from '@ngxs/store';
import { GlobalState, ToggleDarkMode } from '../../state/global';

@Component({
  changeDetection: ChangeDetectionStrategy.OnPush,
  selector: 'app-floating-configurator',
  imports: [ButtonModule, StyleClassModule, AppConfigurator],
  template: `
    <div class="fixed flex gap-4 top-8 right-8">
      <p-button
        type="button"
        (onClick)="toggleDarkMode()"
        [rounded]="true"
        [icon]="selectors.layoutConfig().darkTheme ? 'pi pi-moon' : 'pi pi-sun'"
        severity="secondary"
      />

      <div class="relative">
        @if (selectors.layoutState().showFloatingConfigurator) {
        <p-button
          icon="pi pi-palette"
          pStyleClass="@next"
          enterFromClass="hidden"
          enterActiveClass="animate-scalein"
          leaveToClass="hidden"
          leaveActiveClass="animate-fadeout"
          [hideOnOutsideClick]="true"
          type="button"
          rounded
        />
        }
        <app-configurator />
      </div>
    </div>
  `,
})
export class AppFloatingConfigurator {
  selectors = createSelectMap({
    layoutState: GlobalState.layoutState,
    layoutConfig: GlobalState.layoutConfig,
  });
  private readonly store = inject(Store);

  toggleDarkMode() {
    this.store.dispatch(new ToggleDarkMode());
  }
}
