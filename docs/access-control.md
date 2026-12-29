# Access control

Two kinds of role decide what a person can do: one in each project, and one for the whole workspace.

## Project roles

People outside a project cannot see it, its tasks, comments, wiki or events.

| Action | Viewer | Member | Administrator | Responsible |
| --- | :---: | :---: | :---: | :---: |
| Read everything in the project | Yes | Yes | Yes | Yes |
| Create and edit tasks, wiki pages and events | | Yes | Yes | Yes |
| Comment and log time | | Yes | Yes | Yes |
| Add people to the project | | Yes | Yes | Yes |
| Edit or cancel events created by others | | | Yes | Yes |
| Change roles and remove people | | | Yes | Yes |
| Rename, recolor or archive the project | | | Yes | Yes |
| Grant or remove the Responsible role | | | | Yes |
| Delete the project | | | | Yes |

- The code calls the Responsible role `Owner`.
- The person who creates a project becomes its Responsible. A project always keeps at least one.
- A Member can add people only as Viewer or Member.
- Tasks can be assigned only to people in the project.

## Workspace roles

The first account created is an Admin. Everyone after that starts as a Member. Admins change workspace roles on the Administration page.

| Permission | Key | Member | Manager | Admin |
| --- | --- | :---: | :---: | :---: |
| View the Administration area and statistics | `admin.view` |  | Yes | Yes |
| View the list of all users | `users.view` |  | Yes | Yes |
| Change workspace roles | `users.manage_roles` |  |  | Yes |
| Deactivate accounts | `users.deactivate` |  |  | Yes |
| Delete accounts | `users.delete` |  |  | Yes |
| Delete any project | `projects.delete_any` |  |  | Yes |
| Open and manage every project | `projects.manage_any` |  |  | Yes |
| Manage workspace settings | `workspace.manage_settings` |  |  | Yes |

These are the defaults. Admins can change them in the permission matrix on the Administration page.

Someone with `projects.manage_any` can open and change every project as if they were its Responsible.
