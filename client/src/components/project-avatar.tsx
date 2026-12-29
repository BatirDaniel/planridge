import { cn } from '@/lib/utils';

export function ProjectAvatar({ name, color, className }: { name?: string; color?: string; className?: string }) {
  return (
    <span
      aria-hidden
      className={cn('flex size-6 shrink-0 items-center justify-center rounded-md text-xs font-semibold text-white', className)}
      style={{ backgroundColor: color ?? 'var(--muted-foreground)' }}
    >
      {name?.[0]?.toUpperCase()}
    </span>
  );
}
