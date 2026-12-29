import * as React from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { useTranslation } from 'react-i18next';
import { toast } from 'sonner';

import { projectsApi } from '@/api/projects';
import { PROJECT_COLORS } from '@/lib/ui';
import { useProjectPermissions } from '@/lib/useProjectPermissions';
import type { Project } from '@/types';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card';
import { ColorPicker } from '@/components/color-picker';
import { Dialog, DialogContent, DialogDescription, DialogFooter, DialogHeader, DialogTitle } from '@/components/ui/dialog';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
import { Textarea } from '@/components/ui/textarea';

export function ProjectSettingsPage() {
  const { t } = useTranslation();
  const { projectId } = useParams();
  const { canManageMembers, role } = useProjectPermissions(projectId);
  const { data: project } = useQuery({
    queryKey: ['project', projectId],
    queryFn: () => projectsApi.get(projectId!),
    enabled: !!projectId,
  });

  if (!project || role === undefined) return null;
  if (!canManageMembers)
    return <p className="text-muted-foreground p-8 text-sm">{t('projectSettings.adminsOnly')}</p>;
  return <SettingsForm key={project.id} project={project} canDelete={role === 3} />;
}

function SettingsForm({ project, canDelete }: { project: Project; canDelete: boolean }) {
  const { t } = useTranslation();
  const navigate = useNavigate();
  const queryClient = useQueryClient();
  const [name, setName] = React.useState(project.name);
  const [description, setDescription] = React.useState(project.description ?? '');
  const [color, setColor] = React.useState(project.color);
  const [deleteOpen, setDeleteOpen] = React.useState(false);
  const [confirmText, setConfirmText] = React.useState('');

  function onError(err: any) {
    toast.error(err.response?.data?.message ?? t('settings.saveFailed'));
  }

  const save = useMutation({
    mutationFn: (isArchived: boolean) =>
      projectsApi.update(project.id, { name: name.trim(), description: description.trim(), color, isArchived }),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['project', project.id] });
      queryClient.invalidateQueries({ queryKey: ['projects'] });
      toast.success(t('settings.savedToast'));
    },
    onError,
  });

  const remove = useMutation({
    mutationFn: () => projectsApi.remove(project.id),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['projects'] });
      toast.success(t('projectSettings.deletedToast', { name: project.name }));
      navigate('/projects');
    },
    onError,
  });

  return (
    <div className="h-full overflow-auto">
      <div className="mx-auto max-w-2xl space-y-6 p-4 md:p-8">
        <Card>
          <CardHeader>
            <CardTitle>{t('projectSettings.details')}</CardTitle>
          </CardHeader>
          <CardContent className="pt-4">
            <form
              className="space-y-5"
              onSubmit={(e) => {
                e.preventDefault();
                save.mutate(project.isArchived);
              }}
            >
              <div className="space-y-2">
                <Label htmlFor="project-name">{t('project.name')}</Label>
                <Input id="project-name" required maxLength={80} value={name} onChange={(e) => setName(e.target.value)} />
              </div>
              <div className="space-y-2">
                <Label htmlFor="project-description">{t('project.descriptionOptional')}</Label>
                <Textarea
                  id="project-description"
                  rows={3}
                  maxLength={500}
                  value={description}
                  onChange={(e) => setDescription(e.target.value)}
                />
              </div>
              <div className="space-y-2">
                <Label>{t('project.color')}</Label>
                <ColorPicker colors={PROJECT_COLORS} value={color} onChange={setColor} />
              </div>
              <Button type="submit" disabled={save.isPending || !name.trim()}>
                {t('settings.saveChanges')}
              </Button>
            </form>
          </CardContent>
        </Card>

        <Card>
          <CardHeader>
            <CardTitle>{t(project.isArchived ? 'projectSettings.restoreTitle' : 'projectSettings.archiveTitle')}</CardTitle>
            <CardDescription>{t('projectSettings.archiveDesc')}</CardDescription>
          </CardHeader>
          <CardContent className="pt-4">
            <Button variant="outline" disabled={save.isPending} onClick={() => save.mutate(!project.isArchived)}>
              {t(project.isArchived ? 'projectSettings.restoreTitle' : 'projectSettings.archiveTitle')}
            </Button>
          </CardContent>
        </Card>

        {canDelete && (
          <Card className="border-destructive/40">
            <CardHeader>
              <CardTitle>{t('projectSettings.deleteTitle')}</CardTitle>
              <CardDescription>{t('projectSettings.deleteDesc')}</CardDescription>
            </CardHeader>
            <CardContent className="pt-4">
              <Button variant="destructive" onClick={() => setDeleteOpen(true)}>
                {t('projectSettings.deleteTitle')}
              </Button>
            </CardContent>
          </Card>
        )}
      </div>

      <Dialog
        open={deleteOpen}
        onOpenChange={(open) => {
          setDeleteOpen(open);
          setConfirmText('');
        }}
      >
        <DialogContent>
          <DialogHeader>
            <DialogTitle>{t('projectSettings.deleteTitle')}</DialogTitle>
            <DialogDescription>{t('projectSettings.deleteConfirm', { name: project.name })}</DialogDescription>
          </DialogHeader>
          <Input
            value={confirmText}
            onChange={(e) => setConfirmText(e.target.value)}
            aria-label={t('project.name')}
            placeholder={project.name}
          />
          <DialogFooter>
            <Button variant="outline" onClick={() => setDeleteOpen(false)}>
              {t('common.cancel')}
            </Button>
            <Button
              variant="destructive"
              disabled={confirmText !== project.name || remove.isPending}
              onClick={() => remove.mutate()}
            >
              {t('projectSettings.deleteTitle')}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>
    </div>
  );
}
