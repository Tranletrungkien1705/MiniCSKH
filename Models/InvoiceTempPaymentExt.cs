using System.Text.Json.Serialization;

namespace MiniCSKH.Models;

// ════════════════════════════════════════════════════════════════════════════════════════════
//  PORT 1:1 từ 2023.8A.SkyCS (Wave 12 — Cụm 5: OS_Invoice_InvoiceTempDtl, Invoice_TempGroup, Invoice_CustomField*, Mst_Template, Payment*):
//   - 12.Dev.Common/idn.SkyCS.Constants/Const.Main.cs
//   - 12.Dev.Common/idn.SkyCS.Constants/RegisterCenter/Error.idN.TVAN.VN.Cloud.cs
// ════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>Mã lỗi canonical port 1:1 Error.idN.TVAN.VN.Cloud.cs.</summary>
public static class InvoiceTempPaymentExtErr
{
    public const string Invoice_TempGroup_CheckDB_InvoiceTGroupCodeNotFound = "ErrHTC.Invoice_TempGroup_CheckDB_InvoiceTGroupCodeNotFound";
    public const string Invoice_TempGroup_CheckDB_InvoiceTGroupCodeExist = "ErrHTC.Invoice_TempGroup_CheckDB_InvoiceTGroupCodeExist";
    public const string Invoice_TempGroup_Create_InvalidInvoiceTGroupCode = "ErrHTC.Invoice_TempGroup_Create_InvalidInvoiceTGroupCode";
    public const string Invoice_TempGroup_Create_InvalidInvoiceTGroupName = "ErrHTC.Invoice_TempGroup_Create_InvalidInvoiceTGroupName";

    public const string WAS_Mst_Template_Get = "ErridnSkyCS.WAS_Mst_Template_Get";
    public const string WAS_Mst_Template_Create = "ErridnSkyCS.WAS_Mst_Template_Create";
    public const string WAS_Mst_Template_Update = "ErridnSkyCS.WAS_Mst_Template_Update";
    public const string WAS_Mst_Template_Delete = "ErridnSkyCS.WAS_Mst_Template_Delete";

    public const string Mst_PaymentMethods_CheckDB_PaymentMethodsNotFound = "ErridnSkyCS.Mst_PaymentMethods_CheckDB_PaymentMethodsNotFound";
    public const string Mst_PaymentMethods_CheckDB_PaymentMethodsExist = "ErridnSkyCS.Mst_PaymentMethods_CheckDB_PaymentMethodsExist";
    public const string Mst_PaymentMethods_Get = "ErridnSkyCS.Mst_PaymentMethods_Get";
}

/// <summary>Chi tiết dòng hóa đơn mẫu OS. Port 1:1 <c>TblOS_Invoice_InvoiceTempDtl</c>.</summary>
public class OsInvoiceInvoiceTempDtl : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string InvoiceCode { get; set; } = "";             // TblOS_Invoice_InvoiceTempDtl.InvoiceCode
    public int Idx { get; set; } = 1;                         // TblOS_Invoice_InvoiceTempDtl.Idx
    public string? NetworkID { get; set; }                    // TblOS_Invoice_InvoiceTempDtl.NetworkID
    public string? SpecCode { get; set; }                     // TblOS_Invoice_InvoiceTempDtl.SpecCode
    public string SpecName { get; set; } = "";                // TblOS_Invoice_InvoiceTempDtl.SpecName
    public string? ProductID { get; set; }                    // TblOS_Invoice_InvoiceTempDtl.ProductID
    public string? ProductName { get; set; }                  // TblOS_Invoice_InvoiceTempDtl.ProductName
    public string? VATRateCode { get; set; }                  // TblOS_Invoice_InvoiceTempDtl.VATRateCode
    public decimal VATRate { get; set; }                      // TblOS_Invoice_InvoiceTempDtl.VATRate
    public string? UnitCode { get; set; }                     // TblOS_Invoice_InvoiceTempDtl.UnitCode
    public string? UnitName { get; set; }                     // TblOS_Invoice_InvoiceTempDtl.UnitName
    public decimal UnitPrice { get; set; }                    // TblOS_Invoice_InvoiceTempDtl.UnitPrice
    public decimal Qty { get; set; } = 1m;                    // TblOS_Invoice_InvoiceTempDtl.Qty
    public decimal ValInvoice { get; set; }                   // TblOS_Invoice_InvoiceTempDtl.ValInvoice
    public decimal ValTax { get; set; }                       // TblOS_Invoice_InvoiceTempDtl.ValTax
    public string? InventoryCode { get; set; }                // TblOS_Invoice_InvoiceTempDtl.InventoryCode
    public decimal DiscountRate { get; set; }                 // TblOS_Invoice_InvoiceTempDtl.DiscountRate
    public decimal ValDiscount { get; set; }                  // TblOS_Invoice_InvoiceTempDtl.ValDiscount
    public string? InvoiceDtlStatus { get; set; }             // TblOS_Invoice_InvoiceTempDtl.InvoiceDtlStatus
    public string? Remark { get; set; }                       // TblOS_Invoice_InvoiceTempDtl.Remark
    public string? InvoiceDCF1 { get; set; }                  // TblOS_Invoice_InvoiceTempDtl.InvoiceDCF1
    public string? InvoiceDCF2 { get; set; }                  // TblOS_Invoice_InvoiceTempDtl.InvoiceDCF2
    public string? InvoiceDCF3 { get; set; }                  // TblOS_Invoice_InvoiceTempDtl.InvoiceDCF3
    public string? InvoiceDCF4 { get; set; }                  // TblOS_Invoice_InvoiceTempDtl.InvoiceDCF4
    public string? InvoiceDCF5 { get; set; }                  // TblOS_Invoice_InvoiceTempDtl.InvoiceDCF5
    public string? LogLUDTimeUTC { get; set; }                // TblOS_Invoice_InvoiceTempDtl.LogLUDTimeUTC
    public string? LogLUBy { get; set; }                      // TblOS_Invoice_InvoiceTempDtl.LogLUBy
}

/// <summary>Nhóm mẫu hóa đơn. Port 1:1 <c>TblInvoice_TempGroup</c>.</summary>
public class InvoiceTempGroup : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string InvoiceTGroupCode { get; set; } = "";       // TblInvoice_TempGroup.InvoiceTGroupCode
    public string? NetworkID { get; set; }                    // TblInvoice_TempGroup.NetworkID
    public string? MST { get; set; }                          // TblInvoice_TempGroup.MST
    public string? VATType { get; set; }                      // TblInvoice_TempGroup.VATType
    public string InvoiceTGroupName { get; set; } = "";       // TblInvoice_TempGroup.InvoiceTGroupName
    public string? InvoiceTGroupBody { get; set; }            // TblInvoice_TempGroup.InvoiceTGroupBody
    public string? FilePathThumbnail { get; set; }            // TblInvoice_TempGroup.FilePathThumbnail
    public string? Spec_Prd_Type { get; set; }                // TblInvoice_TempGroup.Spec_Prd_Type
    public string FlagActive { get; set; } = "1";             // TblInvoice_TempGroup.FlagActive
}

/// <summary>Trường tùy chỉnh hóa đơn (Header). Port 1:1 <c>TblInvoice_CustomField</c>.</summary>
public class InvoiceCustomField : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string InvoiceCustomFieldCode { get; set; } = "";  // TblInvoice_CustomField.InvoiceCustomFieldCode
    public string? SrcOrgID { get; set; }                     // TblInvoice_CustomField.OrgID -> SrcOrgID
    public string? NetworkID { get; set; }                    // TblInvoice_CustomField.NetworkID
    public string InvoiceCustomFieldName { get; set; } = "";  // TblInvoice_CustomField.InvoiceCustomFieldName
    public string DBPhysicalType { get; set; } = "nvarchar";  // TblInvoice_CustomField.DBPhysicalType
    public string FlagActive { get; set; } = "1";             // TblInvoice_CustomField.FlagActive
}

/// <summary>Trường tùy chỉnh chi tiết hóa đơn (Detail). Port 1:1 <c>TblInvoice_DtlCustomField</c>.</summary>
public class InvoiceDtlCustomField : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string InvoiceDtlCustomFieldCode { get; set; } = ""; // TblInvoice_DtlCustomField.InvoiceDtlCustomFieldCode
    public string? SrcOrgID { get; set; }                       // TblInvoice_DtlCustomField.OrgID -> SrcOrgID
    public string? NetworkID { get; set; }                      // TblInvoice_DtlCustomField.NetworkID
    public string InvoiceDtlCustomFieldName { get; set; } = ""; // TblInvoice_DtlCustomField.InvoiceDtlCustomFieldName
    public string DBPhysicalType { get; set; } = "nvarchar";    // TblInvoice_DtlCustomField.DBPhysicalType
    public string FlagActive { get; set; } = "1";               // TblInvoice_DtlCustomField.FlagActive
}

/// <summary>Mẫu chứng từ/tài liệu dùng chung. Port 1:1 <c>TblMst_Template</c>.</summary>
public class MstTemplate : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string TplCodeSys { get; set; } = "";              // TblMst_Template.TplCodeSys
    public string? NetworkID { get; set; }                    // TblMst_Template.NetworkID
    public string? SrcOrgID { get; set; }                     // TblMst_Template.OrgID -> SrcOrgID
    public string? CatTplType { get; set; }                   // TblMst_Template.CatTplType
    public string TplCode { get; set; } = "";                 // TblMst_Template.TplCode
    public string TplName { get; set; } = "";                 // TblMst_Template.TplName
    public string? TplDesc { get; set; }                      // TblMst_Template.TplDesc
    public string? TplAvatar { get; set; }                    // TblMst_Template.TplAvatar
    public string FlagESign { get; set; } = "0";              // TblMst_Template.FlagESign
    public string FlagAttachFile { get; set; } = "0";         // TblMst_Template.FlagAttachFile
    public string FlagSignFlowIdx { get; set; } = "0";        // TblMst_Template.FlagSignFlowIdx
    public string FlagActive { get; set; } = "1";             // TblMst_Template.FlagActive
    public string? LogLUDTimeUTC { get; set; }                // TblMst_Template.LogLUDTimeUTC
    public string? LogLUBy { get; set; }                      // TblMst_Template.LogLUBy
}

/// <summary>Phương thức thanh toán. Port 1:1 <c>TblMst_PaymentMethods</c>.</summary>
public class MstPaymentMethod : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string PaymentMethodCode { get; set; } = "";       // TblMst_PaymentMethods.PaymentMethodCode
    public string? NetworkID { get; set; }                    // TblMst_PaymentMethods.NetworkID
    public string PaymentMethodName { get; set; } = "";       // TblMst_PaymentMethods.PaymentMethodName
    public string? Remark { get; set; }                       // TblMst_PaymentMethods.Remark
    public string FlagActive { get; set; } = "1";             // TblMst_PaymentMethods.FlagActive
    public string? LogLUDTimeUTC { get; set; }                // TblMst_PaymentMethods.LogLUDTimeUTC
    public string? LogLUBy { get; set; }                      // TblMst_PaymentMethods.LogLUBy
    public string? PmtMethodType { get; set; } // Nhóm phương thức
    public string? IntegrationGateway { get; set; } // Cổng thanh toán liên kết
    public decimal FeePercent { get; set; } = 0; // Phí giao dịch (%)
    public int SettlementDays { get; set; } = 1; // Thời gian đối soát (ngày)
    public bool SupportRefund { get; set; } = true; // Hỗ trợ hoàn tiền
}

/// <summary>Loại phương thức thanh toán. Port 1:1 <c>TblMst_PmtMethodType</c>.</summary>
public class MstPmtMethodType : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string PmtMethodType { get; set; } = "";           // TblMst_PmtMethodType.PmtMethodType
    public string PmtMethodTypeName { get; set; } = "";       // TblMst_PmtMethodType.PmtMethodTypeName
    public string FlagActive { get; set; } = "1";             // TblMst_PmtMethodType.FlagActive
    public string? CategoryGroup { get; set; } // Nhóm thanh toán
    public bool IsInstantConfirm { get; set; } = true; // Xác nhận tức thì
    public bool RequiresWebhook { get; set; } = true; // Cần Webhook đối soát
    public string? CurrencySupported { get; set; } // Tiền tệ hỗ trợ
    public string? Description { get; set; } // Mô tả chi tiết
    public string? LogLUDTimeUTC { get; set; } // Cập nhật gần nhất
}

/// <summary>Lệnh thanh toán đơn hàng. Port 1:1 <c>TblPmt_PaymentOrder</c>.</summary>
public class PmtPaymentOrder : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string PmtOrdNoSys { get; set; } = "";             // TblPmt_PaymentOrder.PmtOrdNoSys
    public string? NetworkID { get; set; }                    // TblPmt_PaymentOrder.NetworkID
    public string? SrcOrgID { get; set; }                     // TblPmt_PaymentOrder.OrgID -> SrcOrgID
    public string? CustomerCodeSysUser { get; set; }          // TblPmt_PaymentOrder.CustomerCodeSysUser
    public string? CustomerCodeUser { get; set; }             // TblPmt_PaymentOrder.CustomerCodeUser
    public string? CustomerNameUser { get; set; }             // TblPmt_PaymentOrder.CustomerNameUser
    public string PmtOrdType { get; set; } = "ORDER";         // TblPmt_PaymentOrder.PmtOrdType
    public string? PmtOrdNoPayGate { get; set; }              // TblPmt_PaymentOrder.PmtOrdNoPayGate
    public string? PmtPayGateOSCode { get; set; }             // TblPmt_PaymentOrder.PmtPayGateOSCode
    public string? PmtMethodType { get; set; }                // TblPmt_PaymentOrder.PmtMethodType
    public string? OrderNoSys { get; set; }                   // TblPmt_PaymentOrder.OrderNoSys
    public string? OrderSysType { get; set; }                 // TblPmt_PaymentOrder.OrderSysType
    public string? UserCodeOwner { get; set; }                // TblPmt_PaymentOrder.UserCodeOwner
    public decimal PmtVal { get; set; }                       // TblPmt_PaymentOrder.PmtVal
    public string CurrencyCode { get; set; } = "VND";         // TblPmt_PaymentOrder.CurrencyCode
    public decimal ExchangeRate { get; set; } = 1m;           // TblPmt_PaymentOrder.ExchangeRate
    public string? CreateDTimeUTC { get; set; }               // TblPmt_PaymentOrder.CreateDTimeUTC
    public string? CreateBy { get; set; }                     // TblPmt_PaymentOrder.CreateBy
    public string? CreateByCustomerCodeSys { get; set; }      // TblPmt_PaymentOrder.CreateByCustomerCodeSys
    public string? CreateByCustomerCode { get; set; }         // TblPmt_PaymentOrder.CreateByCustomerCode
    public string? CreateByCustomerName { get; set; }         // TblPmt_PaymentOrder.CreateByCustomerName
    public string? ProcessDTimeUTC { get; set; }              // TblPmt_PaymentOrder.ProcessDTimeUTC
    public string? ProcessBy { get; set; }                    // TblPmt_PaymentOrder.ProcessBy
    public string? ProcessByCustomerCodeSys { get; set; }     // TblPmt_PaymentOrder.ProcessByCustomerCodeSys
    public string? ProcessByCustomerCode { get; set; }        // TblPmt_PaymentOrder.ProcessByCustomerCode
    public string? ProcessByCustomerName { get; set; }        // TblPmt_PaymentOrder.ProcessByCustomerName
    public string? ApprDTimeUTC { get; set; }                 // TblPmt_PaymentOrder.ApprDTimeUTC
    public string? ApprBy { get; set; }                       // TblPmt_PaymentOrder.ApprBy
    public string? ApprByCustomerCodeSys { get; set; }        // TblPmt_PaymentOrder.ApprByCustomerCodeSys
    public string? ApprByCustomerCode { get; set; }           // TblPmt_PaymentOrder.ApprByCustomerCode
    public string? ApprByCustomerName { get; set; }           // TblPmt_PaymentOrder.ApprByCustomerName
    public string? CancelDTimeUTC { get; set; }               // TblPmt_PaymentOrder.CancelDTimeUTC
    public string? CancelBy { get; set; }                     // TblPmt_PaymentOrder.CancelBy
    public string? CancelByCustomerCodeSys { get; set; }      // TblPmt_PaymentOrder.CancelByCustomerCodeSys
    public string? CancelByCustomerCode { get; set; }         // TblPmt_PaymentOrder.CancelByCustomerCode
    public string? CancelByCustomerName { get; set; }         // TblPmt_PaymentOrder.CancelByCustomerName
    public string PmtStatus { get; set; } = "PENDING";        // TblPmt_PaymentOrder.PmtStatus
    public string? Remark { get; set; }                       // TblPmt_PaymentOrder.Remark
    public string? ct_CustomerCode { get; set; }              // TblPmt_PaymentOrder.ct_CustomerCode
    public string? ct_CustomerName { get; set; }              // TblPmt_PaymentOrder.ct_CustomerName
}
