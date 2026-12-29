/** The notifications the server sends. Keep in step with NotificationTypes.All on the server. */
export const NotificationTypesList = [
  'taskAssigned',
  'taskStatusChanged',
  'mentioned',
  'newComment',
  'projectMemberChanges',
  'eventInvitation',
  'eventUpdated',
] as const;
