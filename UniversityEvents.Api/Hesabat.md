# Laboratoriya işi № 11 – Hesabat
**Mövzu:** İstisnaların idarə edilməsi, Logging və Debugging
**Layihə:** Universitet tədbirlərinin idarə edilməsi (ASP.NET Core Web API, .NET 8)

## 1. Layihənin strukturu
| Fayl | Rolu |
|---|---|
| `Models/Event.cs` | Tədbir modeli (Id, Name, EventDate, MaxParticipants) |
| `Models/CreateEventRequest.cs` | POST sorğusunun məzmunu |
| `Models/ErrorResponse.cs` | İstifadəçiyə qaytarılan xəta cavabı (stack trace yoxdur) |
| `Exceptions/InvalidEventException.cs` | Ad, iştirakçı sayı, tarix xətaları üçün custom exception |
| `Exceptions/EventNotFoundException.cs` | ID tapılmadıqda |
| `Exceptions/InvalidIdFormatException.cs` | ID rəqəm olmadıqda |
| `Services/EventService.cs` | Biznes məntiqi, yoxlama, try-catch-finally |
| `Services/FileEventLogger.cs` | `events-log.txt` faylına yazır |
| `Middleware/ExceptionHandlingMiddleware.cs` | Mərkəzləşdirilmiş xəta idarəetməsi |
| `Controllers/EventsController.cs` | API endpoint-ləri |
| `Program.cs` | Konfiqurasiya və middleware pipeline |

## 2. Endpoint-lər
| Metod | URL | Təsvir |
|---|---|---|
| POST | `/api/events` | Yeni tədbir əlavə edir |
| GET | `/api/events` | Bütün tədbirləri qaytarır |
| GET | `/api/events/{id}` | ID-yə görə tədbir tapır |
| GET | `/api/events/stats` | Debugging üçün qəsdən xətalı endpoint |

## 3. Test nəticələri
Testlər `tests.http` faylı (və ya Swagger) vasitəsilə icra olunur. **"Faktiki nəticə" sütununu öz işə salmanızdan sonra doldurun.**

| № | Test | Gözlənilən nəticə | HTTP status | Faktiki nəticə |
|---|---|---|---|---|
| 1 | Düzgün tədbir əlavə etmək | Tədbir əlavə olunur | 201 | |
| 2 | Boş tədbir adı | Xəta mesajı göstərilir | 400 | |
| 3 | İştirakçı sayı -5 | Xəta idarə olunur | 400 | |
| 4 | Mövcud olmayan ID (999) | Tədbir tapılmadı mesajı | 404 | |
| 5 | ID yerinə hərf (`abc`) | Proqram dayanmır, xəta idarə olunur | 400 | |
| Əlavə | Keçmiş tarix | Xəta mesajı | 400 | |

Nümunə xəta cavabı (stack trace yoxdur):
```json
{ "status": 404, "title": "Tədbir tapılmadı", "message": "ID=999 olan tədbir tapılmadı.", "traceId": "0HN..." }
```

## 4. Qısa hesabat
### Hansı xətalar aşkar edildi?
- Boş və ya yalnız boşluqlardan ibarət tədbir adı
- Maksimum iştirakçı sayının 0 və ya mənfi olması
- Keçmiş tarix
- Mövcud olmayan ID
- ID-nin rəqəm olmaması (məs. `abc`)
- Qəsdən yaradılmış xəta: `GetAverageParticipants()` metodunda tədbir olmayanda sıfıra bölmə (`DivideByZeroException`)

### Xətalar necə idarə olundu?
- Yoxlama `ValidateEvent` metodunda aparılır, xətalı hallarda `InvalidEventException` atılır.
- `EventService`-də hər əməliyyat `try-catch-finally` ilə əhatə olunub: `catch` xətanı `events-log.txt`-ə yazıb `throw;` ilə yenidən atır, `finally` əməliyyatın bitdiyini bildirir.
- `ExceptionHandlingMiddleware` bütün xətaları bir yerdə tutur və exception tipinə görə status kodu seçir (400, 404, 500). `AppException`-dan törəyənlər üçün öz mesajı göstərilir; gözlənilməz xətalarda isə istifadəçiyə ümumi mesaj qaytarılır.
- Stack trace istifadəçiyə göstərilmir, yalnız serverin konsol logunda qalır.

### Debugging zamanı hansı alətlərdən istifadə edildi?
Breakpoint, Step Over (F10), Step Into (F11), Watch, Locals, Call Stack (aşağıdakı bölməyə bax).

## 5. Debugging addımları (screenshot üçün)
Qəsdən xəta: `EventService.GetAverageParticipants()` – tədbir yoxdursa `count = 0`, `total / count` sıfıra bölür.

1. `EventService.cs`-də `return total / count;` sətrinə **Breakpoint** qoyun (sol kənara klik və ya F9). **Screenshot 1.**
2. Proqramı **F5** ilə (Debug rejimində) işə salın. Tədbir əlavə etmədən `GET /api/events/stats` çağırın.
3. Breakpoint-də dayanır. **Locals** pəncərəsində `total = 0`, `count = 0` görünür. **Watch** pəncərəsinə `count` və `total / (count == 0 ? 1 : count)` əlavə edin. **Screenshot 2.**
4. **Call Stack** pəncərəsində zəncir görünür: `EventService.GetAverageParticipants` ← `EventsController.Stats` ← … **Screenshot 3.**
5. **F10 (Step Over)** ilə növbəti sətrə keçin: `DivideByZeroException` atılır. Sonra yenidən başlayıb `Stats()` metodunda **F11 (Step Into)** ilə servis metoduna daxil olun.
6. Nəticə: səbəb `count == 0` olmasıdır. Düzəliş: `if (count == 0) return 0;` sətrini aktiv edin.
7. Middleware xətanı tutub istifadəçiyə 500 və ümumi mesaj qaytarır, `events-log.txt`-də isə `GET /api/events/stats | Error: DivideByZeroException - ...` sətri yazılır.

## 6. Kodun izahı (müdafiə üçün)
- **Niyə custom exception?** Biznes xətalarını (yanlış məlumat) sistem xətalarından (`NullReference` və s.) ayırmaq üçün. `InvalidEventException` yalnız ad, iştirakçı sayı və tarix üçündür.
- **Niyə `AppException` baza sinfi var?** Hər exception öz HTTP status kodunu və başlığını daşıyır, middleware-də ayrı-ayrı `if` yazmağa ehtiyac qalmır.
- **Niyə `throw;`, `throw ex;` yox?** `throw;` stack trace-i qoruyur, debugging üçün vacibdir.
- **Niyə middleware?** Controller-lərdə `try-catch` təkrarlanmır, bütün API eyni formatda cavab verir, stack trace sızmır.
- **Niyə `GetById(string id)`?** `int id` olsaydı, ASP.NET `abc` dəyərini özü rədd edərdi. `string` qəbul edib özümüz yoxlayırıq ki, xəta bizim formatda və log-da olsun.
- **`finally` nə üçündür?** Xəta olsa da, olmasa da icra olunur (təmizləmə, əməliyyatın bitdiyini bildirmə).
- **Logger-də `lock` niyə var?** Bir neçə sorğu eyni anda fayla yazmağa çalışa bilər.
- **Niyə Singleton?** Tədbirlər yaddaşda (`List<Event>`) saxlanılır, servisin nüsxəsi proqram boyu bir olmalıdır.

## 7. Təhvil veriləcəklər
- [x] Source code (bu layihə)
- [ ] `events-log.txt` (proqramı işlədib testləri icra etdikdən sonra layihə qovluğunda yaranır)
- [ ] Ən azı 3 debugging screenshot (5-ci bölmə)
- [ ] Test nəticələri (3-cü bölmədəki cədvəl doldurulmuş)
