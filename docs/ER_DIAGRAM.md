# School Management System - ER Diagram & Database Design

## Entity Relationship Diagram (Mermaid)

```mermaid
erDiagram
    AspNetUsers ||--o| Student : "has"
    AspNetUsers ||--o| Teacher : "has"
    AspNetUsers ||--o| Parent : "has"
    
    AspNetRoles ||--o{ AspNetUserRoles : "assigned"
    AspNetUsers ||--o{ AspNetUserRoles : "has"
    
    Class ||--o{ StudentClass : "contains"
    Student ||--o{ StudentClass : "enrolled"
    Class ||--o{ TeacherClass : "taught_by"
    Teacher ||--o{ TeacherClass : "teaches"
    
    Student ||--o{ Attendance : "has"
    Class ||--o{ Attendance : "for"
    Teacher ||--o{ Attendance : "marked_by"
    
    Class ||--o{ Exam : "has"
    Student ||--o{ Grade : "receives"
    Exam ||--o{ Grade : "contains"
    
    Student ||--o{ Fee : "assigned"
    Fee ||--o{ Payment : "has"
    
    Student ||--o{ ParentStudent : "linked"
    Parent ||--o{ ParentStudent : "linked"
    
    Student ||--o{ Notification : "receives"
    Parent ||--o{ Notification : "receives"
    
    Class ||--o{ Timetable : "has"
    
    AspNetUsers {
        string Id PK
        string Email
        string UserName
        string PasswordHash
        datetime CreatedAt
    }
    
    AspNetRoles {
        string Id PK
        string Name
    }
    
    Student {
        int Id PK
        string UserId FK
        string FirstName
        string LastName
        string PhotoPath
        date DateOfBirth
        string Gender
        string Address
        string Phone
        bool IsActive
        datetime CreatedAt
    }
    
    Teacher {
        int Id PK
        string UserId FK
        string FirstName
        string LastName
        string Subject
        string Email
        string Phone
        bool IsActive
        datetime CreatedAt
    }
    
    Parent {
        int Id PK
        string UserId FK
        string FirstName
        string LastName
        string Email
        string Phone
        string Address
        datetime CreatedAt
    }
    
    Class {
        int Id PK
        string Name
        string Section
        int AcademicYear
        int Capacity
        bool IsActive
    }
    
    StudentClass {
        int Id PK
        int StudentId FK
        int ClassId FK
        datetime EnrolledAt
    }
    
    TeacherClass {
        int Id PK
        int TeacherId FK
        int ClassId FK
        string Subject
    }
    
    Attendance {
        int Id PK
        int StudentId FK
        int ClassId FK
        date AttendanceDate
        string Status
        int MarkedByTeacherId FK
        string Remarks
    }
    
    Exam {
        int Id PK
        int ClassId FK
        string Name
        string Type
        date ExamDate
        int TotalMarks
        string GradingType
    }
    
    Grade {
        int Id PK
        int StudentId FK
        int ExamId FK
        decimal MarksObtained
        string GradeLetter
        decimal GPA
    }
    
    Fee {
        int Id PK
        int StudentId FK
        decimal Amount
        string FeeType
        date DueDate
        string Status
        decimal LateFeeAmount
    }
    
    Payment {
        int Id PK
        int FeeId FK
        decimal Amount
        date PaymentDate
        string PaymentMethod
        string ReceiptNumber
        string TransactionRef
    }
    
    ParentStudent {
        int Id PK
        int ParentId FK
        int StudentId FK
        string Relationship
    }
    
    Notification {
        int Id PK
        string Type
        string Title
        string Message
        string RecipientUserId
        int StudentId FK
        int ParentId FK
        datetime SentAt
        bool IsRead
    }
    
    Timetable {
        int Id PK
        int ClassId FK
        string DayOfWeek
        string Period
        string Subject
        int TeacherId FK
        string StartTime
        string EndTime
    }
```

---

## Entity Descriptions & Relationships

### 1. Users & Identity (AspNetUsers, AspNetRoles)

| Entity | Description | Key Fields |
|--------|-------------|------------|
| **AspNetUsers** | Extended Identity User - base for all authenticated users | Id, Email, UserName, PasswordHash, CreatedAt |
| **AspNetRoles** | Roles: Admin, Teacher, Student, Parent | Id, Name |
| **AspNetUserRoles** | Many-to-many: User ↔ Role | UserId, RoleId |

**Relationship**: One user can have one role. Student, Teacher, Parent entities link to AspNetUsers via UserId.

---

### 2. Student

| Field | Type | Description |
|-------|------|-------------|
| Id | int | Primary Key |
| UserId | string (FK) | Links to AspNetUsers (nullable for admin-created students before account) |
| FirstName | string | |
| LastName | string | |
| PhotoPath | string | Path to uploaded photo |
| DateOfBirth | DateTime | |
| Gender | string | Male/Female/Other |
| Address | string | |
| Phone | string | |
| IsActive | bool | Soft delete / deactivate |
| CreatedAt | DateTime | |

**Relationships**:
- **User**: One-to-One optional (Student may exist before user account)
- **StudentClass**: One-to-Many (enrollment in classes)
- **Attendance**: One-to-Many
- **Grade**: One-to-Many
- **Fee**: One-to-Many
- **ParentStudent**: One-to-Many (link to parents)

---

### 3. Teacher

| Field | Type | Description |
|-------|------|-------------|
| Id | int | PK |
| UserId | string (FK) | Links to AspNetUsers |
| FirstName | string | |
| LastName | string | |
| Subject | string | Primary subject |
| Email | string | |
| Phone | string | |
| IsActive | bool | |
| CreatedAt | DateTime | |

**Relationships**:
- **User**: One-to-One
- **TeacherClass**: One-to-Many (assigned classes)
- **Attendance**: One-to-Many (marked by)
- **Timetable**: One-to-Many
- **Exam**: Created by (optional - can add CreatedByTeacherId)

---

### 4. Parent

| Field | Type | Description |
|-------|------|-------------|
| Id | int | PK |
| UserId | string (FK) | Links to AspNetUsers |
| FirstName | string | |
| LastName | string | |
| Email | string | |
| Phone | string | |
| Address | string | |
| CreatedAt | DateTime | |

**Relationships**:
- **User**: One-to-One
- **ParentStudent**: One-to-Many (linked students)
- **Notification**: One-to-Many (receives alerts)

---

### 5. Class

| Field | Type | Description |
|-------|------|-------------|
| Id | int | PK |
| Name | string | e.g., "Grade 10" |
| Section | string | e.g., "A", "B" |
| AcademicYear | int | e.g., 2025 |
| Capacity | int | Max students |
| IsActive | bool | |

**Relationships**:
- **StudentClass**: One-to-Many (students enrolled)
- **TeacherClass**: One-to-Many (teachers assigned)
- **Attendance**: One-to-Many
- **Exam**: One-to-Many
- **Timetable**: One-to-Many

---

### 6. StudentClass (Junction Table)

Enrollment of students in classes. A student can be in one class per academic year.

| Field | Type | Description |
|-------|------|-------------|
| Id | int | PK |
| StudentId | int (FK) | |
| ClassId | int (FK) | |
| EnrolledAt | DateTime | |

**Unique constraint**: (StudentId, ClassId) or (StudentId, AcademicYear) depending on business rule.

---

### 7. TeacherClass (Junction Table)

Assignment of teachers to classes for specific subjects.

| Field | Type | Description |
|-------|------|-------------|
| Id | int | PK |
| TeacherId | int (FK) | |
| ClassId | int (FK) | |
| Subject | string | |

---

### 8. Attendance

| Field | Type | Description |
|-------|------|-------------|
| Id | int | PK |
| StudentId | int (FK) | |
| ClassId | int (FK) | |
| AttendanceDate | DateTime | Date only |
| Status | string | Present/Absent/Late |
| MarkedByTeacherId | int (FK) | |
| Remarks | string | Optional |

**Unique constraint**: (StudentId, ClassId, AttendanceDate) - one record per student per class per day.

---

### 9. Exam

| Field | Type | Description |
|-------|------|-------------|
| Id | int | PK |
| ClassId | int (FK) | |
| Name | string | e.g., "Mid-Term" |
| Type | string | MidTerm, Final, Quiz |
| ExamDate | DateTime | |
| TotalMarks | int | |
| GradingType | string | GPA or Percentage |

---

### 10. Grade

| Field | Type | Description |
|-------|------|-------------|
| Id | int | PK |
| StudentId | int (FK) | |
| ExamId | int (FK) | |
| MarksObtained | decimal | |
| GradeLetter | string | A, B, C, etc. |
| GPA | decimal | If GPA grading |

**Unique constraint**: (StudentId, ExamId) - one grade per student per exam.

---

### 11. Fee

| Field | Type | Description |
|-------|------|-------------|
| Id | int | PK |
| StudentId | int (FK) | |
| Amount | decimal | Total fee amount |
| FeeType | string | Tuition, Transport, etc. |
| DueDate | DateTime | |
| Status | string | Pending, Partial, Paid |
| LateFeeAmount | decimal | Auto-calculated if overdue |

---

### 12. Payment

| Field | Type | Description |
|-------|------|-------------|
| Id | int | PK |
| FeeId | int (FK) | |
| Amount | decimal | Payment amount |
| PaymentDate | DateTime | |
| PaymentMethod | string | Cash, Card, Online |
| ReceiptNumber | string | Unique |
| TransactionRef | string | Bank reference |

---

### 13. ParentStudent (Junction Table)

Links parents to their children.

| Field | Type | Description |
|-------|------|-------------|
| Id | int | PK |
| ParentId | int (FK) | |
| StudentId | int (FK) | |
| Relationship | string | Father, Mother, Guardian |

---

### 14. Notification

| Field | Type | Description |
|-------|------|-------------|
| Id | int | PK |
| Type | string | AbsenceAlert, FeeReminder, General |
| Title | string | |
| Message | string | |
| RecipientUserId | string | For email target |
| StudentId | int (FK) | Optional |
| ParentId | int (FK) | Optional |
| SentAt | DateTime | |
| IsRead | bool | |

---

### 15. Timetable

| Field | Type | Description |
|-------|------|-------------|
| Id | int | PK |
| ClassId | int (FK) | |
| DayOfWeek | string | Monday, Tuesday, etc. |
| Period | string | Period 1, 2, etc. |
| Subject | string | |
| TeacherId | int (FK) | |
| StartTime | string | |
| EndTime | string | |

---

## Indexes for Performance

```sql
-- Attendance: Frequently queried by date and student
CREATE INDEX IX_Attendance_StudentId_AttendanceDate ON Attendance(StudentId, AttendanceDate);
CREATE INDEX IX_Attendance_ClassId_AttendanceDate ON Attendance(ClassId, AttendanceDate);

-- Fee: Query by status and due date
CREATE INDEX IX_Fee_StudentId_Status ON Fee(StudentId, Status);
CREATE INDEX IX_Fee_DueDate ON Fee(DueDate);

-- Grade: Query by exam and student
CREATE INDEX IX_Grade_StudentId_ExamId ON Grade(StudentId, ExamId);

-- Notification: Query by recipient and date
CREATE INDEX IX_Notification_RecipientUserId_SentAt ON Notification(RecipientUserId, SentAt);
```

---

## Cascade Delete Rules

| Parent | Child | Behavior |
|--------|-------|----------|
| Student | Attendance | Restrict (don't delete if attendance exists) or Cascade |
| Student | Grade | Cascade |
| Student | Fee | Restrict |
| Fee | Payment | Cascade |
| Class | StudentClass | Cascade |
| Exam | Grade | Cascade |

**Recommendation**: Use `Restrict` for Student deletion if they have Fee/Payment records. Use `Cascade` for Fee → Payment.
