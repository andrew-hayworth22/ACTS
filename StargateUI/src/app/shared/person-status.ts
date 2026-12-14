import { Person } from '../core/api/models';

export type PersonStatus = 'active' | 'retired' | 'none';

export function statusOf(person: Pick<Person, 'careerStartDate' | 'careerEndDate'>): PersonStatus {
  if (person.careerEndDate) return 'retired';
  if (person.careerStartDate) return 'active';
  return 'none';
}

export const STATUS_LABEL: Record<PersonStatus, string> = {
  active: 'Active',
  retired: 'Retired',
  none: 'Not an astronaut',
};

export const STATUS_CLASS: Record<PersonStatus, string> = {
  active: 'bg-emerald-50 text-emerald-700 ring-emerald-600/20',
  retired: 'bg-slate-100 text-slate-600 ring-slate-500/20',
  none: 'bg-amber-50 text-amber-700 ring-amber-600/20',
};
