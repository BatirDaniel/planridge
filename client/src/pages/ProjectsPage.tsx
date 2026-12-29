import * as React from 'react';
import { Link } from 'react-router-dom';
import { useQuery } from '@tanstack/react-query';
import { useTranslation } from 'react-i18next';
import { FolderKanban, Plus, Search, Users } from 'lucide-react';

import { projectsApi } from '@/api/projects';
import { CreateProjectDialog } from '@/components/create-project-dialog';
import { PageHeader } from '@/components/page-header';
import { ProjectAvatar } from '@/components/project-avatar';
import { Badge } from '@/components/ui/badge';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardHeader } from '@/components/ui/card';
import { Input } from '@/components/ui/input';
import { Skeleton } from '@/components/ui/skeleton';

export function ProjectsPage() {
  const { t } = useTranslation();
  const [createOpen, setCreateOpen] = React.useState(false);
  const [query, setQuery] = React.useState('');

  const { data: projects, isLoading } = useQuery({ queryKey: ['projects'], queryFn: projectsApi.list });

  const needle = query.trim().toLowerCase();
  const visible = (projects ?? [])
    .filter((p) => p.name.toLowerCase().includes(needle) || p.identifier.includes(needle))
    .sort((a, b) => Number(a.isArchived) - Number(b.isArchived));

  return (
    <div className="flex h-full flex-col">
      <PageHeader title={t('dashboard.title')} />

      <div className="min-h-0 flex-1 overflow-auto">
        <div className="mx-auto max-w-6xl space-y-6 p-4 md:p-8">
          <div className="flex flex-wrap items-center gap-3">
            <div className="relative w-full sm:w-72">
              <Search className="text-muted-foreground absolute top-1/2 left-3 size-4 -translate-y-1/2" />
              <Input
                value={query}
                onChange={(e) => setQuery(e.target.value)}
                placeholder={t('dashboard.searchPlaceholder')}
                aria-label={t('dashboard.searchPlaceholder')}
                className="pl-9"
              />
            </div>
            <Button className="sm:ml-auto" onClick={() => setCreateOpen(true)}>
              <Plus />
              {t('dashboard.newProject')}
            </Button>
          </div>

          {projects?.length === 0 && (
            <div className="rounded-xl border border-dashed py-24 text-center">
              <FolderKanban className="text-muted-foreground mx-auto mb-3 size-8" />
              <p className="text-muted-foreground mb-4 text-sm">{t('dashboard.noProjects')}</p>
              <Button variant="outline" onClick={() => setCreateOpen(true)}>
                {t('dashboard.createFirst')}
              </Button>
            </div>
          )}
          {!!projects?.length && visible.length === 0 && (
            <p className="text-muted-foreground py-16 text-center text-sm">{t('common.noResults')}</p>
          )}

          <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-3">
            {isLoading && Array.from({ length: 3 }, (_, i) => <Skeleton key={i} className="h-44 rounded-xl" />)}
            {visible.map((p) => {
              const closed = p.workPackageCount - p.openWorkPackageCount;
              const percent = p.workPackageCount ? Math.round((closed / p.workPackageCount) * 100) : 0;
              return (
                <Card
                  key={p.id}
                  className="hover:border-foreground/25 focus-within:border-ring focus-within:ring-ring/50 relative flex flex-col transition-colors focus-within:ring-[3px]"
                >
                  <CardHeader>
                    <div className="flex items-center gap-3">
                      <ProjectAvatar name={p.name} color={p.color} className="size-9 rounded-lg text-sm" />
                      <div className="min-w-0">
                        <Link to={`/projects/${p.id}`} className="block truncate font-medium outline-none after:absolute after:inset-0">
                          {p.name}
                        </Link>
                        <p className="text-muted-foreground font-mono-key truncate text-xs">{p.identifier}</p>
                      </div>
                      {p.isArchived && (
                        <Badge variant="secondary" className="ml-auto">
                          {t('dashboard.archived')}
                        </Badge>
                      )}
                    </div>
                  </CardHeader>
                  <CardContent className="flex flex-1 flex-col pt-3">
                    <p className="text-muted-foreground mb-5 line-clamp-2 text-sm">{p.description}</p>
                    <div className="mt-auto">
                      <div className="text-muted-foreground mb-2 flex items-center justify-between text-xs tabular-nums">
                        <span>{t('dashboard.closedOf', { closed, total: p.workPackageCount })}</span>
                        <span className="flex items-center gap-1">
                          <Users className="size-3.5" aria-label={t('nav.team')} /> {p.memberCount}
                        </span>
                      </div>
                      <div className="bg-muted h-1.5 rounded-full">
                        <div className="bg-brand h-full rounded-full" style={{ width: `${percent}%` }} />
                      </div>
                    </div>
                  </CardContent>
                </Card>
              );
            })}
          </div>
        </div>
      </div>

      <CreateProjectDialog open={createOpen} onOpenChange={setCreateOpen} />
    </div>
  );
}
