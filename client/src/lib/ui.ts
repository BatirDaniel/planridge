import { format, parseISO } from 'date-fns';

import i18n from '@/i18n';
import type { WorkPackagePriority, WorkPackageStatus } from '@/types';

const DATE_LOCALES: Record<string, string> = { en: 'en-US', it: 'it-IT', ro: 'ro-RO', ru: 'ru-RU' };

/** Dark enough for white text on top. */
export const PROJECT_COLORS = ['#0f766e', '#2563eb', '#4f46e5', '#7c3aed', '#be185d', '#b45309', '#15803d', '#475569'] as const;

export const statusMeta: Record<WorkPackageStatus, { var: string }> = {
  0: { var: '--status-todo' },
  1: { var: '--status-progress' },
  2: { var: '--status-review' },
  3: { var: '--status-onhold' },
  4: { var: '--status-done' },
  5: { var: '--status-rejected' },
};

export const priorityMeta: Record<WorkPackagePriority, { var: string }> = {
  0: { var: '--priority-low' },
  1: { var: '--priority-med' },
  2: { var: '--priority-high' },
  3: { var: '--priority-urgent' },
};

export function initials(name: string): string {
  return name
    .split(' ')
    .filter(Boolean)
    .slice(0, 2)
    .map((p) => p[0]?.toUpperCase())
    .join('');
}

export function formatDate(date?: string | null): string {
  if (!date) return '-';
  const locale = DATE_LOCALES[i18n.language] ?? 'en-US';
  // parseISO reads date-only values as local days, so they never shift by one west of UTC.
  return parseISO(date).toLocaleDateString(locale, { day: '2-digit', month: 'short', year: 'numeric' });
}

/** Past its due date and still open. */
export function isOverdue(item: { dueDate?: string | null; status: WorkPackageStatus }): boolean {
  return !!item.dueDate && item.status !== 4 && item.status !== 5 && item.dueDate.slice(0, 10) < format(new Date(), 'yyyy-MM-dd');
}

/** Short ticket key like "PLT-142". Shown in the mono font and used as a stable per-project sequential id. */
export function ticketKey(projectIdentifier: string, seq: number): string {
  return `${projectIdentifier.slice(0, 4).toUpperCase()}-${seq}`;
}
