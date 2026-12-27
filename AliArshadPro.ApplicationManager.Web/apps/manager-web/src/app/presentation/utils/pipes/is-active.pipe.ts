import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'isActive',
})
export class IsActivePipe implements PipeTransform {
  transform(value: boolean): string {
    switch (value) {
      case true:
        return 'Yes';
      case false:
        return 'No';
      default:
        return 'No';
    }
  }
}
