using System.Text.Json.Serialization;

namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 12 — Cụm 3: MD_MetaScreenTemplate, MD_MetaColGroup, ET_MetaColumn, CtmMap_MetaColumnCtmColumn, View_*):
//   - 12.Dev.Common/idn.SkyCS.Constants/Const.Main.cs (Tbl_MD_MetaScreenTemplate, Tbl_MD_MetaColGroup, Tbl_ET_MetaColumn, TblCtmMap_MetaColumnCtmColumn, TblView_GroupView, TblView_ColumnView, TblView_ColumnInGroup)
//   - 12.Dev.Common/idn.SkyCS.Constants/Error.idN.SkyCS.Master.cs
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Mã lỗi canonical port 1:1 Error.idN.SkyCS.Master.cs.</summary>
public static class MdScreenMetaExtErr
{
    public const string Mst_MetaColGroup_CheckDB_MetaColGroupNotFound = "ErridnSkyCS.Mst_MetaColGroup_CheckDB_MetaColGroupNotFound";
    public const string Mst_MetaColGroup_CheckDB_MetaColGroupExist = "ErridnSkyCS.Mst_MetaColGroup_CheckDB_MetaColGroupExist";

    public const string ET_MetaColumn_CheckDB_MetaColumnNotFound = "ErridnSkyCS.ET_MetaColumn_CheckDB_MetaColumnNotFound";
    public const string ET_MetaColumn_CheckDB_MetaColumnExist = "ErridnSkyCS.ET_MetaColumn_CheckDB_MetaColumnExist";
    public const string ET_MetaColumn_Create_InvalidInput = "ErridnSkyCS.ET_MetaColumn_Create_InvalidInput";
    public const string ET_MetaColumn_Update_InvalidInput = "ErridnSkyCS.ET_MetaColumn_Update_InvalidInput";
    public const string ET_MetaColumn_Delete_InvalidInput = "ErridnSkyCS.ET_MetaColumn_Delete_InvalidInput";

    public const string ET_MetaScreenTemplate_Create_InvalidInput = "ErridnSkyCS.ET_MetaScreenTemplate_Create_InvalidInput";
    public const string ET_MetaScreenTemplate_Update_InvalidInput = "ErridnSkyCS.ET_MetaScreenTemplate_Update_InvalidInput";
    public const string ET_MetaScreenTemplate_Delete_InvalidInput = "ErridnSkyCS.ET_MetaScreenTemplate_Delete_InvalidInput";
}

/// <summary>Template màn hình động MasterData. Port 1:1 <c>Tbl_MD_MetaScreenTemplate</c>.</summary>
public class MdMetaScreenTemplate : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string? SrcOrgID { get; set; }                     // Tbl_MD_MetaScreenTemplate.OrgID -> SrcOrgID
    public string ScrTplCodeSys { get; set; } = "";           // Tbl_MD_MetaScreenTemplate.ScrTplCodeSys
    public string? SolutionCode { get; set; }                 // Tbl_MD_MetaScreenTemplate.SolutionCode
    public string? NetworkID { get; set; }                    // Tbl_MD_MetaScreenTemplate.NetworkID
    public string ScrTplCode { get; set; } = "";              // Tbl_MD_MetaScreenTemplate.ScrTplCode
    public string ScrTplName { get; set; } = "";              // Tbl_MD_MetaScreenTemplate.ScrTplName
    public string FlagActive { get; set; } = "1";             // Tbl_MD_MetaScreenTemplate.FlagActive
    public string? LogLUDTimeUTC { get; set; }                // Tbl_MD_MetaScreenTemplate.LogLUDTimeUTC
    public string? LogLUBy { get; set; }                      // Tbl_MD_MetaScreenTemplate.LogLUBy
}

/// <summary>Nhóm cột động MasterData. Port 1:1 <c>Tbl_MD_MetaColGroup</c>.</summary>
public class MdMetaColGroup : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string? SrcOrgID { get; set; }                     // Tbl_MD_MetaColGroup.OrgID -> SrcOrgID
    public string ColGrpCodeSys { get; set; } = "";           // Tbl_MD_MetaColGroup.ColGrpCodeSys
    public string? NetworkID { get; set; }                    // Tbl_MD_MetaColGroup.NetworkID
    public string ScrTplCodeSys { get; set; } = "";           // Tbl_MD_MetaColGroup.ScrTplCodeSys
    public string ColGrpCode { get; set; } = "";              // Tbl_MD_MetaColGroup.ColGrpCode
    public string ColGrpName { get; set; } = "";              // Tbl_MD_MetaColGroup.ColGrpName
    public int OrderIdx { get; set; } = 1;                    // Tbl_MD_MetaColGroup.OrderIdx
    public string FlagActive { get; set; } = "1";             // Tbl_MD_MetaColGroup.FlagActive
    public string? LogLUDTimeUTC { get; set; }                // Tbl_MD_MetaColGroup.LogLUDTimeUTC
    public string? LogLUBy { get; set; }                      // Tbl_MD_MetaColGroup.LogLUBy
}

/// <summary>Định nghĩa cột động eTicket (bảng cấu hình). Port 1:1 <c>Tbl_ET_MetaColumn</c>.</summary>
public class EtMetaColumn : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string? SrcOrgID { get; set; }                     // Tbl_ET_MetaColumn.OrgID -> SrcOrgID
    public string TicketColCfgCodeSys { get; set; } = "";     // Tbl_ET_MetaColumn.TicketColCfgCodeSys
    public string? NetworkID { get; set; }                    // Tbl_ET_MetaColumn.NetworkID
    public string ColCode { get; set; } = "";                 // Tbl_ET_MetaColumn.ColCode
    public string ColDataType { get; set; } = "TEXT";         // Tbl_ET_MetaColumn.ColDataType
    public string ColCaption { get; set; } = "";              // Tbl_ET_MetaColumn.ColCaption
    public string? DTimeUsed { get; set; }                    // Tbl_ET_MetaColumn.DTimeUsed
    public string FlagIsColDynamic { get; set; } = "1";       // Tbl_ET_MetaColumn.FlagIsColDynamic
    public string FlagExportExcel { get; set; } = "1";        // Tbl_ET_MetaColumn.FlagExportExcel
    public string FlagActive { get; set; } = "1";             // Tbl_ET_MetaColumn.FlagActive
    public string? LogLUDTimeUTC { get; set; }                // Tbl_ET_MetaColumn.LogLUDTimeUTC
    public string? LogLUBy { get; set; }                      // Tbl_ET_MetaColumn.LogLUBy
}

/// <summary>Ánh xạ cột động sang cột khách hàng. Port 1:1 <c>TblCtmMap_MetaColumnCtmColumn</c>.</summary>
public class CtmMapMetaColumnCtmColumn : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string? SrcOrgID { get; set; }                     // TblCtmMap_MetaColumnCtmColumn.OrgID -> SrcOrgID
    public string ColCodeSys { get; set; } = "";              // TblCtmMap_MetaColumnCtmColumn.ColCodeSys
    public string CtmCol { get; set; } = "";                  // TblCtmMap_MetaColumnCtmColumn.CtmCol
    public string? NetworkID { get; set; }                    // TblCtmMap_MetaColumnCtmColumn.NetworkID
    public string FlagActive { get; set; } = "1";             // TblCtmMap_MetaColumnCtmColumn.FlagActive
    public string? LogLUDTimeUTC { get; set; }                // TblCtmMap_MetaColumnCtmColumn.LogLUDTimeUTC
    public string? LogLUBy { get; set; }                      // TblCtmMap_MetaColumnCtmColumn.LogLUBy
    public string? ColCaption { get; set; } // Nhãn cột hiển thị
    public string? ColDataType { get; set; } // Kiểu dữ liệu cột
    public int OrderIdx { get; set; } = 1; // Thứ tự hiển thị
    public bool IsRequired { get; set; } = false; // Bắt buộc nhập
    public string? Remark { get; set; } // Ghi chú ánh xạ
}

/// <summary>Nhóm hiển thị cột (GroupView). Port 1:1 <c>TblView_GroupView</c>.</summary>
public class ViewGroupView : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string GroupViewCode { get; set; } = "";           // TblView_GroupView.GroupViewCode
    public string? NetworkID { get; set; }                    // TblView_GroupView.NetworkID
    public string GroupViewName { get; set; } = "";           // TblView_GroupView.GroupViewName
    public string? Remark { get; set; }                       // TblView_GroupView.Remark
    public string FlagActive { get; set; } = "1";             // TblView_GroupView.FlagActive
    public string? ScreenCode { get; set; } // Mã màn hình áp dụng
    public string? LayoutMode { get; set; } // Kiểu bố cục bảng
    public int DefaultPageSize { get; set; } = 15; // Số dòng mặc định
    public bool IsDefaultView { get; set; } = true; // Giao diện mặc định
    public string? LogLUDTimeUTC { get; set; } // Cập nhật gần nhất
}

/// <summary>Cấu hình cột hiển thị (ColumnView). Port 1:1 <c>TblView_ColumnView</c>.</summary>
public class ViewColumnView : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string ColumnViewCode { get; set; } = "";          // TblView_ColumnView.ColumnViewCode
    public string? NetworkID { get; set; }                    // TblView_ColumnView.NetworkID
    public string ColumnViewName { get; set; } = "";          // TblView_ColumnView.ColumnViewName
    public string? Remark { get; set; }                       // TblView_ColumnView.Remark
    public string FlagActive { get; set; } = "1";             // TblView_ColumnView.FlagActive
    public string? FieldKey { get; set; } // Trường dữ liệu JSON
    public string? DataType { get; set; } // Kiểu định dạng
    public string? Align { get; set; } // Căn lề cột
    public bool IsSortable { get; set; } = true; // Cho phép sắp xếp
    public string? LogLUDTimeUTC { get; set; } // Cập nhật gần nhất
}

/// <summary>Gán cột hiển thị vào nhóm hiển thị. Port 1:1 <c>TblView_ColumnInGroup</c>.</summary>
public class ViewColumnInGroup : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string GroupViewCode { get; set; } = "";           // TblView_ColumnInGroup.GroupViewCode
    public string? NetworkID { get; set; }                    // TblView_ColumnInGroup.NetworkID
    public string ColumnViewCode { get; set; } = "";          // TblView_ColumnInGroup.ColumnViewCode
    public string? Remark { get; set; }                       // TblView_ColumnInGroup.Remark
    public string FlagActive { get; set; } = "1";             // TblView_ColumnInGroup.FlagActive
    public string? ColumnViewName { get; set; } // Tên cột hiển thị
    public int OrderIdx { get; set; } = 1; // Thứ tự cột
    public int WidthPx { get; set; } = 140; // Độ rộng mặc định (px)
    public bool IsPinned { get; set; } = false; // Cố định cột trái
    public string? LogLUDTimeUTC { get; set; } // Cập nhật gần nhất
}
