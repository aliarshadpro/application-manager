import { Component, ChangeDetectionStrategy } from '@angular/core';

@Component({
  changeDetection: ChangeDetectionStrategy.OnPush,
  selector: 'app-dashboard',
  imports: [],
  template: `
    <div class="grid grid-cols-12 gap-8">
      <!--<app-stats-widget class="contents" />-->
      <div class="col-span-12 xl:col-span-6">
        <!--<app-best-selling-widget />-->
      </div>
      <div class="col-span-12 xl:col-span-6">
        <!--<app-notifications-widget />-->
      </div>
    </div>
  `,
})
export class Dashboard {}
