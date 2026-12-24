using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniCSKH.Data;
using MiniCSKH.Models;
using MiniCSKH.Services;
using Xunit;

namespace MiniCSKH.Tests;

/// <summary>
/// Kiểm thử Wave 5:
///  1) Cpn_SurveyTicket / ET_TicketCpnSurvey / Cpn_ZaloCampaign / Cpn_ZaloCampaignDtl
///  2) Sys_User / Sys_Group / Sys_UserInGroup / Sys_AbilityViewEticket / Sys_AbilityViewCustomer
///  3) Mst_EstablishAllocateETicket / Sys_UserAutoAssignTicket / Mst_EstablishRemindETicket / Mst_EstablishReceiveNotifyETicket
/// </summary>
public class Wave5Tests
{
    private static async Task<(AppDbContext db, ICpnSurveyZaloService cpnSvc, ISysUserGroupService sysSvc, IEstablishWorkflowService estSvc, SqliteConnection conn)> NewCtx()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var db = new AppDbContext(opt, new TenantContext { OrgId = TenantContext.DefaultOrgId });
        await Seeder.SeedAsync(db);
        return (db, new CpnSurveyZaloService(db), new SysUserGroupService(db), new EstablishWorkflowService(db), conn);
    }

    [Fact]
    public async Task Cluster1_CpnSurveyTicket_And_CpnZaloCampaign_Crud_Guards_And_Calculations()
    {
        var (_, cpnSvc, _, _, conn) = await NewCtx();
        using (conn)
        {
            var svSeed = await cpnSvc.SearchSurveyTicketsAsync();
            Assert.Equal(2, svSeed.Total);

            // Guard: empty CpnSvTicketCode / duplicate / invalid status
            var emptyCode = await cpnSvc.CreateSurveyTicketAsync(new CpnSurveyTicket { CpnSvTicketCode = " ", CpnSvTicketName = "Test" }, "ha@cskh.vn");
            Assert.False(emptyCode.Ok);
            Assert.Equal(CpnSurveyZaloErr.Cpn_SurveyTicket_Save_InvalidCpnSvTicketCode, emptyCode.ErrorCode);

            var dupSv = await cpnSvc.CreateSurveyTicketAsync(new CpnSurveyTicket { CpnSvTicketCode = "SVT26120001", CpnSvTicketName = "Trùng" }, "ha@cskh.vn");
            Assert.False(dupSv.Ok);
            Assert.Equal(409, dupSv.HttpStatus);
            Assert.Equal(CpnSurveyZaloErr.Cpn_SurveyTicket_CheckDB_FrmSurveyExist, dupSv.ErrorCode);

            // Create SurveyTicket
            var crtSv = await cpnSvc.CreateSurveyTicketAsync(new CpnSurveyTicket
            {
                CpnSvTicketCode = "SVT_TEST_01",
                CpnSvTicketName = "Khảo sát sau bảo hành Q4",
                SurveyScope = CpnSurveyZaloConst.SCOPE_TICKET_TYPE,
                TicketType = "WARRANTY",
                CompleteDate = "2026-12-31",
                OrgNameCreate = "Trung tâm Bảo hành"
            }, "ha@cskh.vn");
            Assert.True(crtSv.Ok);

            // Partial update must NOT wipe SurveyScope, TicketType, OrgNameCreate
            var updSv = await cpnSvc.UpdateSurveyTicketAsync("SVT_TEST_01", new CpnSurveyTicketUpdateReq(CpnSvTicketName: "Khảo sát bảo hành V2"), "minh@cskh.vn");
            Assert.True(updSv.Ok);
            Assert.Equal("Khảo sát bảo hành V2", updSv.Data!.CpnSvTicketName);
            Assert.Equal(CpnSurveyZaloConst.SCOPE_TICKET_TYPE, updSv.Data.SurveyScope);
            Assert.Equal("WARRANTY", updSv.Data.TicketType);
            Assert.Equal("Trung tâm Bảo hành", updSv.Data.OrgNameCreate);

            // Approve workflow: PENDING -> APPROVE; second approve -> 409 CpnSvTKStatusNotMatched
            var app1 = await cpnSvc.ApproveSurveyTicketAsync("SVT_TEST_01", "ha@cskh.vn");
            Assert.True(app1.Ok);
            Assert.Equal(CpnSurveyZaloConst.STATUS_APPROVE, app1.Data!.CpnSvTKStatus);
            var app2 = await cpnSvc.ApproveSurveyTicketAsync("SVT_TEST_01", "ha@cskh.vn");
            Assert.False(app2.Ok);
            Assert.Equal(409, app2.HttpStatus);
            Assert.Equal(CpnSurveyZaloErr.Cpn_SurveyTicket_CheckDB_CpnSvTKStatusNotMatched, app2.ErrorCode);

            // Record responses & verify automatic stats calculation
            var rec1 = await cpnSvc.RecordTicketSurveyAsync("SVT_TEST_01", new EtTicketSurveyReq("TK_1", "CSAT_SCORE", "5", "Hài lòng", "KH1"), "ha@cskh.vn");
            var rec2 = await cpnSvc.RecordTicketSurveyAsync("SVT_TEST_01", new EtTicketSurveyReq("TK_2", "CSAT_SCORE", "4", "Hài lòng", "KH2"), "ha@cskh.vn");
            Assert.True(rec1.Ok);
            Assert.True(rec2.Ok);
            var svDetail = await cpnSvc.GetSurveyTicketDetailAsync("SVT_TEST_01");
            Assert.Equal(2, svDetail!.Campaign.QtyTicket);
            Assert.Equal(2, svDetail.Campaign.QtyRespond);
            Assert.Equal(90m, svDetail.Campaign.SatisfactionRate);

            // Exact == for code vs LIKE for name
            Assert.Equal(0, (await cpnSvc.SearchSurveyTicketsAsync(cpnSvTicketCode: "SVT_TEST")).Total);
            Assert.Equal(1, (await cpnSvc.SearchSurveyTicketsAsync(cpnSvTicketCode: "SVT_TEST_01", cpnSvTicketName: "bảo hành V2")).Total);

            // ZaloCampaign CRUD + phone validation + duplicate phone + send
            var zlSeed = await cpnSvc.SearchZaloCampaignsAsync();
            Assert.Equal(2, zlSeed.Total);

            var crtZl = await cpnSvc.CreateZaloCampaignAsync(new CpnZaloCampaign
            {
                ZaloCpnCode = "ZCPN_TEST_01",
                ZaloCpnName = "Thông báo nâng cấp ZNS",
                ZaloSendType = CpnSurveyZaloConst.ZALO_SEND_ZNS,
                SubFormCode = "ZNS_01",
                IDZNS = "998877"
            }, "ha@cskh.vn");
            Assert.True(crtZl.Ok);

            var badPhone = await cpnSvc.AddZaloRecipientAsync("ZCPN_TEST_01", new ZaloRecipientReq("KH1", "Khách 1", "123"), "ha@cskh.vn");
            Assert.False(badPhone.Ok);
            Assert.Equal(CpnSurveyZaloErr.CpnZaloCampaignDtlImport_InvalidCustomerPhone, badPhone.ErrorCode);

            var addP1 = await cpnSvc.AddZaloRecipientAsync("ZCPN_TEST_01", new ZaloRecipientReq("KH1", "Khách 1", "0908889991"), "ha@cskh.vn");
            Assert.True(addP1.Ok);

            var dupPhone = await cpnSvc.AddZaloRecipientAsync("ZCPN_TEST_01", new ZaloRecipientReq("KH2", "Khách 2", "0908889991"), "ha@cskh.vn");
            Assert.False(dupPhone.Ok);
            Assert.Equal(409, dupPhone.HttpStatus);
            Assert.Equal(CpnSurveyZaloErr.CpnZaloCampaignDtlImport_CustomerPhoneDuplicate, dupPhone.ErrorCode);

            var sendZl = await cpnSvc.ApproveAndSendZaloCampaignAsync("ZCPN_TEST_01", "ha@cskh.vn");
            Assert.True(sendZl.Ok);
            Assert.Equal(1, sendZl.Data!.QtySent);
            Assert.Equal(1, sendZl.Data.QtySuccess);
            Assert.Equal(CpnSurveyZaloConst.STATUS_FINISH, sendZl.Data.ZaloCpnStatus);

            Assert.True((await cpnSvc.DeleteSurveyTicketAsync("SVT_TEST_01")).Ok);
            Assert.True((await cpnSvc.DeleteZaloCampaignAsync("ZCPN_TEST_01")).Ok);
        }
    }

    [Fact]
    public async Task Cluster2_SysUser_And_SysGroup_Crud_Guards_Permissions_And_Membership()
    {
        var (_, _, sysSvc, _, conn) = await NewCtx();
        using (conn)
        {
            Assert.Equal(3, (await sysSvc.SearchUsersAsync()).Total);
            Assert.Equal(3, (await sysSvc.SearchGroupsAsync()).Total);

            // Guard: invalid department / duplicate user
            var badDept = await sysSvc.CreateUserAsync(new SysUser
            {
                UserCode = "new@cskh.vn",
                UserName = "Nhân viên mới",
                EMail = "new@cskh.vn",
                DepartmentCode = "NO_SUCH_DEPT"
            }, "admin");
            Assert.False(badDept.Ok);
            Assert.Equal(SysUserGroupErr.Sys_UserMapDepartment_Save_InvalidDepartmentCode, badDept.ErrorCode);

            var crtUser = await sysSvc.CreateUserAsync(new SysUser
            {
                UserCode = "tuan@cskh.vn",
                UserName = "Phạm Anh Tuấn",
                EMail = "tuan@cskh.vn",
                PhoneNo = "0907778899",
                DepartmentCode = "TECH",
                Position = "Chuyên viên",
                ExtId = "109"
            }, "admin");
            Assert.True(crtUser.Ok);

            // Partial update must NOT wipe DepartmentCode, PhoneNo, ExtId
            var updUser = await sysSvc.UpdateUserAsync("tuan@cskh.vn", new SysUserUpdateReq(UserName: "Phạm Anh Tuấn V2"), "admin");
            Assert.True(updUser.Ok);
            Assert.Equal("TECH", updUser.Data!.DepartmentCode);
            Assert.Equal("0907778899", updUser.Data.PhoneNo);
            Assert.Equal("109", updUser.Data.ExtId);

            // Create group + assign user + permissions
            var crtGrp = await sysSvc.CreateGroupAsync(new SysGroup
            {
                GroupCode = "GRP_QC",
                GroupName = "Kiểm soát chất lượng",
                GroupDesc = "Nhóm QA/QC"
            }, "admin");
            Assert.True(crtGrp.Ok);

            var addMem = await sysSvc.AddUserToGroupAsync("GRP_QC", "tuan@cskh.vn", "admin");
            Assert.True(addMem.Ok);

            // Cannot delete user while in group; cannot delete group while having members
            var delUserBlocked = await sysSvc.DeleteUserAsync("tuan@cskh.vn");
            Assert.False(delUserBlocked.Ok);
            Assert.Equal(409, delUserBlocked.HttpStatus);
            Assert.Equal(SysUserGroupErr.Sys_User_Delete_UserCode_DtimeUsedExist, delUserBlocked.ErrorCode);

            var delGrpBlocked = await sysSvc.DeleteGroupAsync("GRP_QC");
            Assert.False(delGrpBlocked.Ok);
            Assert.Equal(409, delGrpBlocked.HttpStatus);
            Assert.Equal(SysUserGroupErr.Sys_Group_HasMembers, delGrpBlocked.ErrorCode);

            // Save permissions (verify false values persist)
            var permRes = await sysSvc.SaveGroupPermissionsAsync("GRP_QC", new GroupPermissionReq(
                FlagViewUserAction: false,
                FlagViewDepartment: true,
                FlagViewCompany: false,
                FlagViewAll: false,
                FlagCtmViewOwner: true,
                FlagCtmViewDepartment: true,
                FlagCtmViewCompany: false,
                FlagCtmViewAll: false), "admin");
            Assert.True(permRes.Ok);

            var grpDetail = await sysSvc.GetGroupDetailAsync("GRP_QC");
            Assert.False(grpDetail!.AbilityEticket.FlagViewUserAction);
            Assert.True(grpDetail.AbilityEticket.FlagViewDepartment);
            Assert.True(grpDetail.AbilityCustomer.FlagCtmViewDepartment);
            Assert.Equal(1, grpDetail.Group.QtyUser);

            // Remove member then verify GroupName synced & delete cleanly
            Assert.True((await sysSvc.RemoveUserFromGroupAsync("GRP_QC", "tuan@cskh.vn", "admin")).Ok);
            var afterRemove = await sysSvc.GetUserByCodeAsync("tuan@cskh.vn");
            Assert.Null(afterRemove!.GroupName);
            Assert.True((await sysSvc.DeleteGroupAsync("GRP_QC")).Ok);
            Assert.True((await sysSvc.DeleteUserAsync("tuan@cskh.vn")).Ok);
        }
    }

    [Fact]
    public async Task Cluster3_EstablishAllocate_And_EstablishRemind_Crud_Guards_And_PartialUpdate()
    {
        var (_, _, _, estSvc, conn) = await NewCtx();
        using (conn)
        {
            Assert.Equal(2, (await estSvc.SearchAllocateAsync()).Total);
            Assert.Equal(2, (await estSvc.SearchRemindAsync()).Total);

            // Guard: FlagAssignAgent=true without AgentCode; invalid DepartmentCode
            var noAgent = await estSvc.CreateAllocateAsync(new MstEstablishAllocateETicket
            {
                AllocateETCode = "ALLOC_BAD",
                DepartmentCode = "CSKH",
                FlagAssignAgent = true
            }, "admin");
            Assert.False(noAgent.Ok);
            Assert.Equal(EstablishErr.Mst_EstablishAllocateETicket_Save_InvalidAgentCode, noAgent.ErrorCode);

            var badDept = await estSvc.CreateAllocateAsync(new MstEstablishAllocateETicket
            {
                AllocateETCode = "ALLOC_BAD2",
                DepartmentCode = "NO_DEPT"
            }, "admin");
            Assert.False(badDept.Ok);
            Assert.Equal(EstablishErr.Sys_UserAutoAssignTicket_Save_InvalidDepartmentCode, badDept.ErrorCode);

            // Create valid Allocate rule
            var crtAlloc = await estSvc.CreateAllocateAsync(new MstEstablishAllocateETicket
            {
                AllocateETCode = "ALLOC_VIP",
                DepartmentCode = "VIP",
                FlagAllocateEven = true,
                FlagAllMissedCall = true,
                FlagActive = true,
                Remark = "Phân bổ khách VIP"
            }, "admin");
            Assert.True(crtAlloc.Ok);

            // Partial update must NOT wipe FlagAllocateEven, FlagAllMissedCall, DepartmentCode
            var updAlloc = await estSvc.UpdateAllocateAsync("ALLOC_VIP", new EstablishAllocateUpdateReq(Remark: "Phân bổ VIP V2"), "admin");
            Assert.True(updAlloc.Ok);
            Assert.True(updAlloc.Data!.FlagAllocateEven);
            Assert.True(updAlloc.Data.FlagAllMissedCall);
            Assert.Equal("VIP", updAlloc.Data.DepartmentCode);
            Assert.Equal("Phân bổ VIP V2", updAlloc.Data.Remark);

            // Create Remind rule with FlagNotifySystem = false (verify default=true override works)
            var crtRem = await estSvc.CreateRemindAsync(new MstEstablishRemindETicket
            {
                EstablishID = "REMIND_VIP",
                FlagNotifySystem = false,
                FlagNotifyZalo = true,
                SubFormCodeZalo = "ZNS_VIP_REMIND",
                FlagActive = true,
                Remark = "Nhắc việc VIP"
            }, "admin");
            Assert.True(crtRem.Ok);
            Assert.False(crtRem.Data!.FlagNotifySystem);
            Assert.True(crtRem.Data.FlagNotifyZalo);

            // Partial update must NOT wipe SubFormCodeZalo or FlagNotifyZalo
            var updRem = await estSvc.UpdateRemindAsync("REMIND_VIP", new EstablishRemindUpdateReq(Remark: "Nhắc việc VIP V2"), "admin");
            Assert.True(updRem.Ok);
            Assert.False(updRem.Data!.FlagNotifySystem);
            Assert.True(updRem.Data.FlagNotifyZalo);
            Assert.Equal("ZNS_VIP_REMIND", updRem.Data.SubFormCodeZalo);

            // AutoAssign user & ReceiveNotify user
            var addAuto = await estSvc.AddAutoAssignUserAsync("VIP", "ha@cskh.vn", "admin");
            Assert.True(addAuto.Ok);
            var addRcv = await estSvc.AddReceiveNotifyAsync("lan@cskh.vn", "Ca chiều", "admin");
            Assert.True(addRcv.Ok);

            // Pagination test
            var paged = await estSvc.SearchAllocateAsync(page: 1, pageSize: 2);
            Assert.Equal(3, paged.Total);
            Assert.Equal(2, paged.Items.Count);

            Assert.True((await estSvc.RemoveAutoAssignUserAsync(addAuto.Data!.Id)).Ok);
            Assert.True((await estSvc.RemoveReceiveNotifyAsync(addRcv.Data!.Id)).Ok);
            Assert.True((await estSvc.DeleteAllocateAsync("ALLOC_VIP")).Ok);
            Assert.True((await estSvc.DeleteRemindAsync("REMIND_VIP")).Ok);
        }
    }
}
