import * as React from 'react';
import { useNavigate } from 'react-router-dom';
import { keepPreviousData, useQuery } from '@tanstack/react-query';
import { useTranslation } from 'react-i18next';
import { CalendarDays, FileText, FolderKanban, LayoutDashboard, Plus } from 'lucide-react';

import { projectsApi } from '@/api/projects';
import { workspaceApi } from '@/api/workspace';
import { ticketKey } from '@/lib/ui';
import { StatusDot } from '@/components/status-badge';
import { CommandDialog, CommandEmpty, CommandGroup, CommandInput, CommandItem, CommandList } from '@/components/ui/command';

const MIN_QUERY = 2;

export function CommandPalette({
  open,
  onOpenChange,
  onCreateProject,
}: {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  onCreateProject: () => void;
}) {
  const { t } = useTranslation();
  const navigate = useNavigate();
  const [input, setInput] = React.useState('');
  const [query, setQuery] = React.useState('');

  React.useEffect(() => {
    const timer = setTimeout(() => setQuery(input.trim()), 200);
    return () => clearTimeout(timer);
  }, [input]);

  const { data: projects } = useQuery({ queryKey: ['projects'], queryFn: projectsApi.list, enabled: open });
  const { data: found } = useQuery({
    queryKey: ['search', query],
    queryFn: () => workspaceApi.search(query),
    enabled: open && query.length >= MIN_QUERY,
    placeholderData: keepPreviousData,
  });
  const results = input.trim().length >= MIN_QUERY ? found : undefined;

  function setOpen(next: boolean) {
    onOpenChange(next);
    if (!next) setInput('');
  }

  function go(path: string) {
    setOpen(false);
    navigate(path);
  }

  return (
    <CommandDialog open={open} onOpenChange={setOpen} title={t('command.title')} description={t('command.description')}>
      <CommandInput placeholder={t('command.placeholder')} value={input} onValueChange={setInput} />
      <CommandList>
        <CommandEmpty>{t('common.noResults')}</CommandEmpty>
        {!!results?.tasks.length && (
          <CommandGroup heading={t('nav.tasks')}>
            {results.tasks.map((task) => (
              <CommandItem key={task.id} value={`${task.subject} ${task.id}`} onSelect={() => go(`/projects/${task.projectId}?task=${task.id}`)}>
                <StatusDot status={task.status} />
                <span className="truncate">{task.subject}</span>
                <span className="text-muted-foreground font-mono-key ml-auto shrink-0 text-xs">
                  {ticketKey(task.projectIdentifier, task.sequence)}
                </span>
              </CommandItem>
            ))}
          </CommandGroup>
        )}
        {!!results?.pages.length && (
          <CommandGroup heading={t('nav.wiki')}>
            {results.pages.map((page) => (
              <CommandItem key={page.id} value={`${page.title} ${page.id}`} onSelect={() => go(`/projects/${page.projectId}/wiki?page=${page.id}`)}>
                <FileText />
                <span className="truncate">{page.title}</span>
                <span className="text-muted-foreground ml-auto shrink-0 text-xs">{page.projectName}</span>
              </CommandItem>
            ))}
          </CommandGroup>
        )}
        {!!projects?.length && (
          <CommandGroup heading={t('command.projects')}>
            {projects.map((p) => (
              <CommandItem key={p.id} value={`${p.name} ${p.identifier}`} onSelect={() => go(`/projects/${p.id}`)}>
                <FolderKanban />
                {p.name}
                <span className="text-muted-foreground ml-auto text-xs">{p.identifier}</span>
              </CommandItem>
            ))}
          </CommandGroup>
        )}
        <CommandGroup heading={t('command.actions')}>
          <CommandItem onSelect={() => go('/')}>
            <LayoutDashboard />
            {t('nav.overview')}
          </CommandItem>
          <CommandItem onSelect={() => go('/projects')}>
            <FolderKanban />
            {t('command.allProjects')}
          </CommandItem>
          <CommandItem onSelect={() => go('/calendar')}>
            <CalendarDays />
            {t('nav.calendar')}
          </CommandItem>
          <CommandItem
            onSelect={() => {
              setOpen(false);
              onCreateProject();
            }}
          >
            <Plus />
            {t('command.newProject')}
          </CommandItem>
        </CommandGroup>
      </CommandList>
    </CommandDialog>
  );
}
