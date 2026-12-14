import { ChangeDetectionStrategy, Component, DestroyRef, computed, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { PeopleService } from '../../../core/api/people.service';
import { Person } from '../../../core/api/models';

@Component({
  selector: 'app-people-list',
  imports: [DatePipe],
  templateUrl: './people-list.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PeopleList {
  private readonly peopleService = inject(PeopleService);
  private readonly destroyRef = inject(DestroyRef);

  protected readonly people = signal<Person[]>([]);
  protected readonly loading = signal(true);
  protected readonly error = signal<string | null>(null);

  protected readonly astronautCount = computed(
    () => this.people().filter(p => p.careerStartDate !== null).length,
  );

  constructor() {
    this.load();
  }

  protected load(): void {
    this.loading.set(true);
    this.error.set(null);

    this.peopleService
      .getPeople()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: people => {
          this.people.set(people);
          this.loading.set(false);
        },
        error: () => {
          this.error.set('Could not load people. Please try again.');
          this.loading.set(false);
        },
      });
  }
}
