import { format } from 'date-fns';

import { api } from './client';
import type { CalendarTask, WorkPackageStatus } from '@/types';

export interface Overview {
  openTasks: number;
  overdueTasks: number;
  dueThisWeek: number;
  hoursLoggedThisWeek: number;
  statusCounts: { status: WorkPackageStatus; count: number }[];
  nextTasks: CalendarTask[];
}

export interface SearchResult {
  tasks: {
    id: string;
    projectId: string;
    projectName: string;
    projectIdentifier: string;
    sequence: number;
    subject: string;
    status: WorkPackageStatus;
  }[];
  pages: { id: string; projectId: string; projectName: string; title: string }[];
}

export const workspaceApi = {
  overview: () =>
    api.get<Overview>('/overview', { params: { today: format(new Date(), 'yyyy-MM-dd') } }).then((r) => r.data),
  search: (q: string) => api.get<SearchResult>('/search', { params: { q } }).then((r) => r.data),
};
