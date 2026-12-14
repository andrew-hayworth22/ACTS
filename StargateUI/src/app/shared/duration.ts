export function formatDuration(start: string, end: string | null, now: Date = new Date()): string {
  const from = new Date(start);
  const to = end ? new Date(end) : now;

  let months = (to.getFullYear() - from.getFullYear()) * 12 + (to.getMonth() - from.getMonth());
  if (to.getDate() < from.getDate()) months--;
  months = Math.max(0, months);

  const years = Math.floor(months / 12);
  const rest = months % 12;
  if (years === 0 && rest === 0) return 'Less than a month';

  return [years ? `${years} yr` : '', rest ? `${rest} mo` : ''].filter(Boolean).join(' ');
}
