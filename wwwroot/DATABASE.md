# Database Investigation — lycevm.db

## Tables Discovered
- Department
- Employee
- Team
- TeamMember
- Customer
- Ticket
- Category
- Priority
- Status
- TicketAssignment
- TicketComment
- Tag
- TicketTag
- TicketAttachment

## Primary Keys
- Department: Id
- Employee: Id
- Team: Id
- Customer: Id
- Ticket: Id
- Category: Id
- Priority: Id
- Status: Id
- TicketAssignment: Id
- TicketComment: Id
- Tag: Id
- TicketTag: TicketId, TagId  ← COMPOSITE KEY
- TeamMember: TeamId, EmployeeId  ← COMPOSITE KEY
- TicketAttachment: Id

## Foreign Keys
- Employee → Department (DepartmentId)
- Team → Department (DepartmentId)
- TeamMember → Team, Employee
- Ticket → Customer, Category, Priority, Status
- TicketAssignment → Ticket, Employee
- TicketComment → Ticket, Employee
- TicketTag → Ticket, Tag
- TicketAttachment → Ticket
- Category → Category (ParentId) — SELF-REFERENCING

## Nullable Columns
- Category: ParentId ✅ NULL
- Ticket: DueDate ✅ NULL
- [ADD OTHERS YOU FIND]

## Relationships
- One-to-Many: Department → Employees, Department → Teams
- One-to-Many: Category → Tickets, Category → Children
- Many-to-Many: Ticket ↔ Tag (via TicketTag)
- Many-to-Many: Team ↔ Employee (via TeamMember)
- Self-Referencing: Category → Category