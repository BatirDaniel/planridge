import type { ReactNode } from 'react';

import { NotificationBell } from '@/components/notification-bell';
import { ThemeToggle } from '@/components/theme-toggle';
import { Separator } from '@/components/ui/separator';
import { SidebarTrigger } from '@/components/ui/sidebar';

/** The bar at the top of every signed-in page. Pass a string for a plain title or a breadcrumb. */
export function PageHeader({ title, children }: { title: ReactNode; children?: ReactNode }) {
  return (
    <header className="flex h-14 shrink-0 items-center gap-2 border-b px-4">
      <SidebarTrigger />
      <Separator orientation="vertical" className="mr-1 data-[orientation=vertical]:h-4" />
      {typeof title === 'string' ? <h1 className="truncate text-sm font-medium">{title}</h1> : title}
      <div className="ml-auto flex items-center gap-1">
        {children}
        <NotificationBell />
        <ThemeToggle />
      </div>
    </header>
  );
}
