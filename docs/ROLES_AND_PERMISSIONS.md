# Roles and permissions

| Capability | Doctor | Medical Admin | System Admin |
|---|---:|---:|---:|
| Search/open patients | Yes | Yes | No |
| Register/edit/archive demographics | No | Yes | No |
| Read/create clinical history | Yes | No | No |
| Generate patient PDF | Yes | No | No |
| Schedule appointments | Yes | Yes | No |
| Bulk SMS reminders | No | Yes | No |
| Create/activate staff and change roles | No | No | Yes |
| View audit/security log | No | No | Yes |

Controller attributes enforce every boundary; conditional navigation is only the visible representation. System administration does not imply clinical authorization.
