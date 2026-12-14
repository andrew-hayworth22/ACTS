import { ChangeDetectionStrategy, Component, DestroyRef, computed, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { PeopleService } from '../../../core/api/people.service';
import { Person } from '../../../core/api/models';
import { StatusBadge } from '../../../shared/status-badge';
import { statusOf } from '../../../shared/person-status';

@Component({
  selector: 'app-people-list',
  imports: [DatePipe, RouterLink, StatusBadge],
  templateUrl: './people-list.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PeopleList {
  private readonly peopleService = inject(PeopleService);
  private readonly destroyRef = inject(DestroyRef);

  protected readonly people = signal<Person[]>([]);
  protected readonly loading = signal(true);
  protected readonly error = signal<string | null>(null);
  protected readonly query = signal('');

  protected readonly rows = computed(() => {
    const q = this.query().trim().toLowerCase();
    return this.people()
      .filter(p =>
        !q ||
        p.name.toLowerCase().includes(q) ||
        p.currentRank.toLowerCase().includes(q) ||
        p.currentDutyTitle.toLowerCase().includes(q))
      .map(p => ({ ...p, status: statusOf(p) }));
  });

  protected readonly stats = computed(() => {
    const statuses = this.people().map(statusOf);
    return {
      total: statuses.length,
      active: statuses.filter(s => s === 'active').length,
      retired: statuses.filter(s => s === 'retired').length,
    };
  });

  protected readonly skeletonRows = [1, 2, 3, 4];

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
