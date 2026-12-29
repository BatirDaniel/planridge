import { Link } from 'react-router-dom';
import { useQuery } from '@tanstack/react-query';
import { useTranslation } from 'react-i18next';
import { addDays, format, isToday, isTomorrow, startOfDay } from 'date-fns';

import { calendarApi } from '@/api/calendar';
import { workspaceApi } from '@/api/workspace';
import { useDateLocale } from '@/lib/period';
import { formatDate, statusMeta, ticketKey } from '@/lib/ui';
import { cn } from '@/lib/utils';
import { useAuthStore } from '@/store/auth';
import { PageHeader } from '@/components/page-header';
import { PriorityBadge, StatusBadge } from '@/components/status-badge';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Skeleton } from '@/components/ui/skeleton';

export function OverviewPage() {
  const { t } = useTranslation();
  const locale = useDateLocale();
  const user = useAuthStore((s) => s.user);
  const today = format(new Date(), 'yyyy-MM-dd');

  const { data, isError, refetch } = useQuery({ queryKey: ['overview', today], queryFn: workspaceApi.overview });
  const { data: feed } = useQuery({
    queryKey: ['overview-events', today],
    queryFn: () => {
      const from = startOfDay(new Date());
      return calendarApi.feed(from.toISOString(), addDays(from, 7).toISOString());
    },
  });

  const now = new Date();
  const events = (feed?.events ?? []).filter((e) => new Date(e.endsAt) > now).slice(0, 5);
  const statusTotal = data?.statusCounts.reduce((sum, s) => sum + s.count, 0) ?? 0;
  const stats = [
    { label: t('overview.openTasks'), value: data?.openTasks },
    { label: t('overview.overdue'), value: data?.overdueTasks, alert: !!data?.overdueTasks },
    { label: t('overview.dueThisWeek'), value: data?.dueThisWeek },
    { label: t('overview.hoursThisWeek'), value: data?.hoursLoggedThisWeek },
  ];

  function eventDay(date: Date) {
    if (isToday(date)) return t('overview.today');
    if (isTomorrow(date)) return t('overview.tomorrow');
    return format(date, 'EEE d MMM', { locale });
  }

  return (
    <div className="flex h-full flex-col">
      <PageHeader title={t('nav.overview')} />
      <div className="min-h-0 flex-1 overflow-auto">
        <div className="mx-auto max-w-6xl space-y-6 p-4 md:p-8">
          <div>
            <h2 className="text-2xl font-semibold tracking-tight">
              {t('overview.greeting', { name: user?.firstName || user?.fullName })}
            </h2>
            <p className="text-muted-foreground mt-1 text-sm">{t('overview.subtitle')}</p>
          </div>

          {isError && (
            <Card>
              <CardContent className="flex items-center justify-between gap-4 pt-5">
                <p className="text-sm">{t('errors.loadFailed')}</p>
                <Button variant="outline" size="sm" onClick={() => refetch()}>
                  {t('errors.retry')}
                </Button>
              </CardContent>
            </Card>
          )}

          <Card>
            <dl className="grid grid-cols-2 lg:grid-cols-4 lg:divide-x">
              {stats.map((s) => (
                <div key={s.label} className="flex flex-col-reverse gap-1 p-5">
                  <dt className="text-muted-foreground text-sm">{s.label}</dt>
                  <dd className={cn('text-3xl font-semibold tracking-tight tabular-nums', s.alert && 'text-destructive')}>
                    {s.value ?? <Skeleton className="h-9 w-12" />}
                  </dd>
                </div>
              ))}
            </dl>
          </Card>

          <div className="grid grid-cols-1 items-start gap-6 lg:grid-cols-3">
            <Card className="min-w-0 lg:col-span-2">
              <CardHeader className="pb-3">
                <CardTitle>{t('overview.nextTasks')}</CardTitle>
              </CardHeader>
              {data?.nextTasks.length === 0 && (
                <CardContent className="text-muted-foreground text-sm">{t('overview.noTasks')}</CardContent>
              )}
              <ul className="divide-y border-t empty:hidden">
                {!data && !isError && Array.from({ length: 4 }, (_, i) => <Skeleton key={i} className="m-4 h-8" />)}
                {data?.nextTasks.map((task) => {
                  const overdue = !!task.dueDate && task.dueDate < today;
                  return (
                    <li key={task.id}>
                      <Link
                        to={`/projects/${task.projectId}?task=${task.id}`}
                        className="hover:bg-muted/50 focus-visible:bg-muted/50 flex items-center gap-4 px-5 py-3 outline-none"
                      >
                        <div className="min-w-0 flex-1">
                          <p className="truncate text-sm font-medium">{task.subject}</p>
                          <p className="text-muted-foreground mt-0.5 flex items-center gap-1.5 text-xs">
                            <span className="size-2 shrink-0 rounded-[3px]" style={{ backgroundColor: task.projectColor }} />
                            <span className="truncate">{task.projectName}</span>
                            <span className="font-mono-key shrink-0">{ticketKey(task.projectIdentifier, task.sequence)}</span>
                          </p>
                        </div>
                        <PriorityBadge priority={task.priority} className="hidden w-20 sm:inline-flex" />
                        <StatusBadge status={task.status} className="hidden w-24 md:inline-flex" />
                        <span
                          className={cn(
                            'w-24 shrink-0 text-right text-xs tabular-nums',
                            overdue ? 'text-destructive font-medium' : 'text-muted-foreground'
                          )}
                        >
                          {task.dueDate ? formatDate(task.dueDate) : ''}
                        </span>
                      </Link>
                    </li>
                  );
                })}
              </ul>
            </Card>

            <div className="min-w-0 space-y-6">
              <Card>
                <CardHeader className="pb-3">
                  <CardTitle>{t('overview.upcomingEvents')}</CardTitle>
                </CardHeader>
                <CardContent>
                  {feed && events.length === 0 && (
                    <p className="text-muted-foreground text-sm">{t('overview.noEvents')}</p>
                  )}
                  <ul className="space-y-3">
                    {events.map((e) => {
                      const start = new Date(e.startsAt);
                      return (
                        <li key={e.id} className="flex gap-3">
                          <span className="w-1 shrink-0 rounded-full" style={{ backgroundColor: e.color ?? e.projectColor }} />
                          <div className="min-w-0">
                            <p className="truncate text-sm font-medium">{e.title}</p>
                            <p className="text-muted-foreground text-xs first-letter:uppercase">
                              {eventDay(start)}
                              {!e.isAllDay && `, ${format(start, 'HH:mm')}`}
                            </p>
                          </div>
                        </li>
                      );
                    })}
                  </ul>
                </CardContent>
              </Card>

              {statusTotal > 0 && (
                <Card>
                  <CardHeader className="pb-3">
                    <CardTitle>{t('overview.byStatus')}</CardTitle>
                  </CardHeader>
                  <CardContent>
                    <ul className="space-y-3">
                      {data!.statusCounts.map((s) => (
                        <li key={s.status}>
                          <div className="mb-1 flex justify-between text-sm">
                            <span>{t(`workPackage.status.${s.status}`)}</span>
                            <span className="text-muted-foreground tabular-nums">{s.count}</span>
                          </div>
                          <div className="bg-muted h-1.5 rounded-full">
                            <div
                              className="h-full rounded-full"
                              style={{ width: `${(s.count / statusTotal) * 100}%`, backgroundColor: `var(${statusMeta[s.status].var})` }}
                            />
                          </div>
                        </li>
                      ))}
                    </ul>
                  </CardContent>
                </Card>
              )}
            </div>
          </div>
        </div>
      </div>
    </div>
  );
}
