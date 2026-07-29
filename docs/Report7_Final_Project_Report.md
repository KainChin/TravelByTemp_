<div align="center">

# MINISTRY OF EDUCATION AND TRAINING
# FPT UNIVERSITY

<br><br><br>

# Capstone Project Document

<br><br>

# TravelByTemp

<br><br>

### Group 5

<br>

| Group Members | 1. Nguyễn Thúc Khánh Trình - SE180271<br>2. Nguyễn Duy Hiếu - HieuNDSE185047<br>3. Nguyễn Anh Khoa - KhoaNASE185095<br>4. Nguyễn Thế Sơn - sonntse160979 |
| :--- | :--- |
| **Supervisor** | Nguyễn Xuân Huy |
| **Ext Supervisor** | Nguyễn Xuân Huy |
| **Capstone Project code** | PRM393 |

<br><br><br>

- Hanoi, 07/2026 -

</div>

---

<div style="page-break-after: always"></div>

## Table of Contents

- [Acknowledgement](#acknowledgement)
- [Definition and Acronyms](#definition-and-acronyms)
- [I. Project Introduction](#i-project-introduction)
- [II. Project Management Plan](#ii-project-management-plan)
- [III. Software Requirement Specification](#iii-software-requirement-specification)
- [IV. Software Design Description](#iv-software-design-description)
- [V. Software Testing Documentation](#v-software-testing-documentation)
- [VI. Release Package & User Guides](#vi-release-package--user-guides)

---

<div style="page-break-after: always"></div>

## Acknowledgement

Chúng em xin gửi lời cảm ơn chân thành đến thầy **Nguyễn Xuân Huy**, người đã tận tình hướng dẫn, góp ý và định hướng cho nhóm trong suốt quá trình thực hiện đồ án Capstone này. Nhờ sự chỉ dẫn của thầy, nhóm đã có thể vượt qua những khó khăn về mặt kỹ thuật cũng như hoàn thiện dự án một cách tốt nhất. 

Chúng em cũng xin cảm ơn Đại học FPT đã tạo điều kiện và môi trường học tập tốt nhất để chúng em có cơ hội thực hiện dự án thực tế này.

## Definition and Acronyms

| Acronym | Definition |
| :--- | :--- |
| AI | Artificial Intelligence (Trí tuệ nhân tạo) |
| API | Application Programming Interface |
| JWT | JSON Web Token |
| LLM | Large Language Model (Mô hình ngôn ngữ lớn) |
| ERD | Entity Relationship Diagram |
| UI/UX | User Interface / User Experience |
| PM | Project Manager |

---

<div style="page-break-after: always"></div>

## I. Project Introduction

### 1. Overview
**1.1 Project Information**
- **Project Name:** TravelByTemp
- **Project Code:** PRM393
- **Group Name:** Group 5

**1.2 Project Team**
- **Supervisor:** Nguyễn Xuân Huy
- **Members:** Nguyễn Thúc Khánh Trình, Nguyễn Duy Hiếu, Nguyễn Anh Khoa, Nguyễn Thế Sơn.

### 2. Product Background
Việc lên kế hoạch cho một chuyến du lịch thường mất rất nhiều thời gian. **TravelByTemp** ra đời từ nhu cầu thực tế của những người đam mê du lịch (đặc biệt là du khách Việt Nam và người nước ngoài) mong muốn có một công cụ tự động hóa quá trình lập kế hoạch (AI-assisted). Ứng dụng cung cấp giải pháp toàn diện: từ phân tích tuyến đường, dự báo thời tiết, tự động đề xuất lịch trình đến lưu giữ kỷ niệm chuyến đi.

### 3. Existing Systems
Trên thị trường hiện nay có một số hệ thống hỗ trợ du lịch như:
- **TripIt:** Gom nhóm lịch trình nhưng thiếu tính gợi ý tự động.
- **Google Travel / Maps:** Hỗ trợ tìm kiếm địa điểm nhưng không tự động sinh ra lịch trình hoàn chỉnh tùy chỉnh theo ngữ cảnh cá nhân.
TravelByTemp khắc phục bằng cách tích hợp nhiều LLM cùng Open-Meteo để mang lại trải nghiệm lập lịch trình tối ưu, đặc biệt thân thiện cho thị trường Việt Nam.

### 4. Business Opportunity
Cơ hội kinh doanh nằm ở việc lấp đầy khoảng trống giữa các công cụ bản đồ và các công cụ đặt vé thuần túy. Ứng dụng cung cấp một trợ lý du lịch AI với giao diện thuần Việt, ấm áp, xóa bỏ sự rập khuôn của phần mềm doanh nghiệp, dễ dàng tiếp cận tệp người dùng trẻ thích đi du lịch tự túc.

### 5. Software Product Vision
**TravelByTemp** hướng đến việc trở thành "người bạn đồng hành" không thể thiếu cho mọi chuyến đi, giúp người dùng tạo hành trình du lịch phù hợp ngân sách và thời tiết chỉ với vài thao tác. 

### 6. Project Scope & Limitations
**Project Scope:**
- Ứng dụng di động (Flutter/Dart) cho người dùng cuối.
- Backend API (ASP.NET Core .NET 8, PostgreSQL).
- Tích hợp AI (Gemini, OpenAI, Groq, Ollama) và API Thời tiết (Open-Meteo).
- Lưu giữ ảnh (Firebase).

**Limitations:**
- Phụ thuộc vào các dịch vụ API bên thứ ba.
- Đôi khi AI có thể gặp hiện tượng hallucination (ảo giác).

---

## II. Project Management Plan

### 1. Overview
**1.1 Scope & Estimation**
| No. | Feature Name | Complexity | Effort Estimation (Man-days) |
| :--- | :--- | :--- | :--- |
| 1 | Authentication & User Management | Simple | 4 |
| 2 | AI Itinerary Planning (LLM Integration) | Complex | 12 |
| 3 | Map Integration & Route Analysis | Complex | 10 |
| 4 | Weather Forecast Integration | Medium | 4 |
| 5 | Story/Gallery feature (Firebase Base64) | Medium | 6 |

**1.2 Project Objectives**
- **Chất lượng:** Hoàn thiện 100% các tính năng core; UI/UX đồng nhất, mượt mà (không giật lag khi tải bản đồ).
- **Thời gian:** Hoàn thành toàn bộ dự án đúng thời hạn (khoảng 2 tháng).
- **Chi phí:** Tối ưu hóa việc sử dụng các API miễn phí (Gemini free tier, Open-Meteo).

**1.3 Project Risks**
| Risk | Impact | Mitigation Plan |
| :--- | :--- | :--- |
| API Rate Limit (Gemini/Google) | High | Tích hợp cơ chế fallback (chuyển đổi qua lại giữa Groq, OpenAI, Ollama). |
| Firebase Storage Overload | Medium | Nén ảnh phía Frontend trước khi upload, giới hạn 1MB/document. |
| AI Hallucination | High | Validate JSON trả về từ AI, nếu lỗi bắt AI parse lại hoặc dùng Regex để cứu dữ liệu. |

### 2. Management Approach
**2.1 Project Process**
Dự án áp dụng mô hình **Agile/Scrum**. Nhóm chia dự án thành các Sprints kéo dài 1-2 tuần, tổ chức họp Daily Standup để báo cáo tiến độ và gỡ rối. Quy trình này giúp nhóm linh hoạt thay đổi yêu cầu UI và logic xử lý AI.

### 3. Master Schedule
- **Ngày bắt đầu:** 12/05/2026
- **Ngày kết thúc:** 14/07/2026
- Các mốc quan trọng: Thiết kế Database & Figma -> Xây dựng core AI API -> Hoàn thiện UI Flutter -> Tích hợp và Fix Bug -> UAT.

### 4. Responsibility Assignments
| Team Member | Roles & Responsibilities |
| :--- | :--- |
| Nguyễn Duy Hiếu | Project Manager (PM), Backend Developer (API, Auth) |
| Nguyễn Thúc Khánh Trình| Frontend Developer (Flutter UI, Firebase) |
| Nguyễn Anh Khoa | Backend Developer (AI Orchestration, Route Analysis) |
| Nguyễn Thế Sơn | Frontend Developer (Map Integration, UX/UI) |

---

## III. Software Requirement Specification

### 1. Product Overview
TravelByTemp là ứng dụng di động hỗ trợ tạo lịch trình tự động dựa vào AI và tối ưu khoảng cách thực tế thông qua các hàm Google Maps.

### 2. User Requirements
- **Traveller (Du khách):** Cần tạo lịch trình, xem bản đồ, xem thời tiết, và tải ảnh lên Story.

### 3. Functional Requirements
**3.1 Tính năng cốt lõi:**
- **Đăng nhập/Đăng ký:** Qua JWT và Firebase.
- **Tạo Lịch trình AI:** Nhận đầu vào (điểm đến, thời gian, sở thích) và trả về kế hoạch chi tiết từng ngày.
- **Tối ưu Lộ trình:** Gọi Google Maps Distance Matrix để sắp xếp thứ tự điểm đến.
- **Thời tiết:** Cảnh báo và gợi ý thay đổi kế hoạch nếu trời mưa.
- **Travel Story:** Upload ảnh lưu giữ kỷ niệm (dưới dạng Base64 trên Firestore).

### 4. Database Design (ERD)
Dự án sử dụng PostgreSQL. Các thực thể chính bao gồm:
- `users`: Thông tin người dùng, mật khẩu băm, role.
- `destinations`: Điểm đến du lịch (tọa độ, danh mục, đánh giá).
- `ai_itineraries`: Chứa file JSON lịch trình do AI sinh ra.
- `trip_routes` & `trip_route_legs`: Lộ trình và các chặng di chuyển (được tối ưu).
- `transport_hubs` & `transport_routes`: Hỗ trợ lộ trình liên tỉnh.

---

## IV. Software Design Description

### 1. System Architecture (C4 Model Context)
Hệ thống thiết kế theo Client-Server và Service-Oriented Architecture (SOA):
- **Client (Flutter App):** Giao tiếp qua HTTPS/REST và Firebase SDK.
- **API Server (.NET 8):** Trung tâm xử lý, sử dụng Partial Classes để module hóa (`TravelChatService`, `RouteAnalysisService`).
- **External Systems:** Gemini/Groq/OpenAI, Google Maps API, Open-Meteo API, Firebase (Auth/Firestore).

### 2. Detailed Design
- **Mobile-First Design:** Ưu tiên Thumb zones, Contrast chuẩn WCAG 2.1 AA.
- **AI Orchestrator Pattern:** Backend .NET không phụ thuộc cứng vào 1 LLM mà sử dụng Provider Pattern để có thể linh hoạt (fallback) sang LLM khác nếu cái hiện tại chết.

---

## V. Software Testing Documentation

### 1. Test Strategy
Kiểm thử Unit Test và System Test tập trung vào Luồng AI và Auth.

### 2. Test Cases (Mẫu)
- **TC_AI_01 (Tạo lịch trình):** Nhập "Đà Lạt 3 ngày" -> Trả về JSON hợp lệ, vẽ bản đồ đúng.
- **TC_AI_02 (Fallback AI):** Ép Gemini trả lỗi 429 -> Hệ thống tự động chuyển sang Groq/OpenAI mà không Crash.
- **TC_STORY_02 (Giới hạn dung lượng):** Upload ảnh 20MB -> Trình nén Flutter hoạt động, nén dưới 1MB rồi mới đẩy lên Firestore.
- **TC_AUTH_03 (Refresh Token):** Access Token hết hạn -> Interceptor (Flutter) tự động gọi làm mới token và gửi lại request vô hình.

---

## VI. Release Package & User Guides

### 1. Deliverable Package
1. Mã nguồn Flutter (Frontend).
2. Mã nguồn .NET 8 (Backend).
3. Script khởi tạo Database PostgreSQL.
4. Báo cáo Capstone Project.

### 2. Installation Guides
**Yêu cầu hệ thống:**
- Flutter SDK >= 3.0
- .NET 8 SDK
- PostgreSQL Server
- Môi trường: `.env` chứa API Keys (Google Maps, LLMs, SerpApi).

**Chạy Backend:**
```bash
cd backend/VietAITravel.Api
dotnet restore
dotnet ef database update
dotnet run
```

**Chạy Frontend:**
```bash
cd frontend
flutter pub get
flutter run
```

### 3. User Manual (Hướng dẫn sử dụng)
1. Mở ứng dụng, tiến hành đăng ký tài khoản.
2. Tại màn hình Home, nhấn **"Tạo lịch trình"**, nhập yêu cầu (VD: "Đà Nẵng 3 ngày, ưu tiên ẩm thực").
3. Chờ AI xử lý, xem kết quả trên danh sách và Bản đồ trực quan.
4. Chuyển sang Tab **"Kỷ niệm"** để tải ảnh lên và xem dạng Story sau mỗi chuyến đi.
