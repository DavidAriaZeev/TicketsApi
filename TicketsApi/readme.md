# 🎟️ Tickets API – Backend

שם פרטי: דוד אריה
משפחה: זאב
ת"ז: 315511766

.שנבנתה כחלק מתרגיל טכני לראיון עבודה ,ASP.NET Core מבוססת ,(Tickets) לניהול פניות API מערכת 
 
מאפשר API-ה:
- יצירת פנייה חדשה
- שליפת כל הפניות
- (עדכון סטטוס פנייה (סגירה

.בצורה שקופה (Repository / Service)המערכת בנויה בצורה מודולרית, עם הפרדה ברורה בין שכבות, ותומכת בהחלפת מימושים 

---

## 🧰 טכנולוגיות עיקריות

- **.NET 8 / ASP.NET Core**
- **Minimal APIs**
- **Dependency Injection**
- **Records + init-only properties**
- **In-Memory Repository (לצורכי תרגיל)**
- **Swagger / OpenAPI**
- **CORS (מותאם ל-Angular Client)**

---

## 🧱 מבנה הפרויקט

Application
├── Interfaces
│   └── Services
│       └── ITicketService.cs 
│
├── Mappers
│   └── TicketMapper.cs
│
├── Request
│   └── CreateTicketRequest.cs
│
├── Response
│   └── TicketResponse.cs
│
├── Services
│   └── TicketService.cs
│
└── Validations
    └── CreateTicketRequestValidator.cs

Domain
├── Entities
│   └── Ticket.cs
│
└── Interfaces
    └── ITicketRepository.cs

Infrastructure
└── Repositories
    └── TicketRepository.cs

Presentation
├── Endpoints
│   └── TicketEndpoint.cs
│
└── Middleware
    └── ExceptionMiddleware.cs

appsettings.json
GlobalUsings.cs
Program.cs
README.md



---

## 🌐 Endpoints זמינים

| Method | URL | תיאור |
|------|-----|------|
| GET | `/tickets` | שליפת כל הפניות |
| POST | `/createTicket` | יצירת פנייה חדשה |
| PUT | `/updateTicket/{id}` | סגירת פנייה |

---

## ▶️ הרצה מקומית

1. שיכפול הפרויקט:

git clone <repository-url>

2. Visual Studio - פתיחת הפרויקט ב

3. (F5) הרצה

4. Swagger - כניסה ל:
https://localhost:7218/swagger

📝 הערות

המידע נשמר בזיכרון בלבד

Gpt השתמשתי ב