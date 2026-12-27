import { Pipe, PipeTransform } from '@angular/core';

// Maps a boolean active status to a PrimeNG Tag severity
// true -> 'success', false/others -> 'danger'
@Pipe({
  name: 'statusSeverity',
})
export class StatusSeverityPipe implements PipeTransform {
  transform(
    value: boolean | null | undefined
  ):
    | 'success'
    | 'secondary'
    | 'info'
    | 'warn'
    | 'danger'
    | 'contrast'
    | undefined {
    return value ? 'success' : 'danger';
  }
}
