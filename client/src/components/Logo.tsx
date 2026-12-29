import { cn } from '@/lib/utils';

interface LogoProps {
  size?: number;
  showText?: boolean;
  className?: string;
}

/** The Planridge mark: plan bars with one thread woven through them. Keep in sync with public/favicon.svg. */
export function Logo({ size = 32, showText = true, className }: LogoProps) {
  return (
    <span className={cn('inline-flex items-center gap-2.5', className)}>
      <svg
        viewBox="0 0 32 32"
        width={size}
        height={size}
        fill="none"
        className="shrink-0"
        role={showText ? undefined : 'img'}
        aria-label={showText ? undefined : 'Planridge'}
        aria-hidden={showText || undefined}
      >
        <rect width="32" height="32" rx="8" fill="var(--primary)" />
        <rect x="12" y="6" width="3.6" height="20" rx="1.8" fill="var(--brand)" />
        <g fill="var(--primary-foreground)">
          <rect x="7" y="8.5" width="18" height="3.6" rx="1.8" />
          <rect x="7" y="14.2" width="4" height="3.6" rx="1.8" />
          <rect x="16.6" y="14.2" width="8.4" height="3.6" rx="1.8" />
          <rect x="7" y="19.9" width="12" height="3.6" rx="1.8" />
        </g>
      </svg>
      {showText && (
        <span className="font-semibold tracking-tight" style={{ fontSize: size * 0.6 }}>
          Planridge
        </span>
      )}
    </span>
  );
}
