import {
  Directive,
  inject,
  Input,
  TemplateRef,
  ViewContainerRef,
} from '@angular/core';
import { PermissionService } from './permission.service';

@Directive({ selector: '[appHasPermission]', standalone: true })
export class HasPermissionDirective {
  private readonly viewContainer = inject(ViewContainerRef);
  private readonly templateRef = inject(TemplateRef<unknown>);
  private readonly permissionService = inject(PermissionService);
  private hasView = false;

  private required: string | string[] | undefined;
  private mode: 'any' | 'all' = 'any';

  @Input()
  set appHasPermission(value: string | string[]) {
    this.required = value;
    this.updateView();
  }

  // Optional: [appHasPermissionMode]="'all' | 'any'"
  @Input()
  set appHasPermissionMode(value: 'any' | 'all') {
    this.mode = value || 'any';
    this.updateView();
  }

  private updateView() {
    let allowed = true;
    if (typeof this.required === 'string') {
      allowed = this.permissionService.has(this.required);
    } else if (Array.isArray(this.required)) {
      allowed =
        this.mode === 'all'
          ? this.permissionService.hasAll(this.required)
          : this.permissionService.hasAny(this.required);
    }

    if (allowed && !this.hasView) {
      this.viewContainer.createEmbeddedView(this.templateRef);
      this.hasView = true;
    } else if (!allowed && this.hasView) {
      this.viewContainer.clear();
      this.hasView = false;
    }
  }
}
