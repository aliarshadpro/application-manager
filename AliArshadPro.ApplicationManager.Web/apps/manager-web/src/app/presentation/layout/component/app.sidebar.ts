import { Component, ElementRef, ChangeDetectionStrategy, inject } from '@angular/core';
import { AppMenu } from './app.menu';

@Component({
  changeDetection: ChangeDetectionStrategy.OnPush,
  selector: 'app-sidebar',
  standalone: true,
  imports: [AppMenu],
  template: ` <div class="layout-sidebar">
    <app-menu></app-menu>
  </div>`,
})
export class AppSidebar {
  public readonly el = inject(ElementRef);
}
