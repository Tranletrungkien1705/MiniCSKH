using Microsoft.EntityFrameworkCore;
using MiniCSKH.Models;
using MiniCSKH.Services;

namespace MiniCSKH.Data;

/// <summary>
/// Bộ khởi tạo dữ liệu mẫu và nâng cấp schema tự động cho MiniCSKH (SQLite và Neon Postgres).
/// Đảm bảo idempotent tuyệt đối: chạy lặp lại nhiều lần không sinh trùng bản ghi.
/// </summary>
public static partial class Seeder
{
    /// <summary>
    /// Mật khẩu seed demo: lấy từ env <c>SEED_DEMO_PASSWORD</c>. Production không đặt env thì sinh ngẫu nhiên
    /// (chỉ đăng nhập bằng SSO); ngoài Production giữ mật khẩu demo cũ để dev/test chạy được.
    /// </summary>
    internal static string DemoPassword()
    {
        var p = Environment.GetEnvironmentVariable("SEED_DEMO_PASSWORD");
        if (!string.IsNullOrWhiteSpace(p)) return p;
        var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
        if (string.Equals(env, "Production", StringComparison.OrdinalIgnoreCase))
            return Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(24));
        return "123456";
    }

    /// <summary>
    /// Khởi tạo schema (SQLite/Postgres) và nạp dữ liệu nền tảng SkyCS.
    /// Khi <paramref name="includeRichEnterpriseDemo"/> bằng <c>true</c>, hệ thống nạp bổ sung bộ dữ liệu doanh nghiệp phong phú.
    /// </summary>
    /// <param name="db">Ngữ cảnh EF Core của tổ chức hiện tại.</param>
    /// <param name="includeRichEnterpriseDemo">Bật nạp dữ liệu doanh nghiệp mở rộng (khởi động web/demo).</param>
    public static async Task SeedAsync(AppDbContext db, bool includeRichEnterpriseDemo = false)
    {
        await db.Database.EnsureCreatedAsync();
        await VinaCore.Data.VinaEfSchemaHealer.EnsureSchemaAsync(db);
        await MigrateSqliteAuto.EnsureSchemaAsync(db); // vá bẫy #28: tạo bảng/cột còn thiếu trên DB SQLite cũ
        await MigratePostgresAsync(db);   // DB cloud cũ: thêm Orgs + cột OrgId nếu thiếu

        if (!await db.Orgs.AnyAsync(o => o.Id == TenantContext.DefaultOrgId))
        {
            db.Orgs.Add(new Org { Id = TenantContext.DefaultOrgId, Name = "Demo CSKH", ApiKey = TenantContext.DefaultApiKey });
            await db.SaveChangesAsync();
        }

        var demoPassHash = PasswordHashHelper.Hash(DemoPassword());
        if (!await db.Agents.AnyAsync())
        {
            db.Agents.AddRange(
                new Agent { Name = "Nguyễn Thu Hà", Email = "ha@cskh.vn", DepartmentCode = "CSKH", PasswordHash = demoPassHash },
                new Agent { Name = "Trần Văn Minh", Email = "minh@cskh.vn", DepartmentCode = "TECH", PasswordHash = demoPassHash },
                new Agent { Name = "Lê Thị Lan", Email = "lan@cskh.vn", DepartmentCode = "CSKH", PasswordHash = demoPassHash });
            await db.SaveChangesAsync();
        }
        else
        {
            var demoAgents = await db.Agents
                .Where(a => a.DepartmentCode == null || a.DepartmentCode == "" || a.PasswordHash == null || a.PasswordHash == "")
                .ToListAsync();
            var changed = false;
            foreach (var ag in demoAgents)
            {
                if (string.IsNullOrEmpty(ag.DepartmentCode))
                {
                    ag.DepartmentCode = ag.Email.Contains("minh", StringComparison.OrdinalIgnoreCase) ? "TECH" : "CSKH";
                    changed = true;
                }
                if (string.IsNullOrWhiteSpace(ag.PasswordHash) && ag.Email is "ha@cskh.vn" or "minh@cskh.vn" or "lan@cskh.vn")
                {
                    ag.PasswordHash = demoPassHash;
                    changed = true;
                }
            }
            if (changed) await db.SaveChangesAsync();
        }
        if (!await db.Categories.AnyAsync())
        {
            db.Categories.AddRange(
                new TicketCategory { Name = "Kỹ thuật", SlaHours = 8 },
                new TicketCategory { Name = "Thanh toán / Hóa đơn", SlaHours = 24 },
                new TicketCategory { Name = "Khiếu nại", SlaHours = 4 },
                new TicketCategory { Name = "Tư vấn chung", SlaHours = 48 });
            await db.SaveChangesAsync();
        }
        if (!await db.KbArticles.AnyAsync())
        {
            db.KbArticles.AddRange(
                new KbArticle { Title = "Cách tra cứu hóa đơn điện tử", Category = "Hóa đơn", Body = "Vào mục Hóa đơn → nhập mã tra cứu (MCCQThue) → tải PDF/XML.", Views = 128 },
                new KbArticle { Title = "Đổi trả sản phẩm trong 7 ngày", Category = "Chính sách", Body = "Sản phẩm còn nguyên tem, hóa đơn hợp lệ được đổi trả trong 7 ngày.", Views = 342 },
                new KbArticle { Title = "Thời gian giao hàng COD toàn quốc", Category = "Vận chuyển", Body = "Nội thành 1-2 ngày, tỉnh 3-5 ngày. COD toàn quốc.", Views = 210 });
            await db.SaveChangesAsync();
        }
        if (!await db.Tickets.AnyAsync())
        {
            var cats = await db.Categories.ToListAsync();
            var agents = await db.Agents.ToListAsync();
            int n = 0;
            Ticket T(string subj, string cust, Channel ch, TicketPriority pri, TicketStatus st, int catIdx, int? agentIdx, int ageHours)
            {
                n++;
                var created = DateTime.Now.AddHours(-ageHours);
                var cat = cats[catIdx];
                return new Ticket
                {
                    Code = $"TK{DateTime.Now:yyMM}{n:D4}",
                    Subject = subj, CustomerName = cust, Channel = ch, Priority = pri, Status = st,
                    CategoryId = cat.Id, AssignedAgentId = agentIdx is { } ai ? agents[ai].Id : null,
                    CreatedAt = created, DueAt = created.AddHours(cat.SlaHours),
                    ResolvedAt = st is TicketStatus.Resolved or TicketStatus.Closed ? created.AddHours(2) : null,
                    Description = "Nội dung yêu cầu từ khách hàng.",
                    Comments = [ new TicketComment { Author = "Hệ thống", Body = "Phiếu được tạo.", CreatedAt = created } ]
                };
            }
            db.Tickets.AddRange(
                T("Không tải được hóa đơn PDF", "Cửa hàng Minh Anh", Channel.Email, TicketPriority.High, TicketStatus.New, 1, null, 1),
                T("Sản phẩm giao bị lỗi", "Shop thời trang Hà", Channel.Zalo, TicketPriority.Urgent, TicketStatus.InProgress, 2, 0, 6),
                T("Hỏi chính sách bảo hành", "Đại lý Phương Nam", Channel.Phone, TicketPriority.Normal, TicketStatus.WaitingCustomer, 3, 1, 30),
                T("Cần xuất lại hóa đơn sai MST", "Công ty ABC", Channel.Web, TicketPriority.High, TicketStatus.Resolved, 1, 2, 50),
                T("Tư vấn chọn size vợt", "Nguyễn Văn A", Channel.Web, TicketPriority.Low, TicketStatus.Closed, 3, 0, 72)
            );
            await db.SaveChangesAsync();
        }

        if (!await db.Calls.AnyAsync())
        {
            var agents = await db.Agents.ToListAsync();
            db.Calls.AddRange(
                new CallLog { Direction = CallDirection.Inbound, PhoneNumber = "0901234567", CustomerName = "Cửa hàng Minh Anh", AgentId = agents[0].Id, StartedAt = DateTime.Now.AddHours(-2), DurationSeconds = 245, Outcome = CallOutcome.Answered, Note = "Hỏi về hóa đơn." },
                new CallLog { Direction = CallDirection.Outbound, PhoneNumber = "0912345678", CustomerName = "Shop thời trang Hà", AgentId = agents[1].Id, StartedAt = DateTime.Now.AddHours(-5), DurationSeconds = 132, Outcome = CallOutcome.Answered, Note = "Gọi lại xác nhận đơn." },
                new CallLog { Direction = CallDirection.Inbound, PhoneNumber = "0923456789", CustomerName = "Khách vãng lai", StartedAt = DateTime.Now.AddHours(-1), DurationSeconds = 0, Outcome = CallOutcome.Missed, Note = "Nhỡ, cần gọi lại." },
                new CallLog { Direction = CallDirection.Inbound, PhoneNumber = "0934567890", CustomerName = "Đại lý Phương Nam", AgentId = agents[2].Id, StartedAt = DateTime.Now.AddHours(-26), DurationSeconds = 410, Outcome = CallOutcome.Answered, Note = "Khiếu nại giao hàng chậm." }
            );
            await db.SaveChangesAsync();
        }

        await SeedSkyCsAsync(db);
        await SeedSavedViewsAsync(db);

        if (includeRichEnterpriseDemo)
            await SafeSeedStepAsync(db, nameof(SeedRichEnterpriseDemoAsync), () => SeedRichEnterpriseDemoAsync(db));
    }

    /// <summary>
    /// Dữ liệu mồi cho cụm port 1:1 từ 2023.8A.SkyCS (SLA / Conversation / Work).
    /// Giá trị mã của 5 bảng tra cứu lấy đúng hằng số nguồn (Models/ConvStatus.cs:12-19,
    /// ConvPriority.cs:12-16, ConvSource.cs:12-15, ConvChannel.cs:12-20) — xem ConvConst.
    /// Idempotent: mỗi khối chỉ chạy khi bảng còn rỗng.
    /// </summary>
    private static async Task SafeSeedStepAsync(AppDbContext db, string stepName, Func<Task> action)
    {
        try
        {
            await action();
        }
        catch (Exception ex)
        {
            db.ChangeTracker.Clear();
            Console.Error.WriteLine($"[MiniCSKH Seeder] Bỏ qua bước lỗi '{stepName}': {ex.Message}");
        }
    }

    private static async Task SeedSkyCsAsync(AppDbContext db)
    {
        if (!await db.ConvLookups.AnyAsync())
        {
            void Them(ConvLookupKind kind, params (int code, string ten)[] ds)
            {
                foreach (var (code, ten) in ds)
                    db.ConvLookups.Add(new ConvLookup { Kind = kind, Code = code, Name = ten, NameCustomer = ten, IsSystem = true, IsActive = true });
            }
            Them(ConvLookupKind.Status,
                (ConvConst.STATUS_NEW, "Mới"), (ConvConst.STATUS_OPEN, "Đang mở"),
                (ConvConst.STATUS_PROCESSING, "Đang xử lý"), (ConvConst.STATUS_RESOLVED, "Đã giải quyết"),
                (ConvConst.STATUS_CLOSED, "Đã đóng"), (ConvConst.STATUS_WAITING_ON_CUSTOMER, "Chờ khách hàng"),
                (ConvConst.STATUS_WAITING_ON_3RD, "Chờ bên thứ ba"));
            Them(ConvLookupKind.Priority,
                (ConvConst.PRIORITY_LOW, "Thấp"), (ConvConst.PRIORITY_NORMAL, "Bình thường"),
                (ConvConst.PRIORITY_HIGH, "Cao"), (ConvConst.PRIORITY_URGENT, "Khẩn"));
            Them(ConvLookupKind.Source,
                (ConvConst.SOURCE_FACEBOOK, "Facebook"), (ConvConst.SOURCE_CALL, "Cuộc gọi"), (ConvConst.SOURCE_OTHER, "Khác"));
            Them(ConvLookupKind.Channel,
                (ConvConst.CHANNEL_EMAIL, "Email"), (ConvConst.CHANNEL_CALL, "Điện thoại"), (ConvConst.CHANNEL_SMS, "SMS"),
                (ConvConst.CHANNEL_CHAT, "Chat"), (ConvConst.CHANNEL_FACEBOOK, "Facebook"), (ConvConst.CHANNEL_ZALO, "Zalo"),
                (ConvConst.CHANNEL_YOUTUBE, "YouTube"), (ConvConst.CHANNEL_PORTAL, "Cổng khách hàng"));
            // ConvType KHÔNG có hằng số ở nguồn (Models/ConvType.cs chỉ có cột) ⇒ đây là dữ liệu mồi, không phải hằng nghiệp vụ.
            Them(ConvLookupKind.Type, (1, "Yêu cầu hỗ trợ"), (2, "Khiếu nại"), (3, "Tư vấn"), (4, "Bảo hành"));
            await db.SaveChangesAsync();
        }

        if (!await db.BizHours.AnyAsync())
        {
            db.BizHours.AddRange(
                new BizHour { Name = "Giờ hành chính (8h-17h30)", IsDefault = true },
                new BizHour { Name = "Trực 24/7", Is247 = true });
            await db.SaveChangesAsync();
        }

        if (!await db.Slas.AnyAsync())
        {
            var gio = await db.BizHours.FirstOrDefaultAsync();
            // FirstResponseTime/EveryResponseTime/ResolutionTime lưu bằng PHÚT (nguồn Models/SLA.cs:23-27)
            db.Slas.AddRange(
                new Sla { Level = "A", Description = "SLA hạng A — phản hồi 30 phút", FirstResponseTime = 30, EveryResponseTime = 60, ResolutionTime = 240, BusinessHourId = gio?.Id ?? 0, IsActive = true },
                new Sla { Level = "B", Description = "SLA hạng B — phản hồi 2 giờ", FirstResponseTime = 120, EveryResponseTime = 240, ResolutionTime = 1440, BusinessHourId = gio?.Id ?? 0, IsActive = true },
                new Sla { Level = "C", Description = "SLA hạng C — phản hồi 8 giờ", FirstResponseTime = 480, EveryResponseTime = 960, ResolutionTime = 2880, BusinessHourId = gio?.Id ?? 0, IsActive = true });
            await db.SaveChangesAsync();
        }

        if (!await db.Teams.AnyAsync())
        {
            var agents = await db.Agents.OrderBy(a => a.Id).ToListAsync();
            var t1 = new Team { Name = "Tổng đài", IsAgent = true, Description = "Tiếp nhận đa kênh", WorkAssignUserId = agents.Count > 0 ? agents[0].Id : 0 };
            var t2 = new Team { Name = "Kỹ thuật", IsTechnician = true, Description = "Xử lý sự cố", WorkAssignUserId = agents.Count > 1 ? agents[1].Id : 0 };
            db.Teams.AddRange(t1, t2);
            await db.SaveChangesAsync();
            // UserInTeam: ô PIC của ConvEdit.cshtml:236 lọc agent theo Team qua bảng này (nguồn ConvEdit.cshtml:400)
            if (agents.Count >= 3)
                db.UserInTeams.AddRange(
                    new UserInTeam { TeamId = t1.Id, UserId = agents[0].Id, Rank = "1" },
                    new UserInTeam { TeamId = t1.Id, UserId = agents[2].Id, Rank = "2" },
                    new UserInTeam { TeamId = t2.Id, UserId = agents[1].Id, Rank = "1" });
            await db.SaveChangesAsync();
        }

        if (!await db.Companies.AnyAsync())
        {
            db.Companies.AddRange(
                new Company { Name = "Công ty ABC", TaxCode = "0101234567" },
                new Company { Name = "Cửa hàng Minh Anh", TaxCode = "0107654321" });
            await db.SaveChangesAsync();
        }

        if (!await db.Products.AnyAsync())
        {
            db.Products.AddRange(
                new Product { Code = "SP01", Name = "Hóa đơn điện tử", GroupCode = "HDDT", BrandName = "VinaCore" },
                new Product { Code = "SP02", Name = "Tổng đài ảo", GroupCode = "CC", BrandName = "VinaCore" },
                new Product { Code = "SP03", Name = "Chăm sóc khách hàng", GroupCode = "CSKH", BrandName = "VinaCore" });
            await db.SaveChangesAsync();
        }

        if (!await db.WorkTypes.AnyAsync())
        {
            var team = await db.Teams.FirstOrDefaultAsync();
            db.WorkTypes.AddRange(
                new WorkType { Name = "Gọi ra cho khách", TeamId = team?.Id ?? 0, Description = "Liên hệ chủ động" },
                new WorkType { Name = "Kiểm tra hệ thống", TeamId = team?.Id ?? 0, Description = "Việc kỹ thuật" });
            await db.SaveChangesAsync();
        }

        if (!await db.WorkUnits.AnyAsync())
        {
            var wt = await db.WorkTypes.OrderBy(x => x.Id).ToListAsync();
            var team = await db.Teams.FirstOrDefaultAsync();
            db.WorkUnits.AddRange(
                new WorkUnit { Name = "Gọi xác nhận thông tin", TypeId = wt.Count > 0 ? wt[0].Id : 0, TeamId = team?.Id ?? 0, StdTime = 15 },
                new WorkUnit { Name = "Khảo sát hài lòng qua điện thoại", TypeId = wt.Count > 0 ? wt[0].Id : 0, TeamId = team?.Id ?? 0, StdTime = 30 },
                new WorkUnit { Name = "Kiểm tra log hệ thống", TypeId = wt.Count > 1 ? wt[1].Id : 0, TeamId = team?.Id ?? 0, StdTime = 60 });
            await db.SaveChangesAsync();
        }

        if (!await db.Conversations.AnyAsync())
        {
            var cty = await db.Companies.OrderBy(c => c.Id).FirstOrDefaultAsync();
            var kh = new CsCustomer
            {
                Code = "KH0001", Name = "Cửa hàng Minh Anh", PhoneNo = "0901234567",
                Email = "minhanh@shop.vn", Address = "12 Lê Lợi, Hà Nội", CompanyId = cty?.Id ?? 0
            };
            db.CsCustomers.Add(kh);
            await db.SaveChangesAsync();

            var team = await db.Teams.OrderBy(t => t.Id).FirstOrDefaultAsync();
            var sla = await db.Slas.OrderBy(s => s.Id).FirstOrDefaultAsync();
            var sp = await db.Products.OrderBy(p => p.Id).FirstOrDefaultAsync();
            var pic = await db.Agents.OrderBy(a => a.Id).Select(a => a.Id).FirstOrDefaultAsync();
            db.Conversations.Add(new Conversation
            {
                Title = "Không tải được hóa đơn PDF", CustomerId = kh.Id, CustomerName = kh.Name,
                ChannelId = ConvConst.CHANNEL_EMAIL, SourceId = ConvConst.SOURCE_OTHER, TypeId = 1,
                StatusId = ConvConst.STATUS_OPEN, PriorityId = ConvConst.PRIORITY_HIGH,
                ProductId = sp?.Id ?? 0, SLAId = sla?.Id ?? 0, TeamId = team?.Id ?? 0, PicId = pic,
                CreatorId = pic, Tags = "hóa đơn,pdf",
                Deadline = DateTime.Now.AddHours(4).ToString(SkyCsService.DangThoiGian),
                FirstResponseTime = 20, MaxResponseTime = 45
            });
            await db.SaveChangesAsync();
            kh.ConversationCount = await db.Conversations.CountAsync(c => c.CustomerId == kh.Id);
            await db.SaveChangesAsync();
        }

        // Tin nhắn & người theo dõi mẫu cho hội thoại đầu tiên (ChatController / ConvFollow)
        if (!await db.ConvMessages.AnyAsync())
        {
            var conv = await db.Conversations.OrderBy(c => c.Id).FirstOrDefaultAsync();
            var agent = await db.Agents.OrderBy(a => a.Id).FirstOrDefaultAsync();
            if (conv != null)
            {
                var m1 = new ConvMessage
                {
                    ConvId = conv.Id, ChannelId = conv.ChannelId, MessageType = "TEXT",
                    SenderType = "CUSTOMER", SenderId = conv.CustomerId,
                    SenderName = conv.CustomerName ?? "Khách hàng",
                    Body = "Chào shop, bên mình không tải được file PDF hóa đơn tháng này, nhờ hỗ trợ gấp.",
                    IsInternal = false, IsRead = true, CreatedAt = DateTime.Now.AddMinutes(-35)
                };
                var m2 = new ConvMessage
                {
                    ConvId = conv.Id, ChannelId = conv.ChannelId, MessageType = "TEXT",
                    SenderType = "AGENT", SenderId = agent?.Id ?? 0,
                    SenderName = agent?.Name ?? "Agent",
                    Body = "Chào anh/chị Minh Anh, bên em đã kiểm tra và gửi lại link PDF qua email đăng ký ạ.",
                    IsInternal = false, IsRead = true, CreatedAt = DateTime.Now.AddMinutes(-15)
                };
                db.ConvMessages.AddRange(m1, m2);
                await db.SaveChangesAsync();
                conv.LastMessageId = m2.Id;
                conv.LastMessageSumary = m2.Body;
                await db.SaveChangesAsync();
            }
        }

        if (!await db.ConvFollows.AnyAsync())
        {
            var conv = await db.Conversations.OrderBy(c => c.Id).FirstOrDefaultAsync();
            var agents = await db.Agents.OrderBy(a => a.Id).ToListAsync();
            if (conv != null && agents.Count > 1)
            {
                db.ConvFollows.Add(new ConvFollow { ConvId = conv.Id, UserId = agents[1].Id });
                await db.SaveChangesAsync();
            }
        }

        if (!await db.Works.AnyAsync())
        {
            var conv = await db.Conversations.OrderBy(c => c.Id).FirstOrDefaultAsync();
            var wt = await db.WorkTypes.OrderBy(x => x.Id).FirstOrDefaultAsync();
            var wu = await db.WorkUnits.OrderBy(x => x.Id).FirstOrDefaultAsync();
            var agent = await db.Agents.OrderBy(a => a.Id).Select(a => a.Id).FirstOrDefaultAsync();
            var moc = DateTime.Now.AddMinutes(-DateTime.Now.Minute);
            db.Works.Add(new Work
            {
                Name = "Gọi xác nhận thông tin hóa đơn", ConvId = conv?.Id ?? 0, TypeId = wt?.Id ?? 0,
                WUId = wu?.Id ?? 0, UserId = agent, CreatorId = agent, StdTime = 15, Duration = 15,
                Start = moc.AddHours(1).ToString(SkyCsService.DangThoiGian),
                End = moc.AddHours(1).AddMinutes(15).ToString(SkyCsService.DangThoiGian),
                Deadline = moc.AddHours(2).ToString(SkyCsService.DangThoiGian),
                Status = WorkStatuses.Open, Priority = WorkPriorites.Normal, WorkPlace = "Tại chỗ"
            });
            await db.SaveChangesAsync();
        }

        // Dữ liệu mồi từng phân hệ được cô lập lỗi (1 bước lỗi không bao giờ chặn các bảng còn lại trên Neon Postgres)
        await SafeSeedStepAsync(db, nameof(SeedEtTicketsAsync), () => SeedEtTicketsAsync(db));
        await SafeSeedStepAsync(db, nameof(SeedSystemSettingsAsync), () => SeedSystemSettingsAsync(db));
        await SafeSeedStepAsync(db, nameof(SeedMstCustomersAsync), () => SeedMstCustomersAsync(db));
        await SafeSeedStepAsync(db, nameof(SeedCpnCampaignsAsync), () => SeedCpnCampaignsAsync(db));
        await SafeSeedStepAsync(db, nameof(SeedKbPostsAsync), () => SeedKbPostsAsync(db));
        await SafeSeedStepAsync(db, nameof(SeedMstDepartmentsAsync), () => SeedMstDepartmentsAsync(db));
        await SafeSeedStepAsync(db, nameof(SeedMstTagsAsync), () => SeedMstTagsAsync(db));
        await SafeSeedStepAsync(db, nameof(SeedNotificationsAsync), () => SeedNotificationsAsync(db));
        await SafeSeedStepAsync(db, nameof(SeedWave5Async), () => SeedWave5Async(db));
        await SafeSeedStepAsync(db, nameof(SeedWave6Async), () => SeedWave6Async(db));
        await SafeSeedStepAsync(db, nameof(SeedWave7Async), () => SeedWave7Async(db));
        await SafeSeedStepAsync(db, nameof(SeedWave8Async), () => SeedWave8Async(db));
        await SafeSeedStepAsync(db, nameof(SeedWave9Async), () => SeedWave9Async(db));
        await SafeSeedStepAsync(db, nameof(SeedWave10Async), () => SeedWave10Async(db));
        await SafeSeedStepAsync(db, nameof(SeedWave11Async), () => SeedWave11Async(db));
        await SafeSeedStepAsync(db, nameof(SeedWave12Async), () => SeedWave12Async(db));
        await SafeSeedStepAsync(db, nameof(SeedPhase1BWorkflowsAsync), () => SeedPhase1BWorkflowsAsync(db));
        await SafeSeedStepAsync(db, nameof(SeedStoredMediaFilesAsync), () => SeedStoredMediaFilesAsync(db));
    }

    private static async Task SeedStoredMediaFilesAsync(AppDbContext db)
    {
        var nowStr = DateTime.Now.ToString(SkyCsService.DangThoiGian);

        static byte[] BuildPreviewSvg(string title, string subtitle, string badge, string line1, string line2)
        {
            var svg = $@"<svg xmlns=""http://www.w3.org/2000/svg"" width=""960"" height=""540"" viewBox=""0 0 960 540"">
  <defs>
    <linearGradient id=""bg"" x1=""0"" y1=""0"" x2=""1"" y2=""1"">
      <stop offset=""0%"" stop-color=""#f0fdf7""/>
      <stop offset=""100%"" stop-color=""#e2e8f0""/>
    </linearGradient>
  </defs>
  <rect width=""960"" height=""540"" rx=""20"" fill=""url(#bg)""/>
  <rect x=""36"" y=""36"" width=""888"" height=""468"" rx=""16"" fill=""#ffffff"" stroke=""#cbd5e1"" stroke-width=""2""/>
  <rect x=""36"" y=""36"" width=""888"" height=""72"" rx=""16"" fill=""#00703c""/>
  <text x=""68"" y=""80"" font-family=""Segoe UI, Arial, sans-serif"" font-size=""24"" font-weight=""700"" fill=""#ffffff"">VinaCore CSKH 360° — {System.Security.SecurityElement.Escape(title)}</text>
  <rect x=""740"" y=""54"" width=""156"" height=""34"" rx=""17"" fill=""#ecfdf5""/>
  <text x=""818"" y=""77"" text-anchor=""middle"" font-family=""Segoe UI, Arial, sans-serif"" font-size=""14"" font-weight=""700"" fill=""#00703c"">{System.Security.SecurityElement.Escape(badge)}</text>
  <text x=""68"" y=""158"" font-family=""Segoe UI, Arial, sans-serif"" font-size=""19"" font-weight=""700"" fill=""#0f172a"">{System.Security.SecurityElement.Escape(subtitle)}</text>
  <rect x=""68"" y=""186"" width=""824"" height=""110"" rx=""12"" fill=""#f8fafc"" stroke=""#e2e8f0""/>
  <text x=""92"" y=""228"" font-family=""Consolas, monospace"" font-size=""16"" fill=""#334155"">{System.Security.SecurityElement.Escape(line1)}</text>
  <text x=""92"" y=""264"" font-family=""Consolas, monospace"" font-size=""16"" fill=""#00703c"">{System.Security.SecurityElement.Escape(line2)}</text>
  <rect x=""68"" y=""324"" width=""396"" height=""142"" rx=""12"" fill=""#ecfdf5"" stroke=""#a7f3d0""/>
  <text x=""92"" y=""362"" font-family=""Segoe UI, Arial, sans-serif"" font-size=""15"" font-weight=""700"" fill=""#065f46"">Xác thực toàn vẹn tệp đính kèm</text>
  <text x=""92"" y=""396"" font-family=""Segoe UI, Arial, sans-serif"" font-size=""14"" fill=""#047857"">• Lưu trữ nhị phân thật trong DB VinaCore</text>
  <text x=""92"" y=""424"" font-family=""Segoe UI, Arial, sans-serif"" font-size=""14"" fill=""#047857"">• Hỗ trợ xem trực tiếp, phóng to &amp; tải xuống</text>
  <rect x=""496"" y=""324"" width=""396"" height=""142"" rx=""12"" fill=""#f8fafc"" stroke=""#e2e8f0""/>
  <text x=""520"" y=""362"" font-family=""Segoe UI, Arial, sans-serif"" font-size=""15"" font-weight=""700"" fill=""#0f172a"">Trạng thái xử lý CSKH</text>
  <text x=""520"" y=""396"" font-family=""Segoe UI, Arial, sans-serif"" font-size=""14"" fill=""#475569"">Tổ chức: VinaCore CSKH Enterprise</text>
  <text x=""520"" y=""424"" font-family=""Segoe UI, Arial, sans-serif"" font-size=""14"" fill=""#475569"">Kênh: Đa kênh eTicket / Khảo sát CSAT</text>
</svg>";
            return System.Text.Encoding.UTF8.GetBytes(svg);
        }

        static byte[] BuildSamplePdf(string heading, string[] bodyLines)
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("%PDF-1.4");
            var objs = new List<string>();
            objs.Add("1 0 obj << /Type /Catalog /Pages 2 0 R >> endobj");
            objs.Add("2 0 obj << /Type /Pages /Kids [3 0 R] /Count 1 >> endobj");
            objs.Add("3 0 obj << /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] /Resources << /Font << /F1 4 0 R >> >> /Contents 5 0 R >> endobj");
            objs.Add("4 0 obj << /Type /Font /Subtype /Type1 /BaseFont /Helvetica >> endobj");
            static string Esc(string s) => s.Replace("\\", "\\\\").Replace("(", "\\(").Replace(")", "\\)");
            var stream = new System.Text.StringBuilder();
            stream.AppendLine("BT");
            stream.AppendLine("/F1 18 Tf 50 780 Td (" + Esc(heading) + ") Tj");
            stream.AppendLine("/F1 11 Tf 0 -32 Td");
            foreach (var l in bodyLines)
            {
                stream.AppendLine("(" + Esc(l) + ") Tj 0 -20 Td");
            }
            stream.AppendLine("ET");
            var streamStr = stream.ToString();
            objs.Add($"5 0 obj << /Length {System.Text.Encoding.ASCII.GetByteCount(streamStr)} >> stream\n{streamStr}endstream endobj");

            var offsets = new List<int>();
            foreach (var o in objs)
            {
                offsets.Add(System.Text.Encoding.ASCII.GetByteCount(sb.ToString()));
                sb.AppendLine(o);
            }
            var xrefPos = System.Text.Encoding.ASCII.GetByteCount(sb.ToString());
            sb.AppendLine($"xref\n0 {objs.Count + 1}\n0000000000 65535 f ");
            foreach (var off in offsets) sb.AppendLine($"{off:D10} 00000 n ");
            sb.AppendLine($"trailer << /Size {objs.Count + 1} /Root 1 0 R >>\nstartxref\n{xrefPos}\n%%EOF");
            return System.Text.Encoding.ASCII.GetBytes(sb.ToString());
        }

        async Task<StoredMediaFile> EnsureMediaAsync(string legacyPath, string fileName, string contentType, byte[] bytes)
        {
            var existing = await db.StoredMediaFiles.FirstOrDefaultAsync(x => x.LegacyPath == legacyPath || x.FileName == fileName);
            if (existing != null) return existing;
            var md5 = Convert.ToHexString(System.Security.Cryptography.MD5.HashData(bytes)).ToLowerInvariant();
            var m = new StoredMediaFile
            {
                FileKey = Guid.NewGuid().ToString("N"),
                FileName = fileName,
                ContentType = contentType,
                SizeBytes = bytes.LongLength,
                Md5Hash = md5,
                LegacyPath = legacyPath,
                ContentBytes = bytes,
                UploadedBy = "system",
                UploadedAtUtc = DateTime.UtcNow
            };
            db.StoredMediaFiles.Add(m);
            await db.SaveChangesAsync();
            return m;
        }

        var imgErr = await EnsureMediaAsync(
            "/uploads/eticket/anh-loi-pdf-0004521.png",
            "anh-loi-pdf-0004521.png",
            "image/svg+xml",
            BuildPreviewSvg(
                "Ảnh chụp hiện trường eTicket #ET20260001",
                "Tệp đính kèm: anh-loi-pdf-0004521.png · Mã phiếu ET20260001",
                "ATTICKET",
                "Mo ta: Khach hang phan anh loi hien thi font chu khi xuat file PDF hoa don #0004521",
                "Ket qua: Da luu tep nhi phan that & dinh kem thanh cong vao ho so xu ly CSKH"));

        var pdfGuide = await EnsureMediaAsync(
            "/uploads/survey/huong-dan-khao-sat.pdf",
            "huong-dan-khao-sat.pdf",
            "application/pdf",
            BuildSamplePdf(
                "VinaCore CSKH 360 - Huong dan Khao sat Chat luong Dich vu",
                [
                    "Ma phieu khao sat: SV_TK_001",
                    "Muc tieu: Danh gia muc do hai long CSAT & chi so NPS sau khi dong eTicket.",
                    "Quy trinh 3 buoc:",
                    "  1. Tu dong gui link khao sat qua Zalo ZNS / Email sau 5 phut dong phieu.",
                    "  2. Ghi nhan diem CSAT (1-5 sao) va phan hoi chi tiet tu khach hang.",
                    "  3. Tu dong tao phieu Recovery Ticket neu khach danh gia <= 2 sao.",
                    "Tai lieu chinh thuc duoc luu tru truc tiep trong he thong VinaCore CSKH."
                ]));

        var imgSurvey = await EnsureMediaAsync(
            "/uploads/survey/bien-ban-nghiem-thu-cskh.svg",
            "bien-ban-nghiem-thu-cskh.svg",
            "image/svg+xml",
            BuildPreviewSvg(
                "Biên bản Khảo sát Hài lòng Khách hàng (CSAT 5/5)",
                "Tệp đính kèm: bien-ban-nghiem-thu-cskh.svg · Chiến dịch CSAT Q4/2026",
                "SURVEY",
                "Khach hang: Cong ty CP Cong nghe Tam Viet · Diem CSAT: 5/5 · NPS: 10/10",
                "Ghi chu: Tong dai vien Nguyen Thu Ha ho tro nhanh chong, dung han SLA"));

        // Cập nhật đường dẫn cũ sang endpoint thật /api/v1/files/{id} và bổ sung mẫu đa dạng
        var legacyBiz = await db.BizAttachFiles.Where(x => x.FilePath.StartsWith("/uploads/")).ToListAsync();
        foreach (var b in legacyBiz)
        {
            if (b.FileName.Contains("anh-loi-pdf", StringComparison.OrdinalIgnoreCase))
            {
                b.FilePath = $"/api/v1/files/{imgErr.Id}";
                b.FileMD5Hash = imgErr.Md5Hash;
            }
            else if (b.FileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
            {
                b.FilePath = $"/api/v1/files/{pdfGuide.Id}";
                b.FileMD5Hash = pdfGuide.Md5Hash;
            }
        }
        if (await db.BizAttachFiles.CountAsync() < 3)
        {
            if (!await db.BizAttachFiles.AnyAsync(x => x.FileName == pdfGuide.FileName))
            {
                db.BizAttachFiles.Add(new BizAttachFile
                {
                    FileName = pdfGuide.FileName,
                    FileMD5Hash = pdfGuide.Md5Hash,
                    FilePath = $"/api/v1/files/{pdfGuide.Id}",
                    UploadDTime = nowStr,
                    BizAttachType = "SURVEY",
                    BizAttachCode = "SV_TK_001",
                    LogLUDTimeUTC = nowStr,
                    LogLUBy = "system"
                });
            }
            if (!await db.BizAttachFiles.AnyAsync(x => x.FileName == imgSurvey.FileName))
            {
                db.BizAttachFiles.Add(new BizAttachFile
                {
                    FileName = imgSurvey.FileName,
                    FileMD5Hash = imgSurvey.Md5Hash,
                    FilePath = $"/api/v1/files/{imgSurvey.Id}",
                    UploadDTime = nowStr,
                    BizAttachType = "SURVEY",
                    BizAttachCode = "SV_TK_002",
                    LogLUDTimeUTC = nowStr,
                    LogLUBy = "system"
                });
            }
        }

        var legacySurveyAtt = await db.CpnSurveyTicketETAttachFiles.Where(x => x.FilePath.StartsWith("/uploads/")).ToListAsync();
        foreach (var sa in legacySurveyAtt)
        {
            sa.FilePath = $"/api/v1/files/{pdfGuide.Id}";
            sa.FileMD5Hash = pdfGuide.Md5Hash;
            sa.FileSize = pdfGuide.SizeBytes;
        }
        var legacyFileSv = await db.FileSvFiles.Where(x => x.FileUrl != null && x.FileUrl.StartsWith("/files/")).ToListAsync();
        foreach (var fs in legacyFileSv)
        {
            fs.FileUrl = $"/api/v1/files/{imgErr.Id}";
            fs.FileMD5Hash = imgErr.Md5Hash;
            fs.FileSize = imgErr.SizeBytes;
        }
        await db.SaveChangesAsync();
    }

    private static async Task SeedPhase1BWorkflowsAsync(AppDbContext db)
    {
        if (!await db.MstTicketResolutionCodes.AnyAsync())
        {
            db.MstTicketResolutionCodes.AddRange(
                new MstTicketResolutionCode { ResolutionCode = "RES_FIXED_CONFIG", ResolutionName = "Đã cấu hình & khắc phục lỗi", RootCauseCategory = "CONFIG_ISSUE", RequireAttachment = false, FlagActive = "1" },
                new MstTicketResolutionCode { ResolutionCode = "RES_USER_GUIDED", ResolutionName = "Đã hướng dẫn khách hàng sử dụng", RootCauseCategory = "USER_GUIDE", RequireAttachment = false, FlagActive = "1" },
                new MstTicketResolutionCode { ResolutionCode = "RES_BUG_PATCHED", ResolutionName = "Đã cập nhật bản vá phần mềm", RootCauseCategory = "SOFTWARE_BUG", RequireAttachment = true, FlagActive = "1" },
                new MstTicketResolutionCode { ResolutionCode = "RES_INVOICE_ADJ", ResolutionName = "Đã điều chỉnh / phát hành lại hóa đơn", RootCauseCategory = "BILLING_ERROR", RequireAttachment = false, FlagActive = "1" },
                new MstTicketResolutionCode { ResolutionCode = "RES_WARRANTY_DONE", ResolutionName = "Đã xử lý bảo hành / đổi trả", RootCauseCategory = "HARDWARE_WARRANTY", RequireAttachment = true, FlagActive = "1" },
                new MstTicketResolutionCode { ResolutionCode = "RES_COMPENSATED", ResolutionName = "Đã bồi hoàn / thỏa thuận đền bù", RootCauseCategory = "SLA_BREACH", RequireAttachment = false, FlagActive = "1" }
            );
            await db.SaveChangesAsync();
        }

        if (!await db.MstSlaHolidays.AnyAsync())
        {
            db.MstSlaHolidays.AddRange(
                new MstSlaHoliday { HolidayDate = "2026-01-01", HolidayName = "Tết Dương lịch", IsRecurringYearly = true, FlagActive = "1" },
                new MstSlaHoliday { HolidayDate = "2026-04-30", HolidayName = "Ngày Giải phóng miền Nam", IsRecurringYearly = true, FlagActive = "1" },
                new MstSlaHoliday { HolidayDate = "2026-05-01", HolidayName = "Ngày Quốc tế Lao động", IsRecurringYearly = true, FlagActive = "1" },
                new MstSlaHoliday { HolidayDate = "2026-09-02", HolidayName = "Ngày Quốc khánh", IsRecurringYearly = true, FlagActive = "1" }
            );
            await db.SaveChangesAsync();
        }

        if (!await db.CpnSurveyTokens.AnyAsync())
        {
            var solved = await db.EtTickets.OrderBy(t => t.Id).Take(3).ToListAsync();
            var nowStr = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
            if (solved.Count > 0)
            {
                var samples = new List<CpnSurveyToken>();
                for (var i = 0; i < solved.Count; i++)
                {
                    var t = solved[i];
                    var tok = $"SV_{t.TicketID}_{i + 1}";
                    t.SurveyToken ??= tok;
                    samples.Add(new CpnSurveyToken
                    {
                        Token = tok,
                        TicketID = t.TicketID,
                        CustomerCodeSys = t.CustomerCodeSys,
                        CustomerName = t.CustomerName,
                        CustomerPhone = t.CustomerPhoneNo,
                        CustomerEmail = t.CustomerEmail,
                        AgentCode = t.AgentCode,
                        AgentName = t.AgentName,
                        CsatScore = i == 0 ? 5 : (i == 1 ? 4 : 0),
                        NpsScore = i == 0 ? 10 : (i == 1 ? 8 : -1),
                        Comment = i == 0 ? "Xử lý rất nhanh, hỗ trợ tận tình." : (i == 1 ? "Hài lòng với chất lượng tổng đài." : null),
                        Status = i < 2 ? "RESPONDED" : "PENDING",
                        CreatedAtUtc = nowStr,
                        RespondedAtUtc = i < 2 ? nowStr : null
                    });
                }
                db.CpnSurveyTokens.AddRange(samples);
                await db.SaveChangesAsync();
            }
        }
    }

    private static async Task SeedMstCustomersAsync(AppDbContext db)
    {
        if (await db.MstCustomers.AnyAsync()) return;
        var now = DateTime.Now;
        db.MstCustomers.AddRange(
            new MstCustomer
            {
                CustomerCode = "KH0001", CustomerName = "Cửa hàng Minh Anh",
                Phone = "0901234567", Email = "minhanh@shop.vn", Address = "12 Lê Lợi, Hoàn Kiếm, Hà Nội",
                Status = MstCustomerConst.STATUS_ACTIVE, CreatedBy = "system", CreatedDate = now.AddDays(-10)
            },
            new MstCustomer
            {
                CustomerCode = "KH0002", CustomerName = "Công ty ABC",
                Phone = "0912345678", Email = "ketoan@abc.vn", Address = "88 Trần Hưng Đạo, Hà Nội",
                Status = MstCustomerConst.STATUS_ACTIVE, CreatedBy = "system", CreatedDate = now.AddDays(-7)
            },
            new MstCustomer
            {
                CustomerCode = "KH0003", CustomerName = "Đại lý Phương Nam",
                Phone = "0934567890", Email = "sales@phuongnam.vn", Address = "45 Nguyễn Huệ, Quận 1, TP.HCM",
                Status = MstCustomerConst.STATUS_ACTIVE, CreatedBy = "system", CreatedDate = now.AddDays(-5)
            },
            new MstCustomer
            {
                CustomerCode = "KH0004", CustomerName = "Shop thời trang Hà",
                Phone = "0987654321", Email = "ha.shop@gmail.com", Address = "102 Cầu Giấy, Hà Nội",
                Status = MstCustomerConst.STATUS_INACTIVE, CreatedBy = "system", CreatedDate = now.AddDays(-2)
            });
        await db.SaveChangesAsync();
    }

    private static async Task SeedCpnCampaignsAsync(AppDbContext db)
    {
        if (await db.CpnCampaigns.AnyAsync()) return;
        var now = DateTime.Today;
        var ag0 = await db.Agents.OrderBy(a => a.Id).FirstOrDefaultAsync();
        var ag1 = await db.Agents.OrderBy(a => a.Id).Skip(1).FirstOrDefaultAsync();

        db.CpnCampaigns.AddRange(
            new CpnCampaign
            {
                CampaignCode = "CPN2612001", CampaignName = "Khảo sát CSAT sau xử lý eTicket Q4",
                CampaignType = "SURVEY", StartDate = now.AddDays(-3), EndDate = now.AddDays(14),
                Status = CpnCampaignConst.STATUS_RUNNING,
                Description = "Chiến dịch gọi ra khảo sát mức độ hài lòng của khách hàng sau khi đóng ticket.",
                CreatedBy = "system", CreatedDate = now.AddDays(-3)
            },
            new CpnCampaign
            {
                CampaignCode = "CPN2612002", CampaignName = "Chăm sóc gia hạn gói Hóa đơn điện tử",
                CampaignType = "CALL", StartDate = now.AddDays(1), EndDate = now.AddDays(30),
                Status = CpnCampaignConst.STATUS_DRAFT,
                Description = "Nhắc lịch gia hạn chữ ký số & hóa đơn điện tử trước 30 ngày.",
                CreatedBy = "system", CreatedDate = now.AddDays(-1)
            });
        await db.SaveChangesAsync();

        if (!await db.CpnCampaignCustomers.AnyAsync())
        {
            db.CpnCampaignCustomers.AddRange(
                new CpnCampaignCustomer
                {
                    CampaignCode = "CPN2612001", CustomerCode = "KH0001", CustomerName = "Cửa hàng Minh Anh",
                    Phone = "0901234567", Email = "minhanh@shop.vn",
                    AgentCode = ag0?.Email ?? "ha@cskh.vn", AgentName = ag0?.Name ?? "Nguyễn Thu Hà",
                    CallStatus = CpnCampaignConst.CALL_CONTACTED, SurveyScore = 5,
                    SurveyComment = "Hỗ trợ xử lý hóa đơn PDF rất nhanh.", AssignedDate = now.AddDays(-2), SurveyedDate = now.AddDays(-1)
                },
                new CpnCampaignCustomer
                {
                    CampaignCode = "CPN2612001", CustomerCode = "KH0002", CustomerName = "Công ty ABC",
                    Phone = "0912345678", Email = "ketoan@abc.vn",
                    AgentCode = ag1?.Email ?? "minh@cskh.vn", AgentName = ag1?.Name ?? "Trần Văn Minh",
                    CallStatus = CpnCampaignConst.CALL_PENDING, AssignedDate = now.AddDays(-1)
                });
            await db.SaveChangesAsync();
        }
    }

    private static async Task SeedKbPostsAsync(AppDbContext db)
    {
        if (await db.KbPosts.AnyAsync()) return;
        var now = DateTime.Now;
        db.KbPosts.AddRange(
            new KbPost
            {
                PostId = "KB26120001", Title = "Cách tra cứu và tải hóa đơn điện tử PDF/XML",
                Summary = "Hướng dẫn tra cứu hóa đơn theo mã MCCQThue và xử lý lỗi trang trắng khi tải PDF.",
                Content = "Bước 1: Truy cập cổng tra cứu hóa đơn.\nBước 2: Nhập mã tra cứu MCCQThue hoặc mã số thuế.\nBước 3: Chọn Tải PDF hoặc XML. Nếu trình duyệt chặn popup, bật cho phép tải xuống.",
                CategoryCode = "HOA_DON", IsPublished = true, ViewCount = 128,
                CreatedBy = "system", CreatedDate = now.AddDays(-15)
            },
            new KbPost
            {
                PostId = "KB26120002", Title = "Quy trình đổi trả và bảo hành sản phẩm trong 7 ngày",
                Summary = "Điều kiện tiếp nhận đổi trả sản phẩm còn nguyên tem và hóa đơn hợp lệ.",
                Content = "Khách hàng được đổi trả miễn phí trong vòng 7 ngày kể từ ngày nhận hàng nếu sản phẩm còn nguyên tem niêm phong, đầy đủ phụ kiện và hóa đơn.",
                CategoryCode = "CHINH_SACH", IsPublished = true, ViewCount = 342,
                CreatedBy = "system", CreatedDate = now.AddDays(-12)
            },
            new KbPost
            {
                PostId = "KB26120003", Title = "Thời gian giao hàng COD toàn quốc và xử lý đơn trễ",
                Summary = "Cam kết thời gian giao hàng nội thành 1-2 ngày, liên tỉnh 3-5 ngày.",
                Content = "Nội thành Hà Nội/TP.HCM: 1-2 ngày làm việc. Tuyến tỉnh: 3-5 ngày làm việc. Nếu trễ quá 24h so với dự kiến, agent tạo phiếu COMPLAINT chuyển bộ phận vận chuyển.",
                CategoryCode = "VAN_CHUYEN", IsPublished = true, ViewCount = 210,
                CreatedBy = "system", CreatedDate = now.AddDays(-8)
            },
            new KbPost
            {
                PostId = "KB26120004", Title = "Hướng dẫn cấu hình chữ ký số USB Token (bản nháp nội bộ)",
                Summary = "Tài liệu kỹ thuật nội bộ kiểm tra driver ký số trên Windows.",
                Content = "Kiểm tra dịch vụ Token Manager đang chạy, cập nhật phiên bản Java/Plugin ký số mới nhất.",
                CategoryCode = "KY_THUAT", IsPublished = false, ViewCount = 14,
                CreatedBy = "system", CreatedDate = now.AddDays(-1)
            });
        await db.SaveChangesAsync();
    }

    private static async Task SeedMstDepartmentsAsync(AppDbContext db)
    {
        if (await db.MstDepartments.AnyAsync()) return;
        var now = DateTime.Now;
        db.MstDepartments.AddRange(
            new MstDepartment
            {
                OrgCode = "ORG_DEFAULT",
                DepartmentCode = "ROOT",
                DepartmentName = "Trung tâm Chăm sóc Khách hàng",
                ParentCode = null,
                Desc = "Đơn vị chủ quản điều phối CSKH đa kênh",
                Status = MstDepartmentConst.STATUS_ACTIVE,
                NNTCode = "NNT_001",
                CreatedBy = "system",
                CreatedDate = now.AddDays(-30)
            },
            new MstDepartment
            {
                OrgCode = "ORG_DEFAULT",
                DepartmentCode = "CSKH",
                DepartmentName = "Phòng Tiếp nhận & Tổng đài",
                ParentCode = "ROOT",
                Desc = "Tiếp nhận eTicket, cuộc gọi và chat đa kênh",
                Status = MstDepartmentConst.STATUS_ACTIVE,
                NNTCode = "NNT_001",
                CreatedBy = "system",
                CreatedDate = now.AddDays(-25)
            },
            new MstDepartment
            {
                OrgCode = "ORG_DEFAULT",
                DepartmentCode = "TECH",
                DepartmentName = "Phòng Hỗ trợ Kỹ thuật",
                ParentCode = "ROOT",
                Desc = "Xử lý sự cố hóa đơn điện tử, chữ ký số và API",
                Status = MstDepartmentConst.STATUS_ACTIVE,
                NNTCode = "NNT_001",
                CreatedBy = "system",
                CreatedDate = now.AddDays(-25)
            },
            new MstDepartment
            {
                OrgCode = "ORG_DEFAULT",
                DepartmentCode = "VIP",
                DepartmentName = "Tổ Chăm sóc Khách hàng VIP",
                ParentCode = "CSKH",
                Desc = "Đơn vị chuyên trách khách hàng doanh nghiệp trọng điểm",
                Status = MstDepartmentConst.STATUS_ACTIVE,
                NNTCode = "NNT_001",
                CreatedBy = "system",
                CreatedDate = now.AddDays(-10)
            });
        await db.SaveChangesAsync();
    }

    private static async Task SeedMstTagsAsync(AppDbContext db)
    {
        if (await db.MstTags.AnyAsync()) return;
        var now = DateTime.Now;
        db.MstTags.AddRange(
            new MstTag
            {
                TagCode = "VIP",
                TagName = "Khách hàng VIP",
                TagType = "CUSTOMER",
                Color = "#6d28d9",
                Desc = "Nhãn ưu tiên SLA cao cho khách hàng trọng điểm",
                Status = MstTagConst.STATUS_ACTIVE,
                NNTCode = "NNT_001",
                CreatedBy = "system",
                CreatedDate = now.AddDays(-20)
            },
            new MstTag
            {
                TagCode = "KHAN",
                TagName = "Xử lý khẩn",
                TagType = "ETICKET",
                Color = "#dc2626",
                Desc = "Phiếu hỗ trợ cần phản hồi ngay trong 30 phút",
                Status = MstTagConst.STATUS_ACTIVE,
                NNTCode = "NNT_001",
                CreatedBy = "system",
                CreatedDate = now.AddDays(-18)
            },
            new MstTag
            {
                TagCode = "HOADON",
                TagName = "Hóa đơn điện tử",
                TagType = "ETICKET",
                Color = "#2563eb",
                Desc = "Yêu cầu liên quan xuất/tải/điều chỉnh hóa đơn",
                Status = MstTagConst.STATUS_ACTIVE,
                NNTCode = "NNT_001",
                CreatedBy = "system",
                CreatedDate = now.AddDays(-15)
            },
            new MstTag
            {
                TagCode = "KHIEUNAI",
                TagName = "Khiếu nại dịch vụ",
                TagType = "CONVERSATION",
                Color = "#d97706",
                Desc = "Hội thoại phản ánh chất lượng hoặc trễ tiến độ",
                Status = MstTagConst.STATUS_ACTIVE,
                NNTCode = "NNT_001",
                CreatedBy = "system",
                CreatedDate = now.AddDays(-12)
            },
            new MstTag
            {
                TagCode = "LUUTRU",
                TagName = "Nhãn tạm ngưng",
                TagType = "GENERAL",
                Color = "#64748b",
                Desc = "Nhãn mẫu ở trạng thái ngưng hoạt động",
                Status = MstTagConst.STATUS_INACTIVE,
                NNTCode = "NNT_001",
                CreatedBy = "system",
                CreatedDate = now.AddDays(-5)
            });
        await db.SaveChangesAsync();
    }

    private static async Task SeedNotificationsAsync(AppDbContext db)
    {
        if (await db.Notifications.AnyAsync()) return;
        var now = DateTime.Now;
        db.Notifications.AddRange(
            new Notification
            {
                NotifyID = "NTF26120001",
                Title = "Cảnh báo eTicket sắp quá hạn SLA",
                Content = "Phiếu ET26120002 (Công ty ABC) còn 30 phút đến hạn xử lý SLA hạng B.",
                SendDate = now.AddHours(-2),
                SenderCode = "system",
                ReceiverCode = "minh@cskh.vn",
                IsRead = false,
                Status = NotificationConst.STATUS_SENT,
                NNTCode = "NNT_001"
            },
            new Notification
            {
                NotifyID = "NTF26120002",
                Title = "Phân công xử lý phiếu mới từ Tổng đài",
                Content = "Bạn được giao phụ trách phiếu hỗ trợ xuất hóa đơn điện tử PDF cho Cửa hàng Minh Anh.",
                SendDate = now.AddHours(-5),
                SenderCode = "system",
                ReceiverCode = "ha@cskh.vn",
                IsRead = true,
                Status = NotificationConst.STATUS_SENT,
                NNTCode = "NNT_001"
            },
            new Notification
            {
                NotifyID = "NTF26120003",
                Title = "Lịch bảo trì hệ thống Zalo OA định kỳ",
                Content = "Hệ thống kết nối Zalo OA sẽ đồng bộ mẫu thông báo ZNS vào 23:00 hôm nay.",
                SendDate = now.AddDays(-1),
                SenderCode = "ha@cskh.vn",
                ReceiverCode = NotificationConst.RECEIVER_ALL,
                IsRead = false,
                Status = NotificationConst.STATUS_SENT,
                NNTCode = "NNT_001"
            },
            new Notification
            {
                NotifyID = "NTF26120004",
                Title = "Thông báo nháp chiến dịch CSAT Q4",
                Content = "Dự thảo thông báo nhắc agent hoàn tất khảo sát hài lòng khách hàng cuối quý.",
                SendDate = now.AddDays(-2),
                SenderCode = "lan@cskh.vn",
                ReceiverCode = "ha@cskh.vn",
                IsRead = false,
                Status = NotificationConst.STATUS_DRAFT,
                NNTCode = "NNT_001"
            });
        await db.SaveChangesAsync();
    }

    private static async Task SeedWave5Async(AppDbContext db)
    {
        var nowStr = DateTime.Now.ToString(SkyCsService.DangThoiGian);
        var todayStr = DateTime.Today.AddDays(14).ToString("yyyy-MM-dd");

        if (!await db.CpnSurveyTickets.AnyAsync())
        {
            db.CpnSurveyTickets.AddRange(
                new CpnSurveyTicket
                {
                    CpnSvTicketCode = "SVT26120001",
                    CpnSvTicketName = "Khảo sát hài lòng xử lý eTicket Q4/2026",
                    SurveyScope = CpnSurveyZaloConst.SCOPE_SOLVED,
                    CompleteDate = todayStr,
                    QtyTicket = 2,
                    QtySent = 2,
                    QtyRespond = 1,
                    DeploySuccessRate = 100m,
                    SatisfactionRate = 90m,
                    TicketType = "INCIDENT",
                    OrgIDCreate = "ORG_DEFAULT",
                    OrgNameCreate = "Trung tâm Chăm sóc Khách hàng",
                    AgentTicketTypeName = "Sự cố kỹ thuật",
                    CustomerTicketTypeName = "Báo lỗi kỹ thuật",
                    CreateDTimeUTC = nowStr,
                    CreateBy = "ha@cskh.vn",
                    CreateByName = "Nguyễn Thu Hà",
                    ApproveDTimeUTC = nowStr,
                    ApproveBy = "ha@cskh.vn",
                    ApproveByName = "Nguyễn Thu Hà",
                    CpnSvTKStatus = CpnSurveyZaloConst.STATUS_APPROVE,
                    LogLUDTimeUTC = nowStr,
                    LogLUBy = "ha@cskh.vn"
                },
                new CpnSurveyTicket
                {
                    CpnSvTicketCode = "SVT26120002",
                    CpnSvTicketName = "Khảo sát chất lượng tổng đài CSKH",
                    SurveyScope = CpnSurveyZaloConst.SCOPE_DEPARTMENT,
                    CompleteDate = todayStr,
                    QtyTicket = 1,
                    QtySent = 0,
                    QtyRespond = 0,
                    DeploySuccessRate = 0m,
                    SatisfactionRate = 0m,
                    TicketType = "SUPPORT",
                    OrgIDCreate = "ORG_DEFAULT",
                    OrgNameCreate = "Trung tâm Chăm sóc Khách hàng",
                    AgentTicketTypeName = "Yêu cầu hỗ trợ",
                    CustomerTicketTypeName = "Hỗ trợ khách hàng",
                    CreateDTimeUTC = nowStr,
                    CreateBy = "lan@cskh.vn",
                    CreateByName = "Lê Thị Lan",
                    CpnSvTKStatus = CpnSurveyZaloConst.STATUS_PENDING,
                    LogLUDTimeUTC = nowStr,
                    LogLUBy = "lan@cskh.vn"
                });

            db.EtTicketCpnSurveys.AddRange(
                new EtTicketCpnSurvey
                {
                    TicketID = $"ET{DateTime.Now:yyMMdd}0003",
                    ColCode = "CSAT_SCORE",
                    CpnSvTicketCode = "SVT26120001",
                    ColValue = "5",
                    ColCaption = "Mức độ hài lòng (1-5)",
                    ColDataType = "NUMBER",
                    OrderIdx = 1,
                    FlagIsColDynamic = false,
                    FlagIsNotNull = true,
                    CreateDTimeUTC = nowStr,
                    CreateBy = "ha@cskh.vn",
                    RespondDTimeUTC = nowStr,
                    RespondBy = "KH0003",
                    LogLUDTimeUTC = nowStr,
                    LogLUBy = "KH0003"
                },
                new EtTicketCpnSurvey
                {
                    TicketID = $"ET{DateTime.Now:yyMMdd}0001",
                    ColCode = "CSAT_SCORE",
                    CpnSvTicketCode = "SVT26120001",
                    ColValue = null,
                    ColCaption = "Mức độ hài lòng (1-5)",
                    ColDataType = "NUMBER",
                    OrderIdx = 1,
                    FlagIsColDynamic = false,
                    FlagIsNotNull = true,
                    CreateDTimeUTC = nowStr,
                    CreateBy = "ha@cskh.vn",
                    LogLUDTimeUTC = nowStr,
                    LogLUBy = "ha@cskh.vn"
                });
            await db.SaveChangesAsync();
        }

        if (!await db.CpnZaloCampaigns.AnyAsync())
        {
            db.CpnZaloCampaigns.AddRange(
                new CpnZaloCampaign
                {
                    ZaloCpnCode = "ZCPN26120001",
                    ZaloCpnName = "Thông báo gia hạn dịch vụ CSKH qua ZNS",
                    CampaignTypeCode = "ZALO",
                    ZaloSendType = CpnSurveyZaloConst.ZALO_SEND_ZNS,
                    SubFormCode = "ZNS_RENEW_01",
                    SubFormName = "Mẫu ZNS Gia hạn gói tổng đài",
                    IDZNS = "284910",
                    ZaloCpnStatus = CpnSurveyZaloConst.STATUS_APPROVE,
                    QtyMsg = 2,
                    QtySent = 1,
                    QtyNotSent = 1,
                    QtySuccess = 1,
                    QtyNotSuccess = 0,
                    CreateDTimeUTC = nowStr,
                    CreateBy = "ha@cskh.vn",
                    ApproveDTimeUTC = nowStr,
                    AprroveBy = "ha@cskh.vn",
                    LogLUDTimeUTC = nowStr,
                    LogLUBy = "ha@cskh.vn"
                },
                new CpnZaloCampaign
                {
                    ZaloCpnCode = "ZCPN26120002",
                    ZaloCpnName = "Chăm sóc khách hàng VIP cuối năm",
                    CampaignTypeCode = "PROMO",
                    ZaloSendType = CpnSurveyZaloConst.ZALO_SEND_ZNS,
                    SubFormCode = "ZNS_VIP_02",
                    SubFormName = "Mẫu ZNS Tri ân khách hàng VIP",
                    IDZNS = "284925",
                    ZaloCpnStatus = CpnSurveyZaloConst.STATUS_PENDING,
                    QtyMsg = 1,
                    QtySent = 0,
                    QtyNotSent = 1,
                    QtySuccess = 0,
                    QtyNotSuccess = 0,
                    CreateDTimeUTC = nowStr,
                    CreateBy = "lan@cskh.vn",
                    LogLUDTimeUTC = nowStr,
                    LogLUBy = "lan@cskh.vn"
                });

            db.CpnZaloCampaignDtls.AddRange(
                new CpnZaloCampaignDtl
                {
                    ZaloCpnCode = "ZCPN26120001",
                    Idx = 1,
                    CustomerCodeSys = "CUS_SYS_0001",
                    CustomerCode = "KH0001",
                    CustomerName = "Cửa hàng Minh Anh",
                    CustomerPhone = "0901234567",
                    ZaloUserID = "ZUID_0001",
                    FlagSentZalo = true,
                    FlagSentSuccess = true,
                    SentDTimeUTC = nowStr,
                    SentBy = "ha@cskh.vn",
                    ZaloCpnDtlStatus = "SENT_OK",
                    TrackingId = "TRK_26120001_1",
                    LogLUDTimeUTC = nowStr,
                    LogLUBy = "ha@cskh.vn"
                },
                new CpnZaloCampaignDtl
                {
                    ZaloCpnCode = "ZCPN26120001",
                    Idx = 2,
                    CustomerCodeSys = "CUS_SYS_0002",
                    CustomerCode = "KH0002",
                    CustomerName = "Công ty ABC",
                    CustomerPhone = "0912345678",
                    FlagSentZalo = false,
                    FlagSentSuccess = false,
                    ZaloCpnDtlStatus = "PENDING",
                    LogLUDTimeUTC = nowStr,
                    LogLUBy = "ha@cskh.vn"
                },
                new CpnZaloCampaignDtl
                {
                    ZaloCpnCode = "ZCPN26120002",
                    Idx = 1,
                    CustomerCodeSys = "CUS_SYS_0003",
                    CustomerCode = "KH0003",
                    CustomerName = "Đại lý Phương Nam",
                    CustomerPhone = "0934567890",
                    FlagSentZalo = false,
                    FlagSentSuccess = false,
                    ZaloCpnDtlStatus = "PENDING",
                    LogLUDTimeUTC = nowStr,
                    LogLUBy = "lan@cskh.vn"
                });
            await db.SaveChangesAsync();
        }

        if (!await db.SysUsers.AnyAsync())
        {
            var demoUserHash = PasswordHashHelper.Hash(DemoPassword());
            db.SysUsers.AddRange(
                new SysUser
                {
                    UserCode = "ha@cskh.vn",
                    UserName = "Nguyễn Thu Hà",
                    EMail = "ha@cskh.vn",
                    PhoneNo = "0901112233",
                    OrganCode = "ORG_DEFAULT",
                    DepartmentCode = "CSKH",
                    DepartmentName = "Phòng Tiếp nhận & Tổng đài",
                    Position = "Trưởng nhóm CSKH",
                    FlagSysAdmin = SysUserGroupConst.FLAG_ACTIVE,
                    FlagNNTAdmin = SysUserGroupConst.FLAG_ACTIVE,
                    FlagActive = SysUserGroupConst.FLAG_ACTIVE,
                    GroupName = "GRP_ADMIN",
                    AgentId = "AG_101",
                    ExtId = "101",
                    Alias = "101",
                    PasswordHash = demoUserHash,
                    LogLUDTimeUTC = nowStr,
                    LogLUBy = "system"
                },
                new SysUser
                {
                    UserCode = "minh@cskh.vn",
                    UserName = "Trần Văn Minh",
                    EMail = "minh@cskh.vn",
                    PhoneNo = "0902223344",
                    OrganCode = "ORG_DEFAULT",
                    DepartmentCode = "TECH",
                    DepartmentName = "Phòng Hỗ trợ Kỹ thuật",
                    Position = "Kỹ sư hỗ trợ",
                    FlagActive = SysUserGroupConst.FLAG_ACTIVE,
                    GroupName = "GRP_TECH",
                    AgentId = "AG_102",
                    ExtId = "102",
                    Alias = "102",
                    PasswordHash = demoUserHash,
                    LogLUDTimeUTC = nowStr,
                    LogLUBy = "system"
                },
                new SysUser
                {
                    UserCode = "lan@cskh.vn",
                    UserName = "Lê Thị Lan",
                    EMail = "lan@cskh.vn",
                    PhoneNo = "0903334455",
                    OrganCode = "ORG_DEFAULT",
                    DepartmentCode = "CSKH",
                    DepartmentName = "Phòng Tiếp nhận & Tổng đài",
                    Position = "Chuyên viên CSKH",
                    FlagActive = SysUserGroupConst.FLAG_ACTIVE,
                    GroupName = "GRP_AGENT",
                    AgentId = "AG_103",
                    ExtId = "103",
                    Alias = "103",
                    PasswordHash = demoUserHash,
                    LogLUDTimeUTC = nowStr,
                    LogLUBy = "system"
                });
            await db.SaveChangesAsync();
        }
        else
        {
            var demoUsersNeedHash = await db.SysUsers
                .Where(u => (u.PasswordHash == null || u.PasswordHash == "") &&
                    (u.UserCode == "ha@cskh.vn" || u.UserCode == "minh@cskh.vn" || u.UserCode == "lan@cskh.vn"))
                .ToListAsync();
            if (demoUsersNeedHash.Count > 0)
            {
                var demoUserHash = PasswordHashHelper.Hash(DemoPassword());
                foreach (var u in demoUsersNeedHash) u.PasswordHash = demoUserHash;
                await db.SaveChangesAsync();
            }
        }

        if (!await db.SysGroups.AnyAsync())
        {
            db.SysGroups.AddRange(
                new SysGroup
                {
                    GroupCode = "GRP_ADMIN",
                    GroupName = "Quản trị hệ thống CSKH",
                    GroupDesc = "Toàn quyền quản trị cấu hình, người dùng và dữ liệu eTicket",
                    FlagActive = SysUserGroupConst.FLAG_ACTIVE,
                    QtyUser = 1,
                    LogLUDTimeUTC = nowStr,
                    LogLUBy = "system"
                },
                new SysGroup
                {
                    GroupCode = "GRP_AGENT",
                    GroupName = "Chuyên viên CSKH Tổng đài",
                    GroupDesc = "Xem và xử lý eTicket, khách hàng theo phòng ban",
                    FlagActive = SysUserGroupConst.FLAG_ACTIVE,
                    QtyUser = 1,
                    LogLUDTimeUTC = nowStr,
                    LogLUBy = "system"
                },
                new SysGroup
                {
                    GroupCode = "GRP_TECH",
                    GroupName = "Kỹ thuật xử lý sự cố",
                    GroupDesc = "Tiếp nhận eTicket chuyển cấp kỹ thuật",
                    FlagActive = SysUserGroupConst.FLAG_ACTIVE,
                    QtyUser = 1,
                    LogLUDTimeUTC = nowStr,
                    LogLUBy = "system"
                });

            db.SysUserInGroups.AddRange(
                new SysUserInGroup { GroupCode = "GRP_ADMIN", UserCode = "ha@cskh.vn", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new SysUserInGroup { GroupCode = "GRP_AGENT", UserCode = "lan@cskh.vn", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new SysUserInGroup { GroupCode = "GRP_TECH", UserCode = "minh@cskh.vn", LogLUDTimeUTC = nowStr, LogLUBy = "system" });

            db.SysAbilityViewEtickets.AddRange(
                new SysAbilityViewEticket { GroupCode = "GRP_ADMIN", FlagViewUserAction = true, FlagViewDepartment = true, FlagViewCompany = true, FlagViewAll = true, LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new SysAbilityViewEticket { GroupCode = "GRP_AGENT", FlagViewUserAction = true, FlagViewDepartment = true, FlagViewCompany = false, FlagViewAll = false, LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new SysAbilityViewEticket { GroupCode = "GRP_TECH", FlagViewUserAction = true, FlagViewDepartment = true, FlagViewCompany = false, FlagViewAll = false, LogLUDTimeUTC = nowStr, LogLUBy = "system" });

            db.SysAbilityViewCustomers.AddRange(
                new SysAbilityViewCustomer { GroupCode = "GRP_ADMIN", FlagCtmViewOwner = true, FlagCtmViewDepartment = true, FlagCtmViewCompany = true, FlagCtmViewAll = true, LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new SysAbilityViewCustomer { GroupCode = "GRP_AGENT", FlagCtmViewOwner = true, FlagCtmViewDepartment = true, FlagCtmViewCompany = false, FlagCtmViewAll = false, LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new SysAbilityViewCustomer { GroupCode = "GRP_TECH", FlagCtmViewOwner = true, FlagCtmViewDepartment = false, FlagCtmViewCompany = false, FlagCtmViewAll = false, LogLUDTimeUTC = nowStr, LogLUBy = "system" });

            await db.SaveChangesAsync();
        }

        await UpsertGlobalAdminsAsync(db, nowStr);

        if (!await db.MstEstablishAllocateETickets.AnyAsync())
        {
            db.MstEstablishAllocateETickets.AddRange(
                new MstEstablishAllocateETicket
                {
                    AllocateETCode = "ALLOC_CSKH",
                    DepartmentCode = "CSKH",
                    FlagAllocateEven = true,
                    FlagAssignAgent = false,
                    FlagAllMissedCall = true,
                    FlagActive = true,
                    Remark = "Phân bổ đều eTicket và cuộc gọi nhỡ cho phòng CSKH",
                    LogLUDTimeUTC = nowStr,
                    LogLUBy = "system"
                },
                new MstEstablishAllocateETicket
                {
                    AllocateETCode = "ALLOC_TECH",
                    DepartmentCode = "TECH",
                    FlagAllocateEven = false,
                    FlagAssignAgent = true,
                    FlagAllMissedCall = false,
                    FlagActive = true,
                    AgentCode = "minh@cskh.vn",
                    Remark = "Chỉ định kỹ sư trực chính tiếp nhận sự cố kỹ thuật",
                    LogLUDTimeUTC = nowStr,
                    LogLUBy = "system"
                });

            db.SysUserAutoAssignTickets.AddRange(
                new SysUserAutoAssignTicket { DepartmentCode = "CSKH", UserCode = "ha@cskh.vn", su_UserName = "Nguyễn Thu Hà", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new SysUserAutoAssignTicket { DepartmentCode = "CSKH", UserCode = "lan@cskh.vn", su_UserName = "Lê Thị Lan", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new SysUserAutoAssignTicket { DepartmentCode = "TECH", UserCode = "minh@cskh.vn", su_UserName = "Trần Văn Minh", LogLUDTimeUTC = nowStr, LogLUBy = "system" });

            await db.SaveChangesAsync();
        }

        if (!await db.MstEstablishRemindETickets.AnyAsync())
        {
            db.MstEstablishRemindETickets.AddRange(
                new MstEstablishRemindETicket
                {
                    EstablishID = "REMIND_SLA_WARN",
                    FlagNotifySystem = true,
                    FlagNotifyEmail = true,
                    FlagNotifySMS = false,
                    FlagNotifyZalo = true,
                    SubFormCodeEmail = "MAIL_SLA_WARN",
                    SubFormCodeZalo = "ZNS_SLA_WARN",
                    FlagActive = true,
                    Remark = "Nhắc việc eTicket sắp quá hạn SLA qua Hệ thống, Email và Zalo",
                    LogLUDTimeUTC = nowStr,
                    LogLUBy = "system"
                },
                new MstEstablishRemindETicket
                {
                    EstablishID = "REMIND_OVERDUE",
                    FlagNotifySystem = true,
                    FlagNotifyEmail = true,
                    FlagNotifySMS = true,
                    FlagNotifyZalo = false,
                    SubFormCodeEmail = "MAIL_SLA_OVERDUE",
                    SubFormCodeSMS = "SMS_SLA_OVERDUE",
                    FlagActive = true,
                    Remark = "Cảnh báo khẩn khi eTicket quá hạn xử lý",
                    LogLUDTimeUTC = nowStr,
                    LogLUBy = "system"
                });

            db.MstEstablishReceiveNotifyETickets.AddRange(
                new MstEstablishReceiveNotifyETicket { AgentCode = "ha@cskh.vn", su_UserName = "Nguyễn Thu Hà", Remark = "Giám sát SLA tổng đài", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new MstEstablishReceiveNotifyETicket { AgentCode = "minh@cskh.vn", su_UserName = "Trần Văn Minh", Remark = "Nhận cảnh báo sự cố kỹ thuật", LogLUDTimeUTC = nowStr, LogLUBy = "system" });

            await db.SaveChangesAsync();
        }
    }

    private static async Task SeedWave6Async(AppDbContext db)
    {
        var nowStr = DateTime.Now.ToString(SkyCsService.DangThoiGian);

        if (!await db.MstSlas.AnyAsync())
        {
            db.MstSlas.AddRange(
                new MstSla
                {
                    SLAID = "SLA_GOLD", OrgID = "ORG_DEFAULT", SLALevel = "GOLD",
                    SLADesc = "SLA Vàng — phản hồi đầu 15 phút, xử lý 2 giờ",
                    FirstResTime = 15, EveryResTime = 30, ResolutionTime = 120,
                    SLAStatus = MstSlaConst.STATUS_ACTIVE,
                    FlagAllTicketType = false, FlagAllTicketCustomType = true,
                    FlagAllCustomerCN = true, FlagAllCustomerGrpCN = true,
                    FlagAllCustomerDN = true, FlagAllCustomerGrpDN = true,
                    LogLUDTimeUTC = nowStr, LogLUBy = "system"
                },
                new MstSla
                {
                    SLAID = "SLA_STANDARD", OrgID = "ORG_DEFAULT", SLALevel = "STANDARD",
                    SLADesc = "SLA Tiêu chuẩn — phản hồi đầu 60 phút, xử lý 8 giờ",
                    FirstResTime = 60, EveryResTime = 120, ResolutionTime = 480,
                    SLAStatus = MstSlaConst.STATUS_ACTIVE,
                    FlagAllTicketType = true, FlagAllTicketCustomType = true,
                    FlagAllCustomerCN = true, FlagAllCustomerGrpCN = true,
                    FlagAllCustomerDN = true, FlagAllCustomerGrpDN = true,
                    LogLUDTimeUTC = nowStr, LogLUBy = "system"
                });

            db.MstSlaTicketTypes.AddRange(
                new MstSlaTicketType { SLAID = "SLA_GOLD", OrgID = "ORG_DEFAULT", TicketType = "SUPPORT", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new MstSlaTicketType { SLAID = "SLA_GOLD", OrgID = "ORG_DEFAULT", TicketType = "COMPLAINT", LogLUDTimeUTC = nowStr, LogLUBy = "system" });

            db.MstSlaWorkingDays.AddRange(
                new MstSlaWorkingDay { SLAID = "SLA_GOLD", OrgID = "ORG_DEFAULT", SLAWorkingDayCode = "MON", Idx = 1, SLAWorkingDayName = "Thứ 2", WorkingDTimeFrom = "08:00", WorkingDTimeTo = "17:30", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new MstSlaWorkingDay { SLAID = "SLA_GOLD", OrgID = "ORG_DEFAULT", SLAWorkingDayCode = "TUE", Idx = 2, SLAWorkingDayName = "Thứ 3", WorkingDTimeFrom = "08:00", WorkingDTimeTo = "17:30", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new MstSlaWorkingDay { SLAID = "SLA_GOLD", OrgID = "ORG_DEFAULT", SLAWorkingDayCode = "WED", Idx = 3, SLAWorkingDayName = "Thứ 4", WorkingDTimeFrom = "08:00", WorkingDTimeTo = "17:30", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new MstSlaWorkingDay { SLAID = "SLA_GOLD", OrgID = "ORG_DEFAULT", SLAWorkingDayCode = "THU", Idx = 4, SLAWorkingDayName = "Thứ 5", WorkingDTimeFrom = "08:00", WorkingDTimeTo = "17:30", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new MstSlaWorkingDay { SLAID = "SLA_GOLD", OrgID = "ORG_DEFAULT", SLAWorkingDayCode = "FRI", Idx = 5, SLAWorkingDayName = "Thứ 6", WorkingDTimeFrom = "08:00", WorkingDTimeTo = "17:30", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            await db.SaveChangesAsync();
        }

        if (!await db.MstTicketTypes.AnyAsync())
        {
            db.MstTicketTypes.AddRange(
                new MstTicketType { OrgID = "ORG_DEFAULT", TicketType = "SUPPORT", AgentTicketTypeName = "Hỗ trợ kỹ thuật", CustomerTicketTypeName = "Yêu cầu hỗ trợ", FlagUseType = MstTicketConst.USE_TYPE1, FlagActive = MstTicketConst.FLAG_ACTIVE, BusinessType = "CSKH", Remark = "Xử lý sự cố & cài đặt", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new MstTicketType { OrgID = "ORG_DEFAULT", TicketType = "COMPLAINT", AgentTicketTypeName = "Khiếu nại dịch vụ", CustomerTicketTypeName = "Góp ý / Khiếu nại", FlagUseType = MstTicketConst.USE_TYPE1, FlagActive = MstTicketConst.FLAG_ACTIVE, BusinessType = "CSKH", Remark = "Khiếu nại SLA / chất lượng", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new MstTicketType { OrgID = "ORG_DEFAULT", TicketType = "CONSULT", AgentTicketTypeName = "Tư vấn sản phẩm", CustomerTicketTypeName = "Tư vấn mua hàng", FlagUseType = MstTicketConst.USE_TYPE1, FlagActive = MstTicketConst.FLAG_ACTIVE, BusinessType = "SALES", Remark = "Tư vấn báo giá", LogLUDTimeUTC = nowStr, LogLUBy = "system" });

            db.MstTicketCustomTypes.AddRange(
                new MstTicketCustomType { OrgID = "ORG_DEFAULT", TicketCustomType = "CT_INVOICE", AgentTicketCustomTypeName = "Lỗi hóa đơn điện tử", CustomerTicketCustomTypeName = "Hóa đơn điện tử", FlagUseType = MstTicketConst.USE_TYPE1, FlagActive = MstTicketConst.FLAG_ACTIVE, LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new MstTicketCustomType { OrgID = "ORG_DEFAULT", TicketCustomType = "CT_SHIPPING", AgentTicketCustomTypeName = "Giao vận / Đổi trả", CustomerTicketCustomTypeName = "Giao nhận hàng", FlagUseType = MstTicketConst.USE_TYPE1, FlagActive = MstTicketConst.FLAG_ACTIVE, LogLUDTimeUTC = nowStr, LogLUBy = "system" });

            db.MstTicketTypeMapCustoms.AddRange(
                new MstTicketTypeMapCustom { OrgID = "ORG_DEFAULT", TicketType = "SUPPORT", TicketCustomType = "CT_INVOICE", AgentTicketCustomTypeName = "Lỗi hóa đơn điện tử", CustomerTicketCustomTypeName = "Hóa đơn điện tử" },
                new MstTicketTypeMapCustom { OrgID = "ORG_DEFAULT", TicketType = "COMPLAINT", TicketCustomType = "CT_SHIPPING", AgentTicketCustomTypeName = "Giao vận / Đổi trả", CustomerTicketCustomTypeName = "Giao nhận hàng" });

            db.MapTicketTypeDepartments.AddRange(
                new MapTicketTypeDepartment { OrgID = "ORG_DEFAULT", DepartmentCode = "TECH", DepartmentName = "Kỹ thuật", TicketType = "SUPPORT", AgentTicketTypeName = "Hỗ trợ kỹ thuật", CustomerTicketTypeName = "Yêu cầu hỗ trợ", Idx = 1, FlagActive = MstTicketConst.FLAG_ACTIVE, LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new MapTicketTypeDepartment { OrgID = "ORG_DEFAULT", DepartmentCode = "CSKH", DepartmentName = "Chăm sóc khách hàng", TicketType = "COMPLAINT", AgentTicketTypeName = "Khiếu nại dịch vụ", CustomerTicketTypeName = "Góp ý / Khiếu nại", Idx = 2, FlagActive = MstTicketConst.FLAG_ACTIVE, LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            await db.SaveChangesAsync();
        }

        if (!await db.MstTicketStatuses.AnyAsync())
        {
            db.MstTicketStatuses.AddRange(
                new MstTicketStatus { OrgID = "ORG_DEFAULT", TicketStatus = "NEW", AgentTicketStatusName = "Mới tiếp nhận", CustomerTicketStatusName = "Đã gửi", FlagUseType = MstTicketConst.USE_TYPE1, FlagActive = MstTicketConst.FLAG_ACTIVE, LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new MstTicketStatus { OrgID = "ORG_DEFAULT", TicketStatus = "OPEN", AgentTicketStatusName = "Đang mở", CustomerTicketStatusName = "Đang kiểm tra", FlagUseType = MstTicketConst.USE_TYPE1, FlagActive = MstTicketConst.FLAG_ACTIVE, LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new MstTicketStatus { OrgID = "ORG_DEFAULT", TicketStatus = "PROCESSING", AgentTicketStatusName = "Đang xử lý", CustomerTicketStatusName = "Đang xử lý", FlagUseType = MstTicketConst.USE_TYPE1, FlagActive = MstTicketConst.FLAG_ACTIVE, LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new MstTicketStatus { OrgID = "ORG_DEFAULT", TicketStatus = "SOLVED", AgentTicketStatusName = "Đã giải quyết", CustomerTicketStatusName = "Hoàn thành", FlagUseType = MstTicketConst.USE_TYPE1, FlagActive = MstTicketConst.FLAG_ACTIVE, LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            await db.SaveChangesAsync();
        }

        if (!await db.MstTicketPriorities.AnyAsync())
        {
            db.MstTicketPriorities.AddRange(
                new MstTicketPriority { OrgID = "ORG_DEFAULT", TicketPriority = "LOW", AgentTicketPriorityName = "Thấp", CustomerTicketPriorityName = "Thấp", FlagUseType = MstTicketConst.USE_TYPE1, FlagActive = MstTicketConst.FLAG_ACTIVE, LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new MstTicketPriority { OrgID = "ORG_DEFAULT", TicketPriority = "NORMAL", AgentTicketPriorityName = "Bình thường", CustomerTicketPriorityName = "Tiêu chuẩn", FlagUseType = MstTicketConst.USE_TYPE1, FlagActive = MstTicketConst.FLAG_ACTIVE, LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new MstTicketPriority { OrgID = "ORG_DEFAULT", TicketPriority = "HIGH", AgentTicketPriorityName = "Cao", CustomerTicketPriorityName = "Ưu tiên", FlagUseType = MstTicketConst.USE_TYPE1, FlagActive = MstTicketConst.FLAG_ACTIVE, LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new MstTicketPriority { OrgID = "ORG_DEFAULT", TicketPriority = "URGENT", AgentTicketPriorityName = "Khẩn cấp", CustomerTicketPriorityName = "Khẩn cấp", FlagUseType = MstTicketConst.USE_TYPE1, FlagActive = MstTicketConst.FLAG_ACTIVE, LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            await db.SaveChangesAsync();
        }

        if (!await db.MstTicketSources.AnyAsync())
        {
            db.MstTicketSources.AddRange(
                new MstTicketSource { OrgID = "ORG_DEFAULT", TicketSource = "CALL", AgentTicketSourceName = "Tổng đài Hotline", CustomerTicketSourceName = "Điện thoại", FlagUseType = MstTicketConst.USE_TYPE1, FlagActive = MstTicketConst.FLAG_ACTIVE, LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new MstTicketSource { OrgID = "ORG_DEFAULT", TicketSource = "EMAIL", AgentTicketSourceName = "Hộp thư hỗ trợ", CustomerTicketSourceName = "Email", FlagUseType = MstTicketConst.USE_TYPE1, FlagActive = MstTicketConst.FLAG_ACTIVE, LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new MstTicketSource { OrgID = "ORG_DEFAULT", TicketSource = "ZALO", AgentTicketSourceName = "Zalo OA", CustomerTicketSourceName = "Zalo", FlagUseType = MstTicketConst.USE_TYPE1, FlagActive = MstTicketConst.FLAG_ACTIVE, LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            await db.SaveChangesAsync();
        }

        if (!await db.MstReceptionChannels.AnyAsync())
        {
            db.MstReceptionChannels.AddRange(
                new MstReceptionChannel { OrgID = "ORG_DEFAULT", ReceptionChannel = "CALL", AgentReceptionChannelName = "Kênh Tổng đài CallCenter", CustomerReceptionChannelName = "Hotline", FlagUseType = MstTicketConst.USE_TYPE1, FlagActive = MstTicketConst.FLAG_ACTIVE, LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new MstReceptionChannel { OrgID = "ORG_DEFAULT", ReceptionChannel = "EMAIL", AgentReceptionChannelName = "Kênh Email CSKH", CustomerReceptionChannelName = "Email", FlagUseType = MstTicketConst.USE_TYPE1, FlagActive = MstTicketConst.FLAG_ACTIVE, LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new MstReceptionChannel { OrgID = "ORG_DEFAULT", ReceptionChannel = "ZALO", AgentReceptionChannelName = "Kênh Zalo OA", CustomerReceptionChannelName = "Zalo OA", FlagUseType = MstTicketConst.USE_TYPE1, FlagActive = MstTicketConst.FLAG_ACTIVE, LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new MstReceptionChannel { OrgID = "ORG_DEFAULT", ReceptionChannel = "OTHER", AgentReceptionChannelName = "Kênh Cổng khách hàng / Khác", CustomerReceptionChannelName = "Portal", FlagUseType = MstTicketConst.USE_TYPE1, FlagActive = MstTicketConst.FLAG_ACTIVE, LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            await db.SaveChangesAsync();
        }

        if (!await db.MstCampaignTypes.AnyAsync())
        {
            db.MstCampaignTypes.AddRange(
                new MstCampaignType { CampaignTypeCode = "SURVEY_CSAT", OrgID = "ORG_DEFAULT", CampaignTypeName = "Khảo sát hài lòng CSAT", CampaignTypeDesc = "Đo lường hài lòng sau xử lý eTicket", FlagActive = MstTicketConst.FLAG_ACTIVE, LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new MstCampaignType { CampaignTypeCode = "PROMO", OrgID = "ORG_DEFAULT", CampaignTypeName = "Tri ân & Khuyến mãi VIP", CampaignTypeDesc = "Chiến dịch Outbound & ZNS chăm sóc khách hàng", FlagActive = MstTicketConst.FLAG_ACTIVE, LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new MstCampaignType { CampaignTypeCode = "ZALO", OrgID = "ORG_DEFAULT", CampaignTypeName = "Truyền thông Zalo ZNS", CampaignTypeDesc = "Gửi thông báo ZNS hàng loạt", FlagActive = MstTicketConst.FLAG_ACTIVE, LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            await db.SaveChangesAsync();
        }

        if (!await db.SysModules.AnyAsync())
        {
            db.SysModules.AddRange(
                new SysModule { ModuleCode = "MOD_ETICKET", SolutionCode = "SKYCS", ModuleName = "Quản lý eTicket V20", Description = "Phân hệ tiếp nhận & xử lý phiếu hỗ trợ", QtyInvoice = 1000, ValCapacity = 50, FlagActive = SysUserGroupConst.FLAG_ACTIVE, ss_SolutionCode = "SKYCS", ss_SolutionName = "SkyCS Omnichannel", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new SysModule { ModuleCode = "MOD_CAMPAIGN", SolutionCode = "SKYCS", ModuleName = "Chiến dịch & Khảo sát", Description = "Phân hệ Outbound / Zalo ZNS / CSAT", QtyInvoice = 500, ValCapacity = 20, FlagActive = SysUserGroupConst.FLAG_ACTIVE, ss_SolutionCode = "SKYCS", ss_SolutionName = "SkyCS Omnichannel", LogLUDTimeUTC = nowStr, LogLUBy = "system" });

            db.SysObjects.AddRange(
                new SysObject { ObjectCode = "MNU_ETICKET_LIST", ObjectName = "Danh sách eTicket", ServiceCode = "MOD_ETICKET", ObjectType = "MENU", FlagExecModal = "0", FlagActive = SysUserGroupConst.FLAG_ACTIVE, LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new SysObject { ObjectCode = "BTN_ETICKET_UPDATE_OTHERDEPARTMENT", ObjectName = "Sửa eTicket phòng ban khác", ServiceCode = "MOD_ETICKET", ObjectType = "BUTTON", FlagExecModal = "0", FlagActive = SysUserGroupConst.FLAG_ACTIVE, LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new SysObject { ObjectCode = "BTN_ETICKET_UPDATE_OTHERORGID", ObjectName = "Sửa eTicket chi nhánh khác", ServiceCode = "MOD_ETICKET", ObjectType = "BUTTON", FlagExecModal = "0", FlagActive = SysUserGroupConst.FLAG_ACTIVE, LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new SysObject { ObjectCode = "MNU_CPN_ZALO", ObjectName = "Quản lý chiến dịch Zalo", ServiceCode = "MOD_CAMPAIGN", ObjectType = "MENU", FlagExecModal = "0", FlagActive = SysUserGroupConst.FLAG_ACTIVE, LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new SysObject { ObjectCode = "MNU_MST_SLA", ObjectName = "Cấu hình SLA & Danh mục", ServiceCode = "MOD_ETICKET", ObjectType = "MENU", FlagExecModal = "0", FlagActive = SysUserGroupConst.FLAG_ACTIVE, LogLUDTimeUTC = nowStr, LogLUBy = "system" });

            db.SysAccesses.AddRange(
                new SysAccess { GroupCode = "GRP_ADMIN", ObjectCode = "MNU_ETICKET_LIST", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new SysAccess { GroupCode = "GRP_ADMIN", ObjectCode = "BTN_ETICKET_UPDATE_OTHERDEPARTMENT", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new SysAccess { GroupCode = "GRP_ADMIN", ObjectCode = "BTN_ETICKET_UPDATE_OTHERORGID", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new SysAccess { GroupCode = "GRP_ADMIN", ObjectCode = "MNU_CPN_ZALO", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new SysAccess { GroupCode = "GRP_ADMIN", ObjectCode = "MNU_MST_SLA", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new SysAccess { GroupCode = "GRP_AGENT", ObjectCode = "MNU_ETICKET_LIST", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            await db.SaveChangesAsync();
        }
    }

    private static async Task SeedWave7Async(AppDbContext db)
    {
        var nowStr = DateTime.Now.ToString(SkyCsService.DangThoiGian);

        // Cụm 1: Mst_CustomerGroup / Mst_CustomerSource / Mst_CustomerType
        if (!await db.MstCustomerGroups.AnyAsync())
        {
            db.MstCustomerGroups.AddRange(
                new MstCustomerGroup { OrgID = "ORG_DEFAULT", CustomerGrpCode = "GRP_VIP", CustomerGrpBUCode = "GRP_VIP", CustomerGrpLevel = "1", CustomerGrpName = "Khách hàng VIP", CustomerGrpDesc = "Doanh nghiệp trọng điểm", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new MstCustomerGroup { OrgID = "ORG_DEFAULT", CustomerGrpCode = "GRP_STD", CustomerGrpBUCode = "GRP_STD", CustomerGrpLevel = "1", CustomerGrpName = "Khách hàng Tiêu chuẩn", CustomerGrpDesc = "Khách hàng phổ thông", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            await db.SaveChangesAsync();
        }
        if (!await db.MstCustomerSources.AnyAsync())
        {
            db.MstCustomerSources.AddRange(
                new MstCustomerSource { OrgID = "ORG_DEFAULT", CustomerSourceCode = "SRC_WEBSITE", CustomerSourceBUCode = "SRC_WEBSITE", CustomerSourceLevel = "1", CustomerSourceName = "Website / Landing Page", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new MstCustomerSource { OrgID = "ORG_DEFAULT", CustomerSourceCode = "SRC_HOTLINE", CustomerSourceBUCode = "SRC_HOTLINE", CustomerSourceLevel = "1", CustomerSourceName = "Tổng đài Hotline", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            await db.SaveChangesAsync();
        }
        if (!await db.MstCustomerTypes.AnyAsync())
        {
            db.MstCustomerTypes.AddRange(
                new MstCustomerType { CustomerType = "TOCHUC", CustomerTypeName = "Tổ chức / Doanh nghiệp", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new MstCustomerType { CustomerType = "CANHAN", CustomerTypeName = "Cá nhân", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            await db.SaveChangesAsync();
        }

        // Cụm 2: Mst_Province / Mst_District / Mst_Ward / Mst_Area
        if (!await db.MstProvinces.AnyAsync())
        {
            db.MstProvinces.AddRange(
                new MstProvince { ProvinceCode = "HN", ProvinceName = "Thành phố Hà Nội", PostCode = "100000", CountryCode = "VN", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new MstProvince { ProvinceCode = "HCM", ProvinceName = "Thành phố Hồ Chí Minh", PostCode = "700000", CountryCode = "VN", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            await db.SaveChangesAsync();
        }
        if (!await db.MstDistricts.AnyAsync())
        {
            db.MstDistricts.AddRange(
                new MstDistrict { DistrictCode = "HN_HK", ProvinceCode = "HN", DistrictName = "Quận Hoàn Kiếm", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new MstDistrict { DistrictCode = "HCM_Q1", ProvinceCode = "HCM", DistrictName = "Quận 1", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            await db.SaveChangesAsync();
        }
        if (!await db.MstWards.AnyAsync())
        {
            db.MstWards.AddRange(
                new MstWard { WardCode = "HN_HK_TH", ProvinceCode = "HN", DistrictCode = "HN_HK", WardName = "Phường Tràng Tiền", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new MstWard { WardCode = "HCM_Q1_BN", ProvinceCode = "HCM", DistrictCode = "HCM_Q1", WardName = "Phường Bến Nghé", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            await db.SaveChangesAsync();
        }
        if (!await db.MstAreas.AnyAsync())
        {
            db.MstAreas.AddRange(
                new MstArea { OrgID = "ORG_DEFAULT", AreaCode = "MB", AreaBUCode = "MB", AreaLevel = "1", AreaName = "Miền Bắc", AreaDesc = "Khu vực phía Bắc", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new MstArea { OrgID = "ORG_DEFAULT", AreaCode = "MN", AreaBUCode = "MN", AreaLevel = "1", AreaName = "Miền Nam", AreaDesc = "Khu vực phía Nam", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            await db.SaveChangesAsync();
        }

        // Cụm 3: Mst_Org / Mst_NNT / Mst_NNTType
        if (!await db.MstNntTypes.AnyAsync())
        {
            db.MstNntTypes.AddRange(
                new MstNntType { NNTType = "DN", NNTTypeName = "Doanh nghiệp", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new MstNntType { NNTType = "CN", NNTTypeName = "Chi nhánh / Đơn vị phụ thuộc", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            await db.SaveChangesAsync();
        }
        if (!await db.MstOrgs.AnyAsync())
        {
            db.MstOrgs.AddRange(
                new MstOrg { OrgID = "ORG_DEFAULT", OrgBUCode = "ORG_DEFAULT", OrgLevel = "1", MST = "0101234567", mnnt_NNTFullName = "Công ty Cổ phần VinaCore Demo", Remark = "Trụ sở chính", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new MstOrg { OrgID = "ORG_HCM", OrgParent = "ORG_DEFAULT", OrgBUCode = "ORG_HCM", OrgLevel = "2", MST = "0101234567-001", mnnt_NNTFullName = "Chi nhánh TP.HCM", Remark = "Chi nhánh miền Nam", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            await db.SaveChangesAsync();
        }
        if (!await db.MstNnts.AnyAsync())
        {
            db.MstNnts.AddRange(
                new MstNnt { MST = "0101234567", NNTFullName = "Công ty Cổ phần VinaCore Demo", NNTShortName = "VinaCore", ProvinceCode = "HN", DistrictCode = "HN_HK", NNTType = "DN", NNTAddress = "12 Lê Lợi, Hoàn Kiếm, Hà Nội", NNTPhone = "02439998888", ContactName = "Nguyễn Thu Hà", ContactEmail = "contact@vinacore.vn", OrgID = "ORG_DEFAULT", FlagActive = "1", CreatedDate = nowStr },
                new MstNnt { MST = "0107654321", NNTFullName = "Cửa hàng Minh Anh", NNTShortName = "Minh Anh", ProvinceCode = "HCM", DistrictCode = "HCM_Q1", NNTType = "CN", NNTAddress = "25 Nguyễn Huệ, Q.1, TP.HCM", NNTPhone = "0901234567", ContactName = "Minh Anh", ContactEmail = "minhanh@shop.vn", OrgID = "ORG_HCM", FlagActive = "1", CreatedDate = nowStr });
            await db.SaveChangesAsync();
        }

        // Cụm 4: Cpn_CampaignAgent / Cpn_CampaignCustomerCallHist
        if (!await db.CpnCampaignAgents.AnyAsync())
        {
            var cpn = await db.CpnCampaigns.OrderBy(c => c.Id).FirstOrDefaultAsync();
            if (cpn != null)
            {
                db.CpnCampaignAgents.AddRange(
                    new CpnCampaignAgent { CampaignCode = cpn.CampaignCode, OrgID = "ORG_DEFAULT", AgentCode = "ha@cskh.vn", AgentName = "Nguyễn Thu Hà", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                    new CpnCampaignAgent { CampaignCode = cpn.CampaignCode, OrgID = "ORG_DEFAULT", AgentCode = "lan@cskh.vn", AgentName = "Lê Thị Lan", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
                await db.SaveChangesAsync();
            }
        }
        if (!await db.CpnCampaignCustomerCallHists.AnyAsync())
        {
            var cpn = await db.CpnCampaigns.OrderBy(c => c.Id).FirstOrDefaultAsync();
            if (cpn != null)
            {
                db.CpnCampaignCustomerCallHists.AddRange(
                    new CpnCampaignCustomerCallHist { CallOutDTimeUTC = nowStr, OrgID = "ORG_DEFAULT", AgentCode = "ha@cskh.vn", CustomerPhoneNo = "0901234567", CampaignCode = cpn.CampaignCode, RecordFileName = "rec_001.wav", CallTime = 145, CampaignCustomerCallStatus = "DONE", CustomerFeedBack = "Khách hài lòng dịch vụ", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                    new CpnCampaignCustomerCallHist { CallOutDTimeUTC = nowStr, OrgID = "ORG_DEFAULT", AgentCode = "lan@cskh.vn", CustomerPhoneNo = "0912345678", CampaignCode = cpn.CampaignCode, CallTime = 0, CampaignCustomerCallStatus = "NO_ANSWER", Remark = "Gọi lại vào buổi chiều", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
                await db.SaveChangesAsync();
            }
        }

        // Cụm 5: KB_Category / KB_PostCategory / KB_PostShareType
        if (!await db.KbCategories.AnyAsync())
        {
            db.KbCategories.AddRange(
                new KbCategory { CategoryCode = "KB_HDDT", OrgID = "ORG_DEFAULT", CategoryName = "Hóa đơn điện tử", CategoryDesc = "Hướng dẫn tra cứu và phát hành HĐĐT", Slug = "hoa-don-dien-tu", CateShareType = "PUBLIC", FlagActive = "1", CreateDTimeUTC = nowStr, CreateBy = "system", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new KbCategory { CategoryCode = "KB_CSKH_NB", OrgID = "ORG_DEFAULT", CategoryName = "Quy trình CSKH nội bộ", CategoryDesc = "Tài liệu đào tạo Agent", Slug = "quy-trinh-cskh", CateShareType = "INTERNAL", FlagActive = "1", CreateDTimeUTC = nowStr, CreateBy = "system", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            await db.SaveChangesAsync();
        }
        if (!await db.KbPostCategories.AnyAsync())
        {
            var post = await db.KbPosts.OrderBy(p => p.Id).FirstOrDefaultAsync();
            if (post != null)
            {
                db.KbPostCategories.Add(new KbPostCategory { PostCode = post.PostId, OrgID = "ORG_DEFAULT", CategoryCode = "KB_HDDT", kbc_CategoryName = "Hóa đơn điện tử", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
                db.KbPostShareTypes.Add(new KbPostShareType { PostCode = post.PostId, OrgID = "ORG_DEFAULT", CateShareType = "PUBLIC", Remark = "Hiển thị cổng khách hàng", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
                await db.SaveChangesAsync();
            }
        }

        // Cụm 6: Mst_PartnerType / Mst_Brand / Mst_Dealer
        if (!await db.MstPartnerTypes.AnyAsync())
        {
            db.MstPartnerTypes.AddRange(
                new MstPartnerType { PartnerType = "DAILY", PartnerTypeName = "Đại lý ủy quyền", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new MstPartnerType { PartnerType = "NCC", PartnerTypeName = "Nhà cung cấp", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            await db.SaveChangesAsync();
        }
        if (!await db.MstBrands.AnyAsync())
        {
            db.MstBrands.AddRange(
                new MstBrand { OrgID = "ORG_DEFAULT", BrandCode = "VINACORE", BrandName = "VinaCore Solutions", NetworkBrandCode = "VNC", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new MstBrand { OrgID = "ORG_DEFAULT", BrandCode = "QCONTRACT", BrandName = "QContract eSign", NetworkBrandCode = "QCT", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            await db.SaveChangesAsync();
        }
        if (!await db.MstDealers.AnyAsync())
        {
            db.MstDealers.AddRange(
                new MstDealer { DLCode = "DL_HN_01", DLBUCode = "DL_HN_01", DLLevel = "1", ProvinceCode = "HN", DLName = "Đại lý Miền Bắc 01", DLType = "DAILY", DLAddress = "90 Láng Hạ, Hà Nội", DLPresentBy = "Trần Văn Nam", DLEmail = "dl01@partner.vn", DLPhoneNo = "0988111222", FlagActive = "1", FlagRoot = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new MstDealer { DLCode = "DL_HCM_01", DLBUCode = "DL_HCM_01", DLLevel = "1", ProvinceCode = "HCM", DLName = "Đại lý Phương Nam", DLType = "DAILY", DLAddress = "100 Nguyễn Thị Minh Khai, TP.HCM", DLPresentBy = "Lê Thị Mai", DLEmail = "phuongnam@partner.vn", DLPhoneNo = "0934567890", FlagActive = "1", FlagRoot = "0", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            await db.SaveChangesAsync();
        }

        // Cụm 7: St_SurveyForm / Config_SurveyFormET / Sv_CallSurvey
        if (!await db.StSurveyForms.AnyAsync())
        {
            db.StSurveyForms.AddRange(
                new StSurveyForm { FrmSurveyCode = "FRM_CSAT_ET", OrgID = "ORG_DEFAULT", FrmSurveyName = "Mẫu khảo sát hài lòng eTicket", FrmSurveyDesc = "Đánh giá 1-5 sao sau khi đóng eTicket", FlagActive = "1", CreateDTimeUTC = nowStr, CreateBy = "system", LUDTimeUTC = nowStr, LUBy = "system", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new StSurveyForm { FrmSurveyCode = "FRM_CSAT_CALL", OrgID = "ORG_DEFAULT", FrmSurveyName = "Mẫu khảo sát chất lượng cuộc gọi", FrmSurveyDesc = "Chấm điểm thái độ & chuyên môn tổng đài viên", FlagActive = "1", CreateDTimeUTC = nowStr, CreateBy = "system", LUDTimeUTC = nowStr, LUBy = "system", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            await db.SaveChangesAsync();
        }
        if (!await db.ConfigSurveyFormEts.AnyAsync())
        {
            db.ConfigSurveyFormEts.Add(new ConfigSurveyFormET { OrgID = "ORG_DEFAULT", FrmSurveyCode = "FRM_CSAT_ET", FrmSurveyName = "Mẫu khảo sát hài lòng eTicket", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            await db.SaveChangesAsync();
        }
        if (!await db.SvCallSurveys.AnyAsync())
        {
            db.SvCallSurveys.Add(new SvCallSurvey
            {
                SurveyCode = "SV_CALL_001",
                SurveyName = "Khảo sát sau cuộc gọi #1",
                OrgIDCreate = "ORG_DEFAULT",
                AgentCodeCreate = "ha@cskh.vn",
                OrgIDSurvey = "ORG_DEFAULT",
                AgentCodeSurvey = "ha@cskh.vn",
                AgentNameSurvey = "Nguyễn Thu Hà",
                SurveyDate = DateTime.Today.ToString("yyyy-MM-dd"),
                SurveyStatus = "PENDING",
                CreateDTimeUTC = nowStr,
                CreateBy = "system",
                LogLUDTimeUTC = nowStr,
                LogLUBy = "system"
            });
            await db.SaveChangesAsync();
        }

        // Cụm 8: ET_MetaScreenTemplate / ET_MetaColGroup / ET_MetaColGroupSpec
        if (!await db.EtMetaScreenTemplates.AnyAsync())
        {
            db.EtMetaScreenTemplates.Add(new EtMetaScreenTemplate
            {
                OrgID = "ORG_DEFAULT",
                ETScrTplCodeSys = "TPL_CSKH_DEFAULT",
                ScrTplCode = "CSKH_STD",
                ScrTplName = "Màn hình tiếp nhận CSKH chuẩn",
                FlagDefault = true,
                FlagActive = "1",
                CreateDTimeUTC = nowStr,
                CreateBy = "system",
                LogLUDTimeUTC = nowStr,
                LogLUBy = "system"
            });
            db.EtMetaColGroups.Add(new EtMetaColGroup
            {
                OrgID = "ORG_DEFAULT",
                ETScrTplCodeSys = "TPL_CSKH_DEFAULT",
                TicketColGrpCode = "GRP_INFO",
                ColGrpName = "Thông tin tiếp nhận chung",
                OrderIdx = 1,
                LogLUDTimeUTC = nowStr,
                LogLUBy = "system"
            });
            db.EtMetaColGroupSpecs.AddRange(
                new EtMetaColGroupSpec { OrgID = "ORG_DEFAULT", ETScrTplCodeSys = "TPL_CSKH_DEFAULT", TicketColGrpCode = "GRP_INFO", TicketColCfgCodeSys = "CFG_ORDER_NO", ColCode = "OrderNo", ColCaption = "Mã đơn hàng", ColDataType = "TEXT", ColOperatorType = "EQUAL", OrderIdx = 1, ColWidth = 6, FlagIsNotNull = false, FlagIsQuery = true, FlagIsColDynamic = true, LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new EtMetaColGroupSpec { OrgID = "ORG_DEFAULT", ETScrTplCodeSys = "TPL_CSKH_DEFAULT", TicketColGrpCode = "GRP_INFO", TicketColCfgCodeSys = "CFG_CONTRACT_NO", ColCode = "ContractNo", ColCaption = "Số hợp đồng", ColDataType = "TEXT", ColOperatorType = "LIKE", OrderIdx = 2, ColWidth = 6, FlagIsCheckDuplicate = false, FlagIsQuery = true, FlagIsColDynamic = true, LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            await db.SaveChangesAsync();
        }
    }

    private static async Task SeedWave8Async(AppDbContext db)
    {
        var nowStr = DateTime.Now.ToString(SkyCsService.DangThoiGian);

        // Cụm 1: Call_Call / Call_CallBizRef / CCQueue
        if (!await db.CallCalls.AnyAsync())
        {
            db.CallCalls.AddRange(
                new CallCall
                {
                    CallId = "CALL_2026_001", SrcOrgID = "ORG_DEFAULT", NetworkID = "NW_DEFAULT",
                    CustomerCodeSys = "CUS_SYS_0001", CustomerName = "Cửa hàng Minh Anh",
                    CallType = "INBOUND", ExtId = "101", AgentUserId = "ha@cskh.vn",
                    RemoteNumber = "0901234567", State = "ANSWERED", FromExtId = "0901234567", ToExtId = "101",
                    FromNumber = "0901234567", ToNumber = "19001000", HoldTime = 5, RingTime = 4, WaitTime = 6, TalkTime = 180,
                    TalkTimeToMinutes = 3.0m, TalkDTime = nowStr, StartDTime = nowStr, EndReason = "NORMAL_CLEARING",
                    suag_UserCode = "ha@cskh.vn", suag_UserName = "Nguyễn Thu Hà", QueueNumber = "3",
                    CreateDTimeUTC = nowStr, CreateBy = "system", LogLUDTimeUTC = nowStr, LogLUBy = "system"
                },
                new CallCall
                {
                    CallId = "CALL_2026_002", SrcOrgID = "ORG_DEFAULT", NetworkID = "NW_DEFAULT",
                    CustomerCodeSys = "CUS_SYS_0002", CustomerName = "Công ty ABC",
                    CallType = "OUTBOUND", ExtId = "102", AgentUserId = "minh@cskh.vn",
                    RemoteNumber = "0912345678", State = "ANSWERED", FromExtId = "102", ToExtId = "0912345678",
                    FromNumber = "19001000", ToNumber = "0912345678", HoldTime = 0, RingTime = 6, WaitTime = 6, TalkTime = 120,
                    TalkTimeToMinutes = 2.0m, TalkDTime = nowStr, StartDTime = nowStr, EndReason = "NORMAL_CLEARING",
                    suag_UserCode = "minh@cskh.vn", suag_UserName = "Trần Văn Minh", QueueNumber = "2",
                    CreateDTimeUTC = nowStr, CreateBy = "system", LogLUDTimeUTC = nowStr, LogLUBy = "system"
                });
            db.CallCallBizRefs.Add(new CallCallBizRef { CallId = "CALL_2026_001", BizRefCode = "ET20260001", BizType = "ETICKET", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            await db.SaveChangesAsync();
        }
        if (!await db.CcQueues.AnyAsync())
        {
            db.CcQueues.AddRange(
                new CcQueue { QueueId = 1001, SrcOrgID = 1, NetworkID = "NW_DEFAULT", Alias = "CSKH_HOTLINE", Description = "Hàng đợi tiếp nhận CSKH chính", Strategy = "rrmemory", TotalTimeout = 90, AgentTimeout = 20, CalloutNumber = "19001000", IsActive = true, IsPublic = true },
                new CcQueue { QueueId = 1002, SrcOrgID = 1, NetworkID = "NW_DEFAULT", Alias = "TECH_SUPPORT", Description = "Hàng đợi hỗ trợ kỹ thuật", Strategy = "ringall", TotalTimeout = 120, AgentTimeout = 25, CalloutNumber = "19001001", IsActive = true, IsPublic = false });
            await db.SaveChangesAsync();
        }

        // Cụm 2: ET_TicketOrg / ET_TicketOrgFollow / ET_Ticket_TalkTime / ET_TicketMessageCall
        if (!await db.EtTicketOrgs.AnyAsync())
        {
            db.EtTicketOrgs.Add(new EtTicketOrg { TicketID = "ET20260001", SrcOrgID = "ORG_DEFAULT", NNTFullName = "Tổ chức Demo CSKH", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            db.EtTicketOrgFollows.Add(new EtTicketOrgFollow { TicketID = "ET20260001", SrcOrgID = "ORG_HN", NNTFullName = "Chi nhánh Hà Nội", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            db.EtTicketTalkTimes.Add(new EtTicketTalkTime { TicketID = "ET20260001", TalkTime = 180, LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            db.EtTicketMessageCalls.Add(new EtTicketMessageCall { TicketID = "ET20260001", CallID = "CALL_2026_001", CallType = "INBOUND", State = "ANSWERED", FromNumber = "0901234567", ToNumber = "19001000", TalkTime = 180, TalkDTime = nowStr, AgentName = "Nguyễn Thu Hà", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            await db.SaveChangesAsync();
        }

        // Cụm 3: ET_DynamicColumns / ET_MetaColumnDataType / ET_MetaColumnOperatorType / ET_OptionValue
        if (!await db.EtMetaColumnDataTypes.AnyAsync())
        {
            db.EtMetaColumnDataTypes.AddRange(
                new EtMetaColumnDataType { ColDataType = "TEXT", ColDataTypeDesc = "Chuỗi ký tự ngắn", SqlDataType = "nvarchar(250)", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new EtMetaColumnDataType { ColDataType = "INT", ColDataTypeDesc = "Số nguyên", SqlDataType = "int", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new EtMetaColumnDataType { ColDataType = "DATE", ColDataTypeDesc = "Ngày tháng", SqlDataType = "date", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new EtMetaColumnDataType { ColDataType = "SELECTONE", ColDataTypeDesc = "Chọn một giá trị", SqlDataType = "nvarchar(100)", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            await db.SaveChangesAsync();
        }
        if (!await db.EtMetaColumnOperatorTypes.AnyAsync())
        {
            db.EtMetaColumnOperatorTypes.AddRange(
                new EtMetaColumnOperatorType { ColOperatorType = "EQUAL", ColOperatorTypeDesc = "Bằng chính xác (=)", SqlOperatorType = "=", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new EtMetaColumnOperatorType { ColOperatorType = "LIKE", ColOperatorTypeDesc = "Chứa chuỗi (LIKE)", SqlOperatorType = "LIKE", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new EtMetaColumnOperatorType { ColOperatorType = "RANGE", ColOperatorTypeDesc = "Trong khoảng (BETWEEN)", SqlOperatorType = "BETWEEN", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            await db.SaveChangesAsync();
        }
        if (!await db.EtDynamicColumns.AnyAsync())
        {
            db.EtDynamicColumns.Add(new EtDynamicColumn { TicketID = "ET20260001", TicketColCfgCodeSys = "CFG_ORDER_NO", ColValue = "DH-2026-0001", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            db.EtOptionValues.AddRange(
                new EtOptionValue { TicketColCfgCodeSys = "CFG_REGION", Key = "HN", Value = "Hà Nội", OrderIdx = 1 },
                new EtOptionValue { TicketColCfgCodeSys = "CFG_REGION", Key = "HCM", Value = "TP. Hồ Chí Minh", OrderIdx = 2 });
            await db.SaveChangesAsync();
        }

        // Cụm 4: Email_BatchSendEmail / Email_BatchSendEmailTo / Email_BatchSendEmailBCC
        if (!await db.EmailBatchSendEmails.AnyAsync())
        {
            db.EmailBatchSendEmails.Add(new EmailBatchSendEmail
            {
                BatchCode = "EMAIL_BATCH_001", Subject = "Thông báo nâng cấp hệ thống CSKH",
                BodyText = "Kính gửi Quý khách hàng, hệ thống CSKH vừa được nâng cấp.",
                BodyHTML = "<p>Kính gửi Quý khách hàng, hệ thống CSKH vừa được nâng cấp.</p>",
                Status = "SENT", CreateDTimeUTC = nowStr, CreateBy = "system", LogLUDTimeUTC = nowStr, LogLUBy = "system"
            });
            db.EmailBatchSendEmailTos.AddRange(
                new EmailBatchSendEmailTo { BatchCode = "EMAIL_BATCH_001", EmailCode = "minhanh@shop.vn", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new EmailBatchSendEmailTo { BatchCode = "EMAIL_BATCH_001", EmailCode = "ketoan@abc.vn", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            db.EmailBatchSendEmailBccs.Add(new EmailBatchSendEmailBcc { BatchCode = "EMAIL_BATCH_001", EmailCode = "audit@cskh.vn", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            await db.SaveChangesAsync();
        }

        // Cụm 5: Hst_KBPost / Hst_KBPostCategory / Hst_KBPostTag
        if (!await db.HstKbPosts.AnyAsync())
        {
            db.HstKbPosts.Add(new HstKbPost
            {
                HstPostNo = "HST_KB_001", PostCode = "KB0001", SrcOrgID = "ORG_DEFAULT", NetworkID = "NW_DEFAULT",
                Title = "Hướng dẫn tra cứu hóa đơn điện tử", DetailText = "Đăng nhập cổng tra cứu và nhập mã tra cứu.",
                Synopsis = "Hướng dẫn tra cứu HĐĐT nhanh", PostStatus = "PUBLISHED", ShareType = "PUBLIC",
                FlagShare = true, TotalView = 128, CreateDTimeUTC = nowStr, CreateBy = "ha@cskh.vn", su_UserName = "Nguyễn Thu Hà",
                kbc_CategoryCode = "KB_HOADON", kbc_CategoryName = "Hóa đơn điện tử",
                HstActionType = "CREATE", HstDTimeUTC = nowStr, HstBy = "ha@cskh.vn", LogLUDTimeUTC = nowStr, LogLUBy = "system"
            });
            db.HstKbPostCategories.Add(new HstKbPostCategory { HstPostNo = "HST_KB_001", CategoryCode = "KB_HOADON", PostCode = "KB0001", SrcOrgID = "ORG_DEFAULT", kbc_CategoryName = "Hóa đơn điện tử", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            db.HstKbPostTags.Add(new HstKbPostTag { HstPostNo = "HST_KB_001", TagID = "TAG_VIP", PostCode = "KB0001", SrcOrgID = "ORG_DEFAULT", mt_TagName = "Khách hàng VIP", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            await db.SaveChangesAsync();
        }

        // Cụm 6: Inos_OrgLicense / Invoice_licenseCreHist
        if (!await db.InosOrgLicenses.AnyAsync())
        {
            db.InosOrgLicenses.Add(new InosOrgLicense
            {
                LicenseCode = "LIC_DEFAULT_2026", SrcOrgID = "ORG_DEFAULT", PackageId = "PKG_SKYCS_PRO",
                PackageName = "SkyCS Enterprise Pro", StartDate = DateTime.UtcNow.Date, EndDate = DateTime.UtcNow.Date.AddYears(1),
                Status = InosLicenseStatuses.Active, OrderStatus = InosLicOrderStatuses.Approved, OrderType = InosLicOrderTypes.RegisterLic,
                LogLUDTimeUTC = nowStr, LogLUBy = "system"
            });
            db.InvoiceLicenseCreHists.Add(new InvoiceLicenseCreHist
            {
                SrcOrgID = "ORG_DEFAULT", PackageId = "PKG_SKYCS_PRO", LicStatus = "Active",
                StartDate = DateTime.UtcNow.ToString("yyyy-MM-dd"), EndDate = DateTime.UtcNow.AddYears(1).ToString("yyyy-MM-dd"),
                osip_PackageId = "PKG_SKYCS_PRO", osip_PackageName = "SkyCS Enterprise Pro", osip_Price = 12000000m,
                osip_Subscription = "YEARLY", ModuleQtyInvoice = 5000,
                OrderStatus = InosLicOrderStatuses.Approved, OrderType = InosLicOrderTypes.RegisterLic,
                LogLUDTimeUTC = nowStr, LogLUBy = "system"
            });
            await db.SaveChangesAsync();
        }

        // Cụm 7: Cpn_SurveyTicketCustomField / Cpn_SurveyTicketETAttachFile / Biz_AttachFile / FileSv_File
        if (!await db.CpnSurveyTicketCustomFields.AnyAsync())
        {
            db.CpnSurveyTicketCustomFields.Add(new CpnSurveyTicketCustomField
            {
                CpnSvTicketCode = "SV_TK_001", ColCode = "CSAT_SCORE", ColDataType = "SELECTONE",
                ColCaption = "Mức độ hài lòng", JsonListOption = "[\"Rất hài lòng\",\"Hài lòng\",\"Bình thường\"]",
                OrderIdx = 1, FlagIsColDynamic = true, FlagIsNotNull = true, FlagActive = true,
                LogLUDTimeUTC = nowStr, LogLUBy = "system"
            });
            db.CpnSurveyTicketETAttachFiles.Add(new CpnSurveyTicketETAttachFile
            {
                CpnSvTicketCode = "SV_TK_001", Idx = 1, SrcOrgID = "ORG_DEFAULT",
                FileName = "huong-dan-khao-sat.pdf", FilePath = "/uploads/survey/huong-dan-khao-sat.pdf",
                FileType = "application/pdf", FileSize = 102400, FileMD5Hash = "d41d8cd98f00b204e9800998ecf8427e",
                LogLUDTimeUTC = nowStr, LogLUBy = "system"
            });
            db.BizAttachFiles.Add(new BizAttachFile
            {
                FileName = "anh-loi-pdf-0004521.png", FileMD5Hash = "9e107d9d372bb6826bd81d3542a419d6",
                FilePath = "/uploads/eticket/anh-loi-pdf-0004521.png", UploadDTime = nowStr,
                BizAttachType = "ATTICKET", BizAttachCode = "ET20260001", LogLUDTimeUTC = nowStr, LogLUBy = "system"
            });
            db.FileSvFiles.Add(new FileSvFile
            {
                FileId = "FS_2026_0001", NodeID = "NODE_01", NetworkID = "NW_DEFAULT", SolutionCode = "SKYCS",
                FileFullName = "anh-loi-pdf-0004521.png", FileType = "image/png", FileSize = 184320,
                FileUrl = "/files/FS_2026_0001", RefNo = "ET20260001", RefType = "ATTICKET",
                FileMD5Hash = "9e107d9d372bb6826bd81d3542a419d6", Idx = 1,
                CreateDTimeUTC = nowStr, CreateBy = "system", LogLUDTimeUTC = nowStr, LogLUBy = "system"
            });
            await db.SaveChangesAsync();
        }

        // Cụm 8: Map_UserInNotifyType / Map_BizCol_CustomerCol / Map_Network_SysOutSide
        if (!await db.MapUserInNotifyTypes.AnyAsync())
        {
            db.MapUserInNotifyTypes.AddRange(
                new MapUserInNotifyType { UserCode = "ha@cskh.vn", NotifyType = "ETicketCreated", FlagNotify = true, LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new MapUserInNotifyType { UserCode = "ha@cskh.vn", NotifyType = "ETTicketSLARemind", FlagNotify = true, LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new MapUserInNotifyType { UserCode = "ha@cskh.vn", NotifyType = "InvoiceIssued", FlagNotify = true, LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            await db.SaveChangesAsync();
        }
        if (!await db.MapBizColCustomerCols.AnyAsync())
        {
            db.MapBizColCustomerCols.Add(new MapBizColCustomerCol
            {
                BizType = "OMNI_ZALO", BizCol = "zalo_phone", SrcOrgID = "ORG_DEFAULT", ColCodeSys = "CustomerPhoneNo",
                mbt_BizType = "OMNI_ZALO", mbt_BizTypeName = "Zalo OA", mbc_BizType = "OMNI_ZALO", mbc_BizCol = "zalo_phone",
                mbc_BizColType = "PHONE", mbc_BizColName = "Số điện thoại Zalo", mdmc_OrgID = "ORG_DEFAULT",
                mdmc_ColCodeSys = "CustomerPhoneNo", mdmc_ColCaption = "Điện thoại KH", FlagActive = "1",
                LogLUDTimeUTC = nowStr, LogLUBy = "system"
            });
            await db.SaveChangesAsync();
        }
        if (!await db.MapNetworkSysOutSides.AnyAsync())
        {
            db.MapNetworkSysOutSides.Add(new MapNetworkSysOutSide { NetworkID = "NW_DEFAULT", SysOSCode = "SYS_TVAN_CLOUD", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            await db.SaveChangesAsync();
        }
    }

    private static async Task SeedWave9Async(AppDbContext db)
    {
        var nowStr = DateTime.Now.ToString(SkyCsService.DangThoiGian);

        // Cụm 1: Car_Car / Mst_CustomerV20 / Customer_InCustomerV20
        if (!await db.CarCars.AnyAsync())
        {
            db.CarCars.AddRange(
                new CarCar { PlateNoSys = "CAR_29A_001", SrcOrgID = "ORG_DEFAULT", PlateNo = "29A-123.45", VIN = "RLHFE123456789001", ColorCode = "WHITE", ColorName = "Trắng ngọc trai", BrandCode = "VINACORE", ProductGrpCode = "SEDAN_AT", ProductGrpName = "VinaCore Sedan 1.4 AT", EngineNo = "G4LC001", WarrantyDate = "2028-12-31", FlagActive = "1", FlagPlateNo = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new CarCar { PlateNoSys = "CAR_51F_002", SrcOrgID = "ORG_DEFAULT", PlateNo = "51F-678.90", VIN = "RLHFE123456789002", ColorCode = "BLACK", ColorName = "Đen ánh kim", BrandCode = "VINACORE", ProductGrpCode = "SUV_PREM", ProductGrpName = "VinaCore SUV Premium", EngineNo = "G4KM002", WarrantyDate = "2029-06-30", FlagActive = "1", FlagPlateNo = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            await db.SaveChangesAsync();
        }
        if (!await db.MstCustomerV20s.AnyAsync())
        {
            db.MstCustomerV20s.AddRange(
                new MstCustomerV20
                {
                    SrcOrgID = "ORG_DEFAULT", CustomerCodeSys = "CUS_V20_ORG01", NetworkID = "NW_DEFAULT",
                    CustomerCode = "KHV20_001", CustomerType = "TOCHUC", CustomerGrpCode = "GRP_VIP", CustomerSourceCode = "SRC_WEBSITE",
                    CustomerName = "Công ty Cổ phần Dịch vụ Ô tô Hà Nội", CustomerPhoneNo = "02439998888", CustomerEmail = "contact@autohanoi.vn",
                    MST = "0101234567", TaxCode = "0101234567", ProvinceCode = "HN", DistrictCode = "HN_HK",
                    FlagEndUser = "1", FlagDealer = "1", FlagActive = "1", CreateDTimeUTC = nowStr, CreateBy = "system", LogLUDTimeUTC = nowStr, LogLUBy = "system"
                },
                new MstCustomerV20
                {
                    SrcOrgID = "ORG_DEFAULT", CustomerCodeSys = "CUS_V20_PER01", NetworkID = "NW_DEFAULT",
                    CustomerCode = "KHV20_002", CustomerType = "CANHAN", CustomerGrpCode = "GRP_STD", CustomerSourceCode = "SRC_HOTLINE",
                    CustomerName = "Nguyễn Hoàng Nam", CustomerPhoneNo = "0909111222", CustomerEmail = "nam.nguyen@gmail.com",
                    GovIDType = "CCCD", GovIDCardNo = "001090001234", ProvinceCode = "HN",
                    FlagEndUser = "1", FlagActive = "1", CreateDTimeUTC = nowStr, CreateBy = "system", LogLUDTimeUTC = nowStr, LogLUBy = "system"
                });
            db.CustomerInCustomerV20s.Add(new CustomerInCustomerV20 { SrcOrgID = "ORG_DEFAULT", CustomerCodeSysOrg = "CUS_V20_ORG01", CustomerCodeSysPerson = "CUS_V20_PER01", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            await db.SaveChangesAsync();
        }

        // Cụm 2: MstSv_Inos_OrgInvite / OrgUser / Package / User / MstSv_Mst_Network
        if (!await db.MstSvMstNetworks.AnyAsync())
        {
            db.MstSvMstNetworks.Add(new MstSvMstNetwork
            {
                NetworkID = "NW_DEFAULT", NetworkName = "Mạng SkyCS Demo Enterprise", GroupNetworkID = "GRP_CLOUD",
                CoreAddr = "https://core.skycs.vn", PingAddr = "https://ping.skycs.vn", WSUrlAddr = "https://ws.skycs.vn",
                MST = "0101234567", OrgIDSln = "ORG_DEFAULT", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system"
            });
            await db.SaveChangesAsync();
        }
        if (!await db.MstSvInosUsers.AnyAsync())
        {
            db.MstSvInosUsers.Add(new MstSvInosUser
            {
                MST = "0101234567", Email = "ha@cskh.vn", Name = "Nguyễn Thu Hà", Language = "vi", TimeZone = 7,
                InosUserId = "INOS_U_001", UUID = "UUID-HA-001", FlagEmailActivate = "1", FlagAdmin = "1", FlagActive = "1",
                LogLUDTimeUTC = nowStr, LogLUBy = "system"
            });
            db.MstSvInosOrgUsers.Add(new MstSvInosOrgUser
            {
                MST = "0101234567", UserId = "INOS_U_001", SrcOrgID = "ORG_DEFAULT", Name = "Nguyễn Thu Hà", Email = "ha@cskh.vn",
                Status = "ACTIVE", Role = "ADMIN", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system"
            });
            db.MstSvInosOrgInvites.Add(new MstSvInosOrgInvite
            {
                AutoId = 1, MST = "0101234567", SrcOrgID = "ORG_DEFAULT", Email = "invite.agent@cskh.vn",
                UUID = "INV-001", OrgAdmin = false, Active = true, FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system"
            });
            db.MstSvInosPackages.Add(new MstSvInosPackage
            {
                MST = "0101234567", PackageId = "PKG_SKYCS_PRO", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system"
            });
            await db.SaveChangesAsync();
        }

        // Cụm 3: Mst_CustomerContact / Hist / InArea / InCustomerGroup / InPartnerType
        if (!await db.MstCustomerContacts.AnyAsync())
        {
            db.MstCustomerContacts.Add(new MstCustomerContact
            {
                SrcOrgID = "ORG_DEFAULT", CustomerCodeSys = "CUS_V20_ORG01", CustomerCodeSysContact = "CUS_V20_PER01",
                NetworkID = "NW_DEFAULT", mcc_CustomerCodeSys = "CUS_V20_PER01", mcc_CustomerCode = "KHV20_002",
                mcc_CustomerName = "Nguyễn Hoàng Nam", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system"
            });
            db.MstCustomerHists.Add(new MstCustomerHist
            {
                AutoId = 1, SrcOrgID = "ORG_DEFAULT", CustomerCodeSys = "CUS_V20_ORG01", NetworkID = "NW_DEFAULT",
                JsonCustomerInfoHist = "{\"action\":\"CREATE\",\"note\":\"Khởi tạo hồ sơ V20\"}",
                LUDTimeUTC = nowStr, LUBy = "system", LUByName = "Hệ thống", LogLUDTimeUTC = nowStr, LogLUBy = "system"
            });
            db.MstCustomerInAreas.Add(new MstCustomerInArea { CustomerCodeSys = "CUS_V20_ORG01", SrcOrgID = "ORG_DEFAULT", AreaCode = "KV_MIENBAC", NetworkID = "NW_DEFAULT", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            db.MstCustomerInCustomerGroups.Add(new MstCustomerInCustomerGroup
            {
                CustomerGrpCode = "GRP_VIP", CustomerCodeSys = "CUS_V20_ORG01", SrcOrgID = "ORG_DEFAULT", NetworkID = "NW_DEFAULT",
                mc_CustomerName = "Công ty Cổ phần Dịch vụ Ô tô Hà Nội", mcg_CustomerGrpName = "Khách hàng VIP", mcg_FlagActive = "1",
                LogLUDTimeUTC = nowStr, LogLUBy = "system"
            });
            db.MstCustomerInPartnerTypes.Add(new MstCustomerInPartnerType
            {
                CustomerCodeSys = "CUS_V20_ORG01", SrcOrgID = "ORG_DEFAULT", PartnerType = "DEALER", NetworkID = "NW_DEFAULT",
                mc_CustomerName = "Công ty Cổ phần Dịch vụ Ô tô Hà Nội", mpt_PartnerTypeName = "Đại lý ủy quyền", mpt_FlagActive = "1",
                FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system"
            });
            await db.SaveChangesAsync();
        }

        // Cụm 4: Mst_ChannelCall / Mst_ChannelType / Mst_ColumnConfig / MD_MetaColGroupSpec
        if (!await db.MstChannelCalls.AnyAsync())
        {
            db.MstChannelCalls.Add(new MstChannelCall
            {
                SrcOrgID = "ORG_DEFAULT", FlagIsCreateETIncoming = true, FlagCreETByCancelCall = true,
                FlagCreETByCallOut = false, FlagCreSVByCallIn = true, FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system"
            });
            await db.SaveChangesAsync();
        }
        if (!await db.MstChannelTypes.AnyAsync())
        {
            db.MstChannelTypes.AddRange(
                new MstChannelType { ChannelType = "CALL", ChannelTypeName = "Tổng đài CallCenter", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new MstChannelType { ChannelType = "ZALO", ChannelTypeName = "Zalo Official Account", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new MstChannelType { ChannelType = "EMAIL", ChannelTypeName = "Hộp thư Email", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            await db.SaveChangesAsync();
        }
        if (!await db.MstColumnConfigs.AnyAsync())
        {
            db.MstColumnConfigs.Add(new MstColumnConfig
            {
                AutoId = 1, SrcOrgID = "ORG_DEFAULT", NetworkID = "NW_DEFAULT", ColumnConfigGrpCode = "GRP_ET",
                TableName = "ET_Ticket", ColumnName = "TicketDeadline", ColumnFormat = "dd/MM/yyyy HH:mm",
                ColumnDesc = "Định dạng hạn xử lý eTicket", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system"
            });
            db.MdMetaColGroupSpecs.Add(new MdMetaColGroupSpec
            {
                SrcOrgID = "ORG_DEFAULT", ColGrpCodeSys = "MD_GRP_INFO", ColCodeSys = "MD_COL_TAX", NetworkID = "NW_DEFAULT",
                ColOperatorType = "EQUAL", OrderIdx = 1, ColCode = "MST", ColCaption = "Mã số thuế", ColDataType = "TEXT",
                FlagIsQuery = true, FlagIsCheckDuplicate = true, FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system"
            });
            await db.SaveChangesAsync();
        }

        // Cụm 5: Mst_SLACustomerGroupCN / Mst_SLATicketCustomType / Mst_SpecCustomField / Mst_SpecUnit
        if (!await db.MstSlaCustomerGroupCns.AnyAsync())
        {
            db.MstSlaCustomerGroupCns.Add(new MstSlaCustomerGroupCn { SLAID = "SLA_GOLD", CustomerGrpCode = "GRP_VIP", SrcOrgID = "ORG_DEFAULT", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            db.MstSlaTicketCustomTypes.Add(new MstSlaTicketCustomType { SLAID = "SLA_GOLD", TicketCustomType = "CT_INVOICE", SrcOrgID = "ORG_DEFAULT", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            db.MstSpecCustomFields.Add(new MstSpecCustomField { SpecCustomFieldCode = "WARRANTY_MONTHS", SrcOrgID = "ORG_DEFAULT", NetworkID = "NW_DEFAULT", SpecCustomFieldName = "Số tháng bảo hành", DBPhysicalType = "INT", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            db.MstSpecUnits.Add(new MstSpecUnit { SrcOrgID = "ORG_DEFAULT", SpecCode = "SPEC_BOX_01", UnitCode = "THUNG", StandardUnitCode = "CAI", SpecUnitDesc = "1 Thùng = 12 Cái", Qty = 12m, Weight = 4.5m, FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            await db.SaveChangesAsync();
        }

        // Cụm 6: Mst_SubmissionFormMessage / ZNS / Mst_OA / Mst_ManageNotify
        if (!await db.MstSubmissionFormMessages.AnyAsync())
        {
            db.MstSubmissionFormMessages.Add(new MstSubmissionFormMessage
            {
                SubFormCode = "ZNS_SLA_WARN", SubTitle = "Cảnh báo SLA eTicket",
                Message = "Phiếu {{ticket_id}} sắp quá hạn xử lý lúc {{deadline}}.",
                SubTitleSend = "Cảnh báo SLA", MessageSend = "Vui lòng xử lý phiếu kịp hạn.",
                EmailFrom = "noreply@cskh.vn", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system"
            });
            db.MstSubmissionFormZnses.Add(new MstSubmissionFormZns
            {
                SubFormCode = "ZNS_SLA_WARN", ParamSFCodeZNS = "ticket_id", SourceDataType = "ETICKET",
                ParamSFCode = "TicketID", ParamSFName = "Mã eTicket", ParamSFType = "STRING",
                FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system"
            });
            db.MstOas.Add(new MstOa { OAID = "ZALO_OA_DEMO_01", OAName = "CSKH SkyCS Official", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            db.MstManageNotifies.Add(new MstManageNotify { UserCode = "ha@cskh.vn", UserName = "Nguyễn Thu Hà", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            await db.SaveChangesAsync();
        }

        // Cụm 7: Mst_CurrencyEx / Mst_Fund / Mst_GovIDType
        if (!await db.MstCurrencyExes.AnyAsync())
        {
            db.MstCurrencyExes.AddRange(
                new MstCurrencyEx { CurrencyCode = "USD", CurrencyName = "Đô la Mỹ", BaseCurrencyCode = "VND", BuyRate = 25200m, SellRate = 25450m, InterEx = 25325m, UpdatedTime = nowStr, LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new MstCurrencyEx { CurrencyCode = "EUR", CurrencyName = "Euro", BaseCurrencyCode = "VND", BuyRate = 27100m, SellRate = 27650m, InterEx = 27375m, UpdatedTime = nowStr, LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            db.MstFunds.Add(new MstFund { FundCode = "FUND_MAIN", OrganCode = "ORG_DEFAULT", FundName = "Quỹ vận hành CSKH chính", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            db.MstGovIdTypes.AddRange(
                new MstGovIdType { GovIDType = "CCCD", GovIDTypeName = "Căn cước công dân gắn chip", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new MstGovIdType { GovIDType = "PASSPORT", GovIDTypeName = "Hộ chiếu phổ thông", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            await db.SaveChangesAsync();
        }

        // Cụm 8: Tách điều kiện kiểm tra ĐỘC LẬP cho từng bảng (tránh bảng này đã có dữ liệu làm bỏ qua bảng khác trên Postgres live)
        if (!await db.MstBulletinTypes.AnyAsync())
        {
            db.MstBulletinTypes.AddRange(
                new MstBulletinType { BulletinType = "SYSTEM_NEWS", BulletinTypeName = "Thông báo hệ thống", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new MstBulletinType { BulletinType = "POLICY", BulletinTypeName = "Chính sách CSKH", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            await db.SaveChangesAsync();
        }
        if (!await db.MstCateShareTypes.AnyAsync())
        {
            db.MstCateShareTypes.AddRange(
                new MstCateShareType { CateShareType = "PUBLIC", CateShareTypeName = "Công khai toàn mạng", OrderIdx = 1, FlagActive = "1" },
                new MstCateShareType { CateShareType = "INTERNAL", CateShareTypeName = "Nội bộ tổ chức", OrderIdx = 2, FlagActive = "1" });
            await db.SaveChangesAsync();
        }
        if (await db.MstAudioAnalysisTypeSearches.CountAsync() < 5)
        {
            var existingTypes = await db.MstAudioAnalysisTypeSearches.Select(x => x.AudioAnalysisType).ToListAsync();
            var seedAudioRows = new[]
            {
                new MstAudioAnalysisTypeSearch
                {
                    AudioAnalysisType = AudioAnalysisTypeConst.SpeechToText,
                    ListAudioAnalysisType = "SPEECHTOTEXT,AUDIOTOSOUNDVALUE",
                    NetworkID = "NW_DEFAULT", SrcOrgID = "ORG_DEFAULT", MST = "0101234567",
                    KeyWord = "hóa đơn, bảo hành, hoàn tiền", FlagActive = "1",
                    FromDate = "2026-01-01", ToDate = "2026-12-31",
                    Ft_PageIndex = 0, Ft_PageSize = 20, LogLUDTimeUTC = nowStr, LogLUBy = "system"
                },
                new MstAudioAnalysisTypeSearch
                {
                    AudioAnalysisType = "SENTIMENT_AI",
                    ListAudioAnalysisType = "SENTIMENT_AI,TONE_STRESS",
                    NetworkID = "NW_DEFAULT", SrcOrgID = "ORG_DEFAULT", MST = "0101234567",
                    KeyWord = "bức xúc, khiếu nại, trễ hẹn SLA", FlagActive = "1",
                    FromDate = "2026-01-01", ToDate = "2026-12-31",
                    Ft_PageIndex = 0, Ft_PageSize = 20, LogLUDTimeUTC = nowStr, LogLUBy = "system"
                },
                new MstAudioAnalysisTypeSearch
                {
                    AudioAnalysisType = "KEYWORD_ALERT",
                    ListAudioAnalysisType = "KEYWORD_ALERT,RISK_ESCALATION",
                    NetworkID = "NW_DEFAULT", SrcOrgID = "ORG_DEFAULT", MST = "0101234567",
                    KeyWord = "hủy hợp đồng, trả hàng, quản lý", FlagActive = "1",
                    FromDate = "2026-01-01", ToDate = "2026-12-31",
                    Ft_PageIndex = 0, Ft_PageSize = 20, LogLUDTimeUTC = nowStr, LogLUBy = "system"
                },
                new MstAudioAnalysisTypeSearch
                {
                    AudioAnalysisType = "SILENCE_HOLD",
                    ListAudioAnalysisType = "SILENCE_HOLD,TALK_RATIO",
                    NetworkID = "NW_DEFAULT", SrcOrgID = "ORG_DEFAULT", MST = "0101234567",
                    KeyWord = "giữ máy > 20s, im lặng kéo dài", FlagActive = "1",
                    FromDate = "2026-01-01", ToDate = "2026-12-31",
                    Ft_PageIndex = 0, Ft_PageSize = 20, LogLUDTimeUTC = nowStr, LogLUBy = "system"
                },
                new MstAudioAnalysisTypeSearch
                {
                    AudioAnalysisType = "SCRIPT_QA",
                    ListAudioAnalysisType = "SCRIPT_QA,GREETING_CLOSING",
                    NetworkID = "NW_DEFAULT", SrcOrgID = "ORG_DEFAULT", MST = "0101234567",
                    KeyWord = "câu chào chuẩn, xác nhận thông tin, cảm ơn", FlagActive = "1",
                    FromDate = "2026-01-01", ToDate = "2026-12-31",
                    Ft_PageIndex = 0, Ft_PageSize = 20, LogLUDTimeUTC = nowStr, LogLUBy = "system"
                },
            };
            foreach (var r in seedAudioRows)
            {
                if (!existingTypes.Contains(r.AudioAnalysisType, StringComparer.OrdinalIgnoreCase))
                    db.MstAudioAnalysisTypeSearches.Add(r);
            }
            await db.SaveChangesAsync();
        }
        if (!await db.MstParamPrivates.AnyAsync())
        {
            db.MstParamPrivates.Add(new MstParamPrivate { ParamCode = "AUTO_AUDIO_ANALYSIS", NetworkID = "NW_DEFAULT", ParamValue = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            await db.SaveChangesAsync();
        }
    }

    private static async Task SeedSystemSettingsAsync(AppDbContext db)
    {
        if (await db.SystemSettings.AnyAsync()) return;

        var slaA = await db.Slas.OrderBy(s => s.Id).FirstOrDefaultAsync();
        var ag0 = await db.Agents.OrderBy(a => a.Id).FirstOrDefaultAsync();
        var nowStr = DateTime.Now.ToString(SkyCsService.DangThoiGian);

        db.SystemSettings.AddRange(
            new SystemSetting
            {
                SettingKey = "CSKH_GENERAL",
                Category = SystemSettingConst.CAT_CSKH,
                DisplayName = "Cấu hình chung Trung tâm CSKH",
                Description = "Thiết lập chính sách tiếp nhận đa kênh và giới hạn tải Agent",
                DefaultSlaId = slaA?.Id,
                WarnBeforeMinutes = 30,
                MaxConcurrentTickets = 25,
                DepartmentCode = "CSKH",
                AutoAssignMode = SystemSettingConst.ASSIGN_ROUND_ROBIN,
                FlagAllocateEven = true,
                FlagNotifySystem = true,
                ConfigJson = "{\"workingHours\":\"08:00-17:30\",\"autoReopenOnReply\":true}",
                IsActive = true,
                IsSystem = true,
                Remark = "Mặc định hệ thống (Mst_Sys_Config)",
                CreateDTimeUTC = nowStr,
                CreateBy = "system",
                LogLUDTimeUTC = nowStr,
                LogLUBy = "system"
            },
            new SystemSetting
            {
                SettingKey = "SLA_ESCALATION",
                Category = SystemSettingConst.CAT_SLA,
                DisplayName = "Cảnh báo & Escalation SLA",
                Description = "Cảnh báo trước hạn SLA 30 phút qua hệ thống và Email",
                DefaultSlaId = slaA?.Id,
                WarnBeforeMinutes = 30,
                MaxConcurrentTickets = 20,
                FlagNotifySystem = true,
                FlagNotifyEmail = true,
                IsActive = true,
                IsSystem = true,
                Remark = "Mst_EstablishRemindETicket",
                CreateDTimeUTC = nowStr,
                CreateBy = "system",
                LogLUDTimeUTC = nowStr,
                LogLUBy = "system"
            },
            new SystemSetting
            {
                SettingKey = "CHANNEL_ZALO_OA",
                Category = SystemSettingConst.CAT_CHANNEL,
                DisplayName = "Kênh Zalo OA CSKH",
                Description = "Tiếp nhận tin nhắn và bình luận từ Zalo Official Account",
                ChannelCode = "ZALO",
                DepartmentCode = "CSKH",
                AutoAssignMode = SystemSettingConst.ASSIGN_ROUND_ROBIN,
                FlagAllocateEven = true,
                FlagNotifySystem = true,
                FlagNotifyZalo = true,
                ConfigJson = "{\"oaId\":\"ZALO_OA_DEMO\",\"autoCreateTicket\":true}",
                IsActive = true,
                IsSystem = false,
                CreateDTimeUTC = nowStr,
                CreateBy = "system",
                LogLUDTimeUTC = nowStr,
                LogLUBy = "system"
            },
            new SystemSetting
            {
                SettingKey = "CHANNEL_CALL_HOTLINE",
                Category = SystemSettingConst.CAT_CHANNEL,
                DisplayName = "Kênh Tổng đài & Cuộc gọi nhỡ",
                Description = "Tự động tạo eTicket từ cuộc gọi nhỡ (FlagAllMissedCall)",
                ChannelCode = "CALL",
                DepartmentCode = "CSKH",
                AgentCode = ag0?.Email,
                AutoAssignMode = SystemSettingConst.ASSIGN_LEAST_LOAD,
                FlagAllocateEven = true,
                FlagAllMissedCall = true,
                FlagNotifySystem = true,
                IsActive = true,
                IsSystem = false,
                Remark = "Mst_EstablishAllocateETicket.FlagAllMissedCall",
                CreateDTimeUTC = nowStr,
                CreateBy = "system",
                LogLUDTimeUTC = nowStr,
                LogLUBy = "system"
            },
            new SystemSetting
            {
                SettingKey = "AUTO_ASSIGN_CSKH",
                Category = SystemSettingConst.CAT_AUTO_ASSIGN,
                DisplayName = "Phân bổ tự động phòng CSKH",
                Description = "Chia đều eTicket cho các Agent trong phòng ban CSKH",
                DepartmentCode = "CSKH",
                AgentCode = ag0?.Email,
                AutoAssignMode = SystemSettingConst.ASSIGN_ROUND_ROBIN,
                FlagAllocateEven = true,
                FlagAssignAgent = false,
                FlagAllMissedCall = true,
                FlagNotifySystem = true,
                WarnBeforeMinutes = 15,
                MaxConcurrentTickets = 15,
                IsActive = true,
                IsSystem = true,
                Remark = "Mst_EstablishAllocateETicket",
                CreateDTimeUTC = nowStr,
                CreateBy = "system",
                LogLUDTimeUTC = nowStr,
                LogLUBy = "system"
            });

        await db.SaveChangesAsync();
    }

    private static async Task SeedEtTicketsAsync(AppDbContext db)
    {
        if (await db.EtTickets.AnyAsync()) return;

        var slaA = await db.Slas.OrderBy(s => s.Id).FirstOrDefaultAsync();
        var slaB = await db.Slas.OrderBy(s => s.Id).Skip(1).FirstOrDefaultAsync();
        var agents = await db.Agents.OrderBy(a => a.Id).ToListAsync();
        var ag0 = agents.ElementAtOrDefault(0);
        var ag1 = agents.ElementAtOrDefault(1);
        var ag2 = agents.ElementAtOrDefault(2);
        var now = DateTime.Now;
        const string fmt = SkyCsService.DangThoiGian;

        var t1 = new EtTicket
        {
            TicketID = $"ET{now:yyMMdd}0001",
            ETScrTplCodeSys = "TPL_CSKH_DEFAULT",
            TicketStatus = EtTicketConst.STATUS_OPEN,
            TicketName = "Lỗi xuất hóa đơn điện tử định dạng PDF",
            TicketDetail = "Khách hàng báo bấm tải PDF trả về trang trắng từ 09:00 sáng.",
            TicketType = "INCIDENT",
            TicketCustomType = "HDDT_PDF",
            TicketPriority = EtTicketConst.PRIORITY_HIGH,
            TicketSource = "EMAIL",
            ReceptionChannel = "EMAIL",
            ContactChannel = "CALL",
            Tags = "hóa đơn,pdf,khẩn",
            CustomerCodeSys = "CUS_SYS_0001",
            CustomerCode = "KH0001",
            CustomerName = "Cửa hàng Minh Anh",
            CustomerPhoneNo = "0901234567",
            CustomerEmail = "minhanh@shop.vn",
            CustomerCIFCode = "CIF0001",
            TicketPhoneNo = "0901234567",
            DepartmentCode = "CSKH",
            DepartmentName = "Tổng đài",
            AgentCode = ag0?.Email ?? "ha@cskh.vn",
            AgentName = ag0?.Name ?? "Nguyễn Thu Hà",
            SLAID = slaA?.Id,
            SLALevel = slaA?.Level ?? "A",
            ResolutionTime = slaA?.ResolutionTime ?? 240,
            FirstResTime = 12,
            TicketDeadline = now.AddHours(3).ToString(fmt),
            ReceptionDTimeUTC = now.AddHours(-1).ToString(fmt),
            CreateDTimeUTC = now.AddHours(-1).ToString(fmt),
            CreateBy = ag0?.Email ?? "ha@cskh.vn",
            OrgIDCreate = "ORG_DEFAULT",
            DepartmentCodeCreate = "CSKH",
            ChannelId = "EMAIL",
            MsgDTime = now.AddMinutes(-45).ToString(fmt),
            Description = "Đã tiếp nhận và kiểm tra log máy chủ ký số.",
            FistTicketMessage = "Khách gửi ảnh màn hình lỗi tải PDF.",
            ListFollowerAgentCode = ag1?.Email ?? "minh@cskh.vn",
            ListFollowerAgentName = ag1?.Name ?? "Trần Văn Minh"
        };

        var t2 = new EtTicket
        {
            TicketID = $"ET{now:yyMMdd}0002",
            ETScrTplCodeSys = "TPL_CSKH_DEFAULT",
            TicketStatus = EtTicketConst.STATUS_PROCESSING,
            TicketName = "Khiếu nại giao hàng chậm hơn cam kết",
            TicketDetail = "Đơn hàng #DH2026-889 trễ 2 ngày so với lịch giao dự kiến.",
            TicketType = "COMPLAINT",
            TicketCustomType = "DELIVERY_LATE",
            TicketPriority = EtTicketConst.PRIORITY_URGENT,
            TicketSource = "HOTLINE",
            ReceptionChannel = "CALL",
            ContactChannel = "ZALO",
            Tags = "khiếu nại,vận chuyển",
            CustomerCodeSys = "CUS_SYS_0002",
            CustomerCode = "KH0002",
            CustomerName = "Công ty ABC",
            CustomerPhoneNo = "0912345678",
            CustomerEmail = "ketoan@abc.vn",
            CustomerCIFCode = "CIF0002",
            TicketPhoneNo = "0912345678",
            DepartmentCode = "TECH",
            DepartmentName = "Kỹ thuật",
            AgentCode = ag1?.Email ?? "minh@cskh.vn",
            AgentName = ag1?.Name ?? "Trần Văn Minh",
            SLAID = slaB?.Id,
            SLALevel = slaB?.Level ?? "B",
            ResolutionTime = slaB?.ResolutionTime ?? 1440,
            FirstResTime = 25,
            TicketDeadline = now.AddHours(-2).ToString(fmt), // cố ý quá hạn để test bộ lọc FlagOutOfDate
            ReceptionDTimeUTC = now.AddHours(-6).ToString(fmt),
            CreateDTimeUTC = now.AddHours(-6).ToString(fmt),
            CreateBy = ag0?.Email ?? "ha@cskh.vn",
            ProcessDTimeUTC = now.AddHours(-5).ToString(fmt),
            ProcessBy = ag1?.Email ?? "minh@cskh.vn",
            OrgIDCreate = "ORG_DEFAULT",
            DepartmentCodeCreate = "CSKH",
            DepartmentCodePrevious = "CSKH",
            AgentCodePrevious = ag0?.Email ?? "ha@cskh.vn",
            ChannelId = "CALL",
            MsgDTime = now.AddHours(-4).ToString(fmt),
            Description = "Đã liên hệ đơn vị vận chuyển xác nhận lộ trình.",
            FistTicketMessage = "Khách gọi hotline phản ánh trễ đơn #DH2026-889."
        };

        var t3 = new EtTicket
        {
            TicketID = $"ET{now:yyMMdd}0003",
            ETScrTplCodeSys = "TPL_CSKH_DEFAULT",
            TicketStatus = EtTicketConst.STATUS_SOLVED,
            TicketName = "Tư vấn nâng cấp gói tổng đài 20 máy nhánh",
            TicketDetail = "Khách cần báo giá nâng cấp gói tổng đài Cloud kèm ghi âm 12 tháng.",
            TicketType = "CONSULT",
            TicketPriority = EtTicketConst.PRIORITY_NORMAL,
            TicketSource = "ZALO_OA",
            ReceptionChannel = "ZALO",
            ContactChannel = "EMAIL",
            Tags = "tư vấn,báo giá",
            CustomerCodeSys = "CUS_SYS_0003",
            CustomerCode = "KH0003",
            CustomerName = "Đại lý Phương Nam",
            CustomerPhoneNo = "0934567890",
            CustomerEmail = "sales@phuongnam.vn",
            CustomerCIFCode = "CIF0003",
            TicketPhoneNo = "0934567890",
            DepartmentCode = "CSKH",
            DepartmentName = "Tổng đài",
            AgentCode = ag2?.Email ?? "lan@cskh.vn",
            AgentName = ag2?.Name ?? "Lê Thị Lan",
            SLAID = slaB?.Id,
            SLALevel = slaB?.Level ?? "B",
            ResolutionTime = slaB?.ResolutionTime ?? 1440,
            FirstResTime = 18,
            ProcessTime = 95,
            TicketDeadline = now.AddHours(12).ToString(fmt),
            ReceptionDTimeUTC = now.AddHours(-4).ToString(fmt),
            CreateDTimeUTC = now.AddHours(-4).ToString(fmt),
            CreateBy = ag2?.Email ?? "lan@cskh.vn",
            ProcessDTimeUTC = now.AddHours(-3).ToString(fmt),
            ProcessBy = ag2?.Email ?? "lan@cskh.vn",
            CloseDTimeUTC = now.AddHours(-2).ToString(fmt),
            CloseBy = ag2?.Email ?? "lan@cskh.vn",
            OrgIDCreate = "ORG_DEFAULT",
            DepartmentCodeCreate = "CSKH",
            ChannelId = "ZALO",
            MsgDTime = now.AddHours(-2).ToString(fmt),
            Description = "Đã gửi bảng báo giá PDF qua email và Zalo.",
            FistTicketMessage = "Nhờ gửi báo giá gói 20 extension."
        };

        db.EtTickets.AddRange(t1, t2, t3);
        db.EtTicketMessages.AddRange(
            new EtTicketMessage
            {
                TicketID = t1.TicketID, ConvMessageType = EtTicketConst.MSG_EMAIL, ChannelId = "EMAIL",
                ObjectSenderId = "minhanh@shop.vn", ObjectReceiveId = "support@cskh.vn",
                Description = "Khách báo lỗi tải PDF", Detail = "Mình tải hóa đơn số 0004521 nhưng trình duyệt báo trang trắng.",
                IsIncoming = true, Status = "RECEIVED", MsgDTime = now.AddHours(-1).ToString(fmt),
                CreateDTimeUTC = now.AddHours(-1).ToString(fmt), CreateBy = "minhanh@shop.vn"
            },
            new EtTicketMessage
            {
                TicketID = t1.TicketID, ConvMessageType = EtTicketConst.MSG_NOTE, ChannelId = "EMAIL",
                ObjectSenderId = ag0?.Email ?? "ha@cskh.vn", AgentName = ag0?.Name ?? "Nguyễn Thu Hà",
                Description = "Đã tiếp nhận và kiểm tra log", Detail = "Đã chuyển kỹ thuật kiểm tra chữ ký XML trên hóa đơn 0004521.",
                IsIncoming = false, Status = "SENT", IsPin = true, MsgDTime = now.AddMinutes(-45).ToString(fmt),
                CreateDTimeUTC = now.AddMinutes(-45).ToString(fmt), CreateBy = ag0?.Email ?? "ha@cskh.vn"
            },
            new EtTicketMessage
            {
                TicketID = t2.TicketID, ConvMessageType = EtTicketConst.MSG_CALL, ChannelId = "CALL",
                ObjectSenderId = "0912345678", Description = "Cuộc gọi đến phản ánh trễ đơn",
                Detail = "Khách gọi hotline yêu cầu kiểm tra đơn #DH2026-889 trễ 2 ngày.",
                IsIncoming = true, Status = "RECEIVED", MsgDTime = now.AddHours(-6).ToString(fmt),
                CreateDTimeUTC = now.AddHours(-6).ToString(fmt), CreateBy = ag0?.Email ?? "ha@cskh.vn"
            });

        db.EtTicketFollowers.Add(new EtTicketFollower
        {
            TicketID = t1.TicketID, AgentCode = ag1?.Email ?? "minh@cskh.vn",
            AgentName = ag1?.Name ?? "Trần Văn Minh", FollowType = EtTicketConst.FOLLOW_AGENT,
            LogLUDTimeUTC = now.ToString(fmt), LogLUBy = ag0?.Email ?? "ha@cskh.vn"
        });

        db.EtTicketAttachFiles.Add(new EtTicketAttachFile
        {
            TicketID = t1.TicketID, Idx = 1, FileName = "anh-loi-pdf-0004521.png",
            FilePath = "/uploads/eticket/anh-loi-pdf-0004521.png", FileType = "image/png", FileSize = 184320,
            UploadDTimeUTC = now.AddHours(-1).ToString(fmt), UploadBy = ag0?.Email ?? "ha@cskh.vn"
        });

        db.EtTicketCustomers.AddRange(
            new EtTicketCustomer
            {
                TicketID = t1.TicketID, CustomerCodeSys = "CUS_SYS_0001", CustomerCode = "KH0001",
                CustomerName = "Cửa hàng Minh Anh", CustomerPhoneNo = "0901234567",
                CustomerEmail = "minhanh@shop.vn", CustomerCompany = "Cửa hàng Minh Anh",
                CustomerAddress = "12 Lê Lợi, Hà Nội", CustomerCIFCode = "CIF0001", MST = "0107654321",
                CustomerType = "TOCHUC", FlagActive = true, CreateDTimeUTC = now.ToString(fmt), CreateBy = ag0?.Email
            },
            new EtTicketCustomer
            {
                TicketID = t2.TicketID, CustomerCodeSys = "CUS_SYS_0002", CustomerCode = "KH0002",
                CustomerName = "Công ty ABC", CustomerPhoneNo = "0912345678",
                CustomerEmail = "ketoan@abc.vn", CustomerCompany = "Công ty ABC",
                CustomerAddress = "88 Trần Hưng Đạo, Hà Nội", CustomerCIFCode = "CIF0002", MST = "0101234567",
                CustomerType = "TOCHUC", FlagActive = true, CreateDTimeUTC = now.ToString(fmt), CreateBy = ag0?.Email
            },
            new EtTicketCustomer
            {
                TicketID = t3.TicketID, CustomerCodeSys = "CUS_SYS_0003", CustomerCode = "KH0003",
                CustomerName = "Đại lý Phương Nam", CustomerPhoneNo = "0934567890",
                CustomerEmail = "sales@phuongnam.vn", CustomerCompany = "Đại lý Phương Nam",
                CustomerCIFCode = "CIF0003", CustomerType = "TOCHUC", FlagActive = true,
                CreateDTimeUTC = now.ToString(fmt), CreateBy = ag2?.Email
            });

        await db.SaveChangesAsync();
    }

    private static async Task SeedWave10Async(AppDbContext db)
    {
        var nowStr = DateTime.Now.ToString(SkyCsService.DangThoiGian);

        if (!await db.MstVatRates.AnyAsync())
        {
            db.MstVatRates.AddRange(
                new MstVatRate { VATRateCode = "VAT0", NetworkID = "NW_DEFAULT", VATRate = 0m, VATDesc = "Không chịu thuế GTGT 0%", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new MstVatRate { VATRateCode = "VAT8", NetworkID = "NW_DEFAULT", VATRate = 8m, VATDesc = "Thuế GTGT ưu đãi 8%", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new MstVatRate { VATRateCode = "VAT10", NetworkID = "NW_DEFAULT", VATRate = 10m, VATDesc = "Thuế GTGT tiêu chuẩn 10%", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }

        if (!await db.MstPaymentTerms.AnyAsync())
        {
            db.MstPaymentTerms.AddRange(
                new MstPaymentTerm { PaymentTermCode = "PT_COD", SrcOrgID = "ORG_DEFAULT", NetworkID = "NW_DEFAULT", PaymentTermName = "Thanh toán ngay (COD)", PTType = "CASH", OwedDay = 0, CreditLimit = 0m, DepositPercent = 100m, FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new MstPaymentTerm { PaymentTermCode = "PT_NET30", SrcOrgID = "ORG_DEFAULT", NetworkID = "NW_DEFAULT", PaymentTermName = "Công nợ 30 ngày", PTType = "CREDIT", OwedDay = 30, CreditLimit = 50000000m, DepositPercent = 20m, FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }

        if (!await db.InosMstBizFields.AnyAsync())
        {
            db.InosMstBizFields.AddRange(
                new InosMstBizField { BizFieldCode = "BF_RETAIL", NetworkID = "NW_DEFAULT", BizFieldName = "Bán lẻ & Thương mại", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new InosMstBizField { BizFieldCode = "BF_TECH", NetworkID = "NW_DEFAULT", BizFieldName = "Công nghệ thông tin & Phần mềm", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }

        if (!await db.MstSysConfigs.AnyAsync())
        {
            db.MstSysConfigs.Add(new MstSysConfig
            {
                NetworkID = "NW_DEFAULT", FlagCurrency = "1", FlagSupportUPDiffer = "0", FlagUPVAT = "1",
                FlagColmnConfig = "1", FlagOrderInvBalanceZero = "0", FlagInventoryIntergration = "1",
                LogLUDTimeUTC = nowStr, LogLUBy = "system"
            });
        }

        if (!await db.MstCustomerDefaultTikets.AnyAsync())
        {
            db.MstCustomerDefaultTikets.Add(new MstCustomerDefaultTiket { SrcOrgID = "ORG_DEFAULT", CustomerCodeSys = "CUS_SYS_0001", Remark = "KH mặc định tạo eTicket vãng lai" });
        }

        if (!await db.MstCustomerUserManagers.AnyAsync())
        {
            db.MstCustomerUserManagers.Add(new MstCustomerUserManager { SrcOrgID = "ORG_DEFAULT", CustomerCodeSys = "CUS_SYS_0001", UserCodeMng = "ha@cskh.vn", NetworkID = "NW_DEFAULT", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }

        if (!await db.UserOwnerCustomers.AnyAsync())
        {
            db.UserOwnerCustomers.Add(new UserOwnerCustomer { UserCode = "ha@cskh.vn", SrcOrgID = "ORG_DEFAULT", CustomerCodeSys = "CUS_SYS_0001", NetworkID = "NW_DEFAULT", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }

        if (!await db.UserOwnerCustomerV20s.AnyAsync())
        {
            db.UserOwnerCustomerV20s.Add(new UserOwnerCustomerV20 { UserCode = "minh@cskh.vn", SrcOrgID = "ORG_DEFAULT", CustomerCodeSys = "CUS_V20_ORG01", NetworkID = "NW_DEFAULT", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }

        if (!await db.MstCustomerZaloUserFollowers.AnyAsync())
        {
            db.MstCustomerZaloUserFollowers.Add(new MstCustomerZaloUserFollower { SrcOrgID = "ORG_DEFAULT", CustomerCodeSys = "CUS_SYS_0001", ZaloUserFollowerId = "ZALO_FOL_001", NetworkID = "NW_DEFAULT", SolutionCode = "SKYCS", Display_Name = "Nguyễn Minh Anh", FlagDefault = "1", FlagActive = "1", FlagIsFollow = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }

        if (!await db.MstCustomerSourceImages.AnyAsync())
        {
            db.MstCustomerSourceImages.Add(new MstCustomerSourceImage { AutoID = 1, Idx = 1, SrcOrgID = "ORG_DEFAULT", CustomerSourceCode = "FACEBOOK", NetworkID = "NW_DEFAULT", ImagePath = BuildSeedSvgDataUri("FACEBOOK", "Nguồn Facebook OA", "#1d4ed8"), ImageName = "fb.svg", FlagPrimaryImage = "1", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }

        if (!await db.MstCustomerTypeImages.AnyAsync())
        {
            db.MstCustomerTypeImages.Add(new MstCustomerTypeImage { AutoID = 1, Idx = 1, CustomerType = "TOCHUC", NetworkID = "NW_DEFAULT", ImagePath = BuildSeedSvgDataUri("TOCHUC", "Khách hàng Doanh nghiệp", "#0f766e"), ImageName = "org.svg", FlagPrimaryImage = "1", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }

        if (!await db.MstSvMstOas.AnyAsync())
        {
            db.MstSvMstOas.Add(new MstSvMstOa { OAID = "OA_NSGATE_01", OAName = "VinaCore Official Account", NetworkID = "NW_DEFAULT", SrcOrgID = "ORG_DEFAULT", CoreAddr = "https://nsgate.skycs.vn", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }

        if (!await db.ZaloAccounts.AnyAsync())
        {
            db.ZaloAccounts.Add(new ZaloAccount { User_id = "ZUID_9001", User_id_by_app = "ZAPP_9001", Display_name = "Trần Minh Anh", User_gender = "2", Isfollow = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }

        if (!await db.ZaloOaConfigs.AnyAsync())
        {
            db.ZaloOaConfigs.Add(new ZaloOaConfig { SrcZaloOaId = 1, SrcOrgID = 1, ZaloId = "ZOA_SKYCS_01", Name = "SkyCS Hỗ Trợ Khách Hàng", Detail = "OA chính thức CSKH", IsActive = true });
        }

        if (!await db.ZaloTemplateDtls.AnyAsync())
        {
            db.ZaloTemplateDtls.Add(new ZaloTemplateDtlRec { TemplateId = "ZNS_TPL_291001", TemplateName = "Thông báo tiếp nhận eTicket", Status = "ENABLE", Timeout = 86400, TemplateQuality = "HIGH", TemplateTag = "TRANSACTION", Price = 220m, ListParamsJson = "[{\"name\":\"ticket_id\",\"require\":true,\"type\":\"STRING\",\"maxLength\":30}]" });
        }

        if (!await db.MstImagePrivateConfigs.AnyAsync())
        {
            db.MstImagePrivateConfigs.Add(new MstImagePrivateConfig { NetworkID = "NW_DEFAULT", JsonListImage = "[\"/img/logo-cskh.png\",\"/img/banner-portal.png\"]" });
        }

        if (!await db.OrgCallConfigs.AnyAsync())
        {
            db.OrgCallConfigs.Add(new OrgCallConfig { SrcOrgCallId = 1001, Name = "Tổng đài CSKH Hà Nội", IsNetwork = true });
        }

        if (!await db.SvImpSvImprvs.AnyAsync())
        {
            db.SvImpSvImprvs.Add(new SvImpSvImprv { SvImprvCodeSys = "SVIMP_01", NetworkID = "NW_DEFAULT", SrcOrgID = "ORG_DEFAULT", SvImprvCode = "QC_CALL_STD", SvImprvItType = "HONORIFIC", SvImprvName = "Bộ chuẩn chất lượng cuộc gọi CSKH", FlagActive = "1", CreateDTimeUTC = nowStr, CreateBy = "system", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            db.SvImpSvImprvCallTalkTimes.Add(new SvImpSvImprvCallTalkTime { SvImprvCodeSys = "SVIMP_01", SvImprvItCode = "TALK_STD", NetworkID = "NW_DEFAULT", TalkTimeMinValue = 30, TalkTimeMaxValue = 300, TalkTimeMinValueToTime = "00:30", TalkTimeMaxValueToTime = "05:00", msii_SvImprvItName = "Thời lượng chuẩn", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            db.SvImpSvImprvHonorifics.AddRange(
                new SvImpSvImprvHonorific { SvImprvCodeSys = "SVIMP_01", Idx = 1, NetworkID = "NW_DEFAULT", WordDesc = "Xin chào anh/chị", QtyStd = 1, FlagIsRequire = "1", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new SvImpSvImprvHonorific { SvImprvCodeSys = "SVIMP_01", Idx = 2, NetworkID = "NW_DEFAULT", WordDesc = "Cảm ơn quý khách", QtyStd = 1, FlagIsRequire = "1", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            db.SvImpAudioAnalysisDtls.Add(new SvImpAudioAnalysisDtl { AudioAnalysisCodeSys = "AA_2612_001", CallId = "CALL_2612_001", NetworkID = "NW_DEFAULT", SrcOrgID = "ORG_DEFAULT", CallType = "INBOUND", ExtId = "101", RemoteNumber = "0901234567", CustomerName = "Cửa hàng Minh Anh", TalkTime = 145, TalkTimeToMinutes = 2.42m, AudioAnalysisStatus = "DONE", AudioAnalysisStatusDtl = "PASS", AnalysisResult = "Đạt chuẩn chào hỏi & thời lượng", ProcessDTimeUTC = nowStr, ProcessBy = "system", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }

        if (!await db.PrdProductIds.AnyAsync())
        {
            db.PrdProductIds.Add(new PrdProductId { SrcOrgID = "ORG_DEFAULT", ProductID = "SN-HDDT-2026-0001", SpecCode = "SPEC_HDDT_PRO", LOTNo = "LOT2612", Buyer = "Cửa hàng Minh Anh", WarrantyDuration = 12, WarrantyStartDate = "2026-01-01", WarrantyExpiredDate = "2027-01-01", ProductIDStatus = "ACTIVE", ms_SpecName = "Gói Hóa đơn điện tử Pro", mb_BrandName = "VinaCore", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }

        if (!await db.PrdBoms.AnyAsync())
        {
            db.PrdBoms.Add(new PrdBom { SrcOrgID = "ORG_DEFAULT", ProductCodeParent = "COMBO_CSKH_PRO", ProductCode = "MOD_ETICKET", NetworkID = "NW_DEFAULT", Qty = 1m, FlagActive = "1", mp_ProductName = "Module eTicket V20", mp_UPBuy = 1000000m, mp_UPSell = 2500000m, LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }

        if (!await db.ProductCustomFields.AnyAsync())
        {
            db.ProductCustomFields.Add(new ProductCustomField { SrcOrgID = "ORG_DEFAULT", ProductCustomFieldCode = "PRD_SERIAL_EXTRA", NetworkID = "NW_DEFAULT", ProductCustomFieldName = "Số hợp đồng đính kèm", DBPhysicalType = "nvarchar", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }

        if (!await db.MstProductImages.AnyAsync())
        {
            db.MstProductImages.Add(new MstProductImage { AutoID = 1, Idx = 1, SrcOrgID = "ORG_DEFAULT", ProductCode = "COMBO_CSKH_PRO", NetworkID = "NW_DEFAULT", ProductImagePath = BuildSeedSvgDataUri("COMBO_CSKH_PRO", "Gói Combo CSKH Pro", "#00703c"), ProductImageName = "combo-pro.svg", FlagPrimaryImage = "1", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }

        if (!await db.SerRoProductParts.AnyAsync())
        {
            db.SerRoProductParts.Add(new SerRoProductPart { RONoSys = "RO_2612_001", IdxPrdPart = 1, NetworkID = "NW_DEFAULT", SrcOrgID = "ORG_DEFAULT", ProductCodePart = "PART_OIL_5W30", ProductCodeUserPart = "DAU-5W30", ProductNamePart = "Dầu động cơ 5W30", UnitCode = "CAN", ObjectType = "KHACHHANG", Qty = 4m, sro_RONo = "RO-001" });
        }

        if (!await db.SerRoProductServices.AnyAsync())
        {
            db.SerRoProductServices.Add(new SerRoProductService { RONoSys = "RO_2612_001", IdxPrdService = 1, NetworkID = "NW_DEFAULT", SrcOrgID = "ORG_DEFAULT", ProductCodeService = "SVC_BD_10K", ProductCodeUserService = "BD-10000", ProductNameService = "Bảo dưỡng định kỳ 10.000 km", UnitCode = "CONG", ObjectType = "KHACHHANG", Qty = 1m });
        }

        if (!await db.RptCallHistories.AnyAsync())
        {
            db.RptCallHistories.Add(new RptCallHistory { SrcId = "CALL_2612_001", SrcOrgID = "ORG_DEFAULT", CallType = "INBOUND", AgentUserId = "ha@cskh.vn", RemoteNumber = "0901234567", CCNumber = "19001000", Status = "COMPLETE", StartDTime = nowStr, EndDTime = nowStr, WaitTime = 5, TalkTime = 145, HoldTime = 0, TotalTime = 150, CustomerName = "Cửa hàng Minh Anh", acf_Name = "Nguyễn Thu Hà" });
            db.RptCallHistoryAgentDtls.Add(new RptCallHistoryAgentDtl { CallId = "CALL_2612_001", ExtId = "101", AgentId = "AG_HA", Number = "101", Name = "Nguyễn Thu Hà", RingDTime = nowStr, TalkDTime = nowStr, EndDTime = nowStr, RingTime = 5, TalkTime = 145, HoldTime = 0 });
            db.RptCallSummaries.Add(new RptCallSummary { PeriodLabel = "2026-12", Total = 120, Incoming = 80, Incoming_Succeed = 74, Incoming_Missed = 6, Outgoing = 40, Outgoing_Succeed = 36, Outgoing_Missed = 4, TalkTime = 15400, TalkTime_Incomming = 10200, TalkTime_Outgoing = 5200, TalkTime_Average = 140m, HoldTime_Average = 3.5m, WaitTime_Average = 6.2m });
            db.RptCallAnalysisByContentHonorifics.Add(new RptCallAnalysisByContentHonorific { RptCallAnalysisCodeSys = "AA_2612_001", UserCode = "ha@cskh.vn", ExtId = "101", CallId = "CALL_2612_001", SvImprvCodeSys = "SVIMP_01", Idx = 1, WordDesc = "Xin chào anh/chị", QtyMathCount = 1, QtyStd = 1, FlagIsRequire = "1", FlagActive = "1", FlagIsFail = "0", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            db.RptCallAnalysisByTimes.Add(new RptCallAnalysisByTime { RptCallAnalysisCodeSys = "AA_TIME_01", UserCode = "ha@cskh.vn", ExtId = "101", UserName = "Nguyễn Thu Hà", TimeMinValue = 30, TimeMaxValue = 300, TotalCall = 74, TotalFail = 2, FailPercent = 2.7m, LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            db.RptCampaignAgents.Add(new RptCampaignAgent { CampaignCode = "CPN2612001", SrcOrgID = "ORG_DEFAULT", CampaignName = "Khảo sát CSAT Q4", CampaignStatus = "RUNNING", UserName = "Nguyễn Thu Hà", Extension = "101", QtyCustomer = 50, QtyCustomerSuccess = 42 });
            db.RptCpnCampaignResultCalls.Add(new RptCpnCampaignResultCall { CampaignCode = "CPN2612001", SrcOrgID = "ORG_DEFAULT", CampaignName = "Khảo sát CSAT Q4", CreateDTimeUTC = nowStr, CampaignStatus = "RUNNING", QtySumCtm = 50, QtyCtmNew = 5, QtyPending = 5, QtyDone = 42, QtyFailed = 1, QtyNoAnswer = 2 });
            db.RptCpnCampaignStatisticCalls.Add(new RptCpnCampaignStatisticCall { CampaignCode = "CPN2612001", SrcOrgID = "ORG_DEFAULT", CampaignName = "Khảo sát CSAT Q4", CreateDTimeUTC = nowStr, CampaignStatus = "RUNNING", QtySumCtm = 50, QtySumCall = 58, QtyCallDone = 42, QtyCallFailed = 16, QtySumCallTime = 6300, CallTimeAverage = 150m });
        }

        if (!await db.RptEtTicketSyntheses.AnyAsync())
        {
            db.RptEtTicketSyntheses.Add(new RptEtTicketSynthesis { PeriodLabel = "2026-12", AvgFirstResponse = 14.5m, MinProcessTime = 10m, MaxProcessTime = 320m, AvgProcessTime = 95.4m, SLAResponseRate = 92.5m });
            db.RptEtTicketVolatilities.Add(new RptEtTicketVolatility { TicketID = "ET26120001", SrcOrgID = "ORG_DEFAULT", TicketStatus = "OPEN", TicketName = "Lỗi xuất hóa đơn PDF", AgentCode = "ha@cskh.vn", AgentName = "Nguyễn Thu Hà", CustomerName = "Cửa hàng Minh Anh", FirstResTime = 12, ResolutionTime = 240, ProcessTime = 45, FlagSLAResponding = "1" });
            db.RptEtTicketProcessingOverdues.Add(new RptEtTicketProcessingOverdue { TicketType = "COMPLAINT", QtyTicket = 2, Percent = 12.5m, TotalQtyTicket = 16, AgentTicketTypeName = "Khiếu nại dịch vụ" });
            db.RptEtTicketKpiAgents.Add(new RptEtTicketKpiAgent { Idx = 1, AgentName = "Nguyễn Thu Hà", TotalRecptTicket = 38, TotalProcessedTicket = 35, TotalSuccess = 94.7m, PercentRecptTicket = 12.0m, PercentProcessedTicket = 10.5m, PercentSuccess = 2.1m });
            db.RptEtTicketKpiSlas.Add(new RptEtTicketKpiSla { Idx = 1, TicketID = "ET26120002", TicketName = "Khiếu nại giao hàng chậm", NNTFullName = "Trung tâm CSKH", AgentTicketTypeName = "Khiếu nại", TicketStatus = "PROCESSING", OrgName = "Phòng Kỹ thuật", ViolateAgentName = "Trần Văn Minh", ViolateCriteria = "ResolutionTime", AgentCode = "minh@cskh.vn", AgentName = "Trần Văn Minh" });
            db.RptEtTicketSlaByOrgs.Add(new RptEtTicketSlaByOrg { SrcOrgID = "ORG_DEFAULT", OrgName = "Trung tâm CSKH Hà Nội", QtyETReception = 120, QtyETProcess = 114, QtyETMeetSLA = 108, RateETMeetSLA = 94.7m, RateETReceptionVsPrev = 8.2m, RateETProcessVsPrev = 7.5m, RateETMeetSLAVsPrev = 1.9m });
            db.RptEtTicketCustomTypes.Add(new RptEtTicketCustomType { Idx = 1, TicketCustomType = "HDDT_PDF", AgentTicketCustomTypeName = "Hóa đơn PDF/XML", TotalETicket = 44, PercentTotal = 36.7m });
            db.RptEtByTicketTypeHos.Add(new RptEtByTicketTypeHo { OrgIDHO = "ORG_HO", TicketTypeHO = "INCIDENT", TicketTypeNameHO = "Sự cố kỹ thuật", QtyTKTotal = 65, QtyTKMeetSLA = 60, PercentTKMeetSLA = 92.3m, QtyOrgCre = 12, QtyTKRespondRound = 4 });
            db.RptTicketReceptionStatuses.Add(new RptTicketReceptionStatus { TicketID = "ET26120001", TicketName = "Lỗi xuất hóa đơn PDF", OrgNameCreate = "CN Hà Nội", DepartmentNameCreate = "CSKH", UserNameCrate = "Nguyễn Thu Hà", TicketStatus = "OPEN", NNTFullName = "Trung tâm CSKH", DepartmentName = "Kỹ thuật", UserName = "Trần Văn Minh", ReceptionStatus = "SEEN", ReceptionDTime = nowStr, SeenDTime = nowStr });
            db.RptCriteriaEticketOrgNotRelateTks.Add(new RptCriteriaEticketOrgNotRelateTk { PeriodType = "CUR", SrcOrgID = "ORG_SUB_02", OrgName = "Chi nhánh Miền Tây" });
            db.RptCriteriaEticketOrgViolateds.Add(new RptCriteriaEticketOrgViolated { PeriodType = "CUR", SrcOrgID = "ORG_DEFAULT", OrgName = "Trung tâm CSKH Hà Nội", QtyET = 6 });
            db.RptCriteriaCreditFundCalls.Add(new RptCriteriaCreditFundCall { PeriodType = "CUR", UserName = "Nguyễn Thu Hà", Qty = 45 });
            db.RptCriteriaCreditFundEtickets.Add(new RptCriteriaCreditFundEticket { PeriodType = "CUR", UserName = "Trần Văn Minh", Qty = 28 });
        }

        if (!await db.MstSvOrgInNetworks.AnyAsync())
        {
            db.MstSvOrgInNetworks.Add(new MstSvOrgInNetwork { NetworkID = "NW_DEFAULT", SrcOrgID = "ORG_DEFAULT", MST = "0101234567", OrgIDSln = "SKYCS", OrgParent = "ORG_ROOT" });
        }

        if (!await db.MstSvSysUsers.AnyAsync())
        {
            db.MstSvSysUsers.Add(new MstSvSysUser { UserCode = "sysadmin@cskh.vn", UserName = "Quản trị MasterServer", UserEmail = "sysadmin@cskh.vn", FlagActive = "1", CreateDTimeUTC = nowStr, EffDTimeUTC = nowStr, LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }

        if (!await db.SeqCommons.AnyAsync())
        {
            db.SeqCommons.AddRange(
                new SeqCommon { SequenceType = "ETICKET", Param_Prefix = "ET26-", Param_Postfix = "", SequenceAmount = 10 },
                new SeqCommon { SequenceType = "CUSTOMER", Param_Prefix = "KH-", Param_Postfix = "", SequenceAmount = 100 });
        }

        if (!await db.RptSvSysGroups.AnyAsync())
        {
            db.RptSvSysGroups.Add(new RptSvSysGroup { GroupCode = "RPT_ADMIN", GroupName = "Nhóm xem toàn bộ báo cáo", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }

        if (!await db.RptSvSysObjects.AnyAsync())
        {
            db.RptSvSysObjects.Add(new RptSvSysObject { ObjectCode = "MNU_RPT_KPI_SLA", NetworkID = "NW_DEFAULT", ObjectName = "Báo cáo KPI / SLA eTicket", ServiceCode = "SKYCS", ObjectType = "MENU", FlagExecModal = "0", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }

        if (!await db.MstCountries.AnyAsync())
        {
            db.MstCountries.AddRange(
                new MstCountry { CountryCode = "VN", CountryName = "Việt Nam", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new MstCountry { CountryCode = "JP", CountryName = "Nhật Bản", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new MstCountry { CountryCode = "US", CountryName = "Hoa Kỳ", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }

        if (!await db.OsInosOrders.AnyAsync())
        {
            db.OsInosOrders.Add(new OsInosOrder { SrcOrderId = 1, SrcOrgID = "ORG_DEFAULT", DiscountCode = "WELCOME10", TotalCost = 12000000m, PaymentCode = "ORD-2612-001", PaymentStatusDesc = "Đã thanh toán", Status = 20, CreateDTime = nowStr, CreateUserId = "system" });
        }

        if (!await db.OsInvoiceInvoiceTemps.AnyAsync())
        {
            db.OsInvoiceInvoiceTemps.Add(new OsInvoiceInvoiceTemp { InvoiceCode = "INV26120001", MST = "0101234567", NetworkID = "NW_DEFAULT", FormNo = "1/001", Sign = "C26TAA", InvoiceNo = "0000001", CustomerNNTName = "Cửa hàng Minh Anh", CustomerMST = "0107654321", CurrencyCode = "VND", CurrencyRate = 1m, TotalValInvoice = 10000000m, TotalValVAT = 800000m, TotalValPmt = 10800000m, InvoiceStatus = "ISSUED", SignStatus = "SIGNED", InvoiceDateUTC = nowStr, CreateDTimeUTC = nowStr, CreateBy = "system", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }

        await db.SaveChangesAsync();
    }

    private static async Task SeedWave11Async(AppDbContext db)
    {
        var nowStr = DateTime.Now.ToString(SkyCsService.DangThoiGian);

        // Cụm 1: EtTicketConfigRated
        if (!await db.ConfigViewETColumns.AnyAsync())
        {
            db.ConfigViewETColumns.AddRange(
                new ConfigViewETColumn { SrcOrgID = "ORG_DEFAULT", NetworkID = "NW_DEFAULT", ColCodeSys = "COL_ET_ID", ColCode = "TicketID", ColCaption = "Mã eTicket", OrderIdx = 1, FlagIsShow = true, LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new ConfigViewETColumn { SrcOrgID = "ORG_DEFAULT", NetworkID = "NW_DEFAULT", ColCodeSys = "COL_ET_NAME", ColCode = "TicketName", ColCaption = "Tiêu đề phiếu", OrderIdx = 2, FlagIsShow = true, LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }
        if (!await db.ConfigEmailNotiCallNoRecords.AnyAsync())
        {
            db.ConfigEmailNotiCallNoRecords.Add(new ConfigEmailNotiCallNoRecord { SrcOrgID = "ORG_DEFAULT", NetworkID = "NW_DEFAULT", EmailList = "qa@cskh.vn;admin@cskh.vn", FlagActive = "1", Remark = "Cảnh báo cuộc gọi thiếu file ghi âm", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }
        if (!await db.EtTicketRateds.AnyAsync())
        {
            db.EtTicketRateds.Add(new EtTicketRated { TicketID = "ET26120001", SrcOrgID = "ORG_DEFAULT", HstIdx = 1, RatedJsonInfo = "{\"RATESTATUS\":\"Đã kiểm soát\",\"RATERESULT\":\"Đạt\",\"RATEUSERNAME\":\"admin@cskh.vn\"}", FrmSurveyCode = "MKS001", FlagRated = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }
        if (!await db.EtTicketRemindWorks.AnyAsync())
        {
            db.EtTicketRemindWorks.Add(new EtTicketRemindWork { TicketID = "ET26120001", SrcOrgID = "ORG_DEFAULT", AgentCode = "ha@cskh.vn", RemindWork = "Kiểm tra lại chứng từ hóa đơn PDF cho KH", RemindDTimeUTC = nowStr, FlagNotify = true, LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }
        if (!await db.CpnSurveyTicketGens.AnyAsync())
        {
            db.CpnSurveyTicketGens.Add(new CpnSurveyTicketGen { CpnSvTicketCode = "SVT2612001", mn_NNTFullName = "Trung tâm CSKH Hà Nội", md_DepartmentName = "Phòng CSKH", su_UserName = "Nguyễn Thu Hà", TicketID = "ET26120001", RespondDTimeUTC = nowStr });
        }

        // Cụm 2: OmniChannelBiz
        if (!await db.MstBizTypes.AnyAsync())
        {
            db.MstBizTypes.AddRange(
                new MstBizType { BizType = "ETICKET", BizTypeName = "Nghiệp vụ eTicket", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new MstBizType { BizType = "CAMPAIGN", BizTypeName = "Nghiệp vụ Chiến dịch", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }
        if (!await db.MstBizColumns.AnyAsync())
        {
            db.MstBizColumns.Add(new MstBizColumn { BizType = "ETICKET", BizCol = "TicketID", BizColType = "TEXT", BizColName = "Mã phiếu hỗ trợ", CountryCode = "VN", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }
        if (!await db.MstChannelEmailConfigs.AnyAsync())
        {
            db.MstChannelEmailConfigs.Add(new MstChannelEmailConfig { SrcOrgID = "ORG_DEFAULT", NetworkID = "NW_DEFAULT", MailFrom = "no-reply@cskh.vn", MailTo = "support@cskh.vn", FlagIsDelete = "0", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }
        if (!await db.MstChannelSmses.AnyAsync())
        {
            db.MstChannelSmses.Add(new MstChannelSms { ChannelSMSCode = "SMS_SKYCS", SrcOrgID = "ORG_DEFAULT", NetworkID = "NW_DEFAULT", BrandName = "VINACORE", Provider = "VIETTEL", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }
        if (!await db.MstSourceDatas.AnyAsync())
        {
            db.MstSourceDatas.Add(new MstSourceData { SourceDataType = "ETICKET", SourceDataCode = "SD_ET_SLA", SourceDataName = "Dữ liệu SLA eTicket", CountryCode = "VN", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }
        if (!await db.MstParamSubmissFormTypes.AnyAsync())
        {
            db.MstParamSubmissFormTypes.Add(new MstParamSubmissFormType { ParamSFType = "COMMON", ParamSFTypeName = "Tham số chung", CountryCode = "VN", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }
        if (!await db.MstParamSubmissForms.AnyAsync())
        {
            db.MstParamSubmissForms.Add(new MstParamSubmissForm { ParamSFCode = "P_CUSTOMER_NAME", ParamSFType = "COMMON", ParamSFName = "Tên khách hàng", ParamSFValue = "{{CustomerName}}", SourceDataType = "ETICKET", CountryCode = "VN", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }

        // Cụm 3: ColumnConfigCatalog
        if (!await db.MstCampaignColumnConfigs.AnyAsync())
        {
            db.MstCampaignColumnConfigs.Add(new MstCampaignColumnConfig { CampaignColCfgCodeSys = "CCF01", SrcOrgID = "ORG_DEFAULT", NetworkID = "NW_DEFAULT", CampaignColCfgCode = "CCF01", CampaignColCfgDataType = "TEXT", CampaignColCfgName = "Ghi chú chiến dịch", CampaignColCfgDateUse = nowStr, JsonListOption = "[{\"Key\":\"Opt1\",\"Value\":\"Quan tâm\"}]", FlagIsDynamic = "1", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }
        if (!await db.MstTicketColumnConfigs.AnyAsync())
        {
            db.MstTicketColumnConfigs.Add(new MstTicketColumnConfig { TicketColCfgCodeSys = "TCF01", SrcOrgID = "ORG_DEFAULT", TicketColCfgCode = "TCF01", NetworkID = "NW_DEFAULT", TicketColCfgDataType = "TEXT", TicketColCfgName = "Mã hợp đồng liên quan", TicketColCfgDateUse = nowStr, JsonListOption = "[]", FlagCheckDuplicate = "0", FlagCheckRequire = "1", FlagIsDynamic = "1", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }
        if (!await db.MstColumnConfigGroups.AnyAsync())
        {
            db.MstColumnConfigGroups.Add(new MstColumnConfigGroup { ColumnConfigGrpCode = "GRP_CANHAN", ColumnGrpName = "Thông tin cá nhân", ColumnGrpFormat = "TEXT", ColumnGrpDesc = "Nhóm cột cơ bản", FlagActive = "1", SrcOrgID = "ORG_DEFAULT", NetworkID = "NW_DEFAULT" });
        }
        if (!await db.MstContactChannels.AnyAsync())
        {
            db.MstContactChannels.Add(new MstContactChannel { SrcOrgID = "ORG_DEFAULT", ContactChannel = "ZALO_OA", NetworkID = "NW_DEFAULT", AgentContactChannelName = "Zalo OA CSKH", CustomerContactChannelName = "Zalo", FlagUseType = "ALL", FlagActive = "1", Remark = "Kênh Zalo chính thức", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }
        if (!await db.MstSatisfactionRatings.AnyAsync())
        {
            db.MstSatisfactionRatings.AddRange(
                new MstSatisfactionRating { SatisfactionRatingCode = "VERY_GOOD", SrcOrgID = "ORG_DEFAULT", NetworkID = "NW_DEFAULT", SatisfactionRatingName = "Rất hài lòng", RatingScore = 5, FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new MstSatisfactionRating { SatisfactionRatingCode = "GOOD", SrcOrgID = "ORG_DEFAULT", NetworkID = "NW_DEFAULT", SatisfactionRatingName = "Hài lòng", RatingScore = 4, FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }

        // Cụm 4: CustomerContactExt
        if (!await db.MstCustomerPhones.AnyAsync())
        {
            db.MstCustomerPhones.Add(new MstCustomerPhone { SrcOrgID = "ORG_DEFAULT", CustomerCodeSys = "CUS_SYS_0001", CtmPhoneNo = "0901234567", NetworkID = "NW_DEFAULT", FlagDefault = "1", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }
        if (!await db.MstCustomerEmails.AnyAsync())
        {
            db.MstCustomerEmails.Add(new MstCustomerEmail { SrcOrgID = "ORG_DEFAULT", CustomerCodeSys = "CUS_SYS_0001", CtmEmail = "minhanh@example.vn", NetworkID = "NW_DEFAULT", FlagDefault = "1", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }
        if (!await db.MstCustomerGovIds.AnyAsync())
        {
            db.MstCustomerGovIds.Add(new MstCustomerGovId { SrcOrgID = "ORG_DEFAULT", CustomerCodeSys = "CUS_SYS_0001", GovIDType = "CCCD", NetworkID = "NW_DEFAULT", GovID = "001090001234", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }
        if (!await db.MstCustomerGroupImages.AnyAsync())
        {
            db.MstCustomerGroupImages.Add(new MstCustomerGroupImage { AutoID = 1, Idx = 1, SrcOrgID = "ORG_DEFAULT", CustomerGrpCode = "VIP", NetworkID = "NW_DEFAULT", ImagePath = BuildSeedSvgDataUri("VIP", "Nhóm Khách hàng VIP", "#7c3aed"), ImageName = "vip.svg", FlagPrimaryImage = "1", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }
        if (!await db.MstCustomerNnts.AnyAsync())
        {
            db.MstCustomerNnts.Add(new MstCustomerNnt { CustomerNNTCode = "CNNT_001", MST = "0107654321", NetworkID = "NW_DEFAULT", CustomerNNTName = "Công ty TNHH Minh Anh", CustomerNNTType = "ENTERPRISE", CustomerNNTAddress = "Cầu Giấy, Hà Nội", CustomerNNTEmail = "minhanh@example.vn", CustomerNNTPhone = "02439998888", ProvinceCode = "01", mp_ProvinceName = "Hà Nội", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }
        if (!await db.CustomerDynamicFields.AnyAsync())
        {
            db.CustomerDynamicFields.Add(new CustomerDynamicField { SrcOrgID = "ORG_DEFAULT", NetworkID = "NW_DEFAULT", Detail = "[{\"Code\":\"LoyaltyTier\",\"Name\":\"Hạng thành viên\"}]", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }
        if (!await db.CustomerSaleses.AnyAsync())
        {
            db.CustomerSaleses.Add(new CustomerSales { Month = "2026-12", CustomerCodeSys = "CUS_SYS_0001", SrcOrgID = "ORG_DEFAULT", SalesLevel0 = 25000000m, ValAwardLevel0 = 500000m, FlagActive = "1", LUDTime = nowStr, LUBy = "system", LogLUDateTime = nowStr, LogLUBy = "system", RewardTypes = "CASHBACK" });
        }
        if (!await db.MdMetaColumns.AnyAsync())
        {
            db.MdMetaColumns.Add(new MdMetaColumn { SrcOrgID = "ORG_DEFAULT", ColCodeSys = "COL_CTM_CIF", ColCode = "CIFCode", NetworkID = "NW_DEFAULT", ColDataType = "TEXT", ColCaption = "Mã khách hàng CIF" });
        }

        // Cụm 5: ProductCatalogExt
        if (!await db.MstModels.AnyAsync())
        {
            db.MstModels.Add(new MstModel { SrcOrgID = "ORG_DEFAULT", ModelCode = "MDL_SKYCS_V20", NetworkID = "NW_DEFAULT", ModelName = "Bộ giải pháp SkyCS V20", OrgModelCode = "MDL_SKYCS_V20", BrandCode = "VINACORE", mb_BrandCode = "VINACORE", mb_BrandName = "VinaCore", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }
        if (!await db.MstProductTypes.AnyAsync())
        {
            db.MstProductTypes.Add(new MstProductType { ProductType = "SOFTWARE", ProductTypeName = "Phần mềm & Dịch vụ Cloud", FlagActive = "1" });
        }
        if (!await db.MstUnits.AnyAsync())
        {
            db.MstUnits.AddRange(
                new MstUnit { UnitCode = "GOI", NetworkID = "NW_DEFAULT", UnitName = "Gói dịch vụ", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
                new MstUnit { UnitCode = "CAI", NetworkID = "NW_DEFAULT", UnitName = "Cái", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }
        if (!await db.MstSpecs.AnyAsync())
        {
            db.MstSpecs.Add(new MstSpec { SrcOrgID = "ORG_DEFAULT", SpecCode = "SPEC_HDDT_PRO", NetworkID = "NW_DEFAULT", SpecName = "Gói Hóa đơn điện tử Pro 1000 số", ModelCode = "MDL_SKYCS_V20", DefaultUnitCode = "GOI", StandardUnitCode = "GOI", FlagHasSerial = "1", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }
        if (!await db.MstSpecPrices.AnyAsync())
        {
            db.MstSpecPrices.Add(new MstSpecPrice { SrcOrgID = "ORG_DEFAULT", SpecCode = "SPEC_HDDT_PRO", UnitCode = "GOI", NetworkID = "NW_DEFAULT", BuyPrice = 800000m, SellPrice = 1500000m, CurrencyCode = "VND", DiscountVND = 0m, VATRateCode = "VAT8", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }
        if (!await db.PrdPrdIdCustomFields.AnyAsync())
        {
            db.PrdPrdIdCustomFields.Add(new PrdPrdIdCustomField { SrcOrgID = "ORG_DEFAULT", PrdCustomFieldCode = "SERIAL_TAXCODE", NetworkID = "NW_DEFAULT", PrdCustomFieldName = "MST gắn bản quyền", DBPhysicalType = "nvarchar", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }

        // Cụm 6: SysSolutionInosOs
        if (!await db.SysSolutions.AnyAsync())
        {
            db.SysSolutions.Add(new SysSolution { SolutionCode = "SKYCS", SolutionName = "Hệ thống CSKH đa kênh SkyCS", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }
        if (!await db.SysObjectInModules.AnyAsync())
        {
            db.SysObjectInModules.Add(new SysObjectInModules { ModuleCode = "MOD_ETICKET", ObjectCode = "MNU_ET_TICKET", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }
        if (!await db.SysUserLicenses.AnyAsync())
        {
            db.SysUserLicenses.Add(new SysUserLicense { SrcOrgID = "ORG_DEFAULT", UserCode = "ha@cskh.vn", SolutionCode = "SKYCS", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }
        if (!await db.SysAbilityViewCalls.AnyAsync())
        {
            db.SysAbilityViewCalls.Add(new SysAbilityViewCall { GroupCode = "GRP_ADMIN", NetworkID = "NW_DEFAULT", FlagViewUserAction = true, FlagViewDepartment = true, FlagViewCompany = true, FlagViewAll = true, LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }
        if (!await db.OsInosOrgs.AnyAsync())
        {
            db.OsInosOrgs.Add(new OsInosOrg { SrcInosOrgId = "ORG_DEFAULT", Name = "Trung tâm CSKH Demo", BizType = "B2B", BizField = "IT", OrgSize = "50-100", ContactName = "Nguyễn Thu Hà", Email = "contact@cskh.vn", Enable = true, CurrentUserRole = "OWNER", FlagActive = "1", FlagNetworkExist = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }
        if (!await db.OsInosUsers.AnyAsync())
        {
            db.OsInosUsers.Add(new OsInosUser { SrcUserId = "USR_OS_01", Name = "Nguyễn Thu Hà", Email = "ha@cskh.vn", Language = "vi", TimeZone = 7, LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }
        if (!await db.OsInosUserLicenses.AnyAsync())
        {
            db.OsInosUserLicenses.Add(new OsInosUserLicense { SrcOrgID = "ORG_DEFAULT", UserId = "USR_OS_01", SolutionCode = "SKYCS", ModulesJson = "[\"MOD_ETICKET\",\"MOD_CALL\"]" });
        }
        if (!await db.OsInosOrgSolutions.AnyAsync())
        {
            db.OsInosOrgSolutions.Add(new OsInosOrgSolution { SrcOrgID = "ORG_DEFAULT", SolutionCode = "SKYCS", NetworkID = "NW_DEFAULT", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }

        // Cụm 7: CcqAgentZaloWebhook
        if (!await db.CcqAgents.AnyAsync())
        {
            db.CcqAgents.Add(new CcqAgent { SrcAgentId = 101, UserId = 1, SrcOrgID = 1, NetworkId = 1, Name = "Nguyễn Thu Hà", PhoneNumber = "0901234567", AliasNumber = "101", ExtId = 101, IsActive = true, Role = 1, AllowCallout = true, CalloutNumber = "19001000", TeamId = 1 });
        }
        if (!await db.CcqMembers.AnyAsync())
        {
            db.CcqMembers.Add(new CcqMember { QueueId = 1, AgentId = 101, NumberType = 1, SrcOrgID = 1, NetworkId = 1, Priority = 1, TotalTalkTime = 3600, LastCallDTime = nowStr });
        }
        if (!await db.CcqNumbers.AnyAsync())
        {
            db.CcqNumbers.Add(new CcqNumber { NumberId = "19001000", SrcOrgID = 1, NetworkId = 1, Description = "Tổng đài CSKH chính", IsActive = true, EnableCallout = true, PreferredCalloutPrefix = "9" });
        }
        if (!await db.ZaloUsers.AnyAsync())
        {
            db.ZaloUsers.Add(new ZaloUser { user_id = 84901234567, user_gender = 2, user_id_by_app = 90001234, display_name = "Trần Minh Anh" });
        }
        if (!await db.ZaloChatMessages.AnyAsync())
        {
            db.ZaloChatMessages.Add(new ZaloChatMessage { src = 1, time = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(), type = "text", message = "Em cần hỗ trợ xuất hóa đơn tháng 12", message_id = "ZMSG_2612_001", from_id = "84901234567", to_id = "ZOA_SKYCS_01", from_display_name = "Trần Minh Anh", to_display_name = "SkyCS OA" });
        }
        if (!await db.ZaloWhEvents.AnyAsync())
        {
            db.ZaloWhEvents.Add(new ZaloWhEvent { app_id = "APP_SKYCS", oa_id = "ZOA_SKYCS_01", event_name = "user_send_text", user_id_by_app = "90001234", timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString(), source = "ZALO_WEBHOOK", sender_id = "84901234567", recipient_id = "ZOA_SKYCS_01", msg_id = "ZMSG_2612_001", message_text = "Em cần hỗ trợ xuất hóa đơn tháng 12", RawPayloadJson = "{\"event_name\":\"user_send_text\"}" });
        }
        if (!await db.SerRos.AnyAsync())
        {
            db.SerRos.Add(new SerRo { RONoSys = "RO_2612_001", PlateNoSys = "30A-999.99", SrcOrgID = "ORG_DEFAULT", NetworkID = "NW_DEFAULT", CustomerCodeSys = "CUS_V20_ORG01", ROStatus = "PROCESSING", Remark = "Bảo dưỡng định kỳ 10.000km", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        }
        if (!await db.SeqMsgIds.AnyAsync())
        {
            db.SeqMsgIds.Add(new SeqMsgId { MsgPrefix = "MSG", CurrentSeq = 10, LastMsgId = "MSG-00000010", LogLUDTimeUTC = nowStr });
        }

        // Cụm 8: ExtendedAnalyticsRpt
        if (!await db.RptEtTicketDetails.AnyAsync())
        {
            db.RptEtTicketDetails.Add(new RptEtTicketDetail { TicketID = "ET26120001", CustomerCodeSys = "CUS_SYS_0001", CustomerName = "Cửa hàng Minh Anh", TicketName = "Lỗi xuất hóa đơn PDF", AgentCode = "ha@cskh.vn", AgentName = "Nguyễn Thu Hà", TicketStatus = "OPEN", AgentTicketStatusName = "Đang xử lý", CustomerTicketStatusName = "Đã tiếp nhận", FirstResTime = 10, ResolutionTime = 120, ProcessTime = 35, ReceptionDTimeUTC = nowStr });
        }
        if (!await db.RptEtTicketSendOrgs.AnyAsync())
        {
            db.RptEtTicketSendOrgs.Add(new RptEtTicketSendOrg { Idx = 1, NNTFullName = "Trung tâm CSKH Hà Nội", TotalTicketCreate = 85, TotalTicketInvolved = 110, TotalAll = 195, PercentChange = 6.5m });
        }
        if (!await db.RptEticketRiskCoordinateOrgs.AnyAsync())
        {
            db.RptEticketRiskCoordinateOrgs.Add(new RptEticketRiskCoordinateOrg { TicketID = "ET26120002", TicketName = "Khiếu nại giao hàng chậm", OrgIDCreate = "ORG_DEFAULT", OrgNameCreate = "CN Hà Nội", TicketType = "COMPLAINT", TicketTypeName = "Khiếu nại", QtyCycle = 5, TicketStatus = "PROCESSING", CreateDTimeUTC = nowStr, ProcessPeriod = "2 ngày 4 giờ", ETDescription = "Đã chuyển qua 5 vòng xử lý" });
        }
        if (!await db.RptCallWithoutRecordFiles.AnyAsync())
        {
            db.RptCallWithoutRecordFiles.Add(new RptCallWithoutRecordFile { CallId = "CALL_NOREC_001", SrcOrgID = "ORG_DEFAULT", AgentCode = "ha@cskh.vn", RemoteNumber = "0909888777", CallType = "OUTBOUND", StartDTime = nowStr, TalkTime = 42, Remark = "Lỗi lưu file ghi âm node 02", LogLUDTimeUTC = nowStr });
        }
        if (!await db.RptCpnCampaignResultCtmFeedbacks.AnyAsync())
        {
            db.RptCpnCampaignResultCtmFeedbacks.Add(new RptCpnCampaignResultCtmFeedback { CampaignCode = "CPN2612001", SrcOrgID = "ORG_DEFAULT", CampaignName = "Khảo sát CSAT Q4", CreateDTimeUTC = nowStr, CampaignStatus = "RUNNING", QtySumCtm = 50, QtyCtmNew = 5, QtyDone = 42 });
        }
        if (!await db.RptCpnCampaignSummaryResults.AnyAsync())
        {
            db.RptCpnCampaignSummaryResults.Add(new RptCpnCampaignSummaryResult { CampaignCode = "CPN2612001", SrcOrgID = "ORG_DEFAULT", CampaignTypeCode = "CALL", CusFBCode = "SATISFIED", CusFBName = "Hài lòng", QtyFeedback = 38, ValCusFeedback = 90.5m });
        }
        if (!await db.RptCpnSurveyTicketResults.AnyAsync())
        {
            db.RptCpnSurveyTicketResults.Add(new RptCpnSurveyTicketResult { CpnSvTicketCode = "SVT2612001", AgentCode = "ha@cskh.vn", AgentName = "Nguyễn Thu Hà", RespondDTime = nowStr });
        }
        if (!await db.RptCriteriaEtickets.AnyAsync())
        {
            db.RptCriteriaEtickets.Add(new RptCriteriaEticket { Idx = 1, CriteriaName = "Tỉ lệ eTicket đạt SLA", QtyCurrent = 108, RateCurrent = 94.7m, RateVsPrevPeriod = 2.1m });
        }

        await db.SaveChangesAsync();
    }

    private static async Task SeedWave12Async(AppDbContext db)
    {
        var nowStr = DateTime.Now.ToString(SkyCsService.DangThoiGian);

        // Cụm 1: OsMstSvUserBrand
        if (!await db.OsMstSvPrdCenterUsers.AnyAsync())
            db.OsMstSvPrdCenterUsers.Add(new OsMstSvPrdCenterUser { UserCode = "prd_admin@cskh.vn", UserName = "Quản trị PrdCenter", UserEmail = "prd_admin@cskh.vn", CreateDTimeUTC = nowStr, EffDTimeUTC = nowStr, FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        if (!await db.OsMstSvTvanUsers.AnyAsync())
            db.OsMstSvTvanUsers.Add(new OsMstSvTvanUser { UserCode = "tvan_admin@cskh.vn", UserName = "Quản trị TVAN", NetworkID = "NW_DEFAULT", UserEmail = "tvan_admin@cskh.vn", CreateDTimeUTC = nowStr, EffDTimeUTC = nowStr, FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        if (!await db.OsPrdCenterMstBrands.AnyAsync())
            db.OsPrdCenterMstBrands.Add(new OsPrdCenterMstBrand { SrcOrgID = "ORG_DEFAULT", BrandCode = "OS_VINACORE", NetworkID = "NW_DEFAULT", BrandName = "VinaCore Solution", NetworkBrandCode = "VINACORE", Remark = "Thương hiệu chuẩn ProductCenter", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });

        // Cụm 2: PrdSpecMediaCatalog
        if (!await db.MstSpecType1s.AnyAsync())
            db.MstSpecType1s.Add(new MstSpecType1 { SrcOrgID = "ORG_DEFAULT", SpecType1 = "SAAS", NetworkID = "NW_DEFAULT", SpecType1Name = "Phần mềm SaaS", Remark = "Phân loại cấp 1", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        if (!await db.MstSpecType2s.AnyAsync())
            db.MstSpecType2s.Add(new MstSpecType2 { SrcOrgID = "ORG_DEFAULT", SpecType2 = "CSKH", NetworkID = "NW_DEFAULT", SpecType2Name = "Giải pháp CSKH", Remark = "Phân loại cấp 2", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        if (!await db.MstSpecImages.AnyAsync())
            db.MstSpecImages.Add(new MstSpecImage { AutoID = 1, NetworkID = "NW_DEFAULT", SpecCode = "SPEC_SKYCS_PRO", SpecImagePath = BuildSeedSvgDataUri("SPEC_SKYCS_PRO", "Ảnh gói SkyCS Pro", "#059669"), SpecImageName = "spec-pro.svg", SpecImageDesc = "Ảnh gói SkyCS Pro", FlagPrimaryImage = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        if (!await db.MstSpecFiles.AnyAsync())
            db.MstSpecFiles.Add(new MstSpecFile { AutoID = 1, NetworkID = "NW_DEFAULT", SpecCode = "SPEC_SKYCS_PRO", SpecFilePath = "/api/v1/files/by-path?path=%2Fassets%2Fspec-pro-guide.pdf&name=spec-pro-guide.pdf", SpecFileName = "spec-pro-guide.pdf", SpecFileDesc = "Tài liệu hướng dẫn", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        if (!await db.MstProductGroups.AnyAsync())
            db.MstProductGroups.Add(new MstProductGroup { SrcOrgID = "ORG_DEFAULT", ProductGrpCode = "GRP_CLOUD", NetworkID = "NW_DEFAULT", ProductGrpBUCode = "BU01", ProductGrpBUPattern = "BU01.", ProductGrpName = "Nhóm sản phẩm Cloud", ProductGrpLevel = 1, FlagActive = "1" });
        if (!await db.MstAttributes.AnyAsync())
            db.MstAttributes.Add(new MstAttribute { NetworkID = "NW_DEFAULT", AttributeCode = "ATTR_CHANNEL", AttributeName = "Số kênh tích hợp", FlagActive = "1" });
        if (!await db.PrdAttributes.AnyAsync())
            db.PrdAttributes.Add(new PrdAttribute { ProductCode = "SPEC_SKYCS_PRO", AttributeCode = "ATTR_CHANNEL", AttributeValue = "Voice,Zalo,Email,Facebook" });

        // Cụm 3: MdScreenMetaExt
        if (!await db.MdMetaScreenTemplates.AnyAsync())
            db.MdMetaScreenTemplates.Add(new MdMetaScreenTemplate { SrcOrgID = "ORG_DEFAULT", ScrTplCodeSys = "MD_SCR_CTM", SolutionCode = "SKYCS", NetworkID = "NW_DEFAULT", ScrTplCode = "CTM_DEFAULT", ScrTplName = "Màn hình Khách hàng MD", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        if (!await db.MdMetaColGroups.AnyAsync())
            db.MdMetaColGroups.Add(new MdMetaColGroup { SrcOrgID = "ORG_DEFAULT", ColGrpCodeSys = "MD_GRP_BASIC", NetworkID = "NW_DEFAULT", ScrTplCodeSys = "MD_SCR_CTM", ColGrpCode = "BASIC", ColGrpName = "Thông tin chung", OrderIdx = 1, FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        if (!await db.EtMetaColumns.AnyAsync())
            db.EtMetaColumns.Add(new EtMetaColumn { SrcOrgID = "ORG_DEFAULT", TicketColCfgCodeSys = "ET_COL_CHANNEL", NetworkID = "NW_DEFAULT", ColCode = "ChannelCode", ColDataType = "TEXT", ColCaption = "Kênh tiếp nhận", DTimeUsed = nowStr, FlagIsColDynamic = "1", FlagExportExcel = "1", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        if (!await db.CtmMapMetaColumnCtmColumns.AnyAsync())
            db.CtmMapMetaColumnCtmColumns.Add(new CtmMapMetaColumnCtmColumn { SrcOrgID = "ORG_DEFAULT", ColCodeSys = "ET_COL_CHANNEL", CtmCol = "CustomerSourceCode", NetworkID = "NW_DEFAULT", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        if (!await db.ViewGroupViews.AnyAsync())
            db.ViewGroupViews.Add(new ViewGroupView { GroupViewCode = "GV_TICKET_MAIN", NetworkID = "NW_DEFAULT", GroupViewName = "Nhóm cột eTicket chính", Remark = "Hiển thị mặc định", FlagActive = "1" });
        if (!await db.ViewColumnViews.AnyAsync())
            db.ViewColumnViews.Add(new ViewColumnView { ColumnViewCode = "CV_TICKET_ID", NetworkID = "NW_DEFAULT", ColumnViewName = "Mã phiếu", Remark = "Cột khóa", FlagActive = "1" });
        if (!await db.ViewColumnInGroups.AnyAsync())
            db.ViewColumnInGroups.Add(new ViewColumnInGroup { GroupViewCode = "GV_TICKET_MAIN", NetworkID = "NW_DEFAULT", ColumnViewCode = "CV_TICKET_ID", Remark = "Thứ tự 1", FlagActive = "1" });

        // Cụm 4: RptSvUserCksAgent
        if (!await db.RptSvSysUsers.AnyAsync())
            db.RptSvSysUsers.Add(new RptSvSysUser { UserCode = "rpt_admin@cskh.vn", NetworkID = "NW_DEFAULT", DLCode = "DL_HN01", UserName = "Quản trị Báo cáo", PhoneNo = "0901000222", UserID = "U_RPT_01", FlagSysAdmin = "1", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        if (!await db.RptSvSysAccesses.AnyAsync())
            db.RptSvSysAccesses.Add(new RptSvSysAccess { GroupCode = "GRP_ADMIN", ObjectCode = "RPT_ET_DETAIL" });
        if (!await db.SysUserCkses.AnyAsync())
            db.SysUserCkses.Add(new SysUserCks { UserCode = "admin@cskh.vn", CANumber = "CA-5402-998811", CAOrg = "Viettel-CA", CAEffDTimeUTCStart = "2026-01-01 00:00:00", CAEffDTimeUTCEnd = "2028-01-01 00:00:00", FlagActive = "1" });
        if (!await db.MstAgents.AnyAsync())
            db.MstAgents.Add(new MstAgent { AgentCode = "AG_HN01", NetworkID = "NW_DEFAULT", ProvinceCode = "01", DistrictCode = "001", AgentName = "Đại lý CSKH Hoàn Kiếm", AgentAddress = "25 Lý Thường Kiệt, Hà Nội", FlagActive = "1" });
        if (!await db.MstCustomerNntTypes.AnyAsync())
            db.MstCustomerNntTypes.Add(new MstCustomerNntType { CustomerNNTType = "DN_SME", NetworkID = "NW_DEFAULT", CustomerNNTTypeName = "Doanh nghiệp vừa & nhỏ", Remark = "Phân loại NNT", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });

        // Cụm 5: InvoiceTempPaymentExt
        if (!await db.OsInvoiceInvoiceTempDtls.AnyAsync())
            db.OsInvoiceInvoiceTempDtls.Add(new OsInvoiceInvoiceTempDtl { InvoiceCode = "INV_DEMO_01", Idx = 1, NetworkID = "NW_DEFAULT", SpecCode = "SPEC_SKYCS_PRO", SpecName = "Gói SkyCS Pro 12 tháng", ProductID = "PRD_01", ProductName = "SkyCS Pro", VATRateCode = "VAT10", VATRate = 10m, UnitCode = "GOI", UnitName = "Gói", UnitPrice = 5000000m, Qty = 1m, ValInvoice = 5000000m, ValTax = 500000m, DiscountRate = 0m, ValDiscount = 0m, InvoiceDtlStatus = "ACTIVE", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        if (!await db.InvoiceTempGroups.AnyAsync())
            db.InvoiceTempGroups.Add(new InvoiceTempGroup { InvoiceTGroupCode = "TGRP_GTGT", NetworkID = "NW_DEFAULT", MST = "0101234567", VATType = "GTGT", InvoiceTGroupName = "Nhóm mẫu HĐ GTGT", Spec_Prd_Type = "SAAS", FlagActive = "1" });
        if (!await db.InvoiceCustomFields.AnyAsync())
            db.InvoiceCustomFields.Add(new InvoiceCustomField { InvoiceCustomFieldCode = "ICF_HOPDONG", SrcOrgID = "ORG_DEFAULT", NetworkID = "NW_DEFAULT", InvoiceCustomFieldName = "Số hợp đồng", DBPhysicalType = "nvarchar", FlagActive = "1" });
        if (!await db.InvoiceDtlCustomFields.AnyAsync())
            db.InvoiceDtlCustomFields.Add(new InvoiceDtlCustomField { InvoiceDtlCustomFieldCode = "IDCF_SERIAL", SrcOrgID = "ORG_DEFAULT", NetworkID = "NW_DEFAULT", InvoiceDtlCustomFieldName = "Số serial", DBPhysicalType = "nvarchar", FlagActive = "1" });
        if (!await db.MstTemplates.AnyAsync())
            db.MstTemplates.Add(new MstTemplate { TplCodeSys = "TPL_CONTRACT_01", NetworkID = "NW_DEFAULT", SrcOrgID = "ORG_DEFAULT", CatTplType = "CONTRACT", TplCode = "HD_CSKH", TplName = "Mẫu hợp đồng CSKH chuẩn", TplDesc = "Hỗ trợ ký số eSign", FlagESign = "1", FlagAttachFile = "1", FlagSignFlowIdx = "1", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        if (!await db.MstPaymentMethods.AnyAsync())
            db.MstPaymentMethods.Add(new MstPaymentMethod { PaymentMethodCode = "BANK_TRANSFER", NetworkID = "NW_DEFAULT", PaymentMethodName = "Chuyển khoản ngân hàng", Remark = "VietQR / IBFT", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" });
        if (!await db.MstPmtMethodTypes.AnyAsync())
            db.MstPmtMethodTypes.Add(new MstPmtMethodType { PmtMethodType = "ONLINE_VNPAY", PmtMethodTypeName = "Thanh toán trực tuyến VNPAY", FlagActive = "1" });
        if (!await db.PmtPaymentOrders.AnyAsync())
            db.PmtPaymentOrders.Add(new PmtPaymentOrder { PmtOrdNoSys = "PMT26120001", NetworkID = "NW_DEFAULT", SrcOrgID = "ORG_DEFAULT", CustomerCodeSysUser = "KH0001", CustomerCodeUser = "KH0001", CustomerNameUser = "Cửa hàng Minh Anh", PmtOrdType = "ORDER", PmtMethodType = "ONLINE_VNPAY", OrderNoSys = "ORD26120001", OrderSysType = "SAAS", UserCodeOwner = "admin@cskh.vn", PmtVal = 5500000m, CurrencyCode = "VND", ExchangeRate = 1m, CreateDTimeUTC = nowStr, CreateBy = "system", PmtStatus = "APPROVE", ApprDTimeUTC = nowStr, ApprBy = "system", ct_CustomerCode = "KH0001", ct_CustomerName = "Cửa hàng Minh Anh" });

        // Cụm 6: CampaignCreditRptExt
        if (!await db.RptCpnCampaignSummaryCampaignStatuses.AnyAsync())
            db.RptCpnCampaignSummaryCampaignStatuses.AddRange(
                new RptCpnCampaignSummaryCampaignStatus { CampaignCode = "CPN2612001", SrcOrgID = "ORG_DEFAULT", CampaignCustomerStatus = "DONE", QtyCCStatus = 42, ValRateCCStatus = 84.0m },
                new RptCpnCampaignSummaryCampaignStatus { CampaignCode = "CPN2612001", SrcOrgID = "ORG_DEFAULT", CampaignCustomerStatus = "PENDING", QtyCCStatus = 8, ValRateCCStatus = 16.0m });
        if (!await db.RptCriteriaCreditFundTickets.AnyAsync())
            db.RptCriteriaCreditFundTickets.Add(new RptCriteriaCreditFundTicket { UserName = "QTDND Đông Anh", Qty = 34 });
        if (!await db.RptCriteriaCreditFundUsers.AnyAsync())
            db.RptCriteriaCreditFundUsers.Add(new RptCriteriaCreditFundUser { UserName = "QTDND Đông Anh", AuthorizeDTimeStart = nowStr });
        if (!await db.RptMissedCalls.AnyAsync())
            db.RptMissedCalls.Add(new RptMissedCall { CallId = "MISS_2612_01", SrcOrgID = "ORG_DEFAULT", RemoteNumber = "0988112233", AgentCode = "ha@cskh.vn", AgentName = "Nguyễn Thu Hà", CallType = "INBOUND", StartDTime = nowStr, WaitTime = 28, EndReason = "MISSED" });
        if (!await db.RptTicketTypeSyntheses.AnyAsync())
            db.RptTicketTypeSyntheses.Add(new RptTicketTypeSynthesis { TicketType = "SUPPORT", TicketTypeName = "Hỗ trợ kỹ thuật", QtyTotal = 120, QtyOpen = 15, QtyProcessing = 25, QtyClosed = 80, QtyOverdue = 4 });

        // Cụm 7: SoundImprvCatalogCall
        if (!await db.MstSlaWorkDays.AnyAsync())
            db.MstSlaWorkDays.AddRange(
                new MstSlaWorkDay { WeekDay = 1, TotalWorkHours = 8, WorkHoursMorning = 4, WorkHoursAfternoon = 4, MorningStart = 8, MorningEnd = 12, AfternoonStart = 13, AfternoonEnd = 17 },
                new MstSlaWorkDay { WeekDay = 2, TotalWorkHours = 8, WorkHoursMorning = 4, WorkHoursAfternoon = 4, MorningStart = 8, MorningEnd = 12, AfternoonStart = 13, AfternoonEnd = 17 });
        if (!await db.MstSvImprvItemTypes.AnyAsync())
            db.MstSvImprvItemTypes.Add(new MstSvImprvItemType { SvImprvItemTypeCode = "GREETING", SvImprvItemTypeName = "Chào hỏi & Xưng danh", NetworkID = "NW_DEFAULT", FlagActive = "1" });
        if (!await db.MstSvImprvItems.AnyAsync())
            db.MstSvImprvItems.Add(new MstSvImprvItem { SvImprvItemCode = "IMP_HELLO", SvImprvItemTypeCode = "GREETING", SvImprvItemName = "Chào khách theo đúng kịch bản chuẩn", NetworkID = "NW_DEFAULT", Score = 10m, FlagActive = "1" });
        if (!await db.IGossOrgCalls.AnyAsync())
            db.IGossOrgCalls.Add(new IGossOrgCall { SrcOrgCallId = 1001, Name = "Tổng đài CSKH Hà Nội", IsNetwork = false });

        // Cụm 8: WebhookOmniSendExt
        if (!await db.WhCallSupplierLogs.AnyAsync())
            db.WhCallSupplierLogs.Add(new WhCallSupplierLog { CallId = "WH_CALL_001", SupplierCode = "IGOSS", EventType = "CALL_ENDED", Direction = "INBOUND", FromNumber = "0901234567", ToNumber = "19001234", Status = "SYNCED", PayloadJson = "{\"duration\":65}", SyncDTimeUTC = nowStr });
        if (!await db.WhMailSupplierLogs.AnyAsync())
            db.WhMailSupplierLogs.Add(new WhMailSupplierLog { MessageId = "<msg-261201@cskh.vn>", SupplierCode = "IMAP_SYNC", FromEmail = "minhanh@shop.vn", ToEmail = "support@cskh.vn", Subject = "Yêu cầu xuất hóa đơn VAT", TicketID = "ET26120001", Status = "SYNCED", SyncDTimeUTC = nowStr });
        if (!await db.EltsKbPostIndices.AnyAsync())
            db.EltsKbPostIndices.Add(new EltsKbPostIndex { PostCode = "KB_001", NetworkID = "NW_DEFAULT", SrcOrgID = "ORG_DEFAULT", Title = "Hướng dẫn tích hợp Tổng đài & Zalo OA", CategoryCode = "HUONG_DAN", TagList = "tong-dai,zalo,sla", FlagActive = "1", SyncStatus = "INDEXED", LastSyncDTimeUTC = nowStr });
        if (!await db.OmniSendLogs.AnyAsync())
            db.OmniSendLogs.Add(new OmniSendLog { SendType = "ZNS", TicketID = "ET26120001", Recipient = "0901234567", SubFormCode = "SF_ZNS_01", TemplateId = "245678", Status = "SENT", ResultJson = "{\"error\":0}", SendDTimeUTC = nowStr });

        await db.SaveChangesAsync();
    }

    /// <summary>
    /// Nạp bổ sung dữ liệu doanh nghiệp Việt Nam phong phú cho Contact Center 360° (idempotent theo khóa nghiệp vụ).
    /// An toàn cho cả Neon Postgres và SQLite: kiểm tra từng mã nghiệp vụ trước khi thêm, không ghi trùng khi DB đã có dữ liệu nền.
    /// </summary>
    /// <param name="db">Ngữ cảnh EF Core của tổ chức hiện tại.</param>
    public static async Task SeedRichEnterpriseDemoAsync(AppDbContext db)
    {
        var now = DateTime.Now;
        var today = DateTime.Today;
        const string fmt = SkyCsService.DangThoiGian;
        var nowStr = now.ToString(fmt);

        var agents = await db.Agents.OrderBy(a => a.Id).ToListAsync();
        var ag0 = agents.ElementAtOrDefault(0);
        var ag1 = agents.ElementAtOrDefault(1);
        var ag2 = agents.ElementAtOrDefault(2);
        var slas = await db.Slas.OrderBy(s => s.Id).ToListAsync();
        var slaA = slas.ElementAtOrDefault(0);
        var slaB = slas.ElementAtOrDefault(1) ?? slaA;
        var slaC = slas.ElementAtOrDefault(2) ?? slaB;

        // 1. Tỉnh / Thành phố (Mst_Province) — bổ sung đủ 3 miền
        var existingProvinces = (await db.MstProvinces.Select(x => x.ProvinceCode).ToListAsync()).ToHashSet();
        var extraProvinces = new[]
        {
            new MstProvince { ProvinceCode = "DN", ProvinceName = "Thành phố Đà Nẵng", PostCode = "550000", CountryCode = "VN", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
            new MstProvince { ProvinceCode = "HP", ProvinceName = "Thành phố Hải Phòng", PostCode = "180000", CountryCode = "VN", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
            new MstProvince { ProvinceCode = "CT", ProvinceName = "Thành phố Cần Thơ", PostCode = "900000", CountryCode = "VN", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
            new MstProvince { ProvinceCode = "BD", ProvinceName = "Tỉnh Bình Dương", PostCode = "820000", CountryCode = "VN", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
            new MstProvince { ProvinceCode = "KH", ProvinceName = "Tỉnh Khánh Hòa", PostCode = "650000", CountryCode = "VN", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
            new MstProvince { ProvinceCode = "NA", ProvinceName = "Tỉnh Nghệ An", PostCode = "460000", CountryCode = "VN", FlagActive = "1", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
        };
        foreach (var p in extraProvinces)
        {
            if (existingProvinces.Add(p.ProvinceCode))
                db.MstProvinces.Add(p);
        }

        // 2. Khách hàng 360° (Mst_Customer: 16 hồ sơ chuẩn Việt Nam + CsCustomers tương ứng)
        var existingCustCodes = (await db.MstCustomers.Select(x => x.CustomerCode).ToListAsync()).ToHashSet();
        var richCustomers = new[]
        {
            new MstCustomer { CustomerCode = "KH0005", CustomerName = "Công ty TNHH Thương mại Hoàng Gia", Phone = "0903456789", Email = "ketoan@hoanggia.vn", Address = "215 Hai Bà Trưng, Quận 3, TP.HCM", Status = MstCustomerConst.STATUS_ACTIVE, CreatedBy = "system", CreatedDate = now.AddDays(-18) },
            new MstCustomer { CustomerCode = "KH0006", CustomerName = "Chuỗi Nhà thuốc An Khang Phát", Phone = "0914567890", Email = "cskh@ankhangphat.vn", Address = "56 Nguyễn Văn Linh, Hải Châu, Đà Nẵng", Status = MstCustomerConst.STATUS_ACTIVE, CreatedBy = "system", CreatedDate = now.AddDays(-16) },
            new MstCustomer { CustomerCode = "KH0007", CustomerName = "Công ty Cổ phần Logistics Biển Đông", Phone = "0938112233", Email = "vanhanh@biendonglog.vn", Address = "18 Lê Hồng Phong, Ngô Quyền, Hải Phòng", Status = MstCustomerConst.STATUS_ACTIVE, CreatedBy = "system", CreatedDate = now.AddDays(-15) },
            new MstCustomer { CustomerCode = "KH0008", CustomerName = "Siêu thị Nội thất Gia Hưng", Phone = "0945667788", Email = "lienhe@giahungdecor.vn", Address = "120 Đại lộ Bình Dương, Thủ Dầu Một, Bình Dương", Status = MstCustomerConst.STATUS_ACTIVE, CreatedBy = "system", CreatedDate = now.AddDays(-14) },
            new MstCustomer { CustomerCode = "KH0009", CustomerName = "Công ty CP Công nghệ Tân Tiến", Phone = "0962334455", Email = "it@tantien.com.vn", Address = "Tòa nhà TTC, Duy Tân, Cầu Giấy, Hà Nội", Status = MstCustomerConst.STATUS_ACTIVE, CreatedBy = "system", CreatedDate = now.AddDays(-12) },
            new MstCustomer { CustomerCode = "KH0010", CustomerName = "Hợp tác xã Nông sản Miền Tây", Phone = "0973889900", Email = "banhang@nongsanmientay.vn", Address = "74 Đường 30/4, Ninh Kiều, Cần Thơ", Status = MstCustomerConst.STATUS_ACTIVE, CreatedBy = "system", CreatedDate = now.AddDays(-11) },
            new MstCustomer { CustomerCode = "KH0011", CustomerName = "Khách sạn Hải Âu Nha Trang", Phone = "0981223344", Email = "letan@haiaunhatrang.vn", Address = "40 Trần Phú, Lộc Thọ, Nha Trang, Khánh Hòa", Status = MstCustomerConst.STATUS_ACTIVE, CreatedBy = "system", CreatedDate = now.AddDays(-9) },
            new MstCustomer { CustomerCode = "KH0012", CustomerName = "Công ty TNHH Dược phẩm Bảo Minh", Phone = "0886554433", Email = "kinhdoanh@duocbaominh.vn", Address = "92 Nguyễn Thị Minh Khai, TP. Vinh, Nghệ An", Status = MstCustomerConst.STATUS_ACTIVE, CreatedBy = "system", CreatedDate = now.AddDays(-8) },
            new MstCustomer { CustomerCode = "KH0013", CustomerName = "Nhà hàng Sen Việt", Phone = "0703998877", Email = "quanly@senvietfood.vn", Address = "27 Phan Đình Phùng, Ba Đình, Hà Nội", Status = MstCustomerConst.STATUS_ACTIVE, CreatedBy = "system", CreatedDate = now.AddDays(-6) },
            new MstCustomer { CustomerCode = "KH0014", CustomerName = "Công ty Xây dựng Nam Á", Phone = "0356778899", Email = "duan@nama-cons.vn", Address = "310 Điện Biên Phủ, Bình Thạnh, TP.HCM", Status = MstCustomerConst.STATUS_ACTIVE, CreatedBy = "system", CreatedDate = now.AddDays(-5) },
            new MstCustomer { CustomerCode = "KH0015", CustomerName = "Phòng khám Đa khoa Tâm Đức", Phone = "0907665544", Email = "tuvan@tamducclinic.vn", Address = "65 Bạch Đằng, Hải Châu, Đà Nẵng", Status = MstCustomerConst.STATUS_ACTIVE, CreatedBy = "system", CreatedDate = now.AddDays(-4) },
            new MstCustomer { CustomerCode = "KH0016", CustomerName = "Cửa hàng Điện máy Tuấn Kiệt", Phone = "0918990011", Email = "tuankiet.dm@gmail.com", Address = "19 Quang Trung, Hà Đông, Hà Nội", Status = MstCustomerConst.STATUS_INACTIVE, CreatedBy = "system", CreatedDate = now.AddDays(-3) },
        };
        foreach (var c in richCustomers)
        {
            if (existingCustCodes.Add(c.CustomerCode))
                db.MstCustomers.Add(c);
        }

        var existingCsCodes = (await db.CsCustomers.Where(x => x.Code != null).Select(x => x.Code!).ToListAsync()).ToHashSet();
        var baseCsSeed = new (string Code, string Name, string Phone, string Email, string Addr)[]
        {
            ("KH0002", "Công ty ABC", "0912345678", "ketoan@abc.vn", "88 Trần Hưng Đạo, Hà Nội"),
            ("KH0003", "Đại lý Phương Nam", "0934567890", "sales@phuongnam.vn", "45 Nguyễn Huệ, Quận 1, TP.HCM"),
            ("KH0004", "Shop thời trang Hà", "0987654321", "ha.shop@gmail.com", "102 Cầu Giấy, Hà Nội"),
        };
        foreach (var (code, name, phone, email, addr) in baseCsSeed)
        {
            if (existingCsCodes.Add(code))
                db.CsCustomers.Add(new CsCustomer { Code = code, Name = name, PhoneNo = phone, Email = email, Address = addr });
        }
        foreach (var c in richCustomers)
        {
            if (existingCsCodes.Add(c.CustomerCode))
                db.CsCustomers.Add(new CsCustomer { Code = c.CustomerCode, Name = c.CustomerName, PhoneNo = c.Phone, Email = c.Email, Address = c.Address });
        }

        // 3. Phiếu hỗ trợ eTicket V20 (tổng 17 phiếu phủ đủ Mới/Mở/Đang xử lý/Chờ KH/Đã giải quyết/Đã đóng + SLA)
        var existingEtIds = (await db.EtTickets.Select(x => x.TicketID).ToListAsync()).ToHashSet();
        EtTicket MakeEt(
            string id, string status, string name, string detail, string type, string pri,
            string channel, string src, string custCode, string custName, string phone, string email,
            string deptCode, string deptName, Agent? ag, Sla? sla, int deadlineOffsetHours, int createdAgoHours,
            int firstResMin, int procMin, string tags)
        {
            var closedOrSolved = status is EtTicketConst.STATUS_SOLVED or EtTicketConst.STATUS_CLOSED;
            return new EtTicket
            {
                TicketID = id,
                ETScrTplCodeSys = "TPL_CSKH_DEFAULT",
                TicketStatus = status,
                TicketName = name,
                TicketDetail = detail,
                TicketType = type,
                TicketPriority = pri,
                TicketSource = src,
                ReceptionChannel = channel,
                ContactChannel = channel,
                Tags = tags,
                CustomerCodeSys = $"CUS_SYS_{custCode}",
                CustomerCode = custCode,
                CustomerName = custName,
                CustomerPhoneNo = phone,
                CustomerEmail = email,
                TicketPhoneNo = phone,
                DepartmentCode = deptCode,
                DepartmentName = deptName,
                AgentCode = ag?.Email ?? "ha@cskh.vn",
                AgentName = ag?.Name ?? "Nguyễn Thu Hà",
                SLAID = sla?.Id,
                SLALevel = sla?.Level ?? "B",
                ResolutionTime = sla?.ResolutionTime ?? 240,
                FirstResTime = firstResMin,
                ProcessTime = procMin,
                TicketDeadline = now.AddHours(deadlineOffsetHours).ToString(fmt),
                ReceptionDTimeUTC = now.AddHours(-createdAgoHours).ToString(fmt),
                CreateDTimeUTC = now.AddHours(-createdAgoHours).ToString(fmt),
                CreateBy = ag?.Email ?? "ha@cskh.vn",
                ProcessDTimeUTC = status != EtTicketConst.STATUS_NEW ? now.AddHours(-(createdAgoHours - 1)).ToString(fmt) : null,
                ProcessBy = status != EtTicketConst.STATUS_NEW ? (ag?.Email ?? "ha@cskh.vn") : null,
                CloseDTimeUTC = closedOrSolved ? now.AddHours(-1).ToString(fmt) : null,
                CloseBy = closedOrSolved ? (ag?.Email ?? "ha@cskh.vn") : null,
                OrgIDCreate = "ORG_DEFAULT",
                DepartmentCodeCreate = deptCode,
                ChannelId = channel,
                MsgDTime = now.AddMinutes(-20).ToString(fmt),
                Description = $"Xử lý yêu cầu cho {custName}.",
                FistTicketMessage = detail
            };
        }

        var extraTickets = new[]
        {
            MakeEt("ETDEMO260004", EtTicketConst.STATUS_OPEN, "Yêu cầu kích hoạt chữ ký số HSM cho chi nhánh Đà Nẵng", "Doanh nghiệp cần cấp quyền ký số đồng thời cho 3 kế toán viên.", "SUPPORT", EtTicketConst.PRIORITY_HIGH, "CALL", "HOTLINE", "KH0006", "Chuỗi Nhà thuốc An Khang Phát", "0914567890", "cskh@ankhangphat.vn", "CSKH", "Phòng Tiếp nhận & Tổng đài", ag0, slaA, 2, 2, 10, 0, "chu ky so,vip"),
            MakeEt("ETDEMO260005", EtTicketConst.STATUS_PROCESSING, "Lỗi đồng bộ cuộc gọi ghi âm từ tổng đài VoIP Hải Phòng", "File ghi âm nhánh 104 không hiển thị trên màn hình tra cứu từ sáng nay.", "INCIDENT", EtTicketConst.PRIORITY_URGENT, "PORTAL", "WEB_PORTAL", "KH0007", "Công ty Cổ phần Logistics Biển Đông", "0938112233", "vanhanh@biendonglog.vn", "TECH", "Phòng Hỗ trợ Kỹ thuật", ag1, slaA, -1, 5, 14, 180, "voip,ghi am,khan"),
            MakeEt("ETDEMO260006", EtTicketConst.STATUS_ONHOLD, "Chờ khách hàng bổ sung biên bản điều chỉnh hóa đơn sai MST", "Đã gửi mẫu biên bản 04/SS-HĐĐT qua email, đang chờ khách ký số gửi lại.", "BILLING", EtTicketConst.PRIORITY_NORMAL, "EMAIL", "EMAIL", "KH0005", "Công ty TNHH Thương mại Hoàng Gia", "0903456789", "ketoan@hoanggia.vn", "CSKH", "Phòng Tiếp nhận & Tổng đài", ag2, slaB, 10, 8, 22, 45, "hoa don,dieu chinh"),
            MakeEt("ETDEMO260007", EtTicketConst.STATUS_SOLVED, "Hướng dẫn cấu hình mẫu ZNS nhắc lịch giao hàng", "Đã kết nối thành công mẫu ZNS #284910 với hệ thống đơn hàng.", "SUPPORT", EtTicketConst.PRIORITY_NORMAL, "ZALO", "ZALO_OA", "KH0008", "Siêu thị Nội thất Gia Hưng", "0945667788", "lienhe@giahungdecor.vn", "TECH", "Phòng Hỗ trợ Kỹ thuật", ag1, slaB, 6, 12, 16, 110, "zalo,zns"),
            MakeEt("ETDEMO260008", EtTicketConst.STATUS_CLOSED, "Cấp lại tài khoản quản trị cổng Khách hàng 360°", "Đã đặt lại mật khẩu và xác nhận khách hàng đăng nhập thành công.", "SUPPORT", EtTicketConst.PRIORITY_LOW, "CHAT", "WEB_PORTAL", "KH0010", "Hợp tác xã Nông sản Miền Tây", "0973889900", "banhang@nongsanmientay.vn", "CSKH", "Phòng Tiếp nhận & Tổng đài", ag2, slaC, 24, 36, 19, 40, "tai khoan,portal"),
            MakeEt("ETDEMO260009", EtTicketConst.STATUS_OPEN, "Yêu cầu tích hợp Webhook trạng thái eTicket sang ERP nội bộ", "Khách hàng cần tài liệu API và token sandbox để tích hợp.", "CONSULT", EtTicketConst.PRIORITY_HIGH, "EMAIL", "EMAIL", "KH0009", "Công ty CP Công nghệ Tân Tiến", "0962334455", "it@tantien.com.vn", "TECH", "Phòng Hỗ trợ Kỹ thuật", ag1, slaA, 3, 1, 8, 0, "api,webhook"),
            MakeEt("ETDEMO260010", EtTicketConst.STATUS_NEW, "Đăng ký thêm 10 máy nhánh tổng đài cho mùa cao điểm du lịch", "Khách sạn Hải Âu đề xuất mở rộng tổng đài lễ tân và đặt phòng.", "CONSULT", EtTicketConst.PRIORITY_NORMAL, "CALL", "HOTLINE", "KH0011", "Khách sạn Hải Âu Nha Trang", "0981223344", "letan@haiaunhatrang.vn", "VIP", "Tổ Chăm sóc Khách hàng VIP", ag0, slaB, 16, 1, 0, 0, "mo rong,tong dai"),
            MakeEt("ETDEMO260011", EtTicketConst.STATUS_PROCESSING, "Kiểm tra cảnh báo trễ phản hồi kênh Facebook Fanpage", "Tin nhắn từ Fanpage chưa tự đẩy về hàng đợi phân bổ tự động.", "INCIDENT", EtTicketConst.PRIORITY_HIGH, "FACEBOOK", "FANPAGE", "KH0013", "Nhà hàng Sen Việt", "0703998877", "quanly@senvietfood.vn", "TECH", "Phòng Hỗ trợ Kỹ thuật", ag1, slaA, -3, 7, 28, 260, "facebook,omnichannel"),
            MakeEt("ETDEMO260012", EtTicketConst.STATUS_PENDING, "Chờ xác nhận danh sách số điện thoại gửi chiến dịch ZNS", "Đang chờ phòng Marketing khách hàng chốt file Excel danh sách 500 số.", "SUPPORT", EtTicketConst.PRIORITY_NORMAL, "ZALO", "ZALO_OA", "KH0012", "Công ty TNHH Dược phẩm Bảo Minh", "0886554433", "kinhdoanh@duocbaominh.vn", "CSKH", "Phòng Tiếp nhận & Tổng đài", ag2, slaB, 18, 0, 20, 60, "chien dich,zns"),
            MakeEt("ETDEMO260013", EtTicketConst.STATUS_SOLVED, "Xử lý sai lệch công nợ gói cước tháng 11/2026", "Đã đối soát và xuất hóa đơn điều chỉnh giảm 1.200.000 VNĐ.", "BILLING", EtTicketConst.PRIORITY_HIGH, "EMAIL", "EMAIL", "KH0014", "Công ty Xây dựng Nam Á", "0356778899", "duan@nama-cons.vn", "CSKH", "Phòng Tiếp nhận & Tổng đài", ag0, slaB, 8, 20, 15, 130, "cong no,hoa don"),
            MakeEt("ETDEMO260014", EtTicketConst.STATUS_CLOSED, "Đào tạo sử dụng báo cáo KPI/SLA cho trưởng ca tổng đài", "Đã hoàn tất buổi hướng dẫn trực tuyến 60 phút và gửi tài liệu PDF.", "CONSULT", EtTicketConst.PRIORITY_LOW, "PORTAL", "AGENT", "KH0015", "Phòng khám Đa khoa Tâm Đức", "0907665544", "tuvan@tamducclinic.vn", "VIP", "Tổ Chăm sóc Khách hàng VIP", ag0, slaC, 30, 48, 25, 90, "dao tao,kpi"),
            MakeEt("ETDEMO260015", EtTicketConst.STATUS_NEW, "Hỗ trợ gia hạn gói bảo trì phần mềm CSKH năm 2027", "Khách hàng yêu cầu báo giá gia hạn hợp đồng trước ngày 20/12.", "BILLING", EtTicketConst.PRIORITY_NORMAL, "CALL", "HOTLINE", "KH0001", "Cửa hàng Minh Anh", "0901234567", "minhanh@shop.vn", "CSKH", "Phòng Tiếp nhận & Tổng đài", ag2, slaB, 20, 1, 0, 0, "gia han,hop dong"),
            MakeEt("ETDEMO260016", EtTicketConst.STATUS_PROCESSING, "Khiếu nại chất lượng âm thanh cuộc gọi ra giờ cao điểm", "Agent phản ánh có tiếng vọng nhẹ khi gọi qua đầu số SIP Trunk 02.", "COMPLAINT", EtTicketConst.PRIORITY_URGENT, "CALL", "HOTLINE", "KH0009", "Công ty CP Công nghệ Tân Tiến", "0962334455", "it@tantien.com.vn", "TECH", "Phòng Hỗ trợ Kỹ thuật", ag1, slaA, 1, 3, 9, 95, "khiếu nại,sip trunk"),
            MakeEt("ETDEMO260017", EtTicketConst.STATUS_ONHOLD, "Chờ khách hàng cung cấp mã thiết bị máy in hóa đơn", "Cần ảnh tem serial mặt dưới máy in để kiểm tra bảo hành chính hãng.", "WARRANTY", EtTicketConst.PRIORITY_LOW, "ZALO", "ZALO_OA", "KH0016", "Cửa hàng Điện máy Tuấn Kiệt", "0918990011", "tuankiet.dm@gmail.com", "CSKH", "Phòng Tiếp nhận & Tổng đài", ag2, slaC, 36, 15, 30, 50, "bao hanh,may in"),
        };

        foreach (var tk in extraTickets)
        {
            if (!existingEtIds.Add(tk.TicketID)) continue;
            db.EtTickets.Add(tk);
            db.EtTicketCustomers.Add(new EtTicketCustomer
            {
                TicketID = tk.TicketID,
                CustomerCodeSys = tk.CustomerCodeSys,
                CustomerCode = tk.CustomerCode,
                CustomerName = tk.CustomerName ?? "",
                CustomerPhoneNo = tk.CustomerPhoneNo,
                CustomerEmail = tk.CustomerEmail,
                CustomerCompany = tk.CustomerName,
                CustomerType = "TOCHUC",
                FlagActive = true,
                CreateDTimeUTC = tk.CreateDTimeUTC,
                CreateBy = tk.CreateBy
            });
            db.EtTicketMessages.Add(new EtTicketMessage
            {
                TicketID = tk.TicketID,
                ConvMessageType = tk.ReceptionChannel == "ZALO" ? EtTicketConst.MSG_ZALO : tk.ReceptionChannel == "CALL" ? EtTicketConst.MSG_CALL : EtTicketConst.MSG_EMAIL,
                ChannelId = tk.ReceptionChannel,
                ObjectSenderId = tk.CustomerPhoneNo ?? tk.CustomerEmail,
                ObjectReceiveId = "support@cskh.vn",
                Description = tk.TicketName,
                Detail = tk.TicketDetail ?? tk.TicketName,
                IsIncoming = true,
                Status = "RECEIVED",
                MsgDTime = tk.CreateDTimeUTC,
                CreateDTimeUTC = tk.CreateDTimeUTC,
                CreateBy = tk.CreateBy
            });
        }

        // 4. Nhật ký cuộc gọi tổng đài (CallLog: tối thiểu 14 cuộc gọi + CallCall: 12 cuộc gọi)
        var existingPhonesAndNotes = (await db.Calls.Select(x => new { x.PhoneNumber, x.Note }).ToListAsync())
            .Select(x => $"{x.PhoneNumber}|{x.Note}")
            .ToHashSet();

        var extraCalls = new[]
        {
            new CallLog { Direction = CallDirection.Inbound, PhoneNumber = "0903456789", CustomerName = "Công ty TNHH Thương mại Hoàng Gia", AgentId = ag0?.Id, StartedAt = now.AddMinutes(-25), DurationSeconds = 195, Outcome = CallOutcome.Answered, Note = "Hỏi thủ tục điều chỉnh hóa đơn GTGT." },
            new CallLog { Direction = CallDirection.Inbound, PhoneNumber = "0914567890", CustomerName = "Chuỗi Nhà thuốc An Khang Phát", AgentId = ag2?.Id, StartedAt = now.AddMinutes(-42), DurationSeconds = 260, Outcome = CallOutcome.Answered, Note = "Kích hoạt chữ ký số HSM chi nhánh." },
            new CallLog { Direction = CallDirection.Outbound, PhoneNumber = "0938112233", CustomerName = "Công ty Cổ phần Logistics Biển Đông", AgentId = ag1?.Id, StartedAt = now.AddMinutes(-65), DurationSeconds = 310, Outcome = CallOutcome.Answered, Note = "Xác nhận cấu hình ghi âm VoIP." },
            new CallLog { Direction = CallDirection.Inbound, PhoneNumber = "0945667788", CustomerName = "Siêu thị Nội thất Gia Hưng", AgentId = ag0?.Id, StartedAt = now.AddMinutes(-90), DurationSeconds = 0, Outcome = CallOutcome.Missed, Note = "Cuộc gọi nhỡ giờ cao điểm trưa." },
            new CallLog { Direction = CallDirection.Outbound, PhoneNumber = "0962334455", CustomerName = "Công ty CP Công nghệ Tân Tiến", AgentId = ag1?.Id, StartedAt = now.AddMinutes(-120), DurationSeconds = 175, Outcome = CallOutcome.Answered, Note = "Hỗ trợ kiểm tra chất lượng SIP Trunk." },
            new CallLog { Direction = CallDirection.Inbound, PhoneNumber = "0973889900", CustomerName = "Hợp tác xã Nông sản Miền Tây", AgentId = ag2?.Id, StartedAt = now.AddMinutes(-145), DurationSeconds = 140, Outcome = CallOutcome.Answered, Note = "Cấp lại mật khẩu Portal khách hàng." },
            new CallLog { Direction = CallDirection.Inbound, PhoneNumber = "0981223344", CustomerName = "Khách sạn Hải Âu Nha Trang", AgentId = ag0?.Id, StartedAt = now.AddMinutes(-180), DurationSeconds = 285, Outcome = CallOutcome.Answered, Note = "Tư vấn mở rộng 10 máy nhánh lễ tân." },
            new CallLog { Direction = CallDirection.Outbound, PhoneNumber = "0886554433", CustomerName = "Công ty TNHH Dược phẩm Bảo Minh", AgentId = ag2?.Id, StartedAt = now.AddMinutes(-210), DurationSeconds = 0, Outcome = CallOutcome.Busy, Note = "Thuê bao bận, hẹn gọi lại sau 15h." },
            new CallLog { Direction = CallDirection.Inbound, PhoneNumber = "0703998877", CustomerName = "Nhà hàng Sen Việt", AgentId = ag1?.Id, StartedAt = now.AddHours(-4), DurationSeconds = 220, Outcome = CallOutcome.Answered, Note = "Báo lỗi đồng bộ tin nhắn Fanpage." },
            new CallLog { Direction = CallDirection.Outbound, PhoneNumber = "0356778899", CustomerName = "Công ty Xây dựng Nam Á", AgentId = ag0?.Id, StartedAt = now.AddHours(-5), DurationSeconds = 165, Outcome = CallOutcome.Answered, Note = "Thông báo hoàn tất hóa đơn điều chỉnh." },
        };
        foreach (var call in extraCalls)
        {
            var key = $"{call.PhoneNumber}|{call.Note}";
            if (existingPhonesAndNotes.Add(key))
                db.Calls.Add(call);
        }

        var existingCallIds = (await db.CallCalls.Select(x => x.CallId).ToListAsync()).ToHashSet();
        for (int i = 2; i <= 12; i++)
        {
            var cid = $"CALL_2026_{i:D3}";
            if (!existingCallIds.Add(cid)) continue;
            var cust = richCustomers[(i - 2) % richCustomers.Length];
            var ag = i % 3 == 0 ? ag1 : (i % 2 == 0 ? ag0 : ag2);
            var isMissed = i is 5 or 10;
            db.CallCalls.Add(new CallCall
            {
                CallId = cid,
                SrcOrgID = "ORG_DEFAULT",
                NetworkID = "NW_DEFAULT",
                CustomerCodeSys = $"CUS_SYS_{cust.CustomerCode}",
                CustomerName = cust.CustomerName,
                CallType = i % 3 == 0 ? "OUTBOUND" : "INBOUND",
                ExtId = i % 3 == 0 ? "102" : "101",
                AgentUserId = ag?.Email ?? "ha@cskh.vn",
                RemoteNumber = cust.Phone,
                State = isMissed ? "MISSED" : "ANSWERED",
                FromExtId = cust.Phone,
                ToExtId = "101",
                FromNumber = cust.Phone,
                ToNumber = "19001000",
                HoldTime = isMissed ? 0 : 4,
                RingTime = isMissed ? 25 : 5,
                WaitTime = isMissed ? 25 : 8,
                TalkTime = isMissed ? 0 : 120 + i * 18,
                TalkTimeToMinutes = isMissed ? 0m : Math.Round((120 + i * 18) / 60m, 2),
                TalkDTime = nowStr,
                StartDTime = nowStr,
                EndReason = isMissed ? "NO_ANSWER" : "NORMAL_CLEARING",
                suag_UserCode = ag?.Email ?? "ha@cskh.vn",
                suag_UserName = ag?.Name ?? "Nguyễn Thu Hà",
                QueueNumber = "1",
                LogLUDTimeUTC = nowStr,
                LogLUBy = "system"
            });
        }

        // 5. Chiến dịch CSKH (6 chiến dịch) & Khảo sát CSAT / Mẫu khảo sát
        var existingCpnCodes = (await db.CpnCampaigns.Select(x => x.CampaignCode).ToListAsync()).ToHashSet();
        var extraCampaigns = new[]
        {
            new CpnCampaign { CampaignCode = "CPN2612003", CampaignName = "Tri ân khách hàng VIP dịp cuối năm 2026", CampaignType = "ZALO", StartDate = today.AddDays(-5), EndDate = today.AddDays(20), Status = CpnCampaignConst.STATUS_RUNNING, Description = "Gửi thông điệp tri ân và ưu đãi gia hạn dịch vụ qua Zalo ZNS.", CreatedBy = "ha@cskh.vn", CreatedDate = now.AddDays(-5) },
            new CpnCampaign { CampaignCode = "CPN2612004", CampaignName = "Gọi xác nhận mức độ hài lòng sau triển khai Tổng đài", CampaignType = "CALL", StartDate = today.AddDays(-10), EndDate = today.AddDays(5), Status = CpnCampaignConst.STATUS_RUNNING, Description = "Đội CSKH gọi kiểm tra chất lượng vận hành tuần đầu sau go-live.", CreatedBy = "lan@cskh.vn", CreatedDate = now.AddDays(-10) },
            new CpnCampaign { CampaignCode = "CPN2612005", CampaignName = "Thông báo nâng cấp tính năng Báo cáo SLA mới", CampaignType = "EMAIL", StartDate = today.AddDays(-20), EndDate = today.AddDays(-2), Status = CpnCampaignConst.STATUS_DONE, Description = "Chiến dịch email thông báo phát hành bảng điều khiển SLA thế hệ mới.", CreatedBy = "ha@cskh.vn", CreatedDate = now.AddDays(-20) },
            new CpnCampaign { CampaignCode = "CPN2612006", CampaignName = "Khảo sát nhu cầu tích hợp Omni-Channel Q1/2027", CampaignType = "SURVEY", StartDate = today.AddDays(3), EndDate = today.AddDays(35), Status = CpnCampaignConst.STATUS_DRAFT, Description = "Thu thập ý kiến khách hàng doanh nghiệp về nhu cầu kênh Zalo OA & Facebook.", CreatedBy = "minh@cskh.vn", CreatedDate = now.AddDays(-1) },
        };
        foreach (var cpn in extraCampaigns)
        {
            if (existingCpnCodes.Add(cpn.CampaignCode))
                db.CpnCampaigns.Add(cpn);
        }

        var existingCpnCusts = (await db.CpnCampaignCustomers.Select(x => new { x.CampaignCode, x.CustomerCode }).ToListAsync())
            .Select(x => $"{x.CampaignCode}|{x.CustomerCode}")
            .ToHashSet();
        var extraCpnCusts = new[]
        {
            new CpnCampaignCustomer { CampaignCode = "CPN2612001", CustomerCode = "KH0005", CustomerName = "Công ty TNHH Thương mại Hoàng Gia", Phone = "0903456789", Email = "ketoan@hoanggia.vn", AgentCode = ag2?.Email ?? "lan@cskh.vn", AgentName = ag2?.Name ?? "Lê Thị Lan", CallStatus = CpnCampaignConst.CALL_CONTACTED, SurveyScore = 5, SurveyComment = "Nhân viên hỗ trợ nhiệt tình, giải quyết dứt điểm.", AssignedDate = now.AddDays(-2), SurveyedDate = now.AddDays(-1) },
            new CpnCampaignCustomer { CampaignCode = "CPN2612003", CustomerCode = "KH0006", CustomerName = "Chuỗi Nhà thuốc An Khang Phát", Phone = "0914567890", Email = "cskh@ankhangphat.vn", AgentCode = ag0?.Email ?? "ha@cskh.vn", AgentName = ag0?.Name ?? "Nguyễn Thu Hà", CallStatus = CpnCampaignConst.CALL_CONTACTED, SurveyScore = 4, SurveyComment = "Tốc độ phản hồi tốt, mong bổ sung hướng dẫn video.", AssignedDate = now.AddDays(-3), SurveyedDate = now.AddDays(-1) },
            new CpnCampaignCustomer { CampaignCode = "CPN2612004", CustomerCode = "KH0007", CustomerName = "Công ty Cổ phần Logistics Biển Đông", Phone = "0938112233", Email = "vanhanh@biendonglog.vn", AgentCode = ag1?.Email ?? "minh@cskh.vn", AgentName = ag1?.Name ?? "Trần Văn Minh", CallStatus = CpnCampaignConst.CALL_CONTACTED, SurveyScore = 5, SurveyComment = "Hệ thống tổng đài ổn định, chất lượng cuộc gọi rõ.", AssignedDate = now.AddDays(-4), SurveyedDate = now.AddDays(-2) },
            new CpnCampaignCustomer { CampaignCode = "CPN2612005", CustomerCode = "KH0009", CustomerName = "Công ty CP Công nghệ Tân Tiến", Phone = "0962334455", Email = "it@tantien.com.vn", AgentCode = ag0?.Email ?? "ha@cskh.vn", AgentName = ag0?.Name ?? "Nguyễn Thu Hà", CallStatus = CpnCampaignConst.CALL_CONTACTED, SurveyScore = 5, SurveyComment = "Báo cáo SLA rất trực quan.", AssignedDate = now.AddDays(-6), SurveyedDate = now.AddDays(-4) },
        };
        foreach (var cc in extraCpnCusts)
        {
            if (existingCpnCusts.Add($"{cc.CampaignCode}|{cc.CustomerCode}"))
                db.CpnCampaignCustomers.Add(cc);
        }

        // Phiếu khảo sát CSAT tổng hợp (Surveys -> nuôi KPI CSAT Dashboard)
        var existingSurveyCodes = (await db.Surveys.Select(x => x.Code).ToListAsync()).ToHashSet();
        var demoSurveys = new[]
        {
            new SurveyResponse { Code = "CSAT261201", TicketId = 1, CustomerName = "Cửa hàng Minh Anh", CustomerPhone = "0901234567", Score = 5, Comment = "Xử lý lỗi hóa đơn PDF rất nhanh chóng.", CreatedAt = now.AddDays(-3), RespondedAt = now.AddDays(-3).AddHours(2) },
            new SurveyResponse { Code = "CSAT261202", TicketId = 2, CustomerName = "Công ty ABC", CustomerPhone = "0912345678", Score = 4, Comment = "Thái độ phục vụ tốt, cập nhật tiến độ rõ ràng.", CreatedAt = now.AddDays(-2), RespondedAt = now.AddDays(-2).AddHours(3) },
            new SurveyResponse { Code = "CSAT261203", TicketId = 3, CustomerName = "Đại lý Phương Nam", CustomerPhone = "0934567890", Score = 5, Comment = "Báo giá chi tiết, chuyên viên tư vấn chuyên nghiệp.", CreatedAt = now.AddDays(-2), RespondedAt = now.AddDays(-1) },
            new SurveyResponse { Code = "CSAT261204", TicketId = 4, CustomerName = "Công ty TNHH Thương mại Hoàng Gia", CustomerPhone = "0903456789", Score = 5, Comment = "Rất hài lòng với quy trình chăm sóc đa kênh.", CreatedAt = now.AddDays(-1), RespondedAt = now.AddHours(-10) },
            new SurveyResponse { Code = "CSAT261205", TicketId = 5, CustomerName = "Chuỗi Nhà thuốc An Khang Phát", CustomerPhone = "0914567890", Score = 4, Comment = "Hỗ trợ kỹ thuật tận tình ngoài giờ hành chính.", CreatedAt = now.AddHours(-16), RespondedAt = now.AddHours(-6) },
            new SurveyResponse { Code = "CSAT261206", TicketId = 6, CustomerName = "Công ty CP Công nghệ Tân Tiến", CustomerPhone = "0962334455", Score = 0, Comment = null, CreatedAt = now.AddHours(-2), RespondedAt = null },
        };
        foreach (var sv in demoSurveys)
        {
            if (existingSurveyCodes.Add(sv.Code))
                db.Surveys.Add(sv);
        }

        // Mẫu khảo sát (St_SurveyForm -> tổng 6 mẫu)
        var existingFormCodes = (await db.StSurveyForms.Select(x => x.FrmSurveyCode).ToListAsync()).ToHashSet();
        var extraForms = new[]
        {
            new StSurveyForm { FrmSurveyCode = "FRM_CSAT_ZALO", OrgID = "ORG_DEFAULT", FrmSurveyName = "Mẫu khảo sát nhanh qua Zalo ZNS", FrmSurveyDesc = "Đánh giá 1 chạm sau khi hoàn tất tư vấn Zalo OA", FlagActive = "1", CreateDTimeUTC = nowStr, CreateBy = "system", LUDTimeUTC = nowStr, LUBy = "system", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
            new StSurveyForm { FrmSurveyCode = "FRM_NPS_Q4", OrgID = "ORG_DEFAULT", FrmSurveyName = "Khảo sát chỉ số NPS khách hàng doanh nghiệp", FrmSurveyDesc = "Thang điểm 0-10 đo lường mức độ sẵn sàng giới thiệu", FlagActive = "1", CreateDTimeUTC = nowStr, CreateBy = "system", LUDTimeUTC = nowStr, LUBy = "system", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
            new StSurveyForm { FrmSurveyCode = "FRM_ONBOARDING", OrgID = "ORG_DEFAULT", FrmSurveyName = "Đánh giá chất lượng triển khai ban đầu", FrmSurveyDesc = "Áp dụng cho khách hàng mới sau 14 ngày sử dụng", FlagActive = "1", CreateDTimeUTC = nowStr, CreateBy = "system", LUDTimeUTC = nowStr, LUBy = "system", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
            new StSurveyForm { FrmSurveyCode = "FRM_WARRANTY", OrgID = "ORG_DEFAULT", FrmSurveyName = "Khảo sát hài lòng dịch vụ bảo hành", FrmSurveyDesc = "Đo thời gian xử lý và chất lượng linh kiện thay thế", FlagActive = "1", CreateDTimeUTC = nowStr, CreateBy = "system", LUDTimeUTC = nowStr, LUBy = "system", LogLUDTimeUTC = nowStr, LogLUBy = "system" },
        };
        foreach (var frm in extraForms)
        {
            if (existingFormCodes.Add(frm.FrmSurveyCode))
                db.StSurveyForms.Add(frm);
        }

        // 6. Kho tri thức Knowledge Base (KB_Post -> tổng 12 bài viết chuẩn CSKH)
        var existingKbIds = (await db.KbPosts.Select(x => x.PostId).ToListAsync()).ToHashSet();
        var extraKb = new[]
        {
            new KbPost { PostId = "KB26120005", Title = "Quy trình lập biên bản điều chỉnh hóa đơn điện tử theo Nghị định 123", Summary = "Các bước xử lý khi hóa đơn đã phát hành bị sai tên công ty, địa chỉ hoặc mã số thuế.", Content = "1. Xác định trạng thái hóa đơn trên cổng CQT.\n2. Lập biên bản thỏa thuận 04/SS-HĐĐT có chữ ký số hai bên.\n3. Phát hành hóa đơn điều chỉnh hoặc thay thế và gửi lại khách hàng.", CategoryCode = "HOA_DON", IsPublished = true, ViewCount = 415, CreatedBy = "ha@cskh.vn", CreatedDate = now.AddDays(-14) },
            new KbPost { PostId = "KB26120006", Title = "Cấu hình cam kết SLA theo hạng khách hàng VIP và Tiêu chuẩn", Summary = "Hướng dẫn thiết lập thời gian phản hồi đầu và thời gian giải quyết tối đa cho từng loại phiếu.", Content = "SLA Hạng A (VIP): Phản hồi đầu 15-30 phút, giải quyết trong 4 giờ.\nSLA Hạng B (Tiêu chuẩn): Phản hồi đầu 2 giờ, giải quyết trong 24 giờ.\nHệ thống tự động gửi cảnh báo trước 30 phút khi sắp chạm ngưỡng.", CategoryCode = "CHUNG", IsPublished = true, ViewCount = 289, CreatedBy = "ha@cskh.vn", CreatedDate = now.AddDays(-11) },
            new KbPost { PostId = "KB26120007", Title = "Khắc phục lỗi không nghe được âm thanh hoặc mất kết nối tổng đài WebRTC", Summary = "Kiểm tra quyền micro trình duyệt, cổng tường lửa WSS/UDP và thiết bị tai nghe.", Content = "Bước 1: Kiểm tra biểu tượng ổ khóa trên trình duyệt và cho phép quyền Microphone.\nBước 2: Đảm bảo cổng 443 (WSS) và dải RTP không bị chặn bởi VPN.\nBước 3: Đăng xuất và kết nối lại máy nhánh (Extension).", CategoryCode = "KY_THUAT", IsPublished = true, ViewCount = 196, CreatedBy = "minh@cskh.vn", CreatedDate = now.AddDays(-9) },
            new KbPost { PostId = "KB26120008", Title = "Hướng dẫn đăng ký và duyệt mẫu tin nhắn Zalo ZNS chăm sóc khách hàng", Summary = "Quy chuẩn nội dung, tham số biến động và thời gian kiểm duyệt mẫu ZNS từ Zalo OA.", Content = "Mẫu tin ZNS cần nêu rõ tên thương hiệu, mục đích thông báo/CSAT và không chứa nội dung quảng cáo thuần túy khi gửi ở nhóm giao dịch.", CategoryCode = "CHINH_SACH", IsPublished = true, ViewCount = 264, CreatedBy = "lan@cskh.vn", CreatedDate = now.AddDays(-7) },
            new KbPost { PostId = "KB26120009", Title = "Quy định tiếp nhận và phân cấp xử lý khiếu nại khẩn cấp", Summary = "Tiêu chí phân loại mức độ URGENT và thời hạn chuyển cấp lên Tổ Kỹ thuật / Ban Giám đốc.", Content = "Các sự cố ảnh hưởng trực tiếp đến xuất hóa đơn hàng loạt hoặc gián đoạn tổng đài trên 15 phút phải gắn nhãn URGENT và chuyển cấp ngay cho Kỹ thuật.", CategoryCode = "CHINH_SACH", IsPublished = true, ViewCount = 312, CreatedBy = "ha@cskh.vn", CreatedDate = now.AddDays(-6) },
            new KbPost { PostId = "KB26120010", Title = "Tích hợp Webhook sự kiện eTicket và Hội thoại vào hệ thống ERP doanh nghiệp", Summary = "Đặc tả payload JSON, chữ ký HMAC-SHA256 và cơ chế retry tự động khi nhận lỗi 5xx.", Content = "Hệ thống gửi sự kiện TicketCreated, TicketStatusChanged, TicketSolved qua HTTP POST với header X-SkyCS-Signature.", CategoryCode = "KY_THUAT", IsPublished = true, ViewCount = 178, CreatedBy = "minh@cskh.vn", CreatedDate = now.AddDays(-4) },
            new KbPost { PostId = "KB26120011", Title = "Thủ tục hoàn tiền và bù trừ công nợ khi hủy gói dịch vụ", Summary = "Hồ sơ cần chuẩn bị và thời gian hoàn tất đối soát kế toán trong 3-5 ngày làm việc.", Content = "Chuyên viên CSKH tiếp nhận phiếu BILLING, kiểm tra ngày hiệu lực còn lại và chuyển bộ phận Kế toán duyệt chi.", CategoryCode = "CHINH_SACH", IsPublished = true, ViewCount = 153, CreatedBy = "lan@cskh.vn", CreatedDate = now.AddDays(-3) },
            new KbPost { PostId = "KB26120012", Title = "Hướng dẫn tra cứu lịch sử chăm sóc Khách hàng 360° cho chuyên viên mới", Summary = "Cách đọc dòng thời gian hợp nhất gồm cuộc gọi, hội thoại Zalo, phiếu hỗ trợ và điểm CSAT.", Content = "Tại màn hình Khách hàng 360°, chọn một hồ sơ bất kỳ để xem toàn bộ eTicket, nhật ký cuộc gọi và hội thoại liên quan theo thời gian thực.", CategoryCode = "CHUNG", IsPublished = true, ViewCount = 241, CreatedBy = "ha@cskh.vn", CreatedDate = now.AddDays(-2) },
        };
        foreach (var kb in extraKb)
        {
            if (existingKbIds.Add(kb.PostId))
                db.KbPosts.Add(kb);
        }

        await db.SaveChangesAsync();
        await SeedEnrichedCatalogsAndReportsAsync(db);

        // Liên kết khách hàng VIP (KH0006, KH0011) vào nhóm GRP_VIP để preset Khách VIP chưa phản hồi có dữ liệu thật
        var existingVipLinks = (await db.MstCustomerInCustomerGroups
            .Where(g => g.CustomerGrpCode == "GRP_VIP")
            .Select(g => g.CustomerCodeSys)
            .ToListAsync()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var vipSeedTargets = new (string SysCode, string Code, string Name)[]
        {
            ("CUS_SYS_KH0006", "KH0006", "Chuỗi Nhà thuốc An Khang Phát"),
            ("CUS_SYS_KH0011", "KH0011", "Khách sạn Hải Âu Nha Trang")
        };
        var vipAdded = false;
        foreach (var (sysCode, code, name) in vipSeedTargets)
        {
            if (existingVipLinks.Add(sysCode))
            {
                db.MstCustomerInCustomerGroups.Add(new MstCustomerInCustomerGroup
                {
                    CustomerGrpCode = "GRP_VIP",
                    CustomerCodeSys = sysCode,
                    SrcOrgID = "ORG_DEFAULT",
                    NetworkID = "NW_DEFAULT",
                    mc_CustomerCodeSys = sysCode,
                    mc_CustomerCode = code,
                    mc_CustomerName = name,
                    mcg_CustomerGrpCode = "GRP_VIP",
                    mcg_CustomerGrpName = "Khách hàng VIP",
                    mcg_FlagActive = "1",
                    LogLUDTimeUTC = nowStr,
                    LogLUBy = "system"
                });
                vipAdded = true;
            }
        }
        if (vipAdded) await db.SaveChangesAsync();
    }

    /// <summary>DB Postgres cloud cũ: tạo Orgs + thêm cột OrgId nếu thiếu, backfill về org mặc định. Idempotent.</summary>
    private static async Task MigratePostgresAsync(AppDbContext db)
    {
        if (!db.Database.IsNpgsql()) return;
        var def = TenantContext.DefaultOrgId;
        var tables = new[] { "Agents", "Categories", "Tickets", "Comments", "KbArticles", "Calls" };
        var sql = new List<string>
        {
            "CREATE TABLE IF NOT EXISTS minicskh.\"Orgs\" (\"Id\" uuid PRIMARY KEY, \"Name\" text NOT NULL DEFAULT '', \"ApiKey\" text NOT NULL DEFAULT '', \"CreatedAt\" timestamp NOT NULL DEFAULT now())",
            "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_Orgs_ApiKey\" ON minicskh.\"Orgs\" (\"ApiKey\")",
            // Bảng khảo sát CSAT (đợt bổ sung HCC Survey)
            "CREATE TABLE IF NOT EXISTS minicskh.\"Surveys\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"Code\" text NOT NULL DEFAULT '', \"TicketId\" integer NOT NULL DEFAULT 0, \"CustomerName\" text, \"CustomerPhone\" text, \"Score\" integer NOT NULL DEFAULT 0, \"Comment\" text, \"CreatedAt\" timestamp NOT NULL DEFAULT now(), \"RespondedAt\" timestamp)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"Campaigns\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"Name\" text NOT NULL DEFAULT '', \"Channel\" integer NOT NULL DEFAULT 3, \"Message\" text, \"Status\" integer NOT NULL DEFAULT 0, \"CreatedAt\" timestamp NOT NULL DEFAULT now())",
            "CREATE TABLE IF NOT EXISTS minicskh.\"CampaignTargets\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"CampaignId\" integer NOT NULL DEFAULT 0, \"Phone\" text NOT NULL DEFAULT '', \"Name\" text, \"SentAt\" timestamp)",

            // ── cụm port 1:1 từ 2023.8A.SkyCS ─────────────────────────────────────────────
            // EnsureCreated KHÔNG thêm bảng vào DB đã tồn tại ⇒ phải DDL tay, đúng mẫu nhà ở trên.
            // Tên cột giữ ĐÚNG tên thuộc tính entity (xem Models/SkyCs.cs) để khớp 1:1 với nguồn.
            "CREATE TABLE IF NOT EXISTS minicskh.\"Slas\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"Level\" varchar(10) NOT NULL DEFAULT '', \"Description\" text NOT NULL DEFAULT '', \"FirstResponseTime\" integer NOT NULL DEFAULT 0, \"EveryResponseTime\" integer NOT NULL DEFAULT 0, \"ResolutionTime\" integer NOT NULL DEFAULT 0, \"BusinessHourId\" integer NOT NULL DEFAULT 0, \"ANDConditionDetails\" text, \"ORConditionDetails\" text, \"AvailableStatus\" integer NOT NULL DEFAULT 1)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"BizHours\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"Name\" text NOT NULL DEFAULT '', \"Is247\" boolean NOT NULL DEFAULT false, \"IsDefault\" boolean NOT NULL DEFAULT false, \"IsActive\" boolean NOT NULL DEFAULT true)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"Companies\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"Name\" text NOT NULL DEFAULT '', \"TaxCode\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"CsCustomers\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"Code\" text, \"Name\" text NOT NULL DEFAULT '', \"PhoneNo\" text, \"Address\" text, \"Email\" text, \"CustomerType\" integer NOT NULL DEFAULT 0, \"CompanyId\" integer NOT NULL DEFAULT 0, \"Avatar\" text, \"TimeZone\" integer NOT NULL DEFAULT 0, \"LastActivityDTime\" timestamp NOT NULL DEFAULT now(), \"ConversationCount\" integer NOT NULL DEFAULT 0)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"Teams\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"Name\" text NOT NULL DEFAULT '', \"Image\" text, \"IsAgent\" boolean NOT NULL DEFAULT false, \"IsTechnician\" boolean NOT NULL DEFAULT false, \"Description\" text, \"WorkAssignUserId\" integer NOT NULL DEFAULT 0, \"RankDetails\" text, \"AvailableStatus\" integer NOT NULL DEFAULT 1)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"UserInTeams\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"TeamId\" integer NOT NULL DEFAULT 0, \"UserId\" integer NOT NULL DEFAULT 0, \"Rank\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"Products\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"Code\" text, \"Name\" text NOT NULL DEFAULT '', \"GroupCode\" text, \"BrandName\" text, \"IsActive\" boolean NOT NULL DEFAULT true)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"ConvLookups\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"Kind\" integer NOT NULL DEFAULT 0, \"Code\" integer NOT NULL DEFAULT 0, \"Name\" text NOT NULL DEFAULT '', \"NameCustomer\" text, \"IsSystem\" boolean NOT NULL DEFAULT false, \"IsRequired\" boolean NOT NULL DEFAULT false, \"IsActive\" boolean NOT NULL DEFAULT true)",
            "CREATE INDEX IF NOT EXISTS \"IX_ConvLookups_Kind_Code\" ON minicskh.\"ConvLookups\" (\"Kind\", \"Code\")",
            "CREATE TABLE IF NOT EXISTS minicskh.\"Conversations\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"CustomerId\" integer NOT NULL DEFAULT 0, \"Title\" varchar(300), \"CustomerName\" text, \"CustomerAvatar\" text, \"LastMessageId\" integer NOT NULL DEFAULT 0, \"LastMessageSumary\" text, \"ChannelId\" integer NOT NULL DEFAULT 0, \"SourceId\" integer NOT NULL DEFAULT 0, \"TypeId\" integer NOT NULL DEFAULT 0, \"StatusId\" integer NOT NULL DEFAULT 0, \"PriorityId\" integer NOT NULL DEFAULT 0, \"ProductId\" integer NOT NULL DEFAULT 0, \"BizHourId\" integer NOT NULL DEFAULT 0, \"SLAId\" integer NOT NULL DEFAULT 0, \"Tags\" text, \"Deadline\" text, \"TeamId\" integer NOT NULL DEFAULT 0, \"PicId\" integer NOT NULL DEFAULT 0, \"WorkflowId\" integer NOT NULL DEFAULT 0, \"CreatorId\" integer NOT NULL DEFAULT 0, \"UnreadCount\" integer NOT NULL DEFAULT 0, \"FirstResponseTime\" integer NOT NULL DEFAULT 0, \"MaxResponseTime\" integer NOT NULL DEFAULT 0, \"ResolveDTime\" text, \"IsLastOfCustomer\" boolean NOT NULL DEFAULT false)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"WorkTypes\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"TeamId\" integer NOT NULL DEFAULT 0, \"Name\" text NOT NULL DEFAULT '', \"Description\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"WorkUnits\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"TeamId\" integer NOT NULL DEFAULT 0, \"GroupId\" integer NOT NULL DEFAULT 0, \"TypeId\" integer NOT NULL DEFAULT 0, \"Name\" text NOT NULL DEFAULT '', \"Description\" text, \"StdTime\" integer NOT NULL DEFAULT 0, \"RankDetails\" text, \"RankList\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"Works\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"ConvId\" integer NOT NULL DEFAULT 0, \"ParentId\" integer NOT NULL DEFAULT 0, \"RootId\" integer NOT NULL DEFAULT 0, \"OriginalId\" integer NOT NULL DEFAULT 0, \"TypeId\" integer NOT NULL DEFAULT 0, \"ProductId\" integer NOT NULL DEFAULT 0, \"GroupId\" integer NOT NULL DEFAULT 0, \"MessengerId\" integer NOT NULL DEFAULT 0, \"Idx\" integer NOT NULL DEFAULT 0, \"IsGroup\" boolean NOT NULL DEFAULT false, \"Name\" text NOT NULL DEFAULT '', \"Description\" text, \"WUId\" integer NOT NULL DEFAULT 0, \"TeamId\" integer NOT NULL DEFAULT 0, \"UserId\" integer NOT NULL DEFAULT 0, \"UserName\" text, \"StdTime\" integer NOT NULL DEFAULT 0, \"ActualTime\" integer NOT NULL DEFAULT 0, \"Duration\" integer NOT NULL DEFAULT 0, \"Start\" text, \"End\" text, \"StartActual\" text, \"EndActual\" text, \"Deadline\" text, \"Status\" integer NOT NULL DEFAULT 0, \"Priority\" integer NOT NULL DEFAULT 0, \"WorkDetails\" text, \"Price\" numeric(18,2) NOT NULL DEFAULT 0, \"RefNo\" text, \"RefType\" text, \"Remark\" text, \"WorkPlace\" text, \"CreatorId\" integer NOT NULL DEFAULT 0, \"DeadlineNotifyDTime\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"WorkFollows\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"WorkId\" integer NOT NULL DEFAULT 0, \"UserId\" integer NOT NULL DEFAULT 0, \"RootId\" integer NOT NULL DEFAULT 0, \"Role\" integer NOT NULL DEFAULT 0)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"ConvMessages\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"ConvId\" integer NOT NULL DEFAULT 0, \"ChannelId\" integer NOT NULL DEFAULT 0, \"MessageType\" text NOT NULL DEFAULT 'TEXT', \"SenderType\" text NOT NULL DEFAULT 'AGENT', \"SenderId\" integer NOT NULL DEFAULT 0, \"SenderName\" text NOT NULL DEFAULT '', \"Body\" text NOT NULL DEFAULT '', \"AttachmentUrl\" text, \"AttachmentName\" text, \"IsInternal\" boolean NOT NULL DEFAULT false, \"IsRead\" boolean NOT NULL DEFAULT true, \"IsPinned\" boolean NOT NULL DEFAULT false, \"ExternalMsgId\" text, \"CreatedAt\" timestamp NOT NULL DEFAULT now())",
            "CREATE TABLE IF NOT EXISTS minicskh.\"ConvFollows\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"ConvId\" integer NOT NULL DEFAULT 0, \"UserId\" integer NOT NULL DEFAULT 0, \"CreatedAt\" timestamp NOT NULL DEFAULT now())",
            // ── cụm port 1:1 eTicket V20 (ETTicketController.cs) ──────────────────────────
            "CREATE TABLE IF NOT EXISTS minicskh.\"EtTickets\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"TicketID\" varchar(50) NOT NULL DEFAULT '', \"ETScrTplCodeSys\" text, \"ScrTplCreateCodeSys\" text, \"ScrTplDetailCodeSys\" text, \"ProcessCode\" text, \"ProcessType\" text, \"TicketStatus\" text NOT NULL DEFAULT 'OPEN', \"TicketName\" varchar(400) NOT NULL DEFAULT '', \"TicketDetail\" text, \"TicketType\" text NOT NULL DEFAULT '', \"TicketCustomType\" text, \"TicketPriority\" text NOT NULL DEFAULT 'NORMAL', \"TicketSource\" text, \"ReceptionChannel\" text, \"ContactChannel\" text, \"Tags\" text, \"TicketJsonInfo\" text, \"RemindWork\" text, \"RemindDTimeUTC\" text, \"TicketEvaluate\" text, \"TicketWarning\" text, \"CustomerCodeSys\" text NOT NULL DEFAULT '', \"CustomerCode\" text, \"CustomerName\" text, \"CustomerPhoneNo\" text, \"CustomerEmail\" text, \"CustomerCIFCode\" text, \"ZaloUserFollowerId\" text, \"TicketPhoneNo\" text, \"PhoneNoUseService\" text, \"CustomerDateOfBirth\" text, \"IdentityPaper\" text, \"IdentityPaperDate\" text, \"AccountNumber\" text, \"DepartmentCode\" text NOT NULL DEFAULT '', \"DepartmentName\" text, \"AgentCode\" text NOT NULL DEFAULT '', \"AgentName\" text, \"SLAID\" integer, \"SLALevel\" text, \"TicketDeadline\" text NOT NULL DEFAULT '', \"ReceptionDTimeUTC\" text, \"FirstResTime\" integer NOT NULL DEFAULT 0, \"ResolutionTime\" integer NOT NULL DEFAULT 0, \"ProcessTime\" integer NOT NULL DEFAULT 0, \"QtyMissCall\" integer NOT NULL DEFAULT 0, \"OrgIDCreate\" text, \"DepartmentCodeCreate\" text, \"OrgIDPrevious\" text, \"DepartmentCodePrevious\" text, \"AgentCodePrevious\" text, \"ChannelId\" text, \"MsgDTime\" text, \"Description\" text, \"FistTicketMessage\" text, \"ListFollowerAgentCode\" text, \"ListFollowerAgentName\" text, \"ListOrgFollow\" text, \"QtyOrgFollow\" integer NOT NULL DEFAULT 0, \"ListDepartmentFollow\" text, \"QtyDepartmentFollow\" integer NOT NULL DEFAULT 0, \"CreateDTimeUTC\" text NOT NULL DEFAULT '', \"CreateBy\" text, \"LUDTimeUTC\" text, \"LUBy\" text, \"ProcessDTimeUTC\" text, \"ProcessBy\" text, \"CloseDTimeUTC\" text, \"CloseBy\" text, \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"EtTicketMessages\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"TicketID\" text NOT NULL DEFAULT '', \"ConvMessageType\" text NOT NULL DEFAULT 'NOTE', \"ObjectId\" text, \"ObjectParentId\" text, \"PageId\" text, \"ObjectSenderId\" text, \"ObjectReceiveId\" text, \"UserId\" text, \"ChannelId\" text, \"Description\" text, \"Detail\" text NOT NULL DEFAULT '', \"IsIncoming\" boolean NOT NULL DEFAULT false, \"Status\" text NOT NULL DEFAULT 'SENT', \"MsgDTime\" text NOT NULL DEFAULT '', \"AttachmentDetails\" text, \"IsPin\" boolean NOT NULL DEFAULT false, \"AgentName\" text, \"CreateDTimeUTC\" text NOT NULL DEFAULT '', \"CreateBy\" text, \"LUDTimeUTC\" text, \"LUBy\" text, \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"EtTicketFollowers\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"TicketID\" text NOT NULL DEFAULT '', \"AgentCode\" text NOT NULL DEFAULT '', \"AgentName\" text, \"FollowType\" text NOT NULL DEFAULT 'FOLLOWER', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"EtTicketAttachFiles\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"TicketID\" text NOT NULL DEFAULT '', \"Idx\" integer NOT NULL DEFAULT 0, \"FileName\" text NOT NULL DEFAULT '', \"FilePath\" text NOT NULL DEFAULT '', \"FileType\" text, \"FileSize\" bigint NOT NULL DEFAULT 0, \"MessageAutoId\" integer, \"UploadDTimeUTC\" text NOT NULL DEFAULT '', \"UploadBy\" text, \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"EtTicketCustomers\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"TicketID\" text NOT NULL DEFAULT '', \"CustomerCodeSys\" text NOT NULL DEFAULT '', \"CustomerCode\" text, \"CustomerName\" text NOT NULL DEFAULT '', \"CustomerPhoneNo\" text, \"CustomerEmail\" text, \"ZaloUserFollowerId\" text, \"ZaloUserID\" text, \"CustomerAvatarPath\" text, \"PartnerType\" text, \"CustomerType\" text, \"CustomerGender\" text, \"CustomerDateOfBirth\" text, \"CustomerPosition\" text, \"CustomerCompany\" text, \"CustomerGrpCode\" text, \"CustomerSourceCode\" text, \"NationCode\" text, \"ProvinceCode\" text, \"DistrictCode\" text, \"WardCode\" text, \"AreaCode\" text, \"CustomerAddress\" text, \"PostalCode\" text, \"CustomerCIFCode\" text, \"PhoneNoUseService\" text, \"IdentityPaper\" text, \"IdentityPaperDate\" text, \"AccountNumber\" text, \"MST\" text, \"FlagActive\" boolean NOT NULL DEFAULT true, \"Remark\" text, \"CreateDTimeUTC\" text NOT NULL DEFAULT '', \"CreateBy\" text, \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"SystemSettings\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SettingKey\" varchar(80) NOT NULL DEFAULT '', \"Category\" varchar(40) NOT NULL DEFAULT 'CSKH', \"DisplayName\" text NOT NULL DEFAULT '', \"Description\" text, \"DefaultSlaId\" integer, \"WarnBeforeMinutes\" integer NOT NULL DEFAULT 30, \"MaxConcurrentTickets\" integer NOT NULL DEFAULT 20, \"ChannelCode\" text, \"DepartmentCode\" text, \"AgentCode\" text, \"AutoAssignMode\" text NOT NULL DEFAULT 'ROUND_ROBIN', \"FlagAllocateEven\" boolean NOT NULL DEFAULT false, \"FlagAssignAgent\" boolean NOT NULL DEFAULT false, \"FlagAllMissedCall\" boolean NOT NULL DEFAULT false, \"FlagNotifySystem\" boolean NOT NULL DEFAULT true, \"FlagNotifyEmail\" boolean NOT NULL DEFAULT false, \"FlagNotifySMS\" boolean NOT NULL DEFAULT false, \"FlagNotifyZalo\" boolean NOT NULL DEFAULT false, \"ConfigJson\" text, \"IsActive\" boolean NOT NULL DEFAULT true, \"IsSystem\" boolean NOT NULL DEFAULT false, \"Remark\" text, \"CreateDTimeUTC\" text NOT NULL DEFAULT '', \"CreateBy\" text, \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            // ── Wave 3: Mst_Customer / CpnCampaign / KB_Post ────────────────────────────
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstCustomers\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"CustomerCode\" varchar(50) NOT NULL DEFAULT '', \"CustomerName\" varchar(250) NOT NULL DEFAULT '', \"Phone\" varchar(50), \"Email\" varchar(150), \"Address\" varchar(500), \"Status\" integer NOT NULL DEFAULT 1, \"CreatedBy\" text, \"CreatedDate\" timestamp NOT NULL DEFAULT now(), \"ModifiedBy\" text, \"ModifiedDate\" timestamp)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"CpnCampaigns\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"CampaignCode\" varchar(50) NOT NULL DEFAULT '', \"CampaignName\" varchar(250) NOT NULL DEFAULT '', \"CampaignType\" varchar(50) NOT NULL DEFAULT 'CALL', \"StartDate\" timestamp NOT NULL DEFAULT now(), \"EndDate\" timestamp NOT NULL DEFAULT now(), \"Status\" integer NOT NULL DEFAULT 0, \"Description\" varchar(1000), \"CreatedBy\" text, \"CreatedDate\" timestamp NOT NULL DEFAULT now(), \"ModifiedBy\" text, \"ModifiedDate\" timestamp)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"CpnCampaignCustomers\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"CampaignCode\" varchar(50) NOT NULL DEFAULT '', \"CustomerCode\" varchar(50) NOT NULL DEFAULT '', \"CustomerName\" varchar(250) NOT NULL DEFAULT '', \"Phone\" text, \"Email\" text, \"AgentCode\" text, \"AgentName\" text, \"CallStatus\" integer NOT NULL DEFAULT 0, \"SurveyScore\" integer, \"SurveyComment\" text, \"AssignedDate\" timestamp NOT NULL DEFAULT now(), \"SurveyedDate\" timestamp)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"KbPosts\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"PostId\" varchar(50) NOT NULL DEFAULT '', \"Title\" varchar(250) NOT NULL DEFAULT '', \"Summary\" varchar(500), \"Content\" text NOT NULL DEFAULT '', \"CategoryCode\" varchar(50) NOT NULL DEFAULT 'CHUNG', \"IsPublished\" boolean NOT NULL DEFAULT true, \"ViewCount\" integer NOT NULL DEFAULT 0, \"CreatedBy\" text, \"CreatedDate\" timestamp NOT NULL DEFAULT now(), \"ModifiedBy\" text, \"ModifiedDate\" timestamp)",
            // ── Wave 4: Mst_Tag / Mst_Department / Notification ─────────────────────────
            "ALTER TABLE minicskh.\"Agents\" ADD COLUMN IF NOT EXISTS \"DepartmentCode\" text",
            "ALTER TABLE minicskh.\"Agents\" ADD COLUMN IF NOT EXISTS \"PasswordHash\" text",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstTags\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"TagCode\" varchar(50) NOT NULL DEFAULT '', \"TagName\" varchar(250) NOT NULL DEFAULT '', \"TagType\" varchar(50) NOT NULL DEFAULT 'GENERAL', \"Color\" varchar(50) NOT NULL DEFAULT '#6d28d9', \"Desc\" varchar(500), \"Status\" integer NOT NULL DEFAULT 1, \"CreatedBy\" text, \"CreatedDate\" timestamp NOT NULL DEFAULT now(), \"ModifiedBy\" text, \"ModifiedDate\" timestamp, \"NNTCode\" varchar(50))",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstDepartments\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"OrgCode\" varchar(50) NOT NULL DEFAULT 'ORG_DEFAULT', \"DepartmentCode\" varchar(50) NOT NULL DEFAULT '', \"DepartmentName\" varchar(250) NOT NULL DEFAULT '', \"ParentCode\" varchar(50), \"Desc\" varchar(500), \"Status\" integer NOT NULL DEFAULT 1, \"CreatedBy\" text, \"CreatedDate\" timestamp NOT NULL DEFAULT now(), \"ModifiedBy\" text, \"ModifiedDate\" timestamp, \"NNTCode\" varchar(50))",
            "CREATE TABLE IF NOT EXISTS minicskh.\"Notifications\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"NotifyID\" varchar(50) NOT NULL DEFAULT '', \"Title\" varchar(250) NOT NULL DEFAULT '', \"Content\" text NOT NULL DEFAULT '', \"SendDate\" timestamp NOT NULL DEFAULT now(), \"SenderCode\" varchar(100) NOT NULL DEFAULT 'system', \"ReceiverCode\" varchar(100) NOT NULL DEFAULT 'ALL', \"IsRead\" boolean NOT NULL DEFAULT false, \"Status\" integer NOT NULL DEFAULT 1, \"NNTCode\" varchar(50))",
            // ── Wave 5: Cpn_SurveyTicket / Cpn_ZaloCampaign / Sys_User / Sys_Group / Mst_Establish* ──
            "CREATE TABLE IF NOT EXISTS minicskh.\"CpnSurveyTickets\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"CpnSvTicketCode\" varchar(50) NOT NULL DEFAULT '', \"NetworkID\" text, \"CpnSvTicketName\" varchar(250) NOT NULL DEFAULT '', \"SurveyScope\" varchar(50) NOT NULL DEFAULT 'ALL', \"CompleteDate\" text, \"QtyTicket\" integer NOT NULL DEFAULT 0, \"QtySent\" integer NOT NULL DEFAULT 0, \"QtyRespond\" integer NOT NULL DEFAULT 0, \"DeploySuccessRate\" numeric(5,2) NOT NULL DEFAULT 0, \"SatisfactionRate\" numeric(5,2) NOT NULL DEFAULT 0, \"TicketType\" varchar(50), \"OrgIDCreate\" varchar(50), \"CreateDTimeUTC\" text NOT NULL DEFAULT '', \"CreateBy\" text, \"LUDTimeUTC\" text, \"LUBy\" text, \"ApproveDTimeUTC\" text, \"ApproveBy\" text, \"CpnSvTKStatus\" varchar(30) NOT NULL DEFAULT 'PENDING', \"LogLUDTimeUTC\" text, \"LogLUBy\" text, \"CreateByName\" text, \"ApproveByName\" text, \"OrgNameCreate\" text, \"AgentTicketTypeName\" text, \"CustomerTicketTypeName\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"EtTicketCpnSurveys\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"TicketID\" varchar(50) NOT NULL DEFAULT '', \"ColCode\" varchar(50) NOT NULL DEFAULT 'SATISFACTION', \"NetworkID\" text, \"CpnSvTicketCode\" varchar(50) NOT NULL DEFAULT '', \"ColValue\" varchar(1000), \"CreateDTimeUTC\" text NOT NULL DEFAULT '', \"CreateBy\" text, \"RespondDTimeUTC\" text, \"RespondBy\" text, \"LogLUDTimeUTC\" text, \"LogLUBy\" text, \"ColCaption\" text, \"ColDataType\" text, \"OrderIdx\" integer NOT NULL DEFAULT 0, \"FlagIsColDynamic\" boolean NOT NULL DEFAULT false, \"FlagIsNotNull\" boolean NOT NULL DEFAULT false, \"JsonListOption\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"CpnZaloCampaigns\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"ZaloCpnCode\" varchar(50) NOT NULL DEFAULT '', \"ZaloCpnName\" varchar(250) NOT NULL DEFAULT '', \"CampaignTypeCode\" varchar(50), \"ZaloSendType\" varchar(30) NOT NULL DEFAULT 'ZaloZNS', \"SubFormCode\" varchar(50), \"SubFormName\" varchar(250), \"CreateDTimeUTC\" text NOT NULL DEFAULT '', \"CreateBy\" text, \"LUDTimeUTC\" text, \"LUBy\" text, \"ApproveDTimeUTC\" text, \"AprroveBy\" text, \"ZaloCpnStatus\" varchar(30) NOT NULL DEFAULT 'PENDING', \"LogLUDTimeUTC\" text, \"LogLUBy\" text, \"IDZNS\" varchar(50), \"QtyMsg\" integer NOT NULL DEFAULT 0, \"QtySent\" integer NOT NULL DEFAULT 0, \"QtyNotSent\" integer NOT NULL DEFAULT 0, \"QtySuccess\" integer NOT NULL DEFAULT 0, \"QtyNotSuccess\" integer NOT NULL DEFAULT 0)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"CpnZaloCampaignDtls\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"ZaloCpnCode\" varchar(50) NOT NULL DEFAULT '', \"Idx\" integer NOT NULL DEFAULT 0, \"CustomerCodeSys\" varchar(50), \"CustomerCode\" varchar(50), \"CustomerName\" varchar(250), \"CustomerPhone\" varchar(50) NOT NULL DEFAULT '', \"ZaloUserID\" text, \"SendError\" text, \"SendJson\" text, \"FlagSentZalo\" boolean NOT NULL DEFAULT false, \"FlagSentSuccess\" boolean NOT NULL DEFAULT false, \"SentDTimeUTC\" text, \"SentBy\" text, \"LogLUDTimeUTC\" text, \"LogLUBy\" text, \"ZaloCpnDtlStatus\" varchar(30) NOT NULL DEFAULT 'PENDING', \"TrackingId\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"SysUsers\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"UserCode\" varchar(100) NOT NULL DEFAULT '', \"NetworkID\" text, \"UserName\" varchar(250) NOT NULL DEFAULT '', \"PhoneNo\" varchar(50), \"EMail\" varchar(150) NOT NULL DEFAULT '', \"MST\" text, \"OrganCode\" text, \"DepartmentCode\" varchar(50), \"Position\" text, \"Avatar\" text, \"UUID\" text, \"FlagDLAdmin\" text NOT NULL DEFAULT '0', \"FlagSysAdmin\" text NOT NULL DEFAULT '0', \"FlagNNTAdmin\" text NOT NULL DEFAULT '0', \"CustomerCodeSys\" text, \"CustomerCode\" text, \"CustomerName\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text, \"ACLanguage\" text, \"ACTimeZone\" text, \"ACId\" text, \"ACName\" text, \"ACAvatar\" text, \"ACEmail\" text, \"ACPhone\" text, \"AuthorizeDTimeStart\" text, \"FlagBG\" text, \"DepartmentName\" text, \"GroupName\" text, \"FlagCreditFund\" text NOT NULL DEFAULT '0', \"FlagBranch\" text NOT NULL DEFAULT '0', \"AgentId\" text, \"ExtId\" text, \"Alias\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"SysGroups\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"GroupCode\" varchar(50) NOT NULL DEFAULT '', \"NetworkID\" text, \"GroupName\" varchar(250) NOT NULL DEFAULT '', \"GroupDesc\" varchar(500), \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text, \"QtyUser\" integer NOT NULL DEFAULT 0)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"SysUserInGroups\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"GroupCode\" varchar(50) NOT NULL DEFAULT '', \"UserCode\" varchar(100) NOT NULL DEFAULT '', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"SysAbilityViewEtickets\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"GroupCode\" varchar(50) NOT NULL DEFAULT '', \"NetworkID\" text, \"FlagViewUserAction\" boolean NOT NULL DEFAULT true, \"FlagViewDepartment\" boolean NOT NULL DEFAULT false, \"FlagViewCompany\" boolean NOT NULL DEFAULT false, \"FlagViewAll\" boolean NOT NULL DEFAULT false, \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"SysAbilityViewCustomers\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"GroupCode\" varchar(50) NOT NULL DEFAULT '', \"NetworkID\" text, \"FlagCtmViewOwner\" boolean NOT NULL DEFAULT true, \"FlagCtmViewDepartment\" boolean NOT NULL DEFAULT false, \"FlagCtmViewCompany\" boolean NOT NULL DEFAULT false, \"FlagCtmViewAll\" boolean NOT NULL DEFAULT false, \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "ALTER TABLE minicskh.\"SysUsers\" ADD COLUMN IF NOT EXISTS \"ACId\" text",
            "ALTER TABLE minicskh.\"SysUsers\" ADD COLUMN IF NOT EXISTS \"ACName\" text",
            "ALTER TABLE minicskh.\"SysUsers\" ADD COLUMN IF NOT EXISTS \"ACAvatar\" text",
            "ALTER TABLE minicskh.\"SysUsers\" ADD COLUMN IF NOT EXISTS \"ACEmail\" text",
            "ALTER TABLE minicskh.\"SysUsers\" ADD COLUMN IF NOT EXISTS \"ACPhone\" text",
            "ALTER TABLE minicskh.\"SysUsers\" ADD COLUMN IF NOT EXISTS \"AuthorizeDTimeStart\" text",
            "ALTER TABLE minicskh.\"SysUsers\" ADD COLUMN IF NOT EXISTS \"FlagBG\" text",
            "ALTER TABLE minicskh.\"SysUsers\" ADD COLUMN IF NOT EXISTS \"PasswordHash\" text",
            "ALTER TABLE minicskh.\"SysAbilityViewEtickets\" ADD COLUMN IF NOT EXISTS \"NetworkID\" text",
            "ALTER TABLE minicskh.\"SysAbilityViewCustomers\" ADD COLUMN IF NOT EXISTS \"NetworkID\" text",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstEstablishAllocateETickets\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"AllocateETCode\" varchar(50) NOT NULL DEFAULT '', \"NetworkID\" text, \"DepartmentCode\" varchar(50) NOT NULL DEFAULT '', \"FlagAllocateEven\" boolean NOT NULL DEFAULT false, \"FlagAssignAgent\" boolean NOT NULL DEFAULT false, \"FlagAllMissedCall\" boolean NOT NULL DEFAULT false, \"FlagActive\" boolean NOT NULL DEFAULT true, \"Remark\" varchar(500), \"LogLUDTimeUTC\" text, \"LogLUBy\" text, \"AgentCode\" varchar(100))",
            "CREATE TABLE IF NOT EXISTS minicskh.\"SysUserAutoAssignTickets\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"DepartmentCode\" varchar(50) NOT NULL DEFAULT '', \"UserCode\" varchar(100) NOT NULL DEFAULT '', \"NetworkID\" text, \"LogLUDTimeUTC\" text, \"LogLUBy\" text, \"su_UserName\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstEstablishRemindETickets\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"EstablishID\" varchar(50) NOT NULL DEFAULT '', \"NetworkID\" text, \"FlagNotifySystem\" boolean NOT NULL DEFAULT true, \"FlagNotifyEmail\" boolean NOT NULL DEFAULT false, \"FlagNotifySMS\" boolean NOT NULL DEFAULT false, \"FlagNotifyZalo\" boolean NOT NULL DEFAULT false, \"SubFormCodeEmail\" varchar(50), \"SubFormCodeSMS\" varchar(50), \"SubFormCodeZalo\" varchar(50), \"FlagActive\" boolean NOT NULL DEFAULT true, \"Remark\" varchar(500), \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstEstablishReceiveNotifyETickets\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"AgentCode\" varchar(100) NOT NULL DEFAULT '', \"su_UserName\" text, \"NetworkID\" text, \"Remark\" varchar(500), \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            // ── Wave 6: Mst_SLA / Mst_TicketType / Mst_TicketCatalog / Mst_ReceptionChannel / Mst_CampaignType / Sys_Access ──
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstSlas\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SLAID\" varchar(50) NOT NULL DEFAULT '', \"SrcOrgID\" text, \"NetworkID\" text, \"SLALevel\" varchar(50) NOT NULL DEFAULT '', \"SLADesc\" varchar(500), \"FirstResTime\" integer NOT NULL DEFAULT 0, \"EveryResTime\" integer NOT NULL DEFAULT 0, \"ResolutionTime\" integer NOT NULL DEFAULT 0, \"SLAStatus\" varchar(20) NOT NULL DEFAULT '1', \"ANDConditionDetails\" text, \"ORConditionDetails\" text, \"FlagAllTicketCustomType\" boolean NOT NULL DEFAULT false, \"FlagAllTicketType\" boolean NOT NULL DEFAULT true, \"FlagAllCustomerCN\" boolean NOT NULL DEFAULT true, \"FlagAllCustomerGrpCN\" boolean NOT NULL DEFAULT true, \"FlagAllCustomerDN\" boolean NOT NULL DEFAULT true, \"FlagAllCustomerGrpDN\" boolean NOT NULL DEFAULT true, \"DTimeUsed\" text, \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstSlaTicketTypes\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SLAID\" varchar(50) NOT NULL DEFAULT '', \"SrcOrgID\" text, \"TicketType\" varchar(50) NOT NULL DEFAULT '', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstSlaWorkingDays\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SLAID\" varchar(50) NOT NULL DEFAULT '', \"SrcOrgID\" text, \"SLAWorkingDayCode\" varchar(20) NOT NULL DEFAULT '', \"Idx\" integer NOT NULL DEFAULT 0, \"SLAWorkingDayName\" varchar(100) NOT NULL DEFAULT '', \"WorkingDTimeFrom\" text NOT NULL DEFAULT '08:00', \"WorkingDTimeTo\" text NOT NULL DEFAULT '17:30', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstTicketTypes\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" text, \"TicketType\" varchar(50) NOT NULL DEFAULT '', \"NetworkID\" text, \"AgentTicketTypeName\" varchar(250) NOT NULL DEFAULT '', \"CustomerTicketTypeName\" varchar(250) NOT NULL DEFAULT '', \"FlagUseType\" varchar(20) NOT NULL DEFAULT 'TYPE1', \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"Remark\" varchar(500), \"BusinessType\" varchar(50), \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstTicketCustomTypes\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" text, \"TicketCustomType\" varchar(50) NOT NULL DEFAULT '', \"NetworkID\" text, \"AgentTicketCustomTypeName\" varchar(250) NOT NULL DEFAULT '', \"CustomerTicketCustomTypeName\" varchar(250) NOT NULL DEFAULT '', \"FlagUseType\" varchar(20) NOT NULL DEFAULT 'TYPE1', \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"Remark\" varchar(500), \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstTicketTypeMapCustoms\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"TicketType\" varchar(50) NOT NULL DEFAULT '', \"SrcOrgID\" text, \"TicketCustomType\" varchar(50) NOT NULL DEFAULT '', \"AgentTicketCustomTypeName\" text, \"CustomerTicketCustomTypeName\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MapTicketTypeDepartments\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" text, \"DepartmentCode\" varchar(50) NOT NULL DEFAULT '', \"DepartmentName\" text, \"TicketType\" varchar(50) NOT NULL DEFAULT '', \"AgentTicketTypeName\" text, \"CustomerTicketTypeName\" text, \"ScrTplCreateCodeSys\" text, \"ScrTplDetailCodeSys\" text, \"Idx\" integer NOT NULL DEFAULT 0, \"NetworkID\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstTicketStatuses\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" text, \"TicketStatus\" varchar(50) NOT NULL DEFAULT '', \"NetworkID\" text, \"AgentTicketStatusName\" varchar(250) NOT NULL DEFAULT '', \"CustomerTicketStatusName\" varchar(250) NOT NULL DEFAULT '', \"FlagUseType\" varchar(20) NOT NULL DEFAULT 'TYPE1', \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"Remark\" varchar(500), \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstTicketPriorities\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" text, \"TicketPriority\" varchar(50) NOT NULL DEFAULT '', \"NetworkID\" text, \"AgentTicketPriorityName\" varchar(250) NOT NULL DEFAULT '', \"CustomerTicketPriorityName\" varchar(250) NOT NULL DEFAULT '', \"FlagUseType\" varchar(20) NOT NULL DEFAULT 'TYPE1', \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"Remark\" varchar(500), \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstTicketSources\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" text, \"TicketSource\" varchar(50) NOT NULL DEFAULT '', \"NetworkID\" text, \"AgentTicketSourceName\" varchar(250) NOT NULL DEFAULT '', \"CustomerTicketSourceName\" varchar(250) NOT NULL DEFAULT '', \"FlagUseType\" varchar(20) NOT NULL DEFAULT 'TYPE1', \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"Remark\" varchar(500), \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstReceptionChannels\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" text, \"ReceptionChannel\" varchar(50) NOT NULL DEFAULT '', \"NetworkID\" text, \"AgentReceptionChannelName\" varchar(250) NOT NULL DEFAULT '', \"CustomerReceptionChannelName\" varchar(250) NOT NULL DEFAULT '', \"FlagUseType\" varchar(20) NOT NULL DEFAULT 'TYPE1', \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"Remark\" varchar(500), \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstCampaignTypes\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"CampaignTypeCode\" varchar(50) NOT NULL DEFAULT '', \"SrcOrgID\" text, \"NetworkID\" text, \"CampaignTypeName\" varchar(250) NOT NULL DEFAULT '', \"CampaignTypeDesc\" varchar(500), \"Remark\" varchar(500), \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"SysModules\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"ModuleCode\" varchar(50) NOT NULL DEFAULT '', \"NetworkID\" text, \"SolutionCode\" text, \"ModuleName\" varchar(250) NOT NULL DEFAULT '', \"Description\" text, \"QtyInvoice\" integer NOT NULL DEFAULT 0, \"ValCapacity\" integer NOT NULL DEFAULT 0, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text, \"ss_SolutionCode\" text, \"ss_SolutionName\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"SysObjects\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"ObjectCode\" varchar(100) NOT NULL DEFAULT '', \"ObjectName\" varchar(250) NOT NULL DEFAULT '', \"ServiceCode\" text, \"ObjectType\" varchar(30) NOT NULL DEFAULT 'MENU', \"FlagExecModal\" varchar(5) NOT NULL DEFAULT '0', \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"SysAccesses\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"GroupCode\" varchar(50) NOT NULL DEFAULT '', \"ObjectCode\" varchar(100) NOT NULL DEFAULT '', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            // ── Wave 7: 24 bảng (8 cụm) ─────────────────────────────────────────────────
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstCustomerGroups\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" text, \"CustomerGrpCode\" varchar(50) NOT NULL DEFAULT '', \"NetworkID\" text, \"CustomerGrpCodeParent\" text, \"CustomerGrpBUCode\" text, \"CustomerGrpBUPattern\" text, \"CustomerGrpLevel\" text, \"CustomerGrpName\" varchar(250) NOT NULL DEFAULT '', \"CustomerGrpDesc\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstCustomerSources\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" text, \"CustomerSourceCode\" varchar(50) NOT NULL DEFAULT '', \"NetworkID\" text, \"CustomerSourceCodeParent\" text, \"CustomerSourceBUCode\" text, \"CustomerSourceBUPattern\" text, \"CustomerSourceLevel\" text, \"CustomerSourceName\" varchar(250) NOT NULL DEFAULT '', \"CustomerSourceDesc\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text, \"SolutionCode\" text, \"FunctionActionType\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstCustomerTypes\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"CustomerType\" varchar(50) NOT NULL DEFAULT '', \"NetworkID\" text, \"CustomerTypeName\" varchar(250) NOT NULL DEFAULT '', \"CustomerTypeDesc\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text, \"SolutionCode\" text, \"FunctionActionType\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstProvinces\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"ProvinceCode\" varchar(50) NOT NULL DEFAULT '', \"ProvinceName\" varchar(250) NOT NULL DEFAULT '', \"PostCode\" text, \"CountryCode\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstDistricts\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"DistrictCode\" varchar(50) NOT NULL DEFAULT '', \"ProvinceCode\" varchar(50) NOT NULL DEFAULT '', \"DistrictName\" varchar(250) NOT NULL DEFAULT '', \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstWards\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"WardCode\" varchar(50) NOT NULL DEFAULT '', \"NetworkID\" text, \"ProvinceCode\" varchar(50) NOT NULL DEFAULT '', \"DistrictCode\" varchar(50) NOT NULL DEFAULT '', \"WardName\" varchar(250) NOT NULL DEFAULT '', \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstAreas\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" text, \"AreaCode\" varchar(50) NOT NULL DEFAULT '', \"NetworkID\" text, \"AreaCodeParent\" text, \"AreaBUCode\" text, \"AreaBUPattern\" text, \"AreaLevel\" text, \"AreaName\" varchar(250) NOT NULL DEFAULT '', \"AreaDesc\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstOrgs\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" varchar(50) NOT NULL DEFAULT '', \"NetworkID\" text, \"OrgParent\" text, \"OrgBUCode\" text, \"OrgBUPattern\" text, \"OrgLevel\" text, \"Remark\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text, \"MST\" text, \"mnnt_NNTFullName\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstNnts\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"MST\" varchar(50) NOT NULL DEFAULT '', \"NNTFullName\" varchar(250) NOT NULL DEFAULT '', \"NNTShortName\" text, \"NetworkID\" text, \"MSTParent\" text, \"MSTBUCode\" text, \"MSTBUPattern\" text, \"MSTLevel\" text, \"ProvinceCode\" text, \"DistrictCode\" text, \"NNTType\" text, \"DLCode\" text, \"NNTAddress\" text, \"NNTMobile\" text, \"NNTPhone\" text, \"NNTFax\" text, \"PresentBy\" text, \"BusinessRegNo\" text, \"NNTPosition\" text, \"PresentIDNo\" text, \"PresentIDType\" text, \"GovTaxID\" text, \"ContactName\" text, \"ContactPhone\" text, \"ContactEmail\" text, \"Website\" text, \"BizType\" text, \"BizFieldCode\" text, \"BizSizeCode\" text, \"CANumber\" text, \"CAOrg\" text, \"CAEffDTimeUTCStart\" text, \"CAEffDTimeUTCEnd\" text, \"PackageCode\" text, \"AccNo\" text, \"AccHolder\" text, \"BankName\" text, \"CreatedDate\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"TCTStatus\" text, \"RegisterStatus\" text, \"Remark\" text, \"SrcOrgID\" text, \"DealerType\" text)",
            "ALTER TABLE minicskh.\"MstNnts\" ADD COLUMN IF NOT EXISTS \"PresentIDNo\" text",
            "ALTER TABLE minicskh.\"MstNnts\" ADD COLUMN IF NOT EXISTS \"PresentIDType\" text",
            "ALTER TABLE minicskh.\"MstNnts\" ADD COLUMN IF NOT EXISTS \"GovTaxID\" text",
            "ALTER TABLE minicskh.\"MstNnts\" ADD COLUMN IF NOT EXISTS \"CANumber\" text",
            "ALTER TABLE minicskh.\"MstNnts\" ADD COLUMN IF NOT EXISTS \"CAOrg\" text",
            "ALTER TABLE minicskh.\"MstNnts\" ADD COLUMN IF NOT EXISTS \"CAEffDTimeUTCStart\" text",
            "ALTER TABLE minicskh.\"MstNnts\" ADD COLUMN IF NOT EXISTS \"CAEffDTimeUTCEnd\" text",
            "ALTER TABLE minicskh.\"MstNnts\" ADD COLUMN IF NOT EXISTS \"PackageCode\" text",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstNntTypes\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"NNTType\" varchar(50) NOT NULL DEFAULT '', \"NNTTypeName\" varchar(250) NOT NULL DEFAULT '', \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"CpnCampaignAgents\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"CampaignCode\" varchar(50) NOT NULL DEFAULT '', \"SrcOrgID\" text, \"AgentCode\" varchar(100) NOT NULL DEFAULT '', \"AgentName\" text, \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"CpnCampaignCustomerCallHists\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"CallOutDTimeUTC\" text NOT NULL DEFAULT '', \"SrcOrgID\" text, \"AgentCode\" varchar(100) NOT NULL DEFAULT '', \"CustomerPhoneNo\" varchar(50) NOT NULL DEFAULT '', \"CampaignCode\" varchar(50) NOT NULL DEFAULT '', \"NetworkID\" text, \"RecordFileName\" text, \"RecordFilePath\" text, \"CallTime\" integer NOT NULL DEFAULT 0, \"CampaignCustomerCallStatus\" varchar(30) NOT NULL DEFAULT 'PENDING', \"CustomerFeedBack\" text, \"CustomerCallJsonInfo\" text, \"Remark\" text, \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"KbCategories\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"CategoryCode\" varchar(50) NOT NULL DEFAULT '', \"SrcOrgID\" text, \"CategoryParentCode\" text, \"NetworkID\" text, \"CategoryName\" varchar(250) NOT NULL DEFAULT '', \"CategoryDesc\" text, \"Slug\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"CreateDTimeUTC\" text, \"CreateBy\" text, \"LogLUDTimeUTC\" text, \"LogLUBy\" text, \"CateShareType\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"KbPostCategories\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"PostCode\" varchar(50) NOT NULL DEFAULT '', \"SrcOrgID\" text, \"CategoryCode\" varchar(50) NOT NULL DEFAULT '', \"NetworkID\" text, \"LogLUDTimeUTC\" text, \"LogLUBy\" text, \"kbc_CategoryName\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"KbPostShareTypes\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"PostCode\" varchar(50) NOT NULL DEFAULT '', \"SrcOrgID\" text, \"CateShareType\" varchar(50) NOT NULL DEFAULT 'PUBLIC', \"NetworkID\" text, \"Remark\" text, \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstPartnerTypes\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"PartnerType\" varchar(50) NOT NULL DEFAULT '', \"NetworkID\" text, \"PartnerTypeName\" varchar(250) NOT NULL DEFAULT '', \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstBrands\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" text, \"BrandCode\" varchar(50) NOT NULL DEFAULT '', \"NetworkID\" text, \"BrandName\" varchar(250) NOT NULL DEFAULT '', \"NetworkBrandCode\" text, \"Remark\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstDealers\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"DLCode\" varchar(50) NOT NULL DEFAULT '', \"DLCodeParent\" text, \"NetworkID\" text, \"DLBUCode\" text, \"DLBUPattern\" text, \"DLLevel\" text, \"ProvinceCode\" varchar(50), \"DLName\" varchar(250) NOT NULL DEFAULT '', \"DLType\" text, \"DLAddress\" text, \"DLPresentBy\" text, \"DLGovIDNumber\" text, \"DLEmail\" text, \"DLPhoneNo\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"FlagRoot\" text, \"InvCode\" text, \"PMType\" text, \"Remark\" text, \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"StSurveyForms\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"FrmSurveyCode\" varchar(50) NOT NULL DEFAULT '', \"SrcOrgID\" text, \"NetworkID\" text, \"FrmSurveyName\" varchar(250) NOT NULL DEFAULT '', \"FrmSurveyDesc\" text, \"Remark\" text, \"CreateDTimeUTC\" text, \"CreateBy\" text, \"LUDTimeUTC\" text, \"LUBy\" text, \"DTimeUsed\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"ConfigSurveyFormEts\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" text, \"FrmSurveyCode\" varchar(50) NOT NULL DEFAULT '', \"NetworkID\" text, \"FrmSurveyName\" text, \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"SvCallSurveys\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SurveyCode\" varchar(50) NOT NULL DEFAULT '', \"SurveyName\" varchar(250) NOT NULL DEFAULT '', \"CallId\" text, \"OrgIDCreate\" text, \"AgentCodeCreate\" text, \"ETScrTplCodeSys\" text, \"OrgIDSurvey\" text, \"AgentCodeSurvey\" varchar(100) NOT NULL DEFAULT '', \"AgentNameSurvey\" text, \"SurveyDate\" text, \"JsonSurveyInfo\" text, \"CreateDTimeUTC\" text, \"CreateBy\" text, \"SurveyDTimeUTC\" text, \"SurveyBy\" text, \"SurveyStatus\" varchar(30) NOT NULL DEFAULT 'PENDING', \"cc_StartDTime\" text, \"cc_RecFilePath\" text, \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"EtMetaScreenTemplates\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" text, \"ETScrTplCodeSys\" varchar(50) NOT NULL DEFAULT '', \"NetworkID\" text, \"ScrTplCode\" varchar(50) NOT NULL DEFAULT '', \"ScrTplName\" varchar(250) NOT NULL DEFAULT '', \"FlagDefault\" boolean NOT NULL DEFAULT false, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"CreateDTimeUTC\" text, \"CreateBy\" text, \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"EtMetaColGroups\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" text, \"ETScrTplCodeSys\" varchar(50) NOT NULL DEFAULT '', \"NetworkID\" text, \"TicketColGrpCode\" varchar(50) NOT NULL DEFAULT '', \"ColGrpName\" text NOT NULL DEFAULT '', \"OrderIdx\" integer NOT NULL DEFAULT 0, \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"EtMetaColGroupSpecs\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" text, \"ETScrTplCodeSys\" varchar(50) NOT NULL DEFAULT '', \"TicketColGrpCode\" varchar(50) NOT NULL DEFAULT '', \"TicketColCfgCodeSys\" varchar(50) NOT NULL DEFAULT '', \"NetworkID\" text, \"ColOperatorType\" text, \"OrderIdx\" integer NOT NULL DEFAULT 0, \"ColWidth\" integer NOT NULL DEFAULT 6, \"JsonRenderParams\" text, \"JsonListOption\" text, \"FlagIsNotNull\" boolean NOT NULL DEFAULT false, \"FlagIsCheckDuplicate\" boolean NOT NULL DEFAULT false, \"FlagIsQuery\" boolean NOT NULL DEFAULT false, \"ColCode\" text, \"ColCaption\" text, \"ColDataType\" text, \"FlagIsColDynamic\" boolean NOT NULL DEFAULT false, \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            // ── Wave 8: 26 bảng (8 cụm) ─────────────────────────────────────────────────
            "CREATE TABLE IF NOT EXISTS minicskh.\"CallCalls\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"CallId\" varchar(80) NOT NULL DEFAULT '', \"NetworkID\" text, \"SrcOrgID\" text, \"CustomerCodeSys\" text, \"CallType\" text, \"ExtId\" text, \"AgentUserId\" text, \"RemoteNumber\" text, \"State\" text, \"FromExtId\" text, \"ToExtId\" text, \"FromNumber\" text, \"ToNumber\" text, \"HoldTime\" integer NOT NULL DEFAULT 0, \"RingTime\" integer NOT NULL DEFAULT 0, \"WaitTime\" integer NOT NULL DEFAULT 0, \"TalkTime\" integer NOT NULL DEFAULT 0, \"TalkDTime\" text, \"StartDTime\" text, \"EndReason\" text, \"RecFilePath\" text, \"RecFilePathFull\" text, \"FromUserId\" text, \"FromUserCode\" text, \"ToUserId\" text, \"ToUserCode\" text, \"CreateDTimeUTC\" text, \"CreateBy\" text, \"LUDTimeUTC\" text, \"LUBy\" text, \"LogLUDTimeUTC\" text, \"LogLUBy\" text, \"Json_Call_CallBizRef\" text, \"sut_UserCode\" text, \"sut_UserName\" text, \"suf_UserCode\" text, \"suf_UserName\" text, \"suag_UserCode\" text, \"suag_UserName\" text, \"CustomerName\" text, \"AudioId\" text, \"AudioName\" text, \"TalkTimeToMinutes\" numeric(18,2) NOT NULL DEFAULT 0, \"AudioAnalysisStatus\" text, \"QueueNumber\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"CallCallBizRefs\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"CallId\" varchar(80) NOT NULL DEFAULT '', \"BizRefCode\" varchar(80) NOT NULL DEFAULT '', \"BizType\" varchar(40) NOT NULL DEFAULT '', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"CcQueues\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"QueueId\" bigint NOT NULL DEFAULT 0, \"SrcOrgID\" bigint NOT NULL DEFAULT 0, \"NetworkID\" text, \"Alias\" varchar(150) NOT NULL DEFAULT '', \"Description\" text, \"JoinEmpty\" boolean NOT NULL DEFAULT false, \"FailOverDest\" text, \"CalloutNumber\" text, \"TotalTimeout\" integer NOT NULL DEFAULT 60, \"AgentTimeout\" integer NOT NULL DEFAULT 20, \"Strategy\" varchar(50), \"AudioMOH\" text, \"AudioBusy\" text, \"WebhookUrl\" text, \"AgentPriorityDays\" integer NOT NULL DEFAULT 0, \"InWorkPriorityLevel\" integer NOT NULL DEFAULT 0, \"IsActive\" boolean NOT NULL DEFAULT true, \"IsPublic\" boolean NOT NULL DEFAULT false, \"CreatedTime\" timestamp NOT NULL DEFAULT now(), \"UpdatedTime\" timestamp NOT NULL DEFAULT now())",
            "CREATE TABLE IF NOT EXISTS minicskh.\"EtTicketOrgs\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"TicketID\" varchar(50) NOT NULL DEFAULT '', \"SrcOrgID\" varchar(50) NOT NULL DEFAULT '', \"NNTFullName\" text, \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"EtTicketOrgFollows\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"TicketID\" varchar(50) NOT NULL DEFAULT '', \"SrcOrgID\" varchar(50) NOT NULL DEFAULT '', \"NNTFullName\" text, \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"EtTicketTalkTimes\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"TicketID\" varchar(50) NOT NULL DEFAULT '', \"TalkTime\" integer NOT NULL DEFAULT 0, \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"EtTicketMessageCalls\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"TicketID\" varchar(50) NOT NULL DEFAULT '', \"CallID\" varchar(80) NOT NULL DEFAULT '', \"CallType\" text, \"State\" text, \"FromNumber\" text, \"ToNumber\" text, \"TalkTime\" integer NOT NULL DEFAULT 0, \"TalkDTime\" text, \"TalkLocalDTimeFrom\" text, \"TalkLocalDTimeTo\" text, \"AgentName\" text, \"RecFilePath\" text, \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"EtDynamicColumns\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"TicketID\" varchar(50) NOT NULL DEFAULT '', \"TicketColCfgCodeSys\" varchar(50) NOT NULL DEFAULT '', \"ColValue\" text, \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"EtMetaColumnDataTypes\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"ColDataType\" varchar(50) NOT NULL DEFAULT '', \"NetworkID\" text, \"ColDataTypeDesc\" text NOT NULL DEFAULT '', \"SqlDataType\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"EtMetaColumnOperatorTypes\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"ColOperatorType\" varchar(50) NOT NULL DEFAULT '', \"NetworkID\" text, \"ColOperatorTypeDesc\" text NOT NULL DEFAULT '', \"SqlOperatorType\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"EtOptionValues\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"TicketColCfgCodeSys\" varchar(50) NOT NULL DEFAULT '', \"Key\" varchar(80) NOT NULL DEFAULT '', \"Value\" text NOT NULL DEFAULT '', \"OrderIdx\" integer NOT NULL DEFAULT 0)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"EmailBatchSendEmails\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"BatchCode\" varchar(50) NOT NULL DEFAULT '', \"Subject\" varchar(300) NOT NULL DEFAULT '', \"BodyText\" text, \"BodyHTML\" text, \"Status\" varchar(30) NOT NULL DEFAULT 'PENDING', \"CreateDTimeUTC\" text, \"CreateBy\" text, \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"EmailBatchSendEmailTos\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"BatchCode\" varchar(50) NOT NULL DEFAULT '', \"EmailCode\" varchar(150) NOT NULL DEFAULT '', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"EmailBatchSendEmailBccs\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"BatchCode\" varchar(50) NOT NULL DEFAULT '', \"EmailCode\" varchar(150) NOT NULL DEFAULT '', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"HstKbPosts\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"HstPostNo\" varchar(50) NOT NULL DEFAULT '', \"PostCode\" varchar(50) NOT NULL DEFAULT '', \"SrcOrgID\" text, \"NetworkID\" text, \"Title\" varchar(300) NOT NULL DEFAULT '', \"Detail\" text, \"DetailText\" text, \"Synopsis\" text, \"PostStatus\" text, \"ShareType\" text, \"FlagEdit\" boolean NOT NULL DEFAULT false, \"FlagShare\" boolean NOT NULL DEFAULT false, \"TotalView\" integer NOT NULL DEFAULT 0, \"LastViewDTimeUTC\" text, \"CreateDTimeUTC\" text, \"CreateBy\" text, \"su_UserName\" text, \"LogLUDTimeUTC\" text, \"LogLUBy\" text, \"kbc_CategoryCode\" text, \"kbc_CategoryName\" text, \"EffectiveDateFrom\" text, \"EffectiveDateTo\" text, \"PublishDTime\" text, \"HstActionType\" text, \"HstDTimeUTC\" text, \"HstBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"HstKbPostCategories\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"HstPostNo\" varchar(50) NOT NULL DEFAULT '', \"CategoryCode\" varchar(50) NOT NULL DEFAULT '', \"PostCode\" varchar(50) NOT NULL DEFAULT '', \"SrcOrgID\" text, \"NetworkID\" text, \"LogLUDTimeUTC\" text, \"LogLUBy\" text, \"kbc_CategoryName\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"HstKbPostTags\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"HstPostNo\" varchar(50) NOT NULL DEFAULT '', \"TagID\" varchar(50) NOT NULL DEFAULT '', \"PostCode\" varchar(50) NOT NULL DEFAULT '', \"SrcOrgID\" text, \"NetworkID\" text, \"LogLUDTimeUTC\" text, \"LogLUBy\" text, \"mt_TagName\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"InosOrgLicenses\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"LicenseCode\" varchar(50) NOT NULL DEFAULT '', \"SrcOrgID\" varchar(50) NOT NULL DEFAULT '', \"PackageId\" varchar(50) NOT NULL DEFAULT '', \"PackageName\" text, \"StartDate\" timestamp NOT NULL DEFAULT now(), \"EndDate\" timestamp NOT NULL DEFAULT now(), \"Status\" integer NOT NULL DEFAULT 1, \"OrderStatus\" integer NOT NULL DEFAULT 10, \"OrderType\" integer NOT NULL DEFAULT 1, \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"InvoiceLicenseCreHists\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" varchar(50) NOT NULL DEFAULT '', \"PackageId\" varchar(50) NOT NULL DEFAULT '', \"LicStatus\" text NOT NULL DEFAULT 'Active', \"StartDate\" text, \"EndDate\" text, \"osip_PackageId\" text, \"osip_PackageName\" text, \"osip_Price\" numeric(18,2) NOT NULL DEFAULT 0, \"osip_Subscription\" text, \"ModuleQtyInvoice\" integer NOT NULL DEFAULT 0, \"OrderStatus\" integer NOT NULL DEFAULT 10, \"OrderType\" integer NOT NULL DEFAULT 1, \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"CpnSurveyTicketCustomFields\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"CpnSvTicketCode\" varchar(50) NOT NULL DEFAULT '', \"ColCode\" varchar(50) NOT NULL DEFAULT '', \"NetworkID\" text, \"ColDataType\" text, \"ColCaption\" text NOT NULL DEFAULT '', \"JsonListOption\" text, \"OrderIdx\" integer NOT NULL DEFAULT 0, \"FlagIsColDynamic\" boolean NOT NULL DEFAULT true, \"FlagIsNotNull\" boolean NOT NULL DEFAULT false, \"FlagActive\" boolean NOT NULL DEFAULT true, \"DTimeUsed\" text, \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"CpnSurveyTicketETAttachFiles\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"CpnSvTicketCode\" varchar(50) NOT NULL DEFAULT '', \"Idx\" integer NOT NULL DEFAULT 0, \"NetworkID\" text, \"SrcOrgID\" text, \"FileName\" varchar(250) NOT NULL DEFAULT '', \"FilePath\" text NOT NULL DEFAULT '', \"FileType\" text, \"FileSize\" bigint NOT NULL DEFAULT 0, \"FileMD5Hash\" text, \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"BizAttachFiles\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"FileName\" varchar(250) NOT NULL DEFAULT '', \"FileMD5Hash\" varchar(100) NOT NULL DEFAULT '', \"FilePath\" text NOT NULL DEFAULT '', \"UploadDTime\" text, \"BizAttachType\" varchar(40) NOT NULL DEFAULT 'ATTICKET', \"BizAttachCode\" varchar(80) NOT NULL DEFAULT '', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"FileSvFiles\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"FileId\" varchar(80) NOT NULL DEFAULT '', \"NodeID\" text, \"NetworkID\" text, \"SolutionCode\" text, \"FileUrlLocal\" text, \"FileUrlFS\" text, \"FileFullName\" varchar(250) NOT NULL DEFAULT '', \"FileType\" varchar(80) NOT NULL DEFAULT '', \"FileSize\" bigint NOT NULL DEFAULT 0, \"FileContent\" text, \"RefNo\" text, \"RefType\" text, \"FileIdDelete\" text, \"CreateDTimeUTC\" text, \"CreateBy\" text, \"LUDTimeUTC\" text, \"LUBy\" text, \"UpdDTimeUTC\" text, \"UpdBy\" text, \"DeleteDTimeUTC\" text, \"DeleteBy\" text, \"FlagIsDeleted\" boolean NOT NULL DEFAULT false, \"FlagIsRecycle\" boolean NOT NULL DEFAULT false, \"LogLUDTimeUTC\" text, \"LogLUBy\" text, \"FileUrl\" text, \"Idx\" integer NOT NULL DEFAULT 0, \"FileMD5Hash\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MapUserInNotifyTypes\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"UserCode\" varchar(100) NOT NULL DEFAULT '', \"NotifyType\" varchar(80) NOT NULL DEFAULT '', \"FlagNotify\" boolean NOT NULL DEFAULT true, \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MapBizColCustomerCols\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"BizType\" varchar(50) NOT NULL DEFAULT '', \"BizCol\" varchar(80) NOT NULL DEFAULT '', \"SrcOrgID\" text, \"ColCodeSys\" varchar(80) NOT NULL DEFAULT '', \"NetworkID\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text, \"mbt_BizType\" text, \"mbt_BizTypeName\" text, \"mbc_BizType\" text, \"mbc_BizCol\" text, \"mbc_BizColType\" text, \"mbc_BizColName\" text, \"mdmc_OrgID\" text, \"mdmc_ColCodeSys\" text, \"mdmc_ColCaption\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MapNetworkSysOutSides\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"NetworkID\" varchar(50) NOT NULL DEFAULT '', \"SysOSCode\" varchar(80) NOT NULL DEFAULT '', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            // ── Wave 9: 32 bảng (8 cụm) ─────────────────────────────────────────────────
            "CREATE TABLE IF NOT EXISTS minicskh.\"CarCars\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"PlateNoSys\" varchar(80) NOT NULL DEFAULT '', \"SrcOrgID\" varchar(50), \"PlateNo\" varchar(50) NOT NULL DEFAULT '', \"VIN\" varchar(80), \"ColorCode\" text, \"ColorName\" text, \"BrandCode\" text, \"ProductGrpCode\" text, \"ProductGrpName\" text, \"ProductCode\" text, \"ProductName\" text, \"WarrantyDate\" text, \"EngineNo\" text, \"Remark\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"FlagPlateNo\" text, \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstCustomerV20s\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" varchar(50), \"CustomerCodeSys\" varchar(60) NOT NULL DEFAULT '', \"NetworkID\" text, \"CustomerCode\" varchar(60) NOT NULL DEFAULT '', \"CustomerType\" text, \"CustomerGrpCode\" text, \"CustomerSourceCode\" text, \"CustomerName\" varchar(250) NOT NULL DEFAULT '', \"CustomerNameEN\" text, \"CustomerGender\" text, \"CustomerPhoneNo\" text, \"CustomerMobilePhone\" text, \"ProvinceCode\" text, \"DistrictCode\" text, \"WardCode\" text, \"AreaCode\" text, \"CustomerAvatarName\" text, \"CustomerAvatarSpec\" text, \"FlagCustomerAvatarPath\" text, \"CustomerAvatarPath\" text, \"CustomerAddress\" text, \"CustomerEmail\" text, \"CustomerDateOfBirth\" text, \"GovIDType\" text, \"GovIDCardNo\" text, \"GovIDCardDate\" text, \"GovIDCardPlace\" text, \"TaxCode\" text, \"BankCode\" text, \"BankName\" text, \"BankAccountNo\" text, \"RepresentName\" text, \"RepresentPosition\" text, \"UserCodeOwner\" text, \"ContactName\" text, \"ContactPhone\" text, \"ContactEmail\" text, \"Fax\" text, \"Facebook\" text, \"InvoiceCustomerName\" text, \"InvoiceCustomerAddress\" text, \"InvoiceOrgName\" text, \"InvoiceEmailSend\" text, \"MST\" text, \"ListOfCustDynamicFieldValue\" text, \"FlagDealer\" text, \"FlagSupplier\" text, \"FlagEndUser\" text, \"FlagShipper\" text, \"FlagBank\" text, \"FlagInsurrance\" text, \"CreateDTimeUTC\" text, \"CreateBy\" text, \"LUDTimeUTC\" text, \"LUBy\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"Remark\" text, \"Coordinates\" text, \"LogLUDTimeUTC\" text, \"LogLUBy\" text, \"Org_NNTFullName\" text, \"Network_NNTFullName\" text, \"mct_CustomerTypeName\" text, \"mcg_CustomerGrpName\" text, \"mcs_CustomerSourceName\" text, \"mp_ProvinceName\" text, \"md_DistrictName\" text, \"mw_WardName\" text, \"ma_AreaName\" text, \"mg_GovIDTypeName\" text, \"SolutionCode\" text, \"FunctionActionType\" text, \"CodeGuid\" text, \"GLN\" text, \"CustomerSourceNameActual\" text, \"OrgIDCTMInvoice\" text, \"CTMCodeSysInvoice\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"CustomerInCustomerV20s\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" varchar(50), \"CustomerCodeSysPerson\" varchar(60) NOT NULL DEFAULT '', \"CustomerCodeSysOrg\" varchar(60) NOT NULL DEFAULT '', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstSvInosOrgInvites\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"AutoId\" bigint NOT NULL DEFAULT 0, \"MST\" varchar(50) NOT NULL DEFAULT '', \"UUID\" text, \"UserId\" text, \"SrcOrgID\" varchar(50), \"Email\" varchar(150) NOT NULL DEFAULT '', \"OrgAdmin\" boolean NOT NULL DEFAULT false, \"Active\" boolean NOT NULL DEFAULT true, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstSvInosOrgUsers\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"MST\" varchar(50) NOT NULL DEFAULT '', \"UserId\" varchar(80) NOT NULL DEFAULT '', \"SrcOrgID\" varchar(50), \"Name\" text, \"Email\" varchar(150) NOT NULL DEFAULT '', \"Status\" text, \"Role\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstSvInosPackages\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"MST\" varchar(50) NOT NULL DEFAULT '', \"PackageId\" varchar(60) NOT NULL DEFAULT '', \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstSvInosUsers\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"MST\" varchar(50), \"Email\" varchar(150) NOT NULL DEFAULT '', \"Name\" varchar(200) NOT NULL DEFAULT '', \"Password\" text, \"Language\" text, \"TimeZone\" integer NOT NULL DEFAULT 7, \"UUID\" text, \"InosUserId\" varchar(80), \"FlagEmailActivate\" text NOT NULL DEFAULT '1', \"FlagAdmin\" text NOT NULL DEFAULT '0', \"FlagEmailSend\" text NOT NULL DEFAULT '0', \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstSvMstNetworks\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"NetworkID\" varchar(50) NOT NULL DEFAULT '', \"NetworkName\" varchar(250) NOT NULL DEFAULT '', \"GroupNetworkID\" text, \"CoreAddr\" text, \"PingAddr\" text, \"XSysAddr\" text, \"WSUrlAddr\" text, \"DBUrlAddr\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text, \"MST\" varchar(50), \"OrgIDSln\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstCustomerContacts\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" varchar(50), \"CustomerCodeSys\" varchar(60) NOT NULL DEFAULT '', \"CustomerCodeSysContact\" varchar(60) NOT NULL DEFAULT '', \"NetworkID\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text, \"mcc_CustomerCodeSys\" text, \"mcc_CustomerCode\" text, \"mcc_CustomerName\" text, \"mcc_CustomerNameEN\" text, \"mcc_CustomerAvatarName\" text, \"mcc_CustomerAvatarPath\" text, \"mcc_JsonCustomerInfo\" text, \"mcc_CustomerPhoneJson\" text, \"mcc_CustomerEmailJson\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstCustomerHists\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"AutoId\" bigint NOT NULL DEFAULT 0, \"SrcOrgID\" varchar(50), \"CustomerCodeSys\" varchar(60) NOT NULL DEFAULT '', \"NetworkID\" text, \"JsonCustomerInfoHist\" text, \"LUDTimeUTC\" text, \"LUBy\" text, \"LUByName\" text, \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstCustomerInAreas\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"CustomerCodeSys\" varchar(60) NOT NULL DEFAULT '', \"SrcOrgID\" varchar(50), \"AreaCode\" varchar(50) NOT NULL DEFAULT '', \"NetworkID\" text, \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstCustomerInCustomerGroups\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"CustomerGrpCode\" varchar(50) NOT NULL DEFAULT '', \"CustomerCodeSys\" varchar(60) NOT NULL DEFAULT '', \"SrcOrgID\" varchar(50), \"NetworkID\" text, \"LogLUDTimeUTC\" text, \"LogLUBy\" text, \"mc_CustomerCodeSys\" text, \"mc_CustomerCode\" text, \"mc_CustomerName\" text, \"mcg_CustomerGrpCode\" text, \"mcg_CustomerGrpName\" text, \"mcg_FlagActive\" text, \"SolutionCode\" text, \"FunctionActionType\" text, \"CodeGuid\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstCustomerInPartnerTypes\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"CustomerCodeSys\" varchar(60) NOT NULL DEFAULT '', \"SrcOrgID\" varchar(50), \"PartnerType\" varchar(50) NOT NULL DEFAULT '', \"NetworkID\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text, \"mc_CustomerCodeSys\" text, \"mc_CustomerCode\" text, \"mc_CustomerName\" text, \"mpt_PartnerType\" text, \"mpt_PartnerTypeName\" text, \"mpt_FlagActive\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstChannelCalls\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" varchar(50) NOT NULL DEFAULT '', \"FlagIsCreateETIncoming\" boolean NOT NULL DEFAULT false, \"FlagCreETByCancelCall\" boolean NOT NULL DEFAULT false, \"FlagCreETByRejectCall\" boolean NOT NULL DEFAULT false, \"FlagCreETByCallOut\" boolean NOT NULL DEFAULT false, \"FlagCreETByInternalIn\" boolean NOT NULL DEFAULT false, \"FlagCreETByInternalOut\" boolean NOT NULL DEFAULT false, \"FlagCreSVByCallIn\" boolean NOT NULL DEFAULT false, \"FlagCreSVByCallOut\" boolean NOT NULL DEFAULT false, \"FlagCreSVByCancelCall\" boolean NOT NULL DEFAULT false, \"FlagCreSVByRejectCall\" boolean NOT NULL DEFAULT false, \"FlagCreSVByInternalIn\" boolean NOT NULL DEFAULT false, \"FlagCreSVByInternalOut\" boolean NOT NULL DEFAULT false, \"FlagCreSVByCreditFundFrom\" boolean NOT NULL DEFAULT false, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstChannelTypes\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"ChannelType\" varchar(50) NOT NULL DEFAULT '', \"ChannelTypeName\" varchar(200) NOT NULL DEFAULT '', \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstColumnConfigs\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"AutoId\" bigint NOT NULL DEFAULT 0, \"SrcOrgID\" varchar(50), \"NetworkID\" text, \"ColumnConfigGrpCode\" text, \"TableName\" varchar(80) NOT NULL DEFAULT '', \"ColumnName\" varchar(80) NOT NULL DEFAULT '', \"ColumnFormat\" text, \"ColumnDesc\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MdMetaColGroupSpecs\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" varchar(50), \"ColGrpCodeSys\" varchar(60) NOT NULL DEFAULT '', \"ColCodeSys\" varchar(60) NOT NULL DEFAULT '', \"NetworkID\" text, \"ColOperatorType\" text, \"OrderIdx\" integer NOT NULL DEFAULT 0, \"JsonRenderParams\" text, \"JsonListOption\" text, \"FlagIsNotNull\" boolean NOT NULL DEFAULT false, \"FlagIsCheckDuplicate\" boolean NOT NULL DEFAULT false, \"FlagIsQuery\" boolean NOT NULL DEFAULT false, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text, \"ColCode\" text, \"ColCaption\" text, \"ColDataType\" text, \"FlagIsColDynamic\" boolean NOT NULL DEFAULT false, \"SqlOperatorType\" text, \"mdmc_JsonListOption\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstSlaCustomerGroupCns\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"CustomerGrpCode\" varchar(50) NOT NULL DEFAULT '', \"SLAID\" varchar(50) NOT NULL DEFAULT '', \"SrcOrgID\" varchar(50), \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstSlaTicketCustomTypes\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SLAID\" varchar(50) NOT NULL DEFAULT '', \"SrcOrgID\" varchar(50), \"TicketCustomType\" varchar(50) NOT NULL DEFAULT '', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstSpecCustomFields\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SpecCustomFieldCode\" varchar(60) NOT NULL DEFAULT '', \"SrcOrgID\" varchar(50), \"NetworkID\" text, \"SpecCustomFieldName\" varchar(200) NOT NULL DEFAULT '', \"DBPhysicalType\" text, \"Remark\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstSpecUnits\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" varchar(50), \"SpecCode\" varchar(60) NOT NULL DEFAULT '', \"UnitCode\" varchar(50) NOT NULL DEFAULT '', \"NetworkID\" text, \"StandardUnitCode\" text, \"SpecUnitDesc\" text, \"Qty\" numeric(18,4) NOT NULL DEFAULT 1, \"Length\" numeric(18,4) NOT NULL DEFAULT 0, \"Width\" numeric(18,4) NOT NULL DEFAULT 0, \"Height\" numeric(18,4) NOT NULL DEFAULT 0, \"Volume\" numeric(18,4) NOT NULL DEFAULT 0, \"Weight\" numeric(18,4) NOT NULL DEFAULT 0, \"Remark\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstSubmissionFormMessages\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SubFormCode\" varchar(60) NOT NULL DEFAULT '', \"Message\" text NOT NULL DEFAULT '', \"SubTitle\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text, \"SubTitleSend\" text, \"MessageSend\" text, \"EmailFrom\" text, \"EmailTo\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstSubmissionFormZnses\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SubFormCode\" varchar(60) NOT NULL DEFAULT '', \"ParamSFCodeZNS\" varchar(80) NOT NULL DEFAULT '', \"SourceDataType\" text, \"ParamSFCode\" text, \"ParamValue\" text, \"ParamSFName\" text, \"ParamSFType\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstOas\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"OAID\" varchar(80) NOT NULL DEFAULT '', \"OAName\" varchar(200) NOT NULL DEFAULT '', \"OAAvatar\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstManageNotifies\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"UserCode\" varchar(100) NOT NULL DEFAULT '', \"UserName\" varchar(200) NOT NULL DEFAULT '', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstCurrencyExes\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"CurrencyCode\" varchar(20) NOT NULL DEFAULT '', \"NetworkID\" text, \"CurrencyName\" varchar(150) NOT NULL DEFAULT '', \"BaseCurrencyCode\" varchar(20) NOT NULL DEFAULT 'VND', \"BuyRate\" numeric(18,4) NOT NULL DEFAULT 0, \"SellRate\" numeric(18,4) NOT NULL DEFAULT 0, \"UpdatedTime\" text, \"InterEx\" numeric(18,4) NOT NULL DEFAULT 0, \"Remark\" text, \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstFunds\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"FundCode\" varchar(60) NOT NULL DEFAULT '', \"OrganCode\" varchar(60), \"FundName\" varchar(200) NOT NULL DEFAULT '', \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstGovIdTypes\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"GovIDType\" varchar(50) NOT NULL DEFAULT '', \"NetworkID\" text, \"GovIDTypeName\" varchar(200) NOT NULL DEFAULT '', \"Remark\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstBulletinTypes\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"BulletinType\" varchar(50) NOT NULL DEFAULT '', \"BulletinTypeName\" varchar(200) NOT NULL DEFAULT '', \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstCateShareTypes\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"CateShareType\" varchar(50) NOT NULL DEFAULT '', \"CateShareTypeName\" varchar(200) NOT NULL DEFAULT '', \"Remark\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"OrderIdx\" integer NOT NULL DEFAULT 0)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstAudioAnalysisTypeSearches\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"AudioAnalysisType\" varchar(60) NOT NULL DEFAULT '', \"ListAudioAnalysisType\" text, \"NetworkID\" text, \"SrcOrgID\" varchar(50), \"MST\" text, \"KeyWord\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"FromDate\" text, \"ToDate\" text, \"Ft_PageIndex\" integer NOT NULL DEFAULT 0, \"Ft_PageSize\" integer NOT NULL DEFAULT 20, \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstParamPrivates\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"ParamCode\" varchar(80) NOT NULL DEFAULT '', \"NetworkID\" varchar(50), \"ParamValue\" text, \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            // ── Wave 10: 56 bảng (8 cụm) ────────────────────────────────────────────────
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstVatRates\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"VATRateCode\" varchar(50) NOT NULL DEFAULT '', \"NetworkID\" text, \"VATRate\" numeric(18,4) NOT NULL DEFAULT 0, \"VATDesc\" text, \"Remark\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstPaymentTerms\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"PaymentTermCode\" varchar(50) NOT NULL DEFAULT '', \"SrcOrgID\" varchar(50), \"NetworkID\" text, \"PaymentTermName\" varchar(200) NOT NULL DEFAULT '', \"PTType\" text, \"PTDesc\" text, \"OwedDay\" integer NOT NULL DEFAULT 0, \"CreditLimit\" numeric(18,2) NOT NULL DEFAULT 0, \"DepositPercent\" numeric(18,4) NOT NULL DEFAULT 0, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"Remark\" text, \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"InosMstBizFields\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"BizFieldCode\" varchar(50) NOT NULL DEFAULT '', \"NetworkID\" text, \"BizFieldName\" varchar(200) NOT NULL DEFAULT '', \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstSysConfigs\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"NetworkID\" varchar(50) NOT NULL DEFAULT 'NW_DEFAULT', \"FlagCurrency\" text NOT NULL DEFAULT '0', \"FlagSupportUPDiffer\" text NOT NULL DEFAULT '0', \"FlagUPVAT\" text NOT NULL DEFAULT '0', \"FlagColmnConfig\" text NOT NULL DEFAULT '1', \"FlagOrderInvBalanceZero\" text NOT NULL DEFAULT '0', \"FlagInventoryIntergration\" text NOT NULL DEFAULT '0', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstCustomerDefaultTikets\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" varchar(50) NOT NULL DEFAULT '', \"CustomerCodeSys\" varchar(60) NOT NULL DEFAULT '', \"Remark\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstCustomerUserManagers\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" varchar(50), \"CustomerCodeSys\" varchar(60) NOT NULL DEFAULT '', \"UserCodeMng\" varchar(100) NOT NULL DEFAULT '', \"NetworkID\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"UserOwnerCustomers\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"UserCode\" varchar(100) NOT NULL DEFAULT '', \"SrcOrgID\" varchar(50), \"CustomerCodeSys\" varchar(60) NOT NULL DEFAULT '', \"NetworkID\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"UserOwnerCustomerV20s\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"UserCode\" varchar(100) NOT NULL DEFAULT '', \"SrcOrgID\" varchar(50), \"CustomerCodeSys\" varchar(60) NOT NULL DEFAULT '', \"NetworkID\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstCustomerZaloUserFollowers\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" varchar(50), \"CustomerCodeSys\" varchar(60) NOT NULL DEFAULT '', \"ZaloUserFollowerId\" varchar(80) NOT NULL DEFAULT '', \"NetworkID\" text, \"SolutionCode\" text, \"FlagDefault\" text NOT NULL DEFAULT '0', \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text, \"Avatar\" text, \"Display_Name\" text, \"Birth_Date\" text, \"User_Id_by_App\" text, \"User_Gender\" text, \"FlagIsFollow\" text NOT NULL DEFAULT '1')",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstCustomerSourceImages\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"AutoID\" bigint NOT NULL DEFAULT 0, \"Idx\" integer NOT NULL DEFAULT 0, \"SrcOrgID\" varchar(50), \"CustomerSourceCode\" varchar(50) NOT NULL DEFAULT '', \"NetworkID\" text, \"ImagePath\" text, \"ImageName\" text, \"ImageDesc\" text, \"FlagPrimaryImage\" text NOT NULL DEFAULT '0', \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text, \"ImageSpec\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstCustomerTypeImages\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"AutoID\" bigint NOT NULL DEFAULT 0, \"Idx\" integer NOT NULL DEFAULT 0, \"CustomerType\" varchar(50) NOT NULL DEFAULT '', \"NetworkID\" text, \"ImageSpec\" text, \"ImagePath\" text, \"ImageName\" text, \"ImageDesc\" text, \"FlagPrimaryImage\" text NOT NULL DEFAULT '0', \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstSvMstOas\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"OAID\" varchar(80) NOT NULL DEFAULT '', \"OAName\" varchar(200) NOT NULL DEFAULT '', \"NetworkID\" text, \"SrcOrgID\" varchar(50), \"CoreAddr\" text, \"PingAddr\" text, \"XSysAddr\" text, \"WSUrlAddr\" text, \"DBUrlAddr\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"ZaloAccounts\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"User_id\" varchar(80) NOT NULL DEFAULT '', \"User_id_by_app\" text, \"Avatar\" text, \"User_gender\" text, \"Display_name\" varchar(200) NOT NULL DEFAULT '', \"Birth_date\" text, \"Isfollow\" text NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"ZaloOaConfigs\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcZaloOaId\" bigint NOT NULL DEFAULT 0, \"SrcOrgID\" bigint NOT NULL DEFAULT 1, \"ZaloId\" varchar(80) NOT NULL DEFAULT '', \"AccessToken\" text, \"Name\" varchar(200) NOT NULL DEFAULT '', \"Image\" text, \"Detail\" text, \"IsActive\" boolean NOT NULL DEFAULT true)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"ZaloTemplateDtls\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"TemplateId\" varchar(80) NOT NULL DEFAULT '', \"TemplateName\" varchar(200) NOT NULL DEFAULT '', \"Status\" text NOT NULL DEFAULT 'ENABLE', \"ListParamsJson\" text, \"Timeout\" integer NOT NULL DEFAULT 0, \"PreviewUrl\" text, \"TemplateQuality\" text, \"TemplateTag\" text, \"Price\" numeric(18,2) NOT NULL DEFAULT 0, \"ApplyTemplateQuota\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstImagePrivateConfigs\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"NetworkID\" varchar(50) NOT NULL DEFAULT '', \"JsonListImage\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"OrgCallConfigs\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgCallId\" bigint NOT NULL DEFAULT 0, \"Name\" varchar(200) NOT NULL DEFAULT '', \"IsNetwork\" boolean NOT NULL DEFAULT false)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"SvImpSvImprvs\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SvImprvCodeSys\" varchar(60) NOT NULL DEFAULT '', \"NetworkID\" text, \"SrcOrgID\" varchar(50), \"SvImprvCode\" varchar(60) NOT NULL DEFAULT '', \"SvImprvItType\" text, \"SvImprvName\" varchar(200) NOT NULL DEFAULT '', \"CreateDTimeUTC\" text, \"CreateBy\" text, \"LUDTimeUTC\" text, \"LUBy\" text, \"DtimeUsed\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"Remark\" text, \"LogLUDTimeUTC\" text, \"LogLUBy\" text, \"msiitp_SvImprvItType\" text, \"msiitp_SvImprvItTypeName\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"SvImpSvImprvCallTalkTimes\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SvImprvCodeSys\" varchar(60) NOT NULL DEFAULT '', \"SvImprvItCode\" varchar(60) NOT NULL DEFAULT '', \"NetworkID\" text, \"TalkTimeMinValue\" integer NOT NULL DEFAULT 0, \"TalkTimeMaxValue\" integer NOT NULL DEFAULT 0, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text, \"TalkTimeMinValueToTime\" text, \"TalkTimeMaxValueToTime\" text, \"msii_SvImprvItCode\" text, \"msii_SvImprvItName\" text, \"msii_SvImprvItDesc\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"SvImpSvImprvHonorifics\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SvImprvCodeSys\" varchar(60) NOT NULL DEFAULT '', \"Idx\" integer NOT NULL DEFAULT 1, \"NetworkID\" text, \"WordDesc\" varchar(200) NOT NULL DEFAULT '', \"QtyStd\" integer NOT NULL DEFAULT 0, \"FlagIsRequire\" text NOT NULL DEFAULT '1', \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"SvImpAudioAnalysisDtls\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"AudioAnalysisCodeSys\" varchar(60) NOT NULL DEFAULT '', \"CallId\" varchar(80) NOT NULL DEFAULT '', \"NetworkID\" text, \"SrcOrgID\" varchar(50), \"CustomerCodeSys\" text, \"CallType\" text, \"ExtId\" text, \"RemoteNumber\" text, \"CustomerName\" text, \"AudioId\" text, \"AudioName\" text, \"TalkTime\" integer NOT NULL DEFAULT 0, \"TalkTimeToMinutes\" numeric(18,4) NOT NULL DEFAULT 0, \"AudioAnalysisStatus\" text, \"ProcessDTimeUTC\" text, \"ProcessBy\" text, \"AnalysisDTimeUTC\" text, \"AnalysisBy\" text, \"AnalysisError\" text, \"AnalysisResult\" text, \"AnalysisResultClient\" text, \"AudioAnalysisStatusDtl\" text, \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"PrdProductIds\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" varchar(50), \"ProductID\" varchar(80) NOT NULL DEFAULT '', \"SpecCode\" varchar(60) NOT NULL DEFAULT '', \"PrdCustomFieldCode\" text, \"ProductionDate\" text, \"LOTNo\" text, \"BuyDate\" text, \"SecretNo\" text, \"WarrantyStartDate\" text, \"WarrantyExpiredDate\" text, \"WarrantyDuration\" integer NOT NULL DEFAULT 0, \"RefNo1\" text, \"RefBiz1\" text, \"RefNo2\" text, \"RefBiz2\" text, \"RefNo3\" text, \"RefBiz3\" text, \"Buyer\" text, \"NetworkProductIDCode\" text, \"ProductIDStatus\" text NOT NULL DEFAULT 'ACTIVE', \"CustomField1\" text, \"CustomField2\" text, \"CustomField3\" text, \"CustomField4\" text, \"CustomField5\" text, \"LogLUDTimeUTC\" text, \"LogLUBy\" text, \"FlagExist\" text, \"ms_SpecCode\" text, \"ms_SpecName\" text, \"ms_SpecDesc\" text, \"ppidc_PrdCustomFieldCode\" text, \"ppidc_PrdCustomFieldName\" text, \"mm_ModelCode\" text, \"mb_BrandCode\" text, \"mb_BrandName\" text, \"msp_UnitCode\" text, \"msp_UnitName\" text, \"ms_CustomField1\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"PrdBoms\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" varchar(50), \"ProductCode\" varchar(60) NOT NULL DEFAULT '', \"NetworkID\" text, \"OrgIDParent\" text, \"ProductCodeParent\" varchar(60) NOT NULL DEFAULT '', \"Qty\" numeric(18,4) NOT NULL DEFAULT 1, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text, \"mp_ProductCode\" text, \"mp_ProductName\" text, \"mp_UPBuy\" numeric(18,2) NOT NULL DEFAULT 0, \"mp_UPSell\" numeric(18,2) NOT NULL DEFAULT 0, \"mp_ProductCodeUser\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"ProductCustomFields\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" varchar(50), \"ProductCustomFieldCode\" varchar(60) NOT NULL DEFAULT '', \"NetworkID\" text, \"ProductCustomFieldName\" varchar(200) NOT NULL DEFAULT '', \"DBPhysicalType\" text NOT NULL DEFAULT 'nvarchar', \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstProductImages\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"AutoID\" bigint NOT NULL DEFAULT 0, \"Idx\" integer NOT NULL DEFAULT 0, \"SrcOrgID\" varchar(50), \"ProductCode\" varchar(60) NOT NULL DEFAULT '', \"NetworkID\" text, \"ProductImagePath\" text, \"ProductImageSpec\" text, \"FlagIsImagePath\" text NOT NULL DEFAULT '1', \"ProductImageName\" text, \"ProductImageDesc\" text, \"FlagPrimaryImage\" text NOT NULL DEFAULT '0', \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"SerRoProductParts\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"RONoSys\" varchar(60) NOT NULL DEFAULT '', \"IdxPrdPart\" integer NOT NULL DEFAULT 0, \"NetworkID\" text, \"SrcOrgID\" varchar(50), \"ProductCodePart\" varchar(60) NOT NULL DEFAULT '', \"ProductCodeUserPart\" text, \"ProductNamePart\" text NOT NULL DEFAULT '', \"UnitCode\" text, \"RepairType\" text, \"ObjectType\" text, \"Qty\" numeric(18,4) NOT NULL DEFAULT 1, \"Remark\" text, \"motp_ObjectTypeName\" text, \"sro_RONo\" text, \"GroupRepairType\" text, \"GroupRepairTypeName\" text, \"mu_UnitName\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"SerRoProductServices\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"RONoSys\" varchar(60) NOT NULL DEFAULT '', \"IdxPrdService\" integer NOT NULL DEFAULT 0, \"NetworkID\" text, \"SrcOrgID\" varchar(50), \"ProductCodeService\" varchar(60) NOT NULL DEFAULT '', \"ProductCodeUserService\" text, \"ProductNameService\" text NOT NULL DEFAULT '', \"UnitCode\" text, \"RepairType\" text, \"ObjectType\" text, \"Qty\" numeric(18,4) NOT NULL DEFAULT 1, \"Remark\" text, \"motp_ObjectTypeName\" text, \"sropst_GroupRepairType\" text, \"GroupRepairType\" text, \"GroupRepairTypeName\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"RptCallHistories\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcId\" varchar(80) NOT NULL DEFAULT '', \"SrcOrgID\" varchar(50), \"CallTypeCode\" text, \"CallType\" text, \"AgentUserId\" text, \"RemoteNumber\" text, \"CCNumber\" text, \"Tag\" text, \"Status\" text, \"StartDTime\" text, \"EndDTime\" text, \"WaitTime\" integer NOT NULL DEFAULT 0, \"TalkTime\" integer NOT NULL DEFAULT 0, \"FirstAgent\" text, \"LastAgent\" text, \"HoldTime\" integer NOT NULL DEFAULT 0, \"TotalTime\" integer NOT NULL DEFAULT 0, \"RecFilePath\" text, \"TicketID\" text, \"CustomerName\" text, \"FromAgentId\" text, \"ToAgentId\" text, \"acf_OrgID\" text, \"acf_Alias\" text, \"acf_Name\" text, \"act_OrgId\" text, \"act_Alias\" text, \"act_Name\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"RptCallHistoryAgentDtls\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"CallId\" varchar(80) NOT NULL DEFAULT '', \"ExtId\" text, \"AgentId\" text, \"Number\" text, \"Name\" text, \"RingDTime\" text, \"EndDTime\" text, \"TalkDTime\" text, \"RingTime\" integer NOT NULL DEFAULT 0, \"TalkTime\" integer NOT NULL DEFAULT 0, \"HoldTime\" integer NOT NULL DEFAULT 0)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"RptCallSummaries\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"PeriodLabel\" varchar(60) NOT NULL DEFAULT '', \"Total\" bigint NOT NULL DEFAULT 0, \"Incoming\" bigint NOT NULL DEFAULT 0, \"Incoming_Succeed\" bigint NOT NULL DEFAULT 0, \"Incoming_Missed\" bigint NOT NULL DEFAULT 0, \"Outgoing\" bigint NOT NULL DEFAULT 0, \"Outgoing_Succeed\" bigint NOT NULL DEFAULT 0, \"Outgoing_Missed\" bigint NOT NULL DEFAULT 0, \"Outgoing_Cancel\" bigint NOT NULL DEFAULT 0, \"Outgoing_Rejected\" bigint NOT NULL DEFAULT 0, \"Outgoing_Others\" bigint NOT NULL DEFAULT 0, \"Incoming_Cancel\" bigint NOT NULL DEFAULT 0, \"Incoming_Rejected\" bigint NOT NULL DEFAULT 0, \"Incoming_Busy\" bigint NOT NULL DEFAULT 0, \"Incoming_NoAnswer\" bigint NOT NULL DEFAULT 0, \"Incoming_Unavail\" bigint NOT NULL DEFAULT 0, \"Incoming_Others\" bigint NOT NULL DEFAULT 0, \"Total_Internal\" bigint NOT NULL DEFAULT 0, \"TalkTime\" integer NOT NULL DEFAULT 0, \"TalkTime_Incomming\" integer NOT NULL DEFAULT 0, \"TalkTime_Outgoing\" integer NOT NULL DEFAULT 0, \"TalkTime_Average\" numeric(18,4) NOT NULL DEFAULT 0, \"HoldTime_Average\" numeric(18,4) NOT NULL DEFAULT 0, \"WaitTime_Average\" numeric(18,4) NOT NULL DEFAULT 0)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"RptCallAnalysisByContentHonorifics\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"RptCallAnalysisCodeSys\" varchar(60) NOT NULL DEFAULT '', \"UserCode\" text NOT NULL DEFAULT '', \"ExtId\" text, \"CallId\" varchar(80) NOT NULL DEFAULT '', \"SvImprvCodeSys\" text, \"Idx\" integer NOT NULL DEFAULT 0, \"NetworkID\" text, \"WordDesc\" text, \"QtyMathCount\" integer NOT NULL DEFAULT 0, \"QtyStd\" integer NOT NULL DEFAULT 0, \"FlagIsRequire\" text NOT NULL DEFAULT '1', \"FlagActive\" text NOT NULL DEFAULT '1', \"FlagIsFail\" text NOT NULL DEFAULT '0', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"RptCallAnalysisByTimes\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"RptCallAnalysisCodeSys\" varchar(60) NOT NULL DEFAULT '', \"UserCode\" text NOT NULL DEFAULT '', \"ExtId\" text, \"NetworkID\" text, \"UserName\" text, \"TimeMinValue\" integer NOT NULL DEFAULT 0, \"TimeMaxValue\" integer NOT NULL DEFAULT 0, \"TotalCall\" integer NOT NULL DEFAULT 0, \"TotalFail\" integer NOT NULL DEFAULT 0, \"FailPercent\" numeric(18,4) NOT NULL DEFAULT 0, \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"RptCampaignAgents\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"CampaignCode\" varchar(60) NOT NULL DEFAULT '', \"SrcOrgID\" varchar(50), \"CampaignName\" text, \"CampaignStatus\" text, \"UserName\" text NOT NULL DEFAULT '', \"Extension\" text, \"QtyCustomer\" integer NOT NULL DEFAULT 0, \"QtyCustomerSuccess\" integer NOT NULL DEFAULT 0)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"RptCpnCampaignResultCalls\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"CampaignCode\" varchar(60) NOT NULL DEFAULT '', \"SrcOrgID\" varchar(50), \"CampaignName\" text, \"CreateDTimeUTC\" text, \"CampaignStatus\" text, \"QtySumCtm\" integer NOT NULL DEFAULT 0, \"QtyCtmNew\" integer NOT NULL DEFAULT 0, \"QtyPending\" integer NOT NULL DEFAULT 0, \"QtyDone\" integer NOT NULL DEFAULT 0, \"QtyFailed\" integer NOT NULL DEFAULT 0, \"QtyNoAnswer\" integer NOT NULL DEFAULT 0, \"QtyCallAgain\" integer NOT NULL DEFAULT 0, \"QtyNoAnswerRetry\" integer NOT NULL DEFAULT 0, \"QtyDoNotCall\" integer NOT NULL DEFAULT 0, \"QtyFailedRetry\" integer NOT NULL DEFAULT 0)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"RptCpnCampaignStatisticCalls\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"CampaignCode\" varchar(60) NOT NULL DEFAULT '', \"SrcOrgID\" varchar(50), \"CampaignName\" text, \"CreateDTimeUTC\" text, \"CampaignStatus\" text, \"QtySumCtm\" integer NOT NULL DEFAULT 0, \"QtyCtmNew\" integer NOT NULL DEFAULT 0, \"QtySumCall\" integer NOT NULL DEFAULT 0, \"QtyCallDone\" integer NOT NULL DEFAULT 0, \"QtyCallFailed\" integer NOT NULL DEFAULT 0, \"QtySumCallTime\" integer NOT NULL DEFAULT 0, \"CallTimeAverage\" numeric(18,4) NOT NULL DEFAULT 0)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"RptEtTicketSyntheses\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"PeriodLabel\" varchar(60) NOT NULL DEFAULT '', \"AvgFirstResponse\" numeric(18,4) NOT NULL DEFAULT 0, \"MinProcessTime\" numeric(18,4) NOT NULL DEFAULT 0, \"MaxProcessTime\" numeric(18,4) NOT NULL DEFAULT 0, \"AvgProcessTime\" numeric(18,4) NOT NULL DEFAULT 0, \"SLAResponseRate\" numeric(18,4) NOT NULL DEFAULT 0)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"RptEtTicketVolatilities\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"TicketID\" varchar(60) NOT NULL DEFAULT '', \"SrcOrgID\" varchar(50), \"NetworkID\" text, \"TicketStatus\" text, \"CustomerCodeSys\" text, \"TicketName\" text, \"TicketDetail\" text, \"AgentCode\" text, \"DepartmentCode\" text, \"TicketType\" text, \"TicketDeadline\" text, \"TicketPriority\" text, \"TicketJsonInfo\" text, \"ReceptionDTimeUTC\" text, \"TicketCustomType\" text, \"TicketSource\" text, \"ReceptionChannel\" text, \"ContactChannel\" text, \"Tags\" text, \"SLAID\" text, \"RemindWork\" text, \"TicketEvaluate\" text, \"RemindDTimeUTC\" text, \"ChannelId\" text, \"MsgDTime\" text, \"Description\" text, \"CreateDTimeUTC\" text, \"CreateBy\" text, \"LUDTimeUTC\" text, \"LUBy\" text, \"ProcessDTimeUTC\" text, \"ProcessBy\" text, \"CloseDTimeUTC\" text, \"CloseBy\" text, \"LogLUDTimeUTC\" text, \"LogLUBy\" text, \"CustomerName\" text, \"AgentName\" text, \"AgentTicketStatusName\" text, \"CustomerTicketStatusName\" text, \"AgentTicketTypeName\" text, \"CustomerTicketTypeName\" text, \"FistTicketMessage\" text, \"FirstResTime\" integer NOT NULL DEFAULT 0, \"ResolutionTime\" integer NOT NULL DEFAULT 0, \"ProcessTime\" integer NOT NULL DEFAULT 0, \"TicketWarning\" text, \"FlagSLAResponding\" text, \"FlagSLANotResponding\" text, \"FlagTicketOutOfDate\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"RptEtTicketProcessingOverdues\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"TicketType\" varchar(60) NOT NULL DEFAULT '', \"QtyTicket\" integer NOT NULL DEFAULT 0, \"Percent\" numeric(18,4) NOT NULL DEFAULT 0, \"TotalQtyTicket\" integer NOT NULL DEFAULT 0, \"AgentTicketTypeName\" text, \"CustomerTicketTypeName\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"RptEtTicketKpiAgents\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"Idx\" integer NOT NULL DEFAULT 0, \"AgentName\" varchar(200) NOT NULL DEFAULT '', \"TotalRecptTicket\" integer NOT NULL DEFAULT 0, \"TotalProcessedTicket\" integer NOT NULL DEFAULT 0, \"TotalSuccess\" numeric(18,4) NOT NULL DEFAULT 0, \"PercentRecptTicket\" numeric(18,4) NOT NULL DEFAULT 0, \"PercentProcessedTicket\" numeric(18,4) NOT NULL DEFAULT 0, \"PercentSuccess\" numeric(18,4) NOT NULL DEFAULT 0)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"RptEtTicketKpiSlas\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"Idx\" integer NOT NULL DEFAULT 0, \"TicketID\" varchar(60) NOT NULL DEFAULT '', \"TicketName\" text, \"NNTFullName\" text, \"AgentTicketTypeName\" text, \"TicketStatus\" text, \"OrgName\" text, \"ViolateAgentName\" text, \"ViolateCriteria\" text, \"AgentCode\" text, \"AgentName\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"RptEtTicketSlaByOrgs\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" varchar(50) NOT NULL DEFAULT '', \"OrgName\" text NOT NULL DEFAULT '', \"QtyETReception\" integer NOT NULL DEFAULT 0, \"QtyETProcess\" integer NOT NULL DEFAULT 0, \"QtyETMeetSLA\" integer NOT NULL DEFAULT 0, \"RateETMeetSLA\" numeric(18,4) NOT NULL DEFAULT 0, \"RateETReceptionVsPrev\" numeric(18,4) NOT NULL DEFAULT 0, \"RateETProcessVsPrev\" numeric(18,4) NOT NULL DEFAULT 0, \"RateETMeetSLAVsPrev\" numeric(18,4) NOT NULL DEFAULT 0)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"RptEtTicketCustomTypes\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"Idx\" integer NOT NULL DEFAULT 0, \"TicketCustomType\" varchar(60) NOT NULL DEFAULT '', \"AgentTicketCustomTypeName\" text, \"TotalETicket\" integer NOT NULL DEFAULT 0, \"PercentTotal\" numeric(18,4) NOT NULL DEFAULT 0)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"RptEtByTicketTypeHos\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"OrgIDHO\" text, \"TicketTypeHO\" varchar(60) NOT NULL DEFAULT '', \"TicketTypeNameHO\" text, \"QtyTKTotal\" integer NOT NULL DEFAULT 0, \"QtyTKMeetSLA\" integer NOT NULL DEFAULT 0, \"PercentTKMeetSLA\" numeric(18,4) NOT NULL DEFAULT 0, \"QtyOrgCre\" integer NOT NULL DEFAULT 0, \"QtyTKRespondRound\" integer NOT NULL DEFAULT 0)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"RptTicketReceptionStatuses\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"TicketID\" varchar(60) NOT NULL DEFAULT '', \"TicketName\" text, \"OrgNameCreate\" text, \"DepartmentNameCreate\" text, \"UserNameCrate\" text, \"TicketStatus\" text, \"NNTFullName\" text, \"DepartmentName\" text, \"UserName\" text, \"ReceptionStatus\" text, \"ReceptionDTime\" text, \"SeenDTime\" text, \"RespondDTime\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"RptCriteriaEticketOrgNotRelateTks\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"PeriodType\" text NOT NULL DEFAULT 'CUR', \"SrcOrgID\" varchar(50) NOT NULL DEFAULT '', \"OrgName\" text NOT NULL DEFAULT '')",
            "CREATE TABLE IF NOT EXISTS minicskh.\"RptCriteriaEticketOrgViolateds\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"PeriodType\" text NOT NULL DEFAULT 'CUR', \"SrcOrgID\" varchar(50) NOT NULL DEFAULT '', \"OrgName\" text NOT NULL DEFAULT '', \"QtyET\" integer NOT NULL DEFAULT 0)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"RptCriteriaCreditFundCalls\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"PeriodType\" text NOT NULL DEFAULT 'CUR', \"UserName\" text NOT NULL DEFAULT '', \"Qty\" integer NOT NULL DEFAULT 0)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"RptCriteriaCreditFundEtickets\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"PeriodType\" text NOT NULL DEFAULT 'CUR', \"UserName\" text NOT NULL DEFAULT '', \"Qty\" integer NOT NULL DEFAULT 0)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstSvOrgInNetworks\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"NetworkID\" varchar(50) NOT NULL DEFAULT '', \"SrcOrgID\" varchar(50) NOT NULL DEFAULT '', \"MST\" varchar(50) NOT NULL DEFAULT '', \"OrgIDSln\" text, \"OrgParent\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstSvSysUsers\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"UserCode\" varchar(100) NOT NULL DEFAULT '', \"UserName\" varchar(200) NOT NULL DEFAULT '', \"UserPassword\" text, \"UserPasswordNew\" text, \"UserEmail\" text, \"CreateDTimeUTC\" text, \"EffDTimeUTC\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"SeqCommons\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SequenceType\" varchar(60) NOT NULL DEFAULT '', \"Param_Prefix\" text, \"Param_Postfix\" text, \"SequenceAmount\" bigint NOT NULL DEFAULT 0)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"RptSvSysGroups\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"GroupCode\" varchar(60) NOT NULL DEFAULT '', \"GroupName\" varchar(200) NOT NULL DEFAULT '', \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"RptSvSysObjects\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"ObjectCode\" varchar(100) NOT NULL DEFAULT '', \"NetworkID\" text, \"ObjectName\" varchar(200) NOT NULL DEFAULT '', \"ServiceCode\" text, \"ObjectType\" text NOT NULL DEFAULT 'MENU', \"FlagExecModal\" text NOT NULL DEFAULT '0', \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstCountries\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"CountryCode\" varchar(20) NOT NULL DEFAULT '', \"CountryName\" varchar(200) NOT NULL DEFAULT '', \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"OsInosOrders\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrderId\" bigint NOT NULL DEFAULT 0, \"SrcOrgID\" varchar(50), \"DiscountCode\" text, \"TotalCost\" numeric(18,2) NOT NULL DEFAULT 0, \"PaymentCode\" text, \"PaymentStatusDesc\" text, \"Status\" integer NOT NULL DEFAULT 10, \"CreateDTime\" text, \"ApproveDTime\" text, \"CreateUserId\" text, \"Remark\" text, \"DetailListJson\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"OsInvoiceInvoiceTemps\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"InvoiceCode\" varchar(60) NOT NULL DEFAULT '', \"MST\" text, \"NetworkID\" text, \"RefNo\" text, \"FormNo\" text, \"Sign\" text, \"SourceInvoiceCode\" text, \"InvoiceAdjType\" text, \"PaymentMethodCode\" text, \"InvoiceType2\" text, \"InvoiceDateUTC\" text, \"CustomerNNTCode\" text, \"CustomerNNTName\" text, \"CustomerNNTAddress\" text, \"CustomerNNTPhone\" text, \"CustomerNNTBankName\" text, \"CustomerNNTEmail\" text, \"CustomerNNTAccNo\" text, \"CustomerNNTBuyerName\" text, \"CustomerMST\" text, \"TInvoiceCode\" text, \"InvoiceNo\" text, \"EmailSend\" text, \"InvoiceFileSpec\" text, \"InvoiceFilePath\" text, \"InvoicePDFFilePath\" text, \"TotalValInvoice\" numeric(18,2) NOT NULL DEFAULT 0, \"TotalValVAT\" numeric(18,2) NOT NULL DEFAULT 0, \"TotalValPmt\" numeric(18,2) NOT NULL DEFAULT 0, \"CreateDTimeUTC\" text, \"CreateBy\" text, \"InvoiceNoDTimeUTC\" text, \"InvoiceNoBy\" text, \"SignDTimeUTC\" text, \"SignBy\" text, \"ApprDTimeUTC\" text, \"ApprBy\" text, \"CancelDTimeUTC\" text, \"CancelBy\" text, \"SendEmailDTimeUTC\" text, \"SendEmailBy\" text, \"IssuedDTimeUTC\" text, \"IssuedBy\" text, \"AttachedDelFilePath\" text, \"DeleteReason\" text, \"DeleteDTimeUTC\" text, \"DeleteBy\" text, \"ChangeDTimeUTC\" text, \"ChangeBy\" text, \"InvoiceVerifyCQTCode\" text, \"CurrencyCode\" text, \"CurrencyRate\" numeric(18,4) NOT NULL DEFAULT 1, \"ValGoodsNotTaxable\" numeric(18,2) NOT NULL DEFAULT 0, \"ValGoodsNotChargeTax\" numeric(18,2) NOT NULL DEFAULT 0, \"ValGoodsVAT5\" numeric(18,2) NOT NULL DEFAULT 0, \"ValVAT5\" numeric(18,2) NOT NULL DEFAULT 0, \"ValGoodsVAT10\" numeric(18,2) NOT NULL DEFAULT 0, \"ValVAT10\" numeric(18,2) NOT NULL DEFAULT 0, \"NNTFullName\" text, \"NNTFullAdress\" text, \"NNTPhone\" text, \"NNTFax\" text, \"NNTEmail\" text, \"NNTWebsite\" text, \"NNTAccNo\" text, \"NNTBankName\" text, \"LUDTimeUTC\" text, \"LUBy\" text, \"Remark\" text, \"InvoiceCF1\" text, \"InvoiceCF2\" text, \"InvoiceCF3\" text, \"InvoiceCF4\" text, \"InvoiceCF5\" text, \"InvoiceCF6\" text, \"InvoiceCF7\" text, \"InvoiceCF8\" text, \"InvoiceCF9\" text, \"InvoiceCF10\" text, \"InvoiceStatus\" text NOT NULL DEFAULT 'PENDING', \"FlagChange\" text, \"FlagPushOutSite\" text, \"FlagDeleteOutSite\" text, \"LogLUDTimeUTC\" text, \"LogLUBy\" text, \"OS_DMS_RefNo\" text, \"OS_DMS_RefID\" text, \"SignStatus\" text, \"mpm_PaymentMethodCode\" text, \"mpm_PaymentMethodName\" text, \"NNTContactName\" text, \"NNTProvinceCode\" text, \"NNTProvinceName\" text)",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"CustomerNNTBankName\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"CustomerNNTAccNo\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"CustomerNNTBuyerName\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"InvoiceFileSpec\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"InvoiceNoDTimeUTC\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"InvoiceNoBy\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"SignDTimeUTC\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"SignBy\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"ApprDTimeUTC\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"ApprBy\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"CancelDTimeUTC\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"CancelBy\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"SendEmailDTimeUTC\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"SendEmailBy\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"IssuedDTimeUTC\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"IssuedBy\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"AttachedDelFilePath\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"DeleteReason\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"DeleteDTimeUTC\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"DeleteBy\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"ChangeDTimeUTC\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"ChangeBy\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"InvoiceVerifyCQTCode\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"CurrencyCode\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"CurrencyRate\" numeric(18,4) NOT NULL DEFAULT 1",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"ValGoodsNotTaxable\" numeric(18,2) NOT NULL DEFAULT 0",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"ValGoodsNotChargeTax\" numeric(18,2) NOT NULL DEFAULT 0",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"ValGoodsVAT5\" numeric(18,2) NOT NULL DEFAULT 0",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"ValVAT5\" numeric(18,2) NOT NULL DEFAULT 0",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"ValGoodsVAT10\" numeric(18,2) NOT NULL DEFAULT 0",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"ValVAT10\" numeric(18,2) NOT NULL DEFAULT 0",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"NNTFullName\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"NNTFullAdress\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"NNTPhone\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"NNTFax\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"NNTEmail\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"NNTWebsite\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"NNTAccNo\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"NNTBankName\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"LUDTimeUTC\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"LUBy\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"InvoiceCF1\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"InvoiceCF2\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"InvoiceCF3\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"InvoiceCF4\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"InvoiceCF5\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"InvoiceCF6\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"InvoiceCF7\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"InvoiceCF8\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"InvoiceCF9\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"InvoiceCF10\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"FlagChange\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"FlagPushOutSite\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"FlagDeleteOutSite\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"OS_DMS_RefNo\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"OS_DMS_RefID\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"mpm_PaymentMethodCode\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"mpm_PaymentMethodName\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"NNTContactName\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"NNTProvinceCode\" text",
            "ALTER TABLE minicskh.\"OsInvoiceInvoiceTemps\" ADD COLUMN IF NOT EXISTS \"NNTProvinceName\" text",
            // ── Wave 11: 57 bảng (8 cụm) ────────────────────────────────────────────────
            "CREATE TABLE IF NOT EXISTS minicskh.\"ConfigViewETColumns\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" varchar(50), \"NetworkID\" text, \"ColCodeSys\" varchar(60) NOT NULL DEFAULT '', \"ColCode\" text NOT NULL DEFAULT '', \"ColCaption\" text NOT NULL DEFAULT '', \"OrderIdx\" integer NOT NULL DEFAULT 0, \"FlagIsShow\" boolean NOT NULL DEFAULT true, \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"ConfigEmailNotiCallNoRecords\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" varchar(50) NOT NULL DEFAULT '', \"NetworkID\" text, \"EmailList\" text NOT NULL DEFAULT '', \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"Remark\" text, \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"EtTicketRateds\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"TicketID\" varchar(60) NOT NULL DEFAULT '', \"SrcOrgID\" varchar(50) NOT NULL DEFAULT '', \"HstIdx\" integer NOT NULL DEFAULT 1, \"RatedJsonInfo\" text, \"FrmSurveyCode\" text, \"FlagRated\" text NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"EtTicketRemindWorks\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"TicketID\" varchar(60) NOT NULL DEFAULT '', \"SrcOrgID\" varchar(50) NOT NULL DEFAULT '', \"AgentCode\" text NOT NULL DEFAULT '', \"RemindWork\" text, \"RemindDTimeUTC\" text, \"FlagNotify\" boolean NOT NULL DEFAULT true, \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"CpnSurveyTicketGens\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"CpnSvTicketCode\" varchar(60) NOT NULL DEFAULT '', \"mn_NNTFullName\" text, \"md_DepartmentName\" text, \"su_UserName\" text, \"TicketID\" varchar(60) NOT NULL DEFAULT '', \"RespondDTimeUTC\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstBizTypes\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"BizType\" varchar(60) NOT NULL DEFAULT '', \"BizTypeName\" text NOT NULL DEFAULT '', \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstBizColumns\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"BizType\" varchar(60) NOT NULL DEFAULT '', \"BizCol\" varchar(80) NOT NULL DEFAULT '', \"BizColType\" text, \"BizColName\" text NOT NULL DEFAULT '', \"CountryCode\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstChannelEmailConfigs\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" varchar(50), \"NetworkID\" text, \"MailFrom\" varchar(200) NOT NULL DEFAULT '', \"MailTo\" text NOT NULL DEFAULT '', \"FlagIsDelete\" text NOT NULL DEFAULT '0', \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstChannelSmses\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"ChannelSMSCode\" varchar(60) NOT NULL DEFAULT '', \"SrcOrgID\" varchar(50), \"NetworkID\" text, \"BrandName\" text NOT NULL DEFAULT '', \"Provider\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstSourceDatas\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SourceDataType\" varchar(60) NOT NULL DEFAULT '', \"SourceDataCode\" varchar(60) NOT NULL DEFAULT '', \"SourceDataName\" text NOT NULL DEFAULT '', \"CountryCode\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstParamSubmissFormTypes\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"ParamSFType\" varchar(60) NOT NULL DEFAULT '', \"ParamSFTypeName\" text NOT NULL DEFAULT '', \"CountryCode\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstParamSubmissForms\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"ParamSFCode\" varchar(60) NOT NULL DEFAULT '', \"ParamSFType\" varchar(60) NOT NULL DEFAULT '', \"ParamSFName\" text NOT NULL DEFAULT '', \"ParamSFValue\" text, \"SourceDataType\" text, \"CountryCode\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstCampaignColumnConfigs\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"CampaignColCfgCodeSys\" varchar(60) NOT NULL DEFAULT '', \"SrcOrgID\" varchar(50), \"NetworkID\" text, \"CampaignColCfgCode\" text NOT NULL DEFAULT '', \"CampaignColCfgDataType\" text, \"CampaignColCfgName\" text NOT NULL DEFAULT '', \"CampaignColCfgDateUse\" text, \"JsonListOption\" text, \"FlagIsDynamic\" text NOT NULL DEFAULT '1', \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstTicketColumnConfigs\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"TicketColCfgCodeSys\" varchar(60) NOT NULL DEFAULT '', \"SrcOrgID\" varchar(50), \"TicketColCfgCode\" text NOT NULL DEFAULT '', \"NetworkID\" text, \"TicketColCfgDataType\" text, \"TicketColCfgName\" text NOT NULL DEFAULT '', \"TicketColCfgDateUse\" text, \"JsonListOption\" text, \"FlagCheckDuplicate\" text NOT NULL DEFAULT '0', \"FlagCheckRequire\" text NOT NULL DEFAULT '0', \"FlagIsDynamic\" text NOT NULL DEFAULT '1', \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstColumnConfigGroups\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"ColumnConfigGrpCode\" varchar(60) NOT NULL DEFAULT '', \"ColumnGrpName\" text NOT NULL DEFAULT '', \"ColumnGrpFormat\" text, \"ColumnGrpDesc\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"SrcOrgID\" varchar(50), \"NetworkID\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstContactChannels\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" varchar(50), \"ContactChannel\" varchar(60) NOT NULL DEFAULT '', \"NetworkID\" text, \"AgentContactChannelName\" text NOT NULL DEFAULT '', \"CustomerContactChannelName\" text NOT NULL DEFAULT '', \"FlagUseType\" text NOT NULL DEFAULT 'ALL', \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"Remark\" text, \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstSatisfactionRatings\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SatisfactionRatingCode\" varchar(60) NOT NULL DEFAULT '', \"SrcOrgID\" varchar(50), \"NetworkID\" text, \"SatisfactionRatingName\" text NOT NULL DEFAULT '', \"RatingScore\" integer NOT NULL DEFAULT 5, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstCustomerPhones\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" varchar(50), \"CustomerCodeSys\" varchar(60) NOT NULL DEFAULT '', \"CtmPhoneNo\" text NOT NULL DEFAULT '', \"NetworkID\" text, \"FlagDefault\" text NOT NULL DEFAULT '0', \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstCustomerEmails\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" varchar(50), \"CustomerCodeSys\" varchar(60) NOT NULL DEFAULT '', \"CtmEmail\" text NOT NULL DEFAULT '', \"NetworkID\" text, \"FlagDefault\" text NOT NULL DEFAULT '0', \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstCustomerGovIds\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" varchar(50), \"CustomerCodeSys\" varchar(60) NOT NULL DEFAULT '', \"GovIDType\" text NOT NULL DEFAULT '', \"NetworkID\" text, \"GovID\" text NOT NULL DEFAULT '', \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstCustomerGroupImages\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"AutoID\" bigint NOT NULL DEFAULT 0, \"Idx\" integer NOT NULL DEFAULT 1, \"SrcOrgID\" varchar(50), \"CustomerGrpCode\" varchar(60) NOT NULL DEFAULT '', \"NetworkID\" text, \"ImagePath\" text, \"ImageName\" text, \"ImageDesc\" text, \"FlagPrimaryImage\" text NOT NULL DEFAULT '0', \"ImageSpec\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstCustomerNnts\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"CustomerNNTCode\" varchar(60) NOT NULL DEFAULT '', \"MST\" text, \"NetworkID\" text, \"AccCenterCode\" text, \"CustomerNNTName\" text NOT NULL DEFAULT '', \"CustomerNNTType\" text, \"CustomerNNTAddress\" text, \"CustomerNNTEmail\" text, \"CustomerNNTPhone\" text, \"CustomerNNTFax\" text, \"ContactName\" text, \"ContactPhone\" text, \"ContactEmail\" text, \"CustomerNNTDOB\" text, \"ProvinceCode\" text, \"DistrictCode\" text, \"AccNo\" text, \"BankName\" text, \"GovIDType\" text, \"GovID\" text, \"Remark\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text, \"mp_ProvinceName\" text, \"CustomerMST\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"CustomerDynamicFields\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" varchar(50) NOT NULL DEFAULT '', \"NetworkID\" text, \"Detail\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"CustomerSaleses\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"Month\" varchar(20) NOT NULL DEFAULT '', \"CustomerCodeSys\" varchar(60) NOT NULL DEFAULT '', \"SrcOrgID\" varchar(50), \"SalesLevel0\" numeric(18,2) NOT NULL DEFAULT 0, \"ValAwardLevel0\" numeric(18,2) NOT NULL DEFAULT 0, \"SalesLevel1\" numeric(18,2) NOT NULL DEFAULT 0, \"ValAwardLevel1\" numeric(18,2) NOT NULL DEFAULT 0, \"SalesLevel2\" numeric(18,2) NOT NULL DEFAULT 0, \"ValAwardLevel2\" numeric(18,2) NOT NULL DEFAULT 0, \"LUDTime\" text, \"LUBy\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDateTime\" text, \"LogLUBy\" text, \"RewardTypes\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MdMetaColumns\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" varchar(50), \"ColCodeSys\" varchar(60) NOT NULL DEFAULT '', \"ColCode\" text NOT NULL DEFAULT '', \"NetworkID\" text, \"ColDataType\" text NOT NULL DEFAULT 'TEXT', \"ColCaption\" text NOT NULL DEFAULT '')",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstModels\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" varchar(50), \"ModelCode\" varchar(60) NOT NULL DEFAULT '', \"NetworkModelCode\" text, \"NetworkID\" text, \"ModelName\" text NOT NULL DEFAULT '', \"OrgModelCode\" text, \"BrandCode\" text, \"Remark\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text, \"mb_BrandCode\" text, \"mb_BrandName\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstProductTypes\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"ProductType\" varchar(60) NOT NULL DEFAULT '', \"ProductTypeName\" text NOT NULL DEFAULT '', \"FlagActive\" varchar(5) NOT NULL DEFAULT '1')",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstUnits\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"UnitCode\" varchar(60) NOT NULL DEFAULT '', \"NetworkID\" text, \"UnitName\" text NOT NULL DEFAULT '', \"Remark\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstSpecs\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" varchar(50), \"SpecCode\" varchar(60) NOT NULL DEFAULT '', \"NetworkSpecCode\" text, \"NetworkID\" text, \"SpecName\" text NOT NULL DEFAULT '', \"SpecDesc\" text, \"ModelCode\" text, \"SpecType1\" text, \"SpecType2\" text, \"Color\" text, \"FlagHasSerial\" text NOT NULL DEFAULT '0', \"FlagHasLOT\" text NOT NULL DEFAULT '0', \"DefaultUnitCode\" text, \"StandardUnitCode\" text, \"Remark\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"CustomField1\" text, \"CustomField2\" text, \"CustomField3\" text, \"CustomField4\" text, \"CustomField5\" text, \"CustomField6\" text, \"CustomField7\" text, \"CustomField8\" text, \"CustomField9\" text, \"CustomField10\" text, \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstSpecPrices\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" varchar(50), \"SpecCode\" varchar(60) NOT NULL DEFAULT '', \"UnitCode\" varchar(60) NOT NULL DEFAULT '', \"NetworkID\" text, \"BuyPrice\" numeric(18,2) NOT NULL DEFAULT 0, \"SellPrice\" numeric(18,2) NOT NULL DEFAULT 0, \"CurrencyCode\" text NOT NULL DEFAULT 'VND', \"DiscountVND\" numeric(18,2) NOT NULL DEFAULT 0, \"VATRateCode\" text, \"EffectDTimeStart\" text, \"EffectDTimeEnd\" text, \"Remark\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"PrdPrdIdCustomFields\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" varchar(50), \"PrdCustomFieldCode\" varchar(60) NOT NULL DEFAULT '', \"NetworkID\" text, \"PrdCustomFieldName\" text NOT NULL DEFAULT '', \"DBPhysicalType\" text NOT NULL DEFAULT 'nvarchar', \"Remark\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"SysSolutions\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SolutionCode\" varchar(60) NOT NULL DEFAULT '', \"SolutionName\" text NOT NULL DEFAULT '', \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"SysObjectInModules\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"ModuleCode\" varchar(60) NOT NULL DEFAULT '', \"ObjectCode\" varchar(100) NOT NULL DEFAULT '', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"SysUserLicenses\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" varchar(50), \"UserCode\" varchar(100) NOT NULL DEFAULT '', \"SolutionCode\" text NOT NULL DEFAULT 'SKYCS', \"LicenseKey\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"SysAbilityViewCalls\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"GroupCode\" varchar(60) NOT NULL DEFAULT '', \"NetworkID\" text, \"FlagViewUserAction\" boolean NOT NULL DEFAULT true, \"FlagViewDepartment\" boolean NOT NULL DEFAULT false, \"FlagViewCompany\" boolean NOT NULL DEFAULT false, \"FlagViewAll\" boolean NOT NULL DEFAULT false, \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"OsInosOrgs\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcInosOrgId\" varchar(60) NOT NULL DEFAULT '', \"ParentId\" text, \"Name\" text NOT NULL DEFAULT '', \"BizType\" text, \"BizField\" text, \"OrgSize\" text, \"ContactName\" text, \"Email\" text, \"PhoneNo\" text, \"Description\" text, \"Enable\" boolean NOT NULL DEFAULT true, \"CurrentUserRole\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text, \"FlagNetworkExist\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"OsInosUsers\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcUserId\" varchar(60) NOT NULL DEFAULT '', \"Name\" text NOT NULL DEFAULT '', \"Email\" varchar(150) NOT NULL DEFAULT '', \"Phone\" text, \"Language\" text, \"TimeZone\" integer NOT NULL DEFAULT 7, \"Avatar\" text, \"ThirdPartyInfoJson\" text, \"LogLUDTimeUTC\" text, \"LogLUBy\" text, \"Password\" text, \"VerificationCode\" text)",
            "ALTER TABLE minicskh.\"OsInosUsers\" ADD COLUMN IF NOT EXISTS \"Phone\" text",
            "ALTER TABLE minicskh.\"OsInosUsers\" ADD COLUMN IF NOT EXISTS \"ThirdPartyInfoJson\" text",
            "CREATE TABLE IF NOT EXISTS minicskh.\"OsInosUserLicenses\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" varchar(50) NOT NULL DEFAULT '', \"UserId\" text NOT NULL DEFAULT '', \"SolutionCode\" text NOT NULL DEFAULT 'SKYCS', \"ModulesJson\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"OsInosOrgSolutions\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" varchar(50) NOT NULL DEFAULT '', \"SolutionCode\" varchar(60) NOT NULL DEFAULT '', \"NetworkID\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"CcqAgents\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcAgentId\" bigint NOT NULL DEFAULT 0, \"UserId\" bigint NOT NULL DEFAULT 0, \"SrcOrgID\" bigint NOT NULL DEFAULT 1, \"NetworkId\" bigint NOT NULL DEFAULT 1, \"Name\" text NOT NULL DEFAULT '', \"PhoneNumber\" text, \"AliasNumber\" text, \"ExtId\" bigint NOT NULL DEFAULT 0, \"ExtIdMobile\" bigint NOT NULL DEFAULT 0, \"IsActive\" boolean NOT NULL DEFAULT true, \"Role\" integer NOT NULL DEFAULT 0, \"AllowCallout\" boolean NOT NULL DEFAULT true, \"CalloutNumber\" text, \"TeamId\" bigint NOT NULL DEFAULT 0)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"CcqMembers\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"QueueId\" bigint NOT NULL DEFAULT 0, \"AgentId\" bigint NOT NULL DEFAULT 0, \"NumberType\" integer NOT NULL DEFAULT 0, \"SrcOrgID\" bigint NOT NULL DEFAULT 1, \"NetworkId\" bigint NOT NULL DEFAULT 1, \"Priority\" integer NOT NULL DEFAULT 1, \"TotalTalkTime\" integer NOT NULL DEFAULT 0, \"LastCallDTime\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"CcqNumbers\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"NumberId\" varchar(60) NOT NULL DEFAULT '', \"SrcOrgID\" bigint NOT NULL DEFAULT 1, \"NetworkId\" bigint NOT NULL DEFAULT 1, \"Description\" text, \"IsActive\" boolean NOT NULL DEFAULT true, \"EnableCallout\" boolean NOT NULL DEFAULT true, \"PreferredCalloutPrefix\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"ZaloUsers\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"user_id\" bigint NOT NULL DEFAULT 0, \"user_gender\" integer NOT NULL DEFAULT 0, \"user_id_by_app\" bigint NOT NULL DEFAULT 0, \"avatar\" text, \"display_name\" text NOT NULL DEFAULT '')",
            "CREATE TABLE IF NOT EXISTS minicskh.\"ZaloChatMessages\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"src\" integer NOT NULL DEFAULT 1, \"time\" bigint NOT NULL DEFAULT 0, \"type\" text, \"message\" text NOT NULL DEFAULT '', \"message_id\" varchar(100) NOT NULL DEFAULT '', \"from_id\" text, \"to_id\" text, \"from_display_name\" text, \"from_avatar\" text, \"to_display_name\" text, \"to_avatar\" text, \"thumb\" text, \"url\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"ZaloWhEvents\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"app_id\" text NOT NULL DEFAULT '', \"oa_id\" text NOT NULL DEFAULT '', \"event_name\" varchar(80) NOT NULL DEFAULT '', \"user_id_by_app\" text, \"timestamp\" text, \"source\" text, \"sender_id\" text, \"recipient_id\" text, \"msg_id\" text, \"message_text\" text, \"RawPayloadJson\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"SerRos\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"RONoSys\" varchar(60) NOT NULL DEFAULT '', \"PlateNoSys\" text NOT NULL DEFAULT '', \"SrcOrgID\" varchar(50), \"NetworkID\" text, \"CustomerCodeSys\" text, \"ROStatus\" text NOT NULL DEFAULT 'OPEN', \"Remark\" text, \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"SeqMsgIds\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"MsgPrefix\" varchar(30) NOT NULL DEFAULT 'MSG', \"CurrentSeq\" bigint NOT NULL DEFAULT 0, \"LastMsgId\" text, \"LogLUDTimeUTC\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"RptEtTicketDetails\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"TicketID\" varchar(60) NOT NULL DEFAULT '', \"CustomerCodeSys\" text, \"CustomerName\" text, \"TicketName\" text NOT NULL DEFAULT '', \"TicketDetail\" text, \"AgentCode\" text, \"AgentName\" text, \"TicketStatus\" text NOT NULL DEFAULT 'OPEN', \"AgentTicketStatusName\" text, \"CustomerTicketStatusName\" text, \"TicketDeadline\" text, \"FistTicketMessage\" text, \"FirstResTime\" integer NOT NULL DEFAULT 0, \"ResolutionTime\" integer NOT NULL DEFAULT 0, \"CloseDTimeUTC\" text, \"ReceptionDTimeUTC\" text, \"ProcessTime\" integer NOT NULL DEFAULT 0, \"TicketWarning\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"RptEtTicketSendOrgs\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"Idx\" integer NOT NULL DEFAULT 1, \"NNTFullName\" text NOT NULL DEFAULT '', \"TotalTicketCreate\" integer NOT NULL DEFAULT 0, \"TotalTicketInvolved\" integer NOT NULL DEFAULT 0, \"TotalAll\" integer NOT NULL DEFAULT 0, \"PercentChange\" numeric(18,4) NOT NULL DEFAULT 0)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"RptEticketRiskCoordinateOrgs\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"TicketID\" varchar(60) NOT NULL DEFAULT '', \"TicketName\" text NOT NULL DEFAULT '', \"OrgIDCreate\" text, \"OrgNameCreate\" text, \"TicketType\" text, \"TicketTypeName\" text, \"QtyCycle\" integer NOT NULL DEFAULT 0, \"TicketStatus\" text NOT NULL DEFAULT 'OPEN', \"CreateDTimeUTC\" text, \"CloseDTimeUTC\" text, \"ProcessPeriod\" text, \"ETDescription\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"RptCallWithoutRecordFiles\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"CallId\" varchar(80) NOT NULL DEFAULT '', \"SrcOrgID\" varchar(50), \"AgentCode\" text, \"RemoteNumber\" text, \"CallType\" text, \"StartDTime\" text, \"TalkTime\" integer NOT NULL DEFAULT 0, \"Remark\" text, \"LogLUDTimeUTC\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"RptCpnCampaignResultCtmFeedbacks\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"CampaignCode\" varchar(60) NOT NULL DEFAULT '', \"SrcOrgID\" varchar(50), \"CampaignName\" text NOT NULL DEFAULT '', \"CreateDTimeUTC\" text, \"CampaignStatus\" text NOT NULL DEFAULT 'RUNNING', \"QtySumCtm\" integer NOT NULL DEFAULT 0, \"QtyCtmNew\" integer NOT NULL DEFAULT 0, \"QtyDone\" integer NOT NULL DEFAULT 0)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"RptCpnCampaignSummaryResults\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"CampaignCode\" varchar(60) NOT NULL DEFAULT '', \"SrcOrgID\" varchar(50), \"CampaignTypeCode\" text, \"CusFBCode\" text NOT NULL DEFAULT '', \"CusFBName\" text NOT NULL DEFAULT '', \"QtyFeedback\" integer NOT NULL DEFAULT 0, \"ValCusFeedback\" numeric(18,4) NOT NULL DEFAULT 0)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"RptCpnSurveyTicketResults\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"CpnSvTicketCode\" varchar(60) NOT NULL DEFAULT '', \"AgentCode\" text NOT NULL DEFAULT '', \"AgentName\" text NOT NULL DEFAULT '', \"RespondDTime\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"RptCriteriaEtickets\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"Idx\" integer NOT NULL DEFAULT 1, \"CriteriaName\" text NOT NULL DEFAULT '', \"QtyCurrent\" integer NOT NULL DEFAULT 0, \"RateCurrent\" numeric(18,4) NOT NULL DEFAULT 0, \"RateVsPrevPeriod\" numeric(18,4) NOT NULL DEFAULT 0)",
            // ── Wave 12: 43 bảng (8 cụm chốt 100% 2023.8A.SkyCS) ────────────────────────
            "CREATE TABLE IF NOT EXISTS minicskh.\"OsMstSvPrdCenterUsers\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"UserCode\" varchar(80) NOT NULL DEFAULT '', \"UserName\" text NOT NULL DEFAULT '', \"UserPassword\" text, \"UserPasswordNew\" text, \"UserEmail\" text, \"CreateDTimeUTC\" text, \"EffDTimeUTC\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"OsMstSvTvanUsers\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"UserCode\" varchar(80) NOT NULL DEFAULT '', \"UserName\" text NOT NULL DEFAULT '', \"NetworkID\" text, \"UserPassword\" text, \"UserPasswordNew\" text, \"UserEmail\" text, \"CreateDTimeUTC\" text, \"EffDTimeUTC\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"OsPrdCenterMstBrands\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" varchar(50), \"BrandCode\" varchar(60) NOT NULL DEFAULT '', \"NetworkID\" text, \"BrandName\" text NOT NULL DEFAULT '', \"NetworkBrandCode\" text, \"Remark\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstSpecType1s\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" varchar(50), \"SpecType1\" varchar(60) NOT NULL DEFAULT '', \"NetworkID\" text, \"SpecType1Name\" text NOT NULL DEFAULT '', \"Remark\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstSpecType2s\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" varchar(50), \"SpecType2\" varchar(60) NOT NULL DEFAULT '', \"NetworkID\" text, \"SpecType2Name\" text NOT NULL DEFAULT '', \"Remark\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstSpecImages\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"AutoID\" bigint NOT NULL DEFAULT 0, \"NetworkID\" text, \"SpecCode\" varchar(60) NOT NULL DEFAULT '', \"SpecImagePath\" text, \"SpecImageName\" text NOT NULL DEFAULT '', \"SpecImageDesc\" text, \"FlagPrimaryImage\" text NOT NULL DEFAULT '0', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstSpecFiles\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"AutoID\" bigint NOT NULL DEFAULT 0, \"NetworkID\" text, \"SpecCode\" varchar(60) NOT NULL DEFAULT '', \"SpecFilePath\" text, \"SpecFileName\" text NOT NULL DEFAULT '', \"SpecFileDesc\" text, \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstProductGroups\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" varchar(50), \"ProductGrpCode\" varchar(60) NOT NULL DEFAULT '', \"NetworkID\" text, \"ProductGrpCodeParent\" text, \"ProductGrpBUCode\" text, \"ProductGrpBUPattern\" text, \"ProductGrpName\" text NOT NULL DEFAULT '', \"ProductGrpLevel\" integer NOT NULL DEFAULT 1, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1')",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstAttributes\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"NetworkID\" text, \"AttributeCode\" varchar(60) NOT NULL DEFAULT '', \"AttributeName\" text NOT NULL DEFAULT '', \"FlagActive\" varchar(5) NOT NULL DEFAULT '1')",
            "CREATE TABLE IF NOT EXISTS minicskh.\"PrdAttributes\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"ProductCode\" varchar(60) NOT NULL DEFAULT '', \"AttributeCode\" varchar(60) NOT NULL DEFAULT '', \"AttributeValue\" text NOT NULL DEFAULT '')",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MdMetaScreenTemplates\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" varchar(50), \"ScrTplCodeSys\" varchar(60) NOT NULL DEFAULT '', \"SolutionCode\" text, \"NetworkID\" text, \"ScrTplCode\" text NOT NULL DEFAULT '', \"ScrTplName\" text NOT NULL DEFAULT '', \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MdMetaColGroups\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" varchar(50), \"ColGrpCodeSys\" varchar(60) NOT NULL DEFAULT '', \"NetworkID\" text, \"ScrTplCodeSys\" text NOT NULL DEFAULT '', \"ColGrpCode\" text NOT NULL DEFAULT '', \"ColGrpName\" text NOT NULL DEFAULT '', \"OrderIdx\" integer NOT NULL DEFAULT 1, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"EtMetaColumns\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" varchar(50), \"TicketColCfgCodeSys\" varchar(60) NOT NULL DEFAULT '', \"NetworkID\" text, \"ColCode\" text NOT NULL DEFAULT '', \"ColDataType\" text NOT NULL DEFAULT 'TEXT', \"ColCaption\" text NOT NULL DEFAULT '', \"DTimeUsed\" text, \"FlagIsColDynamic\" text NOT NULL DEFAULT '1', \"FlagExportExcel\" text NOT NULL DEFAULT '1', \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"CtmMapMetaColumnCtmColumns\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgID\" varchar(50), \"ColCodeSys\" varchar(60) NOT NULL DEFAULT '', \"CtmCol\" varchar(60) NOT NULL DEFAULT '', \"NetworkID\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"ViewGroupViews\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"GroupViewCode\" varchar(60) NOT NULL DEFAULT '', \"NetworkID\" text, \"GroupViewName\" text NOT NULL DEFAULT '', \"Remark\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1')",
            "CREATE TABLE IF NOT EXISTS minicskh.\"ViewColumnViews\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"ColumnViewCode\" varchar(60) NOT NULL DEFAULT '', \"NetworkID\" text, \"ColumnViewName\" text NOT NULL DEFAULT '', \"Remark\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1')",
            "CREATE TABLE IF NOT EXISTS minicskh.\"ViewColumnInGroups\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"GroupViewCode\" varchar(60) NOT NULL DEFAULT '', \"NetworkID\" text, \"ColumnViewCode\" varchar(60) NOT NULL DEFAULT '', \"Remark\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1')",
            "CREATE TABLE IF NOT EXISTS minicskh.\"RptSvSysUsers\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"UserCode\" varchar(80) NOT NULL DEFAULT '', \"NetworkID\" text, \"DLCode\" text, \"UserName\" text NOT NULL DEFAULT '', \"UserPassword\" text, \"UserPasswordNew\" text, \"PhoneNo\" text, \"UserID\" text, \"FlagSysAdmin\" text NOT NULL DEFAULT '0', \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"RptSvSysAccesses\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"GroupCode\" varchar(60) NOT NULL DEFAULT '', \"ObjectCode\" varchar(80) NOT NULL DEFAULT '')",
            "CREATE TABLE IF NOT EXISTS minicskh.\"SysUserCkses\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"UserCode\" varchar(80) NOT NULL DEFAULT '', \"CANumber\" varchar(80) NOT NULL DEFAULT '', \"CAOrg\" text, \"CAEffDTimeUTCStart\" text, \"CAEffDTimeUTCEnd\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1')",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstAgents\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"AgentCode\" varchar(60) NOT NULL DEFAULT '', \"NetworkID\" text, \"ProvinceCode\" text, \"DistrictCode\" text, \"AgentName\" text NOT NULL DEFAULT '', \"AgentAddress\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1')",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstCustomerNntTypes\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"CustomerNNTType\" varchar(60) NOT NULL DEFAULT '', \"NetworkID\" text, \"CustomerNNTTypeName\" text NOT NULL DEFAULT '', \"Remark\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"OsInvoiceInvoiceTempDtls\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"InvoiceCode\" varchar(60) NOT NULL DEFAULT '', \"Idx\" integer NOT NULL DEFAULT 1, \"NetworkID\" text, \"SpecCode\" text, \"SpecName\" text NOT NULL DEFAULT '', \"ProductID\" text, \"ProductName\" text, \"VATRateCode\" text, \"VATRate\" numeric(18,4) NOT NULL DEFAULT 0, \"UnitCode\" text, \"UnitName\" text, \"UnitPrice\" numeric(18,2) NOT NULL DEFAULT 0, \"Qty\" numeric(18,4) NOT NULL DEFAULT 1, \"ValInvoice\" numeric(18,2) NOT NULL DEFAULT 0, \"ValTax\" numeric(18,2) NOT NULL DEFAULT 0, \"InventoryCode\" text, \"DiscountRate\" numeric(18,4) NOT NULL DEFAULT 0, \"ValDiscount\" numeric(18,2) NOT NULL DEFAULT 0, \"InvoiceDtlStatus\" text, \"Remark\" text, \"InvoiceDCF1\" text, \"InvoiceDCF2\" text, \"InvoiceDCF3\" text, \"InvoiceDCF4\" text, \"InvoiceDCF5\" text, \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"InvoiceTempGroups\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"InvoiceTGroupCode\" varchar(60) NOT NULL DEFAULT '', \"NetworkID\" text, \"MST\" text, \"VATType\" text, \"InvoiceTGroupName\" text NOT NULL DEFAULT '', \"InvoiceTGroupBody\" text, \"FilePathThumbnail\" text, \"Spec_Prd_Type\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1')",
            "CREATE TABLE IF NOT EXISTS minicskh.\"InvoiceCustomFields\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"InvoiceCustomFieldCode\" varchar(60) NOT NULL DEFAULT '', \"SrcOrgID\" varchar(50), \"NetworkID\" text, \"InvoiceCustomFieldName\" text NOT NULL DEFAULT '', \"DBPhysicalType\" text NOT NULL DEFAULT 'nvarchar', \"FlagActive\" varchar(5) NOT NULL DEFAULT '1')",
            "CREATE TABLE IF NOT EXISTS minicskh.\"InvoiceDtlCustomFields\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"InvoiceDtlCustomFieldCode\" varchar(60) NOT NULL DEFAULT '', \"SrcOrgID\" varchar(50), \"NetworkID\" text, \"InvoiceDtlCustomFieldName\" text NOT NULL DEFAULT '', \"DBPhysicalType\" text NOT NULL DEFAULT 'nvarchar', \"FlagActive\" varchar(5) NOT NULL DEFAULT '1')",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstTemplates\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"TplCodeSys\" varchar(60) NOT NULL DEFAULT '', \"NetworkID\" text, \"SrcOrgID\" varchar(50), \"CatTplType\" text, \"TplCode\" text NOT NULL DEFAULT '', \"TplName\" text NOT NULL DEFAULT '', \"TplDesc\" text, \"TplAvatar\" text, \"FlagESign\" text NOT NULL DEFAULT '0', \"FlagAttachFile\" text NOT NULL DEFAULT '0', \"FlagSignFlowIdx\" text NOT NULL DEFAULT '0', \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstPaymentMethods\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"PaymentMethodCode\" varchar(60) NOT NULL DEFAULT '', \"NetworkID\" text, \"PaymentMethodName\" text NOT NULL DEFAULT '', \"Remark\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"LogLUDTimeUTC\" text, \"LogLUBy\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstPmtMethodTypes\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"PmtMethodType\" varchar(60) NOT NULL DEFAULT '', \"PmtMethodTypeName\" text NOT NULL DEFAULT '', \"FlagActive\" varchar(5) NOT NULL DEFAULT '1')",
            "CREATE TABLE IF NOT EXISTS minicskh.\"PmtPaymentOrders\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"PmtOrdNoSys\" varchar(60) NOT NULL DEFAULT '', \"NetworkID\" text, \"SrcOrgID\" varchar(50), \"CustomerCodeSysUser\" text, \"CustomerCodeUser\" text, \"CustomerNameUser\" text, \"PmtOrdType\" text NOT NULL DEFAULT 'ORDER', \"PmtOrdNoPayGate\" text, \"PmtPayGateOSCode\" text, \"PmtMethodType\" text, \"OrderNoSys\" text, \"OrderSysType\" text, \"UserCodeOwner\" text, \"PmtVal\" numeric(18,2) NOT NULL DEFAULT 0, \"CurrencyCode\" text NOT NULL DEFAULT 'VND', \"ExchangeRate\" numeric(18,4) NOT NULL DEFAULT 1, \"CreateDTimeUTC\" text, \"CreateBy\" text, \"CreateByCustomerCodeSys\" text, \"CreateByCustomerCode\" text, \"CreateByCustomerName\" text, \"ProcessDTimeUTC\" text, \"ProcessBy\" text, \"ProcessByCustomerCodeSys\" text, \"ProcessByCustomerCode\" text, \"ProcessByCustomerName\" text, \"ApprDTimeUTC\" text, \"ApprBy\" text, \"ApprByCustomerCodeSys\" text, \"ApprByCustomerCode\" text, \"ApprByCustomerName\" text, \"CancelDTimeUTC\" text, \"CancelBy\" text, \"CancelByCustomerCodeSys\" text, \"CancelByCustomerCode\" text, \"CancelByCustomerName\" text, \"PmtStatus\" text NOT NULL DEFAULT 'PENDING', \"Remark\" text, \"ct_CustomerCode\" text, \"ct_CustomerName\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"RptCpnCampaignSummaryCampaignStatuses\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"CampaignCode\" varchar(60) NOT NULL DEFAULT '', \"SrcOrgID\" varchar(50), \"CampaignCustomerStatus\" text NOT NULL DEFAULT '', \"QtyCCStatus\" integer NOT NULL DEFAULT 0, \"ValRateCCStatus\" numeric(18,4) NOT NULL DEFAULT 0)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"RptCriteriaCreditFundTickets\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"UserName\" text NOT NULL DEFAULT '', \"Qty\" integer NOT NULL DEFAULT 0)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"RptCriteriaCreditFundUsers\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"UserName\" text NOT NULL DEFAULT '', \"AuthorizeDTimeStart\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"RptMissedCalls\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"CallId\" varchar(80) NOT NULL DEFAULT '', \"SrcOrgID\" varchar(50), \"RemoteNumber\" text NOT NULL DEFAULT '', \"AgentCode\" text, \"AgentName\" text, \"CallType\" text NOT NULL DEFAULT 'INBOUND', \"StartDTime\" text, \"WaitTime\" integer NOT NULL DEFAULT 0, \"EndReason\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"RptTicketTypeSyntheses\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"TicketType\" varchar(60) NOT NULL DEFAULT '', \"TicketTypeName\" text NOT NULL DEFAULT '', \"QtyTotal\" integer NOT NULL DEFAULT 0, \"QtyOpen\" integer NOT NULL DEFAULT 0, \"QtyProcessing\" integer NOT NULL DEFAULT 0, \"QtyClosed\" integer NOT NULL DEFAULT 0, \"QtyOverdue\" integer NOT NULL DEFAULT 0)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstSlaWorkDays\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"WeekDay\" integer NOT NULL DEFAULT 1, \"TotalWorkHours\" integer NOT NULL DEFAULT 8, \"WorkHoursMorning\" integer NOT NULL DEFAULT 4, \"WorkHoursAfternoon\" integer NOT NULL DEFAULT 4, \"MorningStart\" integer NOT NULL DEFAULT 8, \"MorningEnd\" integer NOT NULL DEFAULT 12, \"AfternoonStart\" integer NOT NULL DEFAULT 13, \"AfternoonEnd\" integer NOT NULL DEFAULT 17)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstSvImprvItemTypes\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SvImprvItemTypeCode\" varchar(60) NOT NULL DEFAULT '', \"SvImprvItemTypeName\" text NOT NULL DEFAULT '', \"NetworkID\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1')",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstSvImprvItems\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SvImprvItemCode\" varchar(60) NOT NULL DEFAULT '', \"SvImprvItemTypeCode\" text NOT NULL DEFAULT '', \"SvImprvItemName\" text NOT NULL DEFAULT '', \"NetworkID\" text, \"Score\" numeric(18,2) NOT NULL DEFAULT 0, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1')",
            "CREATE TABLE IF NOT EXISTS minicskh.\"IGossOrgCalls\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SrcOrgCallId\" bigint NOT NULL DEFAULT 0, \"Name\" text NOT NULL DEFAULT '', \"IsNetwork\" boolean NOT NULL DEFAULT false)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"WhCallSupplierLogs\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"CallId\" varchar(80) NOT NULL DEFAULT '', \"SupplierCode\" text NOT NULL DEFAULT 'IGOSS', \"EventType\" text NOT NULL DEFAULT 'CALL_ENDED', \"Direction\" text NOT NULL DEFAULT 'INBOUND', \"FromNumber\" text, \"ToNumber\" text, \"Status\" text NOT NULL DEFAULT 'SYNCED', \"PayloadJson\" text, \"SyncDTimeUTC\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"WhMailSupplierLogs\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"MessageId\" varchar(120) NOT NULL DEFAULT '', \"SupplierCode\" text NOT NULL DEFAULT 'SMTP_IMAP', \"FromEmail\" text NOT NULL DEFAULT '', \"ToEmail\" text NOT NULL DEFAULT '', \"Subject\" text NOT NULL DEFAULT '', \"TicketID\" text, \"Status\" text NOT NULL DEFAULT 'SYNCED', \"PayloadJson\" text, \"SyncDTimeUTC\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"EltsKbPostIndices\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"PostCode\" varchar(60) NOT NULL DEFAULT '', \"NetworkID\" text, \"SrcOrgID\" varchar(50), \"Title\" text NOT NULL DEFAULT '', \"CategoryCode\" text, \"TagList\" text, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1', \"SyncStatus\" text NOT NULL DEFAULT 'INDEXED', \"LastSyncDTimeUTC\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"OmniSendLogs\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"SendType\" text NOT NULL DEFAULT 'EMAIL', \"TicketID\" varchar(60) NOT NULL DEFAULT '', \"Recipient\" text NOT NULL DEFAULT '', \"SubFormCode\" text, \"TemplateId\" text, \"Status\" text NOT NULL DEFAULT 'SENT', \"ResultJson\" text, \"SendDTimeUTC\" text)",
            // ── Phase 1B Enterprise Workflows ──
            "ALTER TABLE minicskh.\"EtTickets\" ADD COLUMN IF NOT EXISTS \"ResolutionCode\" text",
            "ALTER TABLE minicskh.\"EtTickets\" ADD COLUMN IF NOT EXISTS \"RootCauseCode\" text",
            "ALTER TABLE minicskh.\"EtTickets\" ADD COLUMN IF NOT EXISTS \"SlaPausedMinutes\" integer NOT NULL DEFAULT 0",
            "ALTER TABLE minicskh.\"EtTickets\" ADD COLUMN IF NOT EXISTS \"SlaPauseStartedUtc\" text",
            "ALTER TABLE minicskh.\"EtTickets\" ADD COLUMN IF NOT EXISTS \"FirstResponseDueUtc\" text",
            "ALTER TABLE minicskh.\"EtTickets\" ADD COLUMN IF NOT EXISTS \"ResolutionDueUtc\" text",
            "ALTER TABLE minicskh.\"EtTickets\" ADD COLUMN IF NOT EXISTS \"EscalationLevel\" integer NOT NULL DEFAULT 0",
            "ALTER TABLE minicskh.\"EtTickets\" ADD COLUMN IF NOT EXISTS \"ReopenCount\" integer NOT NULL DEFAULT 0",
            "ALTER TABLE minicskh.\"EtTickets\" ADD COLUMN IF NOT EXISTS \"TransferCount\" integer NOT NULL DEFAULT 0",
            "ALTER TABLE minicskh.\"EtTickets\" ADD COLUMN IF NOT EXISTS \"FirstContactResolved\" boolean NOT NULL DEFAULT true",
            "ALTER TABLE minicskh.\"EtTickets\" ADD COLUMN IF NOT EXISTS \"SlaWarningLevel\" text",
            "ALTER TABLE minicskh.\"EtTickets\" ADD COLUMN IF NOT EXISTS \"SurveyToken\" text",
            "CREATE TABLE IF NOT EXISTS minicskh.\"EtTicketSlaLedgers\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"TicketID\" varchar(60) NOT NULL DEFAULT '', \"EventType\" varchar(30) NOT NULL DEFAULT 'START', \"OccurredAtUtc\" text NOT NULL DEFAULT '', \"EffectiveMinutesElapsed\" integer NOT NULL DEFAULT 0, \"PausedMinutesAdded\" integer NOT NULL DEFAULT 0, \"Note\" text, \"ActorCode\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"EtTicketTransitionLogs\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"TicketID\" varchar(60) NOT NULL DEFAULT '', \"FromStatus\" text NOT NULL DEFAULT '', \"ToStatus\" text NOT NULL DEFAULT '', \"ActorCode\" text NOT NULL DEFAULT '', \"ResolutionCode\" text, \"RootCauseCode\" text, \"Reason\" text, \"TransitionedAtUtc\" text NOT NULL DEFAULT '')",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstTicketResolutionCodes\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"ResolutionCode\" varchar(60) NOT NULL DEFAULT '', \"ResolutionName\" text NOT NULL DEFAULT '', \"RootCauseCategory\" text NOT NULL DEFAULT 'USER_GUIDE', \"RequireAttachment\" boolean NOT NULL DEFAULT false, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1')",
            "CREATE TABLE IF NOT EXISTS minicskh.\"MstSlaHolidays\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"HolidayDate\" varchar(20) NOT NULL DEFAULT '', \"HolidayName\" text NOT NULL DEFAULT '', \"IsRecurringYearly\" boolean NOT NULL DEFAULT false, \"FlagActive\" varchar(5) NOT NULL DEFAULT '1')",
            "CREATE TABLE IF NOT EXISTS minicskh.\"CpnSurveyTokens\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"Token\" varchar(64) NOT NULL DEFAULT '', \"TicketID\" varchar(60) NOT NULL DEFAULT '', \"CustomerCodeSys\" text, \"CustomerName\" text, \"CustomerPhone\" text, \"CustomerEmail\" text, \"AgentCode\" text, \"AgentName\" text, \"CsatScore\" integer NOT NULL DEFAULT 0, \"NpsScore\" integer NOT NULL DEFAULT -1, \"Comment\" text, \"RecoveryTicketID\" text, \"Status\" text NOT NULL DEFAULT 'PENDING', \"CreatedAtUtc\" text NOT NULL DEFAULT '', \"RespondedAtUtc\" text)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"StoredMediaFiles\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"FileKey\" varchar(160) NOT NULL DEFAULT '', \"FileName\" varchar(260) NOT NULL DEFAULT '', \"ContentType\" varchar(120) NOT NULL DEFAULT 'application/octet-stream', \"SizeBytes\" bigint NOT NULL DEFAULT 0, \"Md5Hash\" varchar(64) NOT NULL DEFAULT '', \"LegacyPath\" varchar(500), \"StorageProvider\" varchar(32) NOT NULL DEFAULT 'db', \"ExternalUrl\" varchar(600), \"R2Key\" varchar(260), \"ContentBytes\" bytea NOT NULL DEFAULT '\\x'::bytea, \"UploadedBy\" varchar(120) NOT NULL DEFAULT 'system', \"UploadedAtUtc\" timestamp with time zone NOT NULL DEFAULT now())",
            "ALTER TABLE minicskh.\"StoredMediaFiles\" ADD COLUMN IF NOT EXISTS \"StorageProvider\" varchar(32) NOT NULL DEFAULT 'db'",
            "ALTER TABLE minicskh.\"StoredMediaFiles\" ADD COLUMN IF NOT EXISTS \"ExternalUrl\" varchar(600)",
            "ALTER TABLE minicskh.\"StoredMediaFiles\" ADD COLUMN IF NOT EXISTS \"R2Key\" varchar(260)",
            "CREATE TABLE IF NOT EXISTS minicskh.\"VinaSavedViews\" (\"Id\" serial PRIMARY KEY, \"OrgId\" uuid NOT NULL DEFAULT '" + def + "', \"ViewKey\" varchar(80) NOT NULL DEFAULT '', \"OwnerKey\" varchar(120) NOT NULL DEFAULT 'system', \"AppCode\" varchar(64) NOT NULL DEFAULT 'minicskh', \"ScreenKey\" varchar(120) NOT NULL DEFAULT 'etickets', \"Name\" varchar(120) NOT NULL DEFAULT '', \"Description\" varchar(400), \"PresetCode\" varchar(64), \"FiltersJson\" text NOT NULL DEFAULT '{}', \"ColumnsJson\" text, \"SortField\" varchar(80), \"SortDirection\" varchar(10), \"IsPinned\" boolean NOT NULL DEFAULT false, \"IsSystemPreset\" boolean NOT NULL DEFAULT false, \"DisplayOrder\" integer NOT NULL DEFAULT 0, \"CreatedAtUtc\" timestamp with time zone NOT NULL DEFAULT now(), \"UpdatedAtUtc\" timestamp with time zone NOT NULL DEFAULT now())",
            "CREATE INDEX IF NOT EXISTS \"IX_VinaSavedViews_Org_App_Screen_Owner\" ON minicskh.\"VinaSavedViews\" (\"OrgId\", \"AppCode\", \"ScreenKey\", \"OwnerKey\")",
            "CREATE INDEX IF NOT EXISTS \"IX_VinaSavedViews_Org_ViewKey\" ON minicskh.\"VinaSavedViews\" (\"OrgId\", \"ViewKey\")",
        };
        foreach (var t in tables)
            sql.Add($"ALTER TABLE minicskh.\"{t}\" ADD COLUMN IF NOT EXISTS \"OrgId\" uuid NOT NULL DEFAULT '{def}'");
        var conn = db.Database.GetDbConnection();
        var needClose = conn.State != System.Data.ConnectionState.Open;
        if (needClose) await conn.OpenAsync();
        try
        {
            foreach (var s in sql)
            {
                try
                {
                    await using var cmd = conn.CreateCommand();
                    cmd.CommandText = s;
                    await cmd.ExecuteNonQueryAsync();
                }
                catch (Exception ex)
                {
                    Serilog.Log.Debug(ex, "Bỏ qua lỗi migration cột PostgreSQL benign cho lệnh: {Sql}", s);
                }
            }
        }
        finally
        {
            if (needClose) await conn.CloseAsync();
        }
        await MigratePostgresEnrichedColumnsAsync(db);
    }

    private static async Task UpsertGlobalAdminsAsync(AppDbContext db, string nowStr)
    {
        var orgId = TenantContext.DefaultOrgId;
        const string kienAdminHash = "PBKDF2$100000$KzdgLO/QDgPjdRcSEGI9sg==$qFX/KxC9na6TR9Q4Rql24h060ltYHX3LpQMDucg4PD8=";
        var admins = new (string Email, string FullName, string PasswordHash)[]
        {
            ("kientlt59@mmail.com", "Kien Admin", kienAdminHash),
            ("kientlt59@gmail.com", "Kien Admin (Gmail)", kienAdminHash),
            ("tltkien1705@gmail.com", "Kien TLT Admin", "PBKDF2$100000$DyJHjK8SZkEX4qJ+jV3z+Q==$y87u2YBb4vFWyjIwJZUXJRAMgiZIdVYAoyW6JB6LxmI="),
            ("vun75584@gmail.com", "Vu Admin", "PBKDF2$100000$/PHS8zONOqZMT2rD+pXWPA==$NVb4CA/Vjn7G0Pu0FZNCKfZfGNzHLdq2TVThF2nmJFI=")
        };

        if (!await db.SysGroups.IgnoreQueryFilters().AnyAsync(g => g.OrgId == orgId && g.GroupCode == "GRP_ADMIN"))
        {
            db.SysGroups.Add(new SysGroup
            {
                OrgId = orgId,
                GroupCode = "GRP_ADMIN",
                GroupName = "Quản trị hệ thống CSKH",
                GroupDesc = "Toàn quyền quản trị cấu hình, người dùng và dữ liệu eTicket",
                FlagActive = SysUserGroupConst.FLAG_ACTIVE,
                QtyUser = 1,
                LogLUDTimeUTC = nowStr,
                LogLUBy = "system"
            });
            if (!await db.SysAbilityViewEtickets.IgnoreQueryFilters().AnyAsync(a => a.OrgId == orgId && a.GroupCode == "GRP_ADMIN"))
                db.SysAbilityViewEtickets.Add(new SysAbilityViewEticket { OrgId = orgId, GroupCode = "GRP_ADMIN", FlagViewUserAction = true, FlagViewDepartment = true, FlagViewCompany = true, FlagViewAll = true, LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            if (!await db.SysAbilityViewCustomers.IgnoreQueryFilters().AnyAsync(a => a.OrgId == orgId && a.GroupCode == "GRP_ADMIN"))
                db.SysAbilityViewCustomers.Add(new SysAbilityViewCustomer { OrgId = orgId, GroupCode = "GRP_ADMIN", FlagCtmViewOwner = true, FlagCtmViewDepartment = true, FlagCtmViewCompany = true, FlagCtmViewAll = true, LogLUDTimeUTC = nowStr, LogLUBy = "system" });
            await db.SaveChangesAsync();
        }

        foreach (var (email, fullName, passwordHash) in admins)
        {
            var emailLow = email.ToLowerInvariant();
            var user = await db.SysUsers.IgnoreQueryFilters()
                .FirstOrDefaultAsync(u => u.OrgId == orgId &&
                    (u.UserCode.ToLower() == emailLow || u.EMail.ToLower() == emailLow));
            if (user is null)
            {
                user = new SysUser
                {
                    OrgId = orgId,
                    UserCode = email,
                    UserName = fullName,
                    EMail = email,
                    OrganCode = "ORG_DEFAULT",
                    DepartmentCode = "CSKH",
                    DepartmentName = "Phòng Tiếp nhận & Tổng đài",
                    Position = "Quản trị hệ thống",
                    FlagSysAdmin = SysUserGroupConst.FLAG_ACTIVE,
                    FlagNNTAdmin = SysUserGroupConst.FLAG_ACTIVE,
                    FlagActive = SysUserGroupConst.FLAG_ACTIVE,
                    GroupName = "GRP_ADMIN",
                    PasswordHash = passwordHash,
                    LogLUDTimeUTC = nowStr,
                    LogLUBy = "system"
                };
                db.SysUsers.Add(user);
            }
            else
            {
                user.FlagSysAdmin = SysUserGroupConst.FLAG_ACTIVE;
                user.FlagNNTAdmin = SysUserGroupConst.FLAG_ACTIVE;
                user.FlagActive = SysUserGroupConst.FLAG_ACTIVE;
                if (string.IsNullOrWhiteSpace(user.GroupName)) user.GroupName = "GRP_ADMIN";
                if (string.IsNullOrWhiteSpace(user.UserName)) user.UserName = fullName;
                if (string.IsNullOrWhiteSpace(user.EMail)) user.EMail = email;
                if (string.IsNullOrWhiteSpace(user.PasswordHash)) user.PasswordHash = passwordHash;
            }

            var ucLow = user.UserCode.ToLowerInvariant();
            if (!await db.SysUserInGroups.IgnoreQueryFilters()
                .AnyAsync(x => x.OrgId == orgId && x.GroupCode == "GRP_ADMIN" && x.UserCode.ToLower() == ucLow))
            {
                db.SysUserInGroups.Add(new SysUserInGroup
                {
                    OrgId = orgId,
                    GroupCode = "GRP_ADMIN",
                    UserCode = user.UserCode,
                    LogLUDTimeUTC = nowStr,
                    LogLUBy = "system"
                });
            }
        }

        await db.SaveChangesAsync();
    }

    private static async Task SeedSavedViewsAsync(AppDbContext db)
    {
        var orgId = TenantContext.DefaultOrgId;
        var existingKeys = (await db.UserSavedViews
            .IgnoreQueryFilters()
            .Where(v => v.OrgId == orgId)
            .Select(v => v.ViewKey)
            .ToListAsync())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var now = DateTime.UtcNow;
        var added = false;
        foreach (var spec in CrmSavedViewPresets.Defaults)
        {
            if (!existingKeys.Add(spec.ViewKey)) continue;
            db.UserSavedViews.Add(new UserSavedView
            {
                OrgId = orgId,
                ViewKey = spec.ViewKey,
                OwnerKey = "system",
                AppCode = "minicskh",
                ScreenKey = spec.ScreenKey,
                Name = spec.Name,
                Description = spec.Description,
                PresetCode = spec.PresetCode,
                FiltersJson = spec.Filter.ToJson(),
                IsPinned = spec.IsPinned,
                IsSystemPreset = true,
                DisplayOrder = spec.DisplayOrder,
                CreatedAtUtc = now,
                UpdatedAtUtc = now
            });
            added = true;
        }
        if (added) await db.SaveChangesAsync();
    }

    private static string BuildSeedSvgDataUri(string code, string title, string accentHex)
    {
        var c = System.Net.WebUtility.HtmlEncode(code.Length > 20 ? code[..20] : code);
        var t = System.Net.WebUtility.HtmlEncode(title.Length > 28 ? title[..28] : title);
        var svg = $"<svg xmlns='http://www.w3.org/2000/svg' width='240' height='150' viewBox='0 0 240 150'><rect width='240' height='150' rx='10' fill='{accentHex}'/><text x='50%25' y='44%25' fill='#ffffff' font-family='sans-serif' font-size='14' font-weight='700' text-anchor='middle'>{c}</text><text x='50%25' y='66%25' fill='#e2e8f0' font-family='sans-serif' font-size='11' text-anchor='middle'>{t}</text></svg>";
        return "data:image/svg+xml;utf8," + Uri.EscapeDataString(svg);
    }
}