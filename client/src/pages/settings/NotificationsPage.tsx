import * as React from 'react';
import { useTranslation } from 'react-i18next';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { toast } from 'sonner';

import { usersApi } from '@/api/users';
import { NotificationTypesList } from '@/lib/notifications';
import type { NotificationPreferences } from '@/types';
import { Button } from '@/components/ui/button';
import { Card } from '@/components/ui/card';
import { Checkbox } from '@/components/ui/checkbox';
import { Skeleton } from '@/components/ui/skeleton';
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from '@/components/ui/table';

export function NotificationsPage() {
  const { t } = useTranslation();
  const queryClient = useQueryClient();

  const { data, isLoading } = useQuery({ queryKey: ['notification-preferences'], queryFn: usersApi.getNotificationPreferences });
  const [prefs, setPrefs] = React.useState<NotificationPreferences | null>(null);

  React.useEffect(() => {
    if (data) setPrefs(data);
  }, [data]);

  const saveMutation = useMutation({
    mutationFn: (value: NotificationPreferences) => usersApi.updateNotificationPreferences(value),
    onSuccess: (updated) => {
      queryClient.setQueryData(['notification-preferences'], updated);
      toast.success(t('settings.savedToast'));
    },
    onError: () => toast.error(t('settings.saveFailed')),
  });

  function toggleInApp(type: string) {
    setPrefs((prev) => {
      if (!prev) return prev;
      const current = prev.types[type] ?? { inApp: false, email: false, push: false };
      return { ...prev, types: { ...prev.types, [type]: { ...current, inApp: !current.inApp } } };
    });
  }

  if (isLoading || !prefs) {
    return (
      <div className="space-y-3">
        {Array.from({ length: 6 }).map((_, i) => (
          <Skeleton key={i} className="h-9 w-full" />
        ))}
      </div>
    );
  }

  return (
    <div className="space-y-6">
      <div>
        <h2 className="text-lg font-semibold">{t('notifications.title')}</h2>
        <p className="text-muted-foreground text-sm">{t('notifications.desc')}</p>
      </div>

      <Card className="py-0 overflow-hidden">
        <div className="overflow-x-auto">
          <Table>
            <TableHeader>
              <TableRow>
                <TableHead>{t('notifications.type')}</TableHead>
                <TableHead className="text-center">{t('notifications.inApp')}</TableHead>
              </TableRow>
            </TableHeader>
            <TableBody>
              {NotificationTypesList.map((type) => {
                const channels = prefs.types[type] ?? { inApp: false, email: false, push: false };
                return (
                  <TableRow key={type}>
                    <TableCell className="font-medium">{t(`notifications.${type}`)}</TableCell>
                    <TableCell className="text-center">
                      <Checkbox aria-label={t(`notifications.${type}`)} checked={channels.inApp} onCheckedChange={() => toggleInApp(type)} />
                    </TableCell>
                  </TableRow>
                );
              })}
            </TableBody>
          </Table>
        </div>
      </Card>

      <div className="flex justify-end">
        <Button onClick={() => prefs && saveMutation.mutate(prefs)} disabled={saveMutation.isPending}>
          {saveMutation.isPending ? t('common.saving') : t('settings.saveChanges')}
        </Button>
      </div>
    </div>
  );
}
