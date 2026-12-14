import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import { PersonStatus, STATUS_CLASS, STATUS_LABEL } from './person-status';

@Component({
  selector: 'app-status-badge',
  template: `
    <span class="inline-flex items-center rounded-full px-2 py-0.5 text-xs font-medium ring-1 ring-inset"
          [class]="classes()">{{ label() }}</span>
  `,
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class StatusBadge {
  readonly status = input.required<PersonStatus>();

  protected readonly label = computed(() => STATUS_LABEL[this.status()]);
  protected readonly classes = computed(() => STATUS_CLASS[this.status()]);
}
