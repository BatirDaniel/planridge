# API reference

In Development, interactive documentation is available at <http://localhost:5102/swagger>.

Send the token from sign-in or sign-up with every request except sign-in, sign-up and `/health`:

```
Authorization: Bearer <token>
```

In paths and code, a task is called a *work package*.

| Status | Meaning |
| --- | --- |
| `400` | The request is not valid. The response has a `message`. |
| `401` | The token is missing, expired or revoked. |
| `403` | Your role does not allow this. |
| `404` | It does not exist. |
| `429` | Too many sign-in or sign-up attempts. |

## Authentication

| Method | Path | What it does |
| --- | --- | --- |
| `POST` | `/api/auth/register` | Create an account and sign in |
| `POST` | `/api/auth/login` | Sign in |
| `POST` | `/api/auth/logout` | End the current session |

## Overview and search

| Method | Path | What it does |
| --- | --- | --- |
| `GET` | `/api/overview` | Your task counts and next tasks. Takes `today` as `YYYY-MM-DD`. |
| `GET` | `/api/search` | Find tasks and wiki pages in your projects. Takes `q`. |

## Projects and members

| Method | Path | What it does |
| --- | --- | --- |
| `GET` | `/api/projects` | List your projects |
| `POST` | `/api/projects` | Create a project |
| `GET` | `/api/projects/{id}` | Get a project |
| `PUT` | `/api/projects/{id}` | Update or archive a project |
| `DELETE` | `/api/projects/{id}` | Delete a project and everything in it |
| `GET` | `/api/projects/{id}/members` | List members |
| `POST` | `/api/projects/{id}/members` | Add a member by email |
| `PUT` | `/api/projects/{id}/members/{memberId}` | Change a role |
| `DELETE` | `/api/projects/{id}/members/{memberId}` | Remove a member |

## Tasks

| Method | Path | What it does |
| --- | --- | --- |
| `GET` | `/api/projects/{projectId}/work-packages` | List tasks |
| `POST` | `/api/projects/{projectId}/work-packages` | Create a task |
| `GET` | `/api/projects/{projectId}/work-packages/{id}` | Get a task |
| `PUT` | `/api/projects/{projectId}/work-packages/{id}` | Update a task |
| `DELETE` | `/api/projects/{projectId}/work-packages/{id}` | Delete a task |
| `PATCH` | `/api/projects/{projectId}/work-packages/{id}/move` | Move a task on the board |
| `PATCH` | `/api/projects/{projectId}/work-packages/{id}/status` | Change the status |
| `PATCH` | `/api/projects/{projectId}/work-packages/{id}/schedule` | Change the dates |
| `GET` | `/api/projects/{projectId}/work-packages/{id}/comments` | List comments |
| `POST` | `/api/projects/{projectId}/work-packages/{id}/comments` | Add a comment |
| `GET` | `/api/projects/{projectId}/work-packages/{id}/time-entries` | List time logged on a task |
| `POST` | `/api/projects/{projectId}/work-packages/{id}/time-entries` | Log time |

## Time entries

| Method | Path | What it does |
| --- | --- | --- |
| `GET` | `/api/projects/{projectId}/time-entries` | List all time logged in a project |
| `PUT` | `/api/projects/{projectId}/time-entries/{id}` | Update your own entry |
| `DELETE` | `/api/projects/{projectId}/time-entries/{id}` | Delete your own entry |

## Calendar and events

| Method | Path | What it does |
| --- | --- | --- |
| `GET` | `/api/calendar` | Tasks and events from all your projects |
| `GET` | `/api/calendar/backlog` | Tasks without dates |
| `GET` | `/api/projects/{projectId}/events` | List events |
| `POST` | `/api/projects/{projectId}/events` | Create an event |
| `GET` | `/api/projects/{projectId}/events/{id}` | Get an event |
| `PUT` | `/api/projects/{projectId}/events/{id}` | Update an event |
| `DELETE` | `/api/projects/{projectId}/events/{id}` | Cancel an event |
| `PATCH` | `/api/projects/{projectId}/events/{id}/reschedule` | Move an event |
| `POST` | `/api/projects/{projectId}/events/{id}/respond` | Answer an invitation |

## Wiki

| Method | Path | What it does |
| --- | --- | --- |
| `GET` | `/api/projects/{projectId}/wiki` | List folders and pages |
| `POST` | `/api/projects/{projectId}/wiki` | Create a folder or page |
| `GET` | `/api/projects/{projectId}/wiki/{id}` | Get a page |
| `PUT` | `/api/projects/{projectId}/wiki/{id}` | Save a page |
| `DELETE` | `/api/projects/{projectId}/wiki/{id}` | Delete a folder or page |
| `PATCH` | `/api/projects/{projectId}/wiki/{id}/move` | Move a folder or page |
| `GET` | `/api/projects/{projectId}/wiki/{id}/versions` | List earlier versions |
| `GET` | `/api/projects/{projectId}/wiki/{id}/versions/{versionId}` | Get an earlier version |
| `POST` | `/api/projects/{projectId}/wiki/{id}/versions/{versionId}/restore` | Restore a version |

## Notifications

| Method | Path | What it does |
| --- | --- | --- |
| `GET` | `/api/notifications` | List notifications |
| `GET` | `/api/notifications/unread-count` | Count unread notifications |
| `POST` | `/api/notifications/{id}/read` | Mark one as read |
| `POST` | `/api/notifications/read-all` | Mark all as read |

## Your account

| Method | Path | What it does |
| --- | --- | --- |
| `GET` | `/api/users/me` | Get your account |
| `DELETE` | `/api/users/me` | Delete your account |
| `PUT` | `/api/users/me/profile` | Update your profile |
| `PUT` | `/api/users/me/preferences` | Update language, theme and formats |
| `GET` | `/api/users/me/notifications` | Get notification settings |
| `PUT` | `/api/users/me/notifications` | Update notification settings |
| `GET` | `/api/users/me/working-hours` | Get working hours |
| `PUT` | `/api/users/me/working-hours` | Update working hours |
| `POST` | `/api/users/me/change-password` | Change your password |
| `GET` | `/api/users/me/sessions` | List sessions |
| `DELETE` | `/api/users/me/sessions/{id}` | Sign out one session |
| `POST` | `/api/users/me/sessions/revoke-others` | Sign out all other sessions |
| `POST` | `/api/users/me/deactivate` | Deactivate your account |
| `GET` | `/api/users/me/activity` | List your recent activity |
| `GET` | `/api/users/me/export` | Export your data |

## People and administration

| Method | Path | What it does |
| --- | --- | --- |
| `GET` | `/api/users` | Search people |
| `GET` | `/api/users/departments` | List departments |
| `GET` | `/api/users/admin/all` | List all users |
| `GET` | `/api/users/admin/stats` | Workspace statistics |
| `PUT` | `/api/users/admin/{id}/role` | Change a workspace role |
| `POST` | `/api/users/admin/{id}/deactivate` | Deactivate an account |
| `POST` | `/api/users/admin/{id}/reactivate` | Reactivate an account |
| `DELETE` | `/api/users/admin/{id}` | Delete an account |
| `GET` | `/api/permissions` | List all workspace permissions |
| `GET` | `/api/permissions/matrix` | Get the permission matrix |
| `PUT` | `/api/permissions/matrix` | Update the permission matrix |

## Uploads

| Method | Path | What it does |
| --- | --- | --- |
| `POST` | `/api/uploads/image` | Upload a PNG, JPEG, GIF or WebP image of up to 8 MB |
