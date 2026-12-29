import type { ReactNode } from 'react';
import { useTranslation } from 'react-i18next';

import { Logo } from '@/components/Logo';

/** Bars of an abstract plan: [column start, column span, status color]. */
const BARS: [number, number, string][] = [
  [1, 4, '--status-done'],
  [3, 5, '--status-done'],
  [4, 3, '--status-review'],
  [6, 5, '--status-progress'],
  [7, 3, '--status-onhold'],
  [8, 5, '--status-progress'],
  [10, 3, '--status-todo'],
];

/** Two-column frame shared by sign in and sign up. */
export function AuthShell({ title, subtitle, children }: { title: string; subtitle: string; children: ReactNode }) {
  const { t } = useTranslation();

  return (
    <div className="grid min-h-svh lg:grid-cols-2">
      <main className="flex flex-col p-6 md:p-10">
        <Logo size={28} />
        <div className="flex flex-1 items-center justify-center py-10">
          <div className="w-full max-w-sm">
            <h1 className="text-2xl font-semibold tracking-tight">{title}</h1>
            <p className="text-muted-foreground mt-1.5 mb-7 text-sm">{subtitle}</p>
            {children}
          </div>
        </div>
      </main>

      <aside className="bg-muted/60 hidden flex-col justify-center gap-10 border-l p-14 lg:flex">
        <div aria-hidden className="relative grid grid-cols-12 gap-y-3">
          {BARS.map(([start, span, color], i) => (
            <div key={i} className="bg-background col-span-12 grid grid-cols-12 rounded-lg border p-2 shadow-xs">
              <div
                className="h-4 rounded"
                style={{ gridColumn: `${start} / span ${span}`, backgroundColor: `var(${color})`, opacity: 0.85 }}
              />
            </div>
          ))}
          <div className="bg-brand absolute -inset-y-3 left-[58%] w-0.5 rounded-full" />
        </div>
        <p className="max-w-md text-xl font-medium tracking-tight text-balance">{t('auth.pitch')}</p>
      </aside>
    </div>
  );
}

export function FormError({ message }: { message: string | null }) {
  if (!message) return null;
  return (
    <div role="alert" className="border-destructive/30 bg-destructive/10 text-destructive mb-4 rounded-md border px-3 py-2 text-sm">
      {message}
    </div>
  );
}
