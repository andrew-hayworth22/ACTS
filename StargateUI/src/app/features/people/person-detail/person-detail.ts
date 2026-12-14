import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { DatePipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { rxResource } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { PeopleService } from '../../../core/api/people.service';
import { StatusBadge } from '../../../shared/status-badge';
import { statusOf } from '../../../shared/person-status';
import { formatDuration } from '../../../shared/duration';

@Component({
  selector: 'app-person-detail',
  imports: [DatePipe, RouterLink, StatusBadge],
  templateUrl: './person-detail.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PersonDetail {
  private readonly peopleService = inject(PeopleService);

  /** Bound from the `:name` route parameter via withComponentInputBinding(). */
  readonly name = input.required<string>();

  protected readonly details = rxResource({
    params: () => this.name(),
    stream: ({ params: name }) => this.peopleService.getDuties(name),
  });

  protected readonly person = computed(() => (this.details.hasValue() ? this.details.value().person : null));

  protected readonly status = computed(() => {
    const person = this.person();
    return person ? statusOf(person) : 'none';
  });

  protected readonly duties = computed(() =>
    (this.details.hasValue() ? this.details.value().astronautDuties : []).map(duty => {
      const retired = duty.title.trim().toUpperCase() === 'RETIRED';
      return {
        ...duty,
        retired,
        current: duty.endDate === null && !retired,
        duration: formatDuration(duty.startDate, duty.endDate),
      };
    }),
  );

  protected readonly notFound = computed(() => {
    const error = this.details.error();
    return error instanceof HttpErrorResponse && error.status === 404;
  });
}
