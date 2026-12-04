using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;
using Xunit;

namespace MiniCSKH.Tests;

/// <summary>
/// Kiểm thử Wave 6 (6 cụm 1:1 + vá Audit Wave 5):
///  1) Mst_SLA / Mst_SLATicketType / Mst_SLAWorkingDay
///  2) Mst_TicketType / Mst_TicketCustomType / Mst_TicketTypeMapCustom / Map_TicketTypeDepartment
///  3) Mst_TicketStatus / Mst_TicketPriority / Mst_TicketSource
///  4) Mst_ReceptionChannel
///  5) Mst_CampaignType
///  6) Sys_Access / Sys_Object / Sys_Modules
///  7) Audit Wave 5: SysUser 7 cột canonical + NetworkID trên AbilityView + mã lỗi + RemoveUserFromGroup sync GroupName
/// </summary>
public class Wave6Tests
{
    private static async Task<(
        AppDbContext db,
        IMstSlaService slaSvc,
        IMstTicketTypeService ttSvc,
        IMstTicketCatalogService catSvc,
        IMstReceptionChannelService rcSvc,
        IMstCampaignTypeService ctSvc,
        ISysAccessService accSvc,
        ISysUserGroupService ugSvc,
        SqliteConnection conn)> NewCtx()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var db = new AppDbContext(opt, new TenantContext { OrgId = TenantContext.DefaultOrgId });
        await Seeder.SeedAsync(db);
        return (
            db,
            new MstSlaService(db),
            new MstTicketTypeService(db),
            new MstTicketCatalogService(db),
            new MstReceptionChannelService(db),
            new MstCampaignTypeService(db),
            new SysAccessService(db),
            new SysUserGroupService(db),
            conn);
    }

    [Fact]
    public async Task Cluster1_MstSla_Crud_Guards_Children_And_PartialUpdate()
    {
        var (db, slaSvc, _, _, _, _, _, _, conn) = await NewCtx();
        using (conn)
        {
            Assert.Equal(2, (await slaSvc.SearchAsync()).Total);

            var badTime = await slaSvc.CreateAsync(new MstSla
            {
                SLAID = "SLA_BAD",
                SLALevel = "VIP",
                FirstResTime = 60,
                ResolutionTime = 30
            }, "admin");
            Assert.False(badTime.Ok);
            Assert.Equal(MstSlaErr.Mst_SLA_Save_InvalidResolutionTime, badTime.ErrorCode);

            var crt = await slaSvc.CreateAsync(new MstSla
            {
                SLAID = "SLA_PLATINUM",
                SLALevel = "PLATINUM",
                SLADesc = "Hỗ trợ 24/7",
                FirstResTime = 10,
                EveryResTime = 20,
                ResolutionTime = 90,
                FlagAllTicketType = false,
                FlagAllCustomerCN = true
            }, "admin");
            Assert.True(crt.Ok);

            // Partial update must NOT wipe FirstResTime, ResolutionTime, FlagAllCustomerCN
            var upd = await slaSvc.UpdateAsync("SLA_PLATINUM", new MstSlaUpdateReq(SLADesc: "Hỗ trợ VIP 24/7"), "admin");
            Assert.True(upd.Ok);
            Assert.Equal(10, upd.Data!.FirstResTime);
            Assert.Equal(90, upd.Data.ResolutionTime);
            Assert.True(upd.Data.FlagAllCustomerCN);
            Assert.False(upd.Data.FlagAllTicketType);

            // Exact == on SLAID
            Assert.Equal(0, (await slaSvc.SearchAsync(slaId: "SLA_PLAT")).Total);
            Assert.Equal(1, (await slaSvc.SearchAsync(slaId: "SLA_PLATINUM")).Total);

            // Child ticket types & working days + duplicate guard
            var tt1 = await slaSvc.AddTicketTypeAsync("SLA_PLATINUM", "SUPPORT", "admin");
            Assert.True(tt1.Ok);
            var ttDup = await slaSvc.AddTicketTypeAsync("SLA_PLATINUM", "SUPPORT", "admin");
            Assert.False(ttDup.Ok);
            Assert.Equal(MstSlaErr.Mst_SLA_Save_DataDetail_Duplicate, ttDup.ErrorCode);

            var wd1 = await slaSvc.AddWorkingDayAsync("SLA_PLATINUM", new MstSlaWorkingDay
            {
                SLAWorkingDayCode = "SAT",
                Idx = 6,
                SLAWorkingDayName = "Thứ 7",
                WorkingDTimeFrom = "08:00",
                WorkingDTimeTo = "12:00"
            }, "admin");
            Assert.True(wd1.Ok);

            var det = await slaSvc.GetDetailAsync("SLA_PLATINUM");
            Assert.Single(det!.TicketTypes);
            Assert.Single(det.WorkingDays);

            // Block delete if DTimeUsed is set
            det.Sla.DTimeUsed = "2026-12-01 10:00:00";
            await db.SaveChangesAsync();
            var delBlocked = await slaSvc.DeleteAsync("SLA_PLATINUM");
            Assert.False(delBlocked.Ok);
            Assert.Equal(409, delBlocked.HttpStatus);
            Assert.Equal(MstSlaErr.Mst_SLA_Save_SLAID_DTimeUsedExist, delBlocked.ErrorCode);

            det.Sla.DTimeUsed = null;
            await db.SaveChangesAsync();
            Assert.True((await slaSvc.DeleteAsync("SLA_PLATINUM")).Ok);
        }
    }

    [Fact]
    public async Task Cluster2_MstTicketType_CustomType_And_DepartmentMap()
    {
        var (_, _, ttSvc, _, _, _, _, _, conn) = await NewCtx();
        using (conn)
        {
            Assert.Equal(3, (await ttSvc.SearchTypesAsync()).Total);

            var badUse = await ttSvc.CreateTypeAsync(new MstTicketType
            {
                TicketType = "BAD",
                AgentTicketTypeName = "A",
                CustomerTicketTypeName = "C",
                FlagUseType = "INVALID"
            }, "admin");
            Assert.False(badUse.Ok);
            Assert.Equal(MstTicketTypeErr.Mst_TicketType_Save_InvalidFlagUseType, badUse.ErrorCode);

            var crt = await ttSvc.CreateTypeAsync(new MstTicketType
            {
                TicketType = "WARRANTY",
                AgentTicketTypeName = "Bảo hành thiết bị",
                CustomerTicketTypeName = "Yêu cầu bảo hành",
                FlagUseType = MstTicketConst.USE_TYPE2,
                BusinessType = "AFTER_SALES"
            }, "admin");
            Assert.True(crt.Ok);

            var upd = await ttSvc.UpdateTypeAsync("WARRANTY", new MstTicketTypeUpdateReq(Remark: "BH 12 tháng"), "admin");
            Assert.True(upd.Ok);
            Assert.Equal(MstTicketConst.USE_TYPE2, upd.Data!.FlagUseType);
            Assert.Equal("AFTER_SALES", upd.Data.BusinessType);

            var mapC = await ttSvc.AddMapCustomAsync("WARRANTY", "CT_INVOICE");
            Assert.True(mapC.Ok);

            var mapD = await ttSvc.AddMapDepartmentAsync("TECH", "WARRANTY", "SCR_CRT", "SCR_DTL", 1, "admin");
            Assert.True(mapD.Ok);

            Assert.True((await ttSvc.DeleteTypeAsync("WARRANTY")).Ok);
        }
    }

    [Fact]
    public async Task Cluster3_4_5_Catalog_ReceptionChannel_And_CampaignType()
    {
        var (_, _, _, catSvc, rcSvc, ctSvc, _, _, conn) = await NewCtx();
        using (conn)
        {
            // Cluster 3: Status / Priority / Source
            Assert.Equal(4, (await catSvc.SearchStatusAsync()).Total);
            Assert.Equal(4, (await catSvc.SearchPriorityAsync()).Total);
            Assert.Equal(3, (await catSvc.SearchSourceAsync()).Total);

            var stCrt = await catSvc.CreateStatusAsync(new MstTicketStatus
            {
                TicketStatus = "WAITING",
                AgentTicketStatusName = "Chờ khách phản hồi",
                CustomerTicketStatusName = "Chờ phản hồi",
                FlagUseType = MstTicketConst.USE_TYPE1
            }, "admin");
            Assert.True(stCrt.Ok);
            var stUpd = await catSvc.UpdateStatusAsync("WAITING", new CatalogUpdateReq(Remark: "Auto close sau 48h"), "admin");
            Assert.True(stUpd.Ok);
            Assert.Equal("Chờ khách phản hồi", stUpd.Data!.AgentTicketStatusName);
            Assert.True((await catSvc.DeleteStatusAsync("WAITING")).Ok);

            var prCrt = await catSvc.CreatePriorityAsync(new MstTicketPriority
            {
                TicketPriority = "CRITICAL",
                AgentTicketPriorityName = "Nghiêm trọng",
                CustomerTicketPriorityName = "Khẩn cấp VIP"
            }, "admin");
            Assert.True(prCrt.Ok);
            Assert.True((await catSvc.DeletePriorityAsync("CRITICAL")).Ok);

            var srCrt = await catSvc.CreateSourceAsync(new MstTicketSource
            {
                TicketSource = "PORTAL_V2",
                AgentTicketSourceName = "Cổng CSKH V2",
                CustomerTicketSourceName = "Web Portal"
            }, "admin");
            Assert.True(srCrt.Ok);
            Assert.True((await catSvc.DeleteSourceAsync("PORTAL_V2")).Ok);

            // Cluster 4: Mst_ReceptionChannel
            Assert.Equal(4, (await rcSvc.SearchAsync()).Total);
            var rcCrt = await rcSvc.CreateAsync(new MstReceptionChannel
            {
                ReceptionChannel = "FACEBOOK",
                AgentReceptionChannelName = "Fanpage Facebook",
                CustomerReceptionChannelName = "Facebook Messenger",
                FlagUseType = MstTicketConst.USE_TYPE1
            }, "admin");
            Assert.True(rcCrt.Ok);
            var rcUpd = await rcSvc.UpdateAsync("FACEBOOK", new MstReceptionChannelUpdateReq(Remark: "Inbox FB"), "admin");
            Assert.True(rcUpd.Ok);
            Assert.Equal("Fanpage Facebook", rcUpd.Data!.AgentReceptionChannelName);
            Assert.True((await rcSvc.DeleteAsync("FACEBOOK")).Ok);

            // Cluster 5: Mst_CampaignType (guard used in campaign)
            Assert.Equal(3, (await ctSvc.SearchAsync()).Total);
            var usedDel = await ctSvc.DeleteAsync("ZALO");
            Assert.False(usedDel.Ok);
            Assert.Equal(409, usedDel.HttpStatus);
            Assert.Equal(MstCampaignTypeErr.Mst_CampaignType_Save_Input_CampaignTypeCodeUsedInCampaign, usedDel.ErrorCode);

            var ctCrt = await ctSvc.CreateAsync(new MstCampaignType
            {
                CampaignTypeCode = "LOYALTY_VIP",
                CampaignTypeName = "Chăm sóc VIP",
                CampaignTypeDesc = "Ưu đãi sinh nhật"
            }, "admin");
            Assert.True(ctCrt.Ok);
            var ctUpd = await ctSvc.UpdateAsync("LOYALTY_VIP", new MstCampaignTypeUpdateReq(Remark: "Q4"), "admin");
            Assert.True(ctUpd.Ok);
            Assert.Equal("Chăm sóc VIP", ctUpd.Data!.CampaignTypeName);
            Assert.True((await ctSvc.DeleteAsync("LOYALTY_VIP")).Ok);
        }
    }

    [Fact]
    public async Task Cluster6_SysAccess_Matrix_And_Wave5_Audit_Fixes()
    {
        var (db, _, _, _, _, _, accSvc, ugSvc, conn) = await NewCtx();
        using (conn)
        {
            // SysAccess: Modules, Objects, Batch Save
            Assert.Equal(2, (await accSvc.ListModulesAsync()).Count);
            Assert.Equal(5, (await accSvc.SearchObjectsAsync()).Total);

            var objCrt = await accSvc.CreateObjectAsync(new SysObject
            {
                ObjectCode = "BTN_SLA_EXPORT",
                ObjectName = "Xuất báo cáo SLA",
                ServiceCode = "MOD_ETICKET",
                ObjectType = "BUTTON"
            }, "admin");
            Assert.True(objCrt.Ok);

            var batch = await accSvc.SaveGroupAccessBatchAsync("GRP_AGENT", ["MNU_ETICKET_LIST", "BTN_SLA_EXPORT"], "admin");
            Assert.True(batch.Ok);
            Assert.Equal(2, batch.Items.Count);
            Assert.Equal(2, (await accSvc.ListAccessAsync(groupCode: "GRP_AGENT")).Count);

            var badGroup = await accSvc.AssignAccessAsync("NO_SUCH_GROUP", "BTN_SLA_EXPORT", "admin");
            Assert.False(badGroup.Ok);
            Assert.Equal(404, badGroup.HttpStatus);
            Assert.Equal(SysAccessErr.Sys_Group_NotFound, badGroup.ErrorCode);

            Assert.True((await accSvc.DeleteObjectAsync("BTN_SLA_EXPORT")).Ok);

            // Wave 5 Audit Fix verification:
            // 1) NetworkID on SysAbilityViewEticket & SysAbilityViewCustomer
            var abEt = await db.SysAbilityViewEtickets.FirstAsync();
            var abCus = await db.SysAbilityViewCustomers.FirstAsync();
            abEt.NetworkID = "NW_01";
            abCus.NetworkID = "NW_01";
            await db.SaveChangesAsync();

            // 2) SysUser canonical cols + 7 AC* cols + error codes
            var dupUser = await ugSvc.CreateUserAsync(new SysUser
            {
                UserCode = "ha@cskh.vn",
                UserName = "Trùng",
                EMail = "ha@cskh.vn"
            }, "admin");
            Assert.False(dupUser.Ok);
            Assert.Equal(SysUserGroupErr.MstSv_Sys_User_CheckDB_UserExist, dupUser.ErrorCode);

            var newUsr = await ugSvc.CreateUserAsync(new SysUser
            {
                UserCode = "audit@cskh.vn",
                NetworkID = "NW_01",
                UserName = "Kiểm toán viên",
                EMail = "audit@cskh.vn",
                Avatar = "/img/a.png",
                UUID = "uuid-1",
                CustomerCodeSys = "CSYS_1",
                CustomerCode = "KH_1",
                CustomerName = "Khách 1",
                FlagCreditFund = "1",
                FlagBranch = "1",
                ACId = "ac-1",
                ACName = "Audit User",
                ACAvatar = "/ac.png",
                ACEmail = "audit@cskh.vn",
                ACPhone = "0909000111",
                AuthorizeDTimeStart = "2026-01-01",
                FlagBG = "0"
            }, "admin");
            Assert.True(newUsr.Ok);
            Assert.Equal("NW_01", newUsr.Data!.NetworkID);
            Assert.Equal("ac-1", newUsr.Data.ACId);
            Assert.Equal("0", newUsr.Data.FlagBG);

            var updUsr = await ugSvc.UpdateUserAsync("audit@cskh.vn", new SysUserUpdateReq(ACName: "Audit V2"), "admin");
            Assert.True(updUsr.Ok);
            Assert.Equal("Audit V2", updUsr.Data!.ACName);
            Assert.Equal("ac-1", updUsr.Data.ACId);
            Assert.Equal("NW_01", updUsr.Data.NetworkID);

            var notFoundUsr = await ugSvc.UpdateUserAsync("no-one", new SysUserUpdateReq(UserName: "X"), "admin");
            Assert.False(notFoundUsr.Ok);
            Assert.Equal(SysUserGroupErr.Sys_User_CheckDB_UserCodeNotFound, notFoundUsr.ErrorCode);

            // 3) AddUserToGroup & RemoveUserFromGroup must sync usr.GroupName
            Assert.True((await ugSvc.AddUserToGroupAsync("GRP_AGENT", "audit@cskh.vn", "admin")).Ok);
            var afterAdd = await ugSvc.GetUserByCodeAsync("audit@cskh.vn");
            Assert.Equal("GRP_AGENT", afterAdd!.GroupName);

            Assert.True((await ugSvc.RemoveUserFromGroupAsync("GRP_AGENT", "audit@cskh.vn", "admin")).Ok);
            var afterRm = await ugSvc.GetUserByCodeAsync("audit@cskh.vn");
            Assert.Null(afterRm!.GroupName);

            Assert.True((await ugSvc.DeleteUserAsync("audit@cskh.vn")).Ok);
        }
    }
}
