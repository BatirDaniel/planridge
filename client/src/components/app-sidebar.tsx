import { Link, NavLink, useNavigate, useParams } from 'react-router-dom';
import { useQuery } from '@tanstack/react-query';
import { useTranslation } from 'react-i18next';
import {
  Bell,
  BookOpen,
  CalendarDays,
  ChevronsUpDown,
  Clock,
  FolderKanban,
  LayoutDashboard,
  ListTodo,
  LogOut,
  Plus,
  Search,
  Settings,
  Settings2,
  ShieldCheck,
  Users,
} from 'lucide-react';

import { authApi } from '@/api/auth';
import { projectsApi } from '@/api/projects';
import { useAuthStore } from '@/store/auth';
import { initials } from '@/lib/ui';
import { useProjectPermissions } from '@/lib/useProjectPermissions';
import { Logo } from '@/components/Logo';
import { ProjectAvatar } from '@/components/project-avatar';
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuLabel,
  DropdownMenuSeparator,
  DropdownMenuTrigger,
} from '@/components/ui/dropdown-menu';
import {
  Sidebar,
  SidebarContent,
  SidebarFooter,
  SidebarGroup,
  SidebarGroupContent,
  SidebarGroupLabel,
  SidebarHeader,
  SidebarMenu,
  SidebarMenuButton,
  SidebarMenuItem,
  SidebarSeparator,
} from '@/components/ui/sidebar';
import { Avatar, AvatarFallback } from '@/components/ui/avatar';

export function AppSidebar({
  onOpenCommand,
  onCreateProject,
}: {
  onOpenCommand: () => void;
  onCreateProject: () => void;
}) {
  const { t } = useTranslation();
  const navigate = useNavigate();
  const { projectId } = useParams();
  const { user, logout } = useAuthStore();
  const { canManageMembers } = useProjectPermissions(projectId);

  const { data: projects } = useQuery({ queryKey: ['projects'], queryFn: projectsApi.list });
  const currentProject = projects?.find((p) => p.id === projectId);

  const projectNav = [
    { to: '', label: t('nav.tasks'), icon: ListTodo, end: true },
    { to: 'wiki', label: t('nav.wiki'), icon: BookOpen },
    { to: 'time', label: t('nav.time'), icon: Clock },
    { to: 'members', label: t('nav.team'), icon: Users },
    ...(canManageMembers ? [{ to: 'settings', label: t('nav.projectSettings'), icon: Settings2 }] : []),
  ];
  const generalNav = [
    { to: '/', label: t('nav.overview'), icon: LayoutDashboard, end: true },
    { to: '/projects', label: t('nav.projects'), icon: FolderKanban, end: true },
    { to: '/calendar', label: t('nav.calendar'), icon: CalendarDays },
  ];

  async function onLogout() {
    await authApi.logout().catch(() => {});
    logout();
    // A full page load also drops cached data and live connections that belong to this user.
    window.location.assign('/login');
  }

  return (
    <Sidebar collapsible="icon" variant="inset">
      <SidebarHeader>
        <SidebarMenu>
          <SidebarMenuItem>
            <SidebarMenuButton size="lg" asChild>
              <Link to="/">
                <Logo size={22} showText={false} />
                <span className="font-semibold tracking-tight group-data-[collapsible=icon]:hidden">
                  Planridge
                </span>
              </Link>
            </SidebarMenuButton>
          </SidebarMenuItem>
        </SidebarMenu>

        <SidebarMenu>
          <SidebarMenuItem>
            <SidebarMenuButton onClick={onOpenCommand} tooltip={`${t('nav.quickSearch')} (⌘K)`}>
              <Search />
              <span className="group-data-[collapsible=icon]:hidden">{t('nav.quickSearch')}</span>
              <kbd className="bg-sidebar-accent text-sidebar-foreground/70 ml-auto rounded px-1.5 py-0.5 text-[10px] font-medium group-data-[collapsible=icon]:hidden">
                ⌘K
              </kbd>
            </SidebarMenuButton>
          </SidebarMenuItem>
        </SidebarMenu>

        {projectId && (
          <DropdownMenu>
            <DropdownMenuTrigger asChild>
              <SidebarMenuButton
                size="lg"
                className="data-[state=open]:bg-sidebar-accent data-[state=open]:text-sidebar-accent-foreground"
              >
                <ProjectAvatar name={currentProject?.name} color={currentProject?.color} />
                <div className="flex flex-col gap-0.5 leading-none group-data-[collapsible=icon]:hidden">
                  <span className="truncate text-sm font-medium">{currentProject?.name ?? '···'}</span>
                  <span className="text-muted-foreground truncate text-xs">{currentProject?.identifier}</span>
                </div>
                <ChevronsUpDown className="ml-auto group-data-[collapsible=icon]:hidden" />
              </SidebarMenuButton>
            </DropdownMenuTrigger>
            <DropdownMenuContent className="w-64" align="start">
              <DropdownMenuLabel>{t('nav.switchProject')}</DropdownMenuLabel>
              <DropdownMenuSeparator />
              {projects?.map((p) => (
                <DropdownMenuItem key={p.id} onSelect={() => navigate(`/projects/${p.id}`)}>
                  <ProjectAvatar name={p.name} color={p.color} className="size-5 rounded text-[10px]" />
                  {p.name}
                </DropdownMenuItem>
              ))}
              <DropdownMenuSeparator />
              <DropdownMenuItem onSelect={onCreateProject}>
                <Plus />
                {t('nav.newProject')}
              </DropdownMenuItem>
            </DropdownMenuContent>
          </DropdownMenu>
        )}
      </SidebarHeader>

      <SidebarSeparator />

      <SidebarContent>
        <SidebarGroup>
          <SidebarGroupLabel>{t('nav.general')}</SidebarGroupLabel>
          <SidebarGroupContent>
            <SidebarMenu>
              {generalNav.map((item) => (
                <SidebarMenuItem key={item.to}>
                  <SidebarMenuButton asChild tooltip={item.label}>
                    <NavLink to={item.to} end={item.end}>
                      <item.icon />
                      <span>{item.label}</span>
                    </NavLink>
                  </SidebarMenuButton>
                </SidebarMenuItem>
              ))}
            </SidebarMenu>
          </SidebarGroupContent>
        </SidebarGroup>

        {projectId && (
          <SidebarGroup>
            <SidebarGroupLabel>{currentProject?.name ?? '···'}</SidebarGroupLabel>
            <SidebarGroupContent>
              <SidebarMenu>
                {projectNav.map((item) => (
                  <SidebarMenuItem key={item.label}>
                    <SidebarMenuButton asChild tooltip={item.label}>
                      <NavLink to={item.to ? `/projects/${projectId}/${item.to}` : `/projects/${projectId}`} end={item.end}>
                        <item.icon />
                        <span>{item.label}</span>
                      </NavLink>
                    </SidebarMenuButton>
                  </SidebarMenuItem>
                ))}
              </SidebarMenu>
            </SidebarGroupContent>
          </SidebarGroup>
        )}
        {!projectId && !!projects?.length && (
          <SidebarGroup className="group-data-[collapsible=icon]:hidden">
            <SidebarGroupLabel>{t('nav.projects')}</SidebarGroupLabel>
            <SidebarGroupContent>
              <SidebarMenu>
                {projects
                  .filter((p) => !p.isArchived)
                  .slice(0, 8)
                  .map((p) => (
                    <SidebarMenuItem key={p.id}>
                      <SidebarMenuButton asChild>
                        <NavLink to={`/projects/${p.id}`}>
                          <ProjectAvatar name={p.name} color={p.color} className="size-5 rounded text-[10px]" />
                          <span>{p.name}</span>
                        </NavLink>
                      </SidebarMenuButton>
                    </SidebarMenuItem>
                  ))}
              </SidebarMenu>
            </SidebarGroupContent>
          </SidebarGroup>
        )}
      </SidebarContent>

      <SidebarFooter>
        <SidebarMenu>
          <SidebarMenuItem>
            <DropdownMenu>
              <DropdownMenuTrigger asChild>
                <SidebarMenuButton size="lg">
                  <Avatar className="size-7">
                    <AvatarFallback style={{ backgroundColor: user?.avatarColor }}>
                      {user ? initials(user.fullName) : ''}
                    </AvatarFallback>
                  </Avatar>
                  <div className="flex flex-col gap-0.5 leading-none group-data-[collapsible=icon]:hidden">
                    <span className="truncate text-sm font-medium">{user?.fullName}</span>
                    <span className="text-muted-foreground truncate text-xs">{user?.email}</span>
                  </div>
                  <ChevronsUpDown className="ml-auto group-data-[collapsible=icon]:hidden" />
                </SidebarMenuButton>
              </DropdownMenuTrigger>
              <DropdownMenuContent className="w-56" align="start" side="top">
                <DropdownMenuItem onSelect={() => navigate('/settings')}>
                  <Settings />
                  {t('nav.settings')}
                </DropdownMenuItem>
                <DropdownMenuItem onSelect={() => navigate('/notifications')}>
                  <Bell />
                  {t('nav.notifications')}
                </DropdownMenuItem>
                {(user?.role === 1 || user?.role === 2) && (
                  <DropdownMenuItem onSelect={() => navigate('/administration')}>
                    <ShieldCheck />
                    {t('nav.administration')}
                  </DropdownMenuItem>
                )}
                <DropdownMenuSeparator />
                <DropdownMenuItem onSelect={onLogout}>
                  <LogOut />
                  {t('nav.logout')}
                </DropdownMenuItem>
              </DropdownMenuContent>
            </DropdownMenu>
          </SidebarMenuItem>
        </SidebarMenu>
      </SidebarFooter>
    </Sidebar>
  );
}
