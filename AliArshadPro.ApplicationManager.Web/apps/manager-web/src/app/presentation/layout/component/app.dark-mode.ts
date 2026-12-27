import { Component, ChangeDetectionStrategy } from '@angular/core';
import { RouterModule } from '@angular/router';
import { CommonModule } from '@angular/common';
import { StyleClassModule } from 'primeng/styleclass';
import { GlobalState, ToggleDarkMode } from '../../state/global';
import { createDispatchMap, createSelectMap } from '@ngxs/store';

@Component({
  changeDetection: ChangeDetectionStrategy.OnPush,
  selector: 'app-dark-mode',
  standalone: true,
  imports: [RouterModule, CommonModule, StyleClassModule],
  template: ` <button
    type="button"
    class="layout-topbar-action"
    (click)="toggleDarkMode()"
  >
    <i
      [ngClass]="{
        pi: true,
        'pi-moon': this.selectors.isDarkTheme(),
        'pi-sun': !this.selectors.isDarkTheme()
      }"
    ></i>
  </button>`,
})
export class AppDarkMode {
  readonly selectors = createSelectMap({
    isDarkTheme: GlobalState.isDarkTheme,
  });

  readonly actions = createDispatchMap({
    toggleDarkMode: ToggleDarkMode,
  });

  toggleDarkMode() {
    this.actions.toggleDarkMode();
  }
}
