import type { ReactNode } from 'react';
import { useTranslation } from 'react-i18next';

import { Logo } from '@/components/Logo';
import { cn } from '@/lib/utils';

/** Bars of an abstract plan: [column start, column span, color]. */
const BARS: [number, number, string][] = [
  [1, 4, '#ffffff'],
  [3, 5, '#99f6e4'],
  [4, 3, '#fcd34d'],
  [6, 5, '#ffffff'],
  [7, 3, '#fda4af'],
  [8, 5, '#99f6e4'],
  [10, 3, '#ffffff'],
];

function Bars({ framed }: { framed?: boolean }) {
  return (
    <div className="space-y-3">
      {BARS.map(([start, span, color], i) => (
        <div
          key={i}
          className={cn('grid grid-cols-12 rounded-lg p-2.5', framed && 'auth-row bg-white/10')}
          style={framed ? { animationDelay: `${i * 60}ms` } : undefined}
        >
          <div
            className={cn('h-4 rounded', framed && 'opacity-25')}
            style={{ gridColumn: `${start} / span ${span}`, backgroundColor: color }}
          />
        </div>
      ))}
    </div>
  );
}

/** A plan on which the "today" line moves forward and fills in the work it passes. Plays once. */
function PlanAnimation() {
  return (
    <div aria-hidden className="relative">
      <Bars framed />
      <div className="auth-progress absolute inset-0">
        <Bars />
      </div>
      <div className="auth-today absolute -inset-y-4 w-0.5 rounded-full bg-white">
        <span className="absolute -top-1 left-1/2 size-2.5 -translate-x-1/2 rounded-full bg-white" />
      </div>
    </div>
  );
}

/** Two-column frame shared by sign in and sign up. */
export function AuthShell({ title, subtitle, children }: { title: string; subtitle: string; children: ReactNode }) {
  const { t } = useTranslation();

  return (
    <div className="auth-theme bg-background grid min-h-svh lg:grid-cols-2">
      <main className="flex flex-col p-6 md:p-10">
        <Logo size={28} />
        <div className="flex flex-1 items-center justify-center py-10">
          <div className="auth-form w-full max-w-sm">
            <h1 className="text-2xl font-semibold tracking-tight">{title}</h1>
            <p className="text-muted-foreground mt-1.5 mb-7 text-sm">{subtitle}</p>
            {children}
          </div>
        </div>
      </main>

      <aside className="m-3 hidden flex-col justify-center gap-12 overflow-hidden rounded-2xl bg-(--auth-panel) p-14 text-white lg:flex">
        <PlanAnimation />
        <p className="auth-form max-w-md text-2xl font-medium tracking-tight text-balance">{t('auth.pitch')}</p>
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
