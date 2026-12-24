const BASE = '/api/v1'

export function qs(params = {}) {
  const sp = new URLSearchParams()
  for (const [k, v] of Object.entries(params)) {
    if (v !== undefined && v !== null && String(v).trim() !== '') {
      sp.set(k, String(v).trim())
    }
  }
  const s = sp.toString()
  return s ? `?${s}` : ''
}

export async function apiFetch(path, opts = {}) {
  const url = path.startsWith('/api/') || path.startsWith('/Mst') || path.startsWith('/Rpt') || path.startsWith('/Guest')
    ? path
    : BASE + path
  const res = await fetch(url, {
    credentials: 'same-origin',
    headers: { 'Content-Type': 'application/json', ...(opts.headers || {}) },
    ...opts,
    body: opts.body !== undefined ? JSON.stringify(opts.body) : undefined
  })
  const text = await res.text()
  let data = null
  try { data = text ? JSON.parse(text) : null } catch { data = text }
  if (!res.ok) {
    const code = data?.errorCode ? `[${data.errorCode}] ` : ''
    const msg = data?.error || data?.message || data?.title || (typeof data === 'string' && data) || `Lỗi HTTP ${res.status}`
    throw new Error(code + msg)
  }
  return data
}

export function extractList(data) {
  if (!data) return { items: [], total: 0, page: 1, pageSize: 20 }
  if (Array.isArray(data)) return { items: data, total: data.length, page: 1, pageSize: data.length || 20 }
  const items = data.items || data.Items || data.data || data.Data || data.rows || data.Rows || data.results || []
  const arr = Array.isArray(items) ? items : []
  const total = data.total ?? data.Total ?? data.totalCount ?? data.TotalCount ?? arr.length
  const page = data.page ?? data.Page ?? 1
  const pageSize = data.pageSize ?? data.PageSize ?? 20
  return { items: arr, total, page, pageSize, raw: data }
}

export function downloadCsv(path, params = {}) {
  const url = (path.startsWith('/api/') || path.startsWith('/Mst') || path.startsWith('/Rpt') ? path : BASE + path) + qs(params)
  window.open(url, '_blank')
}

export async function downloadBlob(path, fallbackName, opts = {}) {
  const url = path.startsWith('/api/') ? path : BASE + path
  const res = await fetch(url, {
    credentials: 'same-origin',
    method: opts.method || 'GET',
    headers: opts.body !== undefined ? { 'Content-Type': 'application/json', ...(opts.headers || {}) } : opts.headers,
    body: opts.body !== undefined ? JSON.stringify(opts.body) : undefined
  })
  if (!res.ok) {
    const txt = await res.text().catch(() => '')
    throw new Error(txt || `Lỗi xuất tệp (${res.status})`)
  }
  const blob = await res.blob()
  const cd = res.headers.get('Content-Disposition') || ''
  const m = /filename\*=UTF-8''([^;]+)|filename="?([^";]+)"?/i.exec(cd)
  const fileName = m ? decodeURIComponent(m[1] || m[2]) : fallbackName
  const objUrl = URL.createObjectURL(blob)
  const isPdf = /\.pdf(\?|$)/i.test(fileName || '') || /\.pdf(\?|$)/i.test(path || '') || blob.type === 'application/pdf'
  if (isPdf && typeof window !== 'undefined' && typeof window.__VINACORE_OPEN_PDF_PREVIEW__ === 'function') {
    window.__VINACORE_OPEN_PDF_PREVIEW__({ url: objUrl, title: opts?.body?.title || fileName, fileName, revokeOnClose: true })
    return
  }
  const a = document.createElement('a')
  a.href = objUrl
  a.download = fileName
  document.body.appendChild(a)
  a.click()
  document.body.removeChild(a)
  setTimeout(() => URL.revokeObjectURL(objUrl), 1500)
}

export function exportRowsToCsv(filename, rows) {
  if (!rows || rows.length === 0) return
  const keys = Object.keys(rows[0]).filter(k => rows[0][k] === null || typeof rows[0][k] !== 'object')
  const esc = v => {
    const s = v === null || v === undefined ? '' : String(v)
    return /[",\r\n]/.test(s) ? `"${s.replace(/"/g, '""')}"` : s
  }
  const lines = [keys.join(','), ...rows.map(r => keys.map(k => esc(r[k])).join(','))]
  const blob = new Blob(['\uFEFF' + lines.join('\r\n')], { type: 'text/csv;charset=utf-8;' })
  const a = document.createElement('a')
  a.href = URL.createObjectURL(blob)
  a.download = filename.endsWith('.csv') ? filename : filename + '.csv'
  document.body.appendChild(a)
  a.click()
  document.body.removeChild(a)
  URL.revokeObjectURL(a.href)
}

export function fmtNum(n) {
  if (n === null || n === undefined || n === '') return '—'
  const v = Number(n)
  return Number.isNaN(v) ? String(n) : v.toLocaleString('vi-VN')
}

export function fmtDate(s) {
  if (!s) return '—'
  const d = new Date(s)
  return Number.isNaN(d.getTime()) ? String(s) : d.toLocaleDateString('vi-VN')
}

export function fmtDateTime(s) {
  if (!s) return '—'
  const d = new Date(s)
  return Number.isNaN(d.getTime()) ? String(s) : d.toLocaleString('vi-VN')
}

export function todayIso() {
  return new Date().toISOString().slice(0, 10)
}

export function addDaysIso(days) {
  const d = new Date()
  d.setDate(d.getDate() + days)
  return d.toISOString().slice(0, 10)
}

export function deadlineStr(hours = 24) {
  const d = new Date(Date.now() + hours * 3600 * 1000)
  const pad = n => String(n).padStart(2, '0')
  return `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())} ${pad(d.getHours())}:${pad(d.getMinutes())}:00`
}

// Hằng số nghiệp vụ CSKH & eTicket V20
export const ET_STATUSES = [
  'NEW', 'OPEN', 'ASSIGNED', 'PROCESSING',
  'ONHOLD', 'ONHOLD_CUSTOMER', 'ONHOLD_3RD', 'PENDING',
  'ESCALATED', 'SOLVED', 'REOPENED', 'CLOSED', 'CANCEL', 'CANCELLED'
]
export const ET_PRIORITIES = ['LOW', 'NORMAL', 'HIGH', 'URGENT']
export const ET_TYPES = [
  { code: 'SUPPORT', name: 'Yêu cầu hỗ trợ' },
  { code: 'COMPLAINT', name: 'Khiếu nại' },
  { code: 'INCIDENT', name: 'Sự cố kỹ thuật' },
  { code: 'BILLING', name: 'Hóa đơn / Thanh toán' },
  { code: 'CONSULT', name: 'Tư vấn' },
  { code: 'WARRANTY', name: 'Bảo hành' },
]
export const ET_CHANNELS = ['CALL', 'EMAIL', 'ZALO', 'FACEBOOK', 'CHAT', 'PORTAL', 'SMS', 'DIRECT']
export const ET_SOURCES = ['HOTLINE', 'EMAIL', 'ZALO_OA', 'FANPAGE', 'WEB_PORTAL', 'AGENT']

export const LEGACY_STATUS = ['Mới', 'Đang xử lý', 'Chờ khách', 'Đã giải quyết', 'Đã đóng', 'Đã hủy']
export const LEGACY_PRIORITY = ['Thấp', 'Bình thường', 'Cao', 'Khẩn cấp']
export const LEGACY_CHANNELS = ['Web', 'Email', 'Zalo', 'Điện thoại', 'Facebook']

// Lookups cho Popup Picker toàn hệ thống
export const lookups = {
  customers: (q = '') => apiFetch('/customers' + qs({ q, page: 1, pageSize: 100 })).then(extractList),
  sysUsers: (q = '') => apiFetch('/sys-users' + qs({ userName: q, page: 1, pageSize: 100 })).then(extractList),
  agents: () => apiFetch('/agents').then(extractList),
  departments: (q = '') => apiFetch('/departments' + qs({ departmentName: q, page: 1, pageSize: 100 })).then(extractList),
  slas: () => apiFetch('/mst-sla' + qs({ page: 1, pageSize: 100 })).then(extractList),
  skySlas: () => apiFetch('/slas').then(extractList),
  ticketTypes: (q = '') => apiFetch('/mst-ticket-type' + qs({ name: q, page: 1, pageSize: 100 })).then(extractList),
  campaigns: (q = '') => apiFetch('/cpn-campaigns' + qs({ campaignName: q, page: 1, pageSize: 100 })).then(extractList),
  surveyForms: (q = '') => apiFetch('/st-survey-form' + qs({ name: q, page: 1, pageSize: 100 })).then(extractList),
  tags: (q = '') => apiFetch('/tags' + qs({ tagName: q, page: 1, pageSize: 100 })).then(extractList),
  kbCategories: (q = '') => apiFetch('/kb-category' + qs({ name: q, page: 1, pageSize: 100 })).then(extractList),
  provinces: (q = '') => apiFetch('/mst-province' + qs({ name: q, page: 1, pageSize: 100 })).then(extractList),
  dealers: (q = '') => apiFetch('/mst-dealer' + qs({ name: q, page: 1, pageSize: 100 })).then(extractList),
  etickets: (q = '') => apiFetch('/etickets' + qs({ TicketName: q })).then(extractList),
}

export const auth = {
  me: () => apiFetch('/auth/me'),
  ssoSession: () => apiFetch('/api/auth/session'),
  orgs: () => apiFetch('/auth/orgs'),
  login: (b) => apiFetch('/auth/login', { method: 'POST', body: b }),
  logout: () => apiFetch('/auth/logout', { method: 'POST' }),
  ssoLogout: () => apiFetch('/api/auth/logout', { method: 'POST' }),
  switchOrg: (orgApiKey) => apiFetch('/auth/switch-org', { method: 'POST', body: { orgApiKey } }),
}

export const api = {
  // Dashboard & Legacy basic
  dashboard: () => apiFetch('/dashboard'),
  agents: () => apiFetch('/agents'),
  categories: () => apiFetch('/categories'),

  // Legacy Tickets
  tickets: (f) => apiFetch('/tickets' + qs(f)).then(extractList),
  ticketGet: (id) => apiFetch(`/tickets/${id}`),
  ticketCreate: (b) => apiFetch('/tickets', { method: 'POST', body: b }),
  ticketSetStatus: (id, status) => apiFetch(`/tickets/${id}/status`, { method: 'POST', body: { status } }),
  ticketSetPriority: (id, priority) => apiFetch(`/tickets/${id}/priority`, { method: 'POST', body: { priority } }),
  ticketAssign: (id, agentId) => apiFetch(`/tickets/${id}/assign`, { method: 'POST', body: { agentId } }),
  ticketComment: (id, b) => apiFetch(`/tickets/${id}/comments`, { method: 'POST', body: b }),

  // eTicket V20
  etickets: (f) => apiFetch('/etickets' + qs(f)).then(extractList),
  eticketSummary: () => apiFetch('/etickets/summary'),
  eticketGet: (ticketId) => apiFetch(`/etickets/${encodeURIComponent(ticketId)}`),
  eticketCreate: (b) => apiFetch('/etickets', { method: 'POST', body: b }),
  eticketUpdate: (ticketId, b) => apiFetch(`/etickets/${encodeURIComponent(ticketId)}`, { method: 'PUT', body: b }),
  eticketChangeStatus: (ticketId, b) => apiFetch(`/etickets/${encodeURIComponent(ticketId)}/status`, { method: 'PATCH', body: b }),
  eticketCalcSla: (ticketId, slaid) => apiFetch(`/etickets/${encodeURIComponent(ticketId)}/calc-process-time`, { method: 'POST', body: slaid ? { slaid } : {} }),
  eticketAddMsg: (ticketId, b) => apiFetch(`/etickets/${encodeURIComponent(ticketId)}/messages`, { method: 'POST', body: b }),
  eticketPinMsg: (ticketId, msgId) => apiFetch(`/etickets/${encodeURIComponent(ticketId)}/messages/${msgId}/pin`, { method: 'POST' }),
  eticketAddFollower: (ticketId, b) => apiFetch(`/etickets/${encodeURIComponent(ticketId)}/followers`, { method: 'POST', body: b }),
  eticketDelFollower: (ticketId, followerId) => apiFetch(`/etickets/${encodeURIComponent(ticketId)}/followers/${followerId}`, { method: 'DELETE' }),
  eticketAddAttach: (ticketId, b) => apiFetch(`/etickets/${encodeURIComponent(ticketId)}/attachments`, { method: 'POST', body: b }),
  eticketDelAttach: (ticketId, fileId) => apiFetch(`/etickets/${encodeURIComponent(ticketId)}/attachments/${fileId}`, { method: 'DELETE' }),
  eticketMerge: (ticketId, sourceTicketIDs) => apiFetch(`/etickets/${encodeURIComponent(ticketId)}/merge`, { method: 'POST', body: { sourceTicketIDs } }),
  eticketSplit: (ticketId, messageIds, newTicketName) => apiFetch(`/etickets/${encodeURIComponent(ticketId)}/split`, { method: 'POST', body: { messageIds, newTicketName } }),
  eticketDelete: (ticketId, force = false) => apiFetch(`/etickets/${encodeURIComponent(ticketId)}` + qs({ force }), { method: 'DELETE' }),
  eticketWorkflow: (ticketId) => apiFetch(`/etickets/${encodeURIComponent(ticketId)}/workflow`),
  eticketTransition: (ticketId, b) => apiFetch(`/etickets/${encodeURIComponent(ticketId)}/transition`, { method: 'POST', body: b }),

  // Customers 360° & Contacts
  customers: (f) => apiFetch('/customers' + qs(f)).then(extractList),
  customerGet: (code) => apiFetch(`/customers/${encodeURIComponent(code)}`),
  customer360: (code) => apiFetch(`/customers/${encodeURIComponent(code)}/360`),
  customerCreate: (b) => apiFetch('/customers', { method: 'POST', body: b }),
  customerUpdate: (code, b) => apiFetch(`/customers/${encodeURIComponent(code)}`, { method: 'PUT', body: b }),
  customerDelete: (code) => apiFetch(`/customers/${encodeURIComponent(code)}`, { method: 'DELETE' }),
  customerDuplicates: (f) => apiFetch('/customers/duplicates' + qs(f)),
  customerMergeAudits: (limit = 30) => apiFetch('/customers/merge-audits' + qs({ limit })),
  customerMerge: (b) => apiFetch('/customers/merge', { method: 'POST', body: b }),
  customerEnrich: (idOrCode, b = {}) => apiFetch(`/customers/${encodeURIComponent(idOrCode)}/enrich`, { method: 'POST', body: b }),

  // Saved Views & CRM Filter Presets
  views: (f) => apiFetch('/views' + qs(f)),
  viewPresets: (screenKey) => apiFetch('/views/presets' + qs({ screenKey })),
  viewGet: (id) => apiFetch(`/views/${encodeURIComponent(id)}`),
  viewCreate: (b) => apiFetch('/views', { method: 'POST', body: b }),
  viewUpdate: (id, b) => apiFetch(`/views/${encodeURIComponent(id)}`, { method: 'PUT', body: b }),
  viewPin: (id, isPinned) => apiFetch(`/views/${encodeURIComponent(id)}/pin`, { method: 'PATCH', body: { isPinned } }),
  viewDelete: (id) => apiFetch(`/views/${encodeURIComponent(id)}`, { method: 'DELETE' }),
  viewApply: (id, page = 1, pageSize = 50) => apiFetch(`/views/${encodeURIComponent(id)}/apply` + qs({ page, pageSize }), { method: 'POST', body: {} }),
  viewEvaluate: (screenKey, preset, page = 1, pageSize = 50) =>
    apiFetch('/views/evaluate', { method: 'POST', body: { screenKey, preset, page, pageSize } }),

  // SLA Automation Rules & Dry-Run
  automationRules: (f) => apiFetch('/automation-rules' + qs(f)),
  automationRuleCreate: (b) => apiFetch('/automation-rules', { method: 'POST', body: b }),
  automationRuleUpdate: (id, b) => apiFetch(`/automation-rules/${encodeURIComponent(id)}`, { method: 'PUT', body: b }),
  automationRuleToggle: (id) => apiFetch(`/automation-rules/${encodeURIComponent(id)}/toggle`, { method: 'PATCH' }),
  automationRuleDryRun: (b) => apiFetch('/automation-rules/dry-run', { method: 'POST', body: b }),
  automationRuleDryRunById: (id, b = {}) => apiFetch(`/automation-rules/${encodeURIComponent(id)}/dry-run`, { method: 'POST', body: b }),

  // Assignment Policies & Weighted Round-Robin + No-Show
  assignmentPolicies: () => apiFetch('/assignment-policies'),
  assignmentPolicySave: (id, b) =>
    id
      ? apiFetch(`/assignment-policies/${encodeURIComponent(id)}`, { method: 'PUT', body: b })
      : apiFetch('/assignment-policies', { method: 'POST', body: b }),
  assignmentPolicyToggle: (id) => apiFetch(`/assignment-policies/${encodeURIComponent(id)}/toggle`, { method: 'PATCH' }),
  roundRobinNext: (b = {}) => apiFetch('/assignments/round-robin/next', { method: 'POST', body: b }),
  customerImportJson: (items) => apiFetch('/mst-customer-excel/import', { method: 'POST', body: { items } }),
  customerPhones: (f) => apiFetch('/mst-customer-phone' + qs(f)).then(extractList),
  customerPhoneAdd: (b) => apiFetch('/mst-customer-phone', { method: 'POST', body: b }),
  customerPhoneDel: (id) => apiFetch(`/mst-customer-phone/${id}`, { method: 'DELETE' }),
  customerEmails: (f) => apiFetch('/mst-customer-email' + qs(f)).then(extractList),
  customerEmailAdd: (b) => apiFetch('/mst-customer-email', { method: 'POST', body: b }),
  customerEmailDel: (id) => apiFetch(`/mst-customer-email/${id}`, { method: 'DELETE' }),
  customerContacts: (f) => apiFetch('/customer-contact' + qs(f)).then(extractList),
  customerContactAdd: (b) => apiFetch('/customer-contact', { method: 'POST', body: b }),
  customerContactDel: (id) => apiFetch(`/customer-contact/${id}`, { method: 'DELETE' }),
  customerGovIds: (f) => apiFetch('/mst-customer-gov-id' + qs(f)).then(extractList),
  customerGovIdAdd: (b) => apiFetch('/mst-customer-gov-id', { method: 'POST', body: b }),
  customerGovIdDel: (id) => apiFetch(`/mst-customer-gov-id/${id}`, { method: 'DELETE' }),
  customerInGroupAdd: (b) => apiFetch('/customer-in-group', { method: 'POST', body: b }),
  customerInGroupDel: (id) => apiFetch(`/customer-in-group/${id}`, { method: 'DELETE' }),
  customerInAreaAdd: (b) => apiFetch('/customer-in-area', { method: 'POST', body: b }),
  customerInAreaDel: (id) => apiFetch(`/customer-in-area/${id}`, { method: 'DELETE' }),
  customerInPartnerTypeAdd: (b) => apiFetch('/customer-in-partner-type', { method: 'POST', body: b }),
  customerInPartnerTypeDel: (id) => apiFetch(`/customer-in-partner-type/${id}`, { method: 'DELETE' }),
  customerOrgLinkAdd: (b) => apiFetch('/customer-in-customer-v20', { method: 'POST', body: b }),
  customerOrgLinkDel: (id) => apiFetch(`/customer-in-customer-v20/${id}`, { method: 'DELETE' }),
  carCreate: (b) => apiFetch('/car-car', { method: 'POST', body: b }),

  // Campaigns & Surveys & Zalo & Email
  cpnCampaigns: (f) => apiFetch('/cpn-campaigns' + qs(f)).then(extractList),
  cpnCampaignGet: (code) => apiFetch(`/cpn-campaigns/${encodeURIComponent(code)}`),
  cpnCampaignCreate: (b) => apiFetch('/cpn-campaigns', { method: 'POST', body: b }),
  cpnCampaignUpdate: (code, b) => apiFetch(`/cpn-campaigns/${encodeURIComponent(code)}`, { method: 'PUT', body: b }),
  cpnCampaignDelete: (code) => apiFetch(`/cpn-campaigns/${encodeURIComponent(code)}`, { method: 'DELETE' }),
  cpnCampaignAssign: (code, b) => apiFetch(`/cpn-campaigns/${encodeURIComponent(code)}/assign`, { method: 'POST', body: b }),
  cpnCampaignSurvey: (code, custCode, b) => apiFetch(`/cpn-campaigns/${encodeURIComponent(code)}/customers/${encodeURIComponent(custCode)}/survey`, { method: 'POST', body: b }),

  surveyTickets: (f) => apiFetch('/cpn-survey-tickets' + qs(f)).then(extractList),
  surveyTicketGet: (code) => apiFetch(`/cpn-survey-tickets/${encodeURIComponent(code)}`),
  surveyTicketCreate: (b) => apiFetch('/cpn-survey-tickets', { method: 'POST', body: b }),
  surveyTicketUpdate: (code, b) => apiFetch(`/cpn-survey-tickets/${encodeURIComponent(code)}`, { method: 'PUT', body: b }),
  surveyTicketApprove: (code) => apiFetch(`/cpn-survey-tickets/${encodeURIComponent(code)}/approve`, { method: 'POST' }),
  surveyTicketRespond: (code, b) => apiFetch(`/cpn-survey-tickets/${encodeURIComponent(code)}/responses`, { method: 'POST', body: b }),
  surveyTicketDelete: (code) => apiFetch(`/cpn-survey-tickets/${encodeURIComponent(code)}`, { method: 'DELETE' }),

  surveyForms: (f) => apiFetch('/st-survey-form' + qs(f)).then(extractList),
  surveyFormCreate: (b) => apiFetch('/st-survey-form', { method: 'POST', body: b }),
  surveyFormUpdate: (code, b) => apiFetch(`/st-survey-form/${encodeURIComponent(code)}`, { method: 'PUT', body: b }),
  surveyFormDelete: (code) => apiFetch(`/st-survey-form/${encodeURIComponent(code)}`, { method: 'DELETE' }),
  surveyFormEtConfigs: () => apiFetch('/config-survey-form-et').then(extractList),
  surveyFormEtSet: (frmSurveyCode) => apiFetch('/config-survey-form-et', { method: 'POST', body: { frmSurveyCode } }),
  callSurveys: (f) => apiFetch('/sv-call-survey' + qs(f)).then(extractList),
  callSurveyCreate: (b) => apiFetch('/sv-call-survey', { method: 'POST', body: b }),
  callSurveyRespond: (code, b) => apiFetch(`/sv-call-survey/${encodeURIComponent(code)}/respond`, { method: 'PUT', body: b }),
  surveys: () => apiFetch('/surveys').then(extractList),
  csat: () => apiFetch('/csat'),
  submitCsat: (code, b) => apiFetch(`/survey/${encodeURIComponent(code)}/submit`, { method: 'POST', body: b }),

  zaloCampaigns: (f) => apiFetch('/cpn-zalo-campaigns' + qs(f)).then(extractList),
  zaloCampaignGet: (code) => apiFetch(`/cpn-zalo-campaigns/${encodeURIComponent(code)}`),
  zaloCampaignCreate: (b) => apiFetch('/cpn-zalo-campaigns', { method: 'POST', body: b }),
  zaloCampaignAddRecipient: (code, b) => apiFetch(`/cpn-zalo-campaigns/${encodeURIComponent(code)}/recipients`, { method: 'POST', body: b }),
  zaloCampaignSend: (code) => apiFetch(`/cpn-zalo-campaigns/${encodeURIComponent(code)}/send`, { method: 'POST' }),
  zaloCampaignDelete: (code) => apiFetch(`/cpn-zalo-campaigns/${encodeURIComponent(code)}`, { method: 'DELETE' }),

  emailBatches: (f) => apiFetch('/email-batch' + qs(f)).then(extractList),
  emailBatchCreate: (b) => apiFetch('/email-batch', { method: 'POST', body: b }),
  emailBatchSend: (code) => apiFetch(`/email-batch/${encodeURIComponent(code)}/send`, { method: 'POST' }),

  // Calls, Queue, Conversations, Works, SLA
  calls: (f) => apiFetch('/calls' + qs(f)).then(extractList),
  callStats: () => apiFetch('/call-stats'),
  logCall: (b) => apiFetch('/calls', { method: 'POST', body: b }),
  inboundCall: (b) => apiFetch('/calls/inbound', { method: 'POST', body: b }),
  ctiInboundCall: (b) => apiFetch('/cti/inbound-call', { method: 'POST', body: b }),
  callCalls: (f) => apiFetch('/call-call' + qs(f)).then(extractList),
  ccQueues: (f) => apiFetch('/cc-queue' + qs(f)).then(extractList),
  ccQueueCreate: (b) => apiFetch('/cc-queue', { method: 'POST', body: b }),

  conversations: (f) => apiFetch('/conversations' + qs(f)).then(extractList),
  conversationGet: (id) => apiFetch(`/conversations/${id}`),
  conversationCreate: (b) => apiFetch('/conversations', { method: 'POST', body: b }),
  conversationAddMsg: (id, b) => apiFetch(`/conversations/${id}/messages`, { method: 'POST', body: b }),
  conversationPinMsg: (id, msgId) => apiFetch(`/conversations/${id}/messages/${msgId}/pin`, { method: 'POST' }),
  conversationQuick: (id, b) => apiFetch(`/conversations/${id}/quick`, { method: 'PATCH', body: b }),
  conversationMarkRead: (id) => apiFetch(`/conversations/${id}/read`, { method: 'POST' }),

  works: (f) => apiFetch('/works' + qs(f)).then(extractList),
  workCheckOverlap: (b) => apiFetch('/works/check-overlap', { method: 'POST', body: b }),
  workCreate: (b) => apiFetch('/works', { method: 'POST', body: b }),
  slas: () => apiFetch('/slas').then(extractList),
  slaSave: (b) => apiFetch('/slas', { method: 'POST', body: b }),

  // Knowledge Base
  kbPosts: (f) => apiFetch('/kb-posts' + qs(f)).then(extractList),
  kbPostGet: (postId) => apiFetch(`/kb-posts/${encodeURIComponent(postId)}?countView=true`),
  kbPostCreate: (b) => apiFetch('/kb-posts', { method: 'POST', body: b }),
  kbPostUpdate: (postId, b) => apiFetch(`/kb-posts/${encodeURIComponent(postId)}`, { method: 'PUT', body: b }),
  kbPostTogglePublish: (postId) => apiFetch(`/kb-posts/${encodeURIComponent(postId)}/publish`, { method: 'PATCH' }),
  kbPostDelete: (postId) => apiFetch(`/kb-posts/${encodeURIComponent(postId)}`, { method: 'DELETE' }),
  kbLegacy: (q) => apiFetch('/kb' + qs({ q })).then(extractList),

  // Reports & Live BI + SLA + Portal + Public Survey + Error Codes
  reportKpiSla: (f) => apiFetch('/reports/kpi-sla' + qs(f)),
  reportBiOverview: (f) => apiFetch('/reports/bi-overview' + qs(f)),
  errorCodes: (f) => apiFetch('/error-codes' + qs(f)),
  errorCodeGet: (code) => apiFetch(`/error-codes/${encodeURIComponent(code)}`),
  exportCatalogReportXlsx: (reportId) => downloadBlob(`/reports/catalog/${encodeURIComponent(reportId)}/export.xlsx`, `${reportId}.xlsx`),
  exportCatalogReportPdf: (reportId) => downloadBlob(`/reports/catalog/${encodeURIComponent(reportId)}/export.pdf`, `${reportId}.pdf`),
  slaEvaluate: () => apiFetch('/sla/evaluate', { method: 'POST', body: {} }),
  slaHolidays: () => apiFetch('/sla/holidays').then(extractList),
  slaResolutionCodes: () => apiFetch('/sla/resolution-codes').then(extractList),

  portalKb: (q = '', category = '') => apiFetch('/portal/kb' + qs({ q, category })).then(extractList),
  portalKbDetail: (postId) => apiFetch(`/portal/kb/${encodeURIComponent(postId)}`),
  portalCreateTicket: (b) => apiFetch('/portal/tickets', { method: 'POST', body: b }),
  portalTrackTicket: (b) => apiFetch('/portal/tickets/track', { method: 'POST', body: b }),
  portalReplyTicket: (ticketId, message, verifyPhoneOrEmail) => apiFetch(`/portal/tickets/${encodeURIComponent(ticketId)}/reply`, { method: 'POST', body: { message, verifyPhoneOrEmail } }),
  portalConfirmClosed: (ticketId, verifyPhoneOrEmail) => apiFetch(`/portal/tickets/${encodeURIComponent(ticketId)}/confirm-closed`, { method: 'POST', body: { verifyPhoneOrEmail } }),

  publicSurveyGet: (token) => apiFetch(`/public/surveys/${encodeURIComponent(token)}`),
  publicSurveySubmit: (token, b) => apiFetch(`/public/surveys/${encodeURIComponent(token)}`, { method: 'POST', body: b }),

  // Export Excel (.xlsx) & PDF (.pdf)
  exportCskhXlsx: () => downloadBlob('/export/cskh.xlsx', 'tong-hop-cskh-sla.xlsx'),
  exportCskhPdf: () => downloadBlob('/export/cskh.pdf', 'bao-cao-cskh-sla.pdf'),
  exportTicketSlipPdf: (ticketId) => downloadBlob(`/export/tickets/${encodeURIComponent(ticketId)}/slip.pdf`, `phieu-eticket-${ticketId}.pdf`),
  exportTableXlsx: (payload) => downloadBlob('/export/table.xlsx', payload?.fileName || 'du-lieu-cskh.xlsx', { method: 'POST', body: payload }),
  exportTablePdf: (payload) => downloadBlob('/export/table.pdf', payload?.fileName || 'bao-cao-cskh.pdf', { method: 'POST', body: payload }),

  // Generic CRUD for 210 catalog & report modules
  list: (path, params) => apiFetch(path + qs(params)).then(extractList),
  create: (path, body) => apiFetch(path, { method: 'POST', body }),
  update: (path, key, body, opts = {}) => {
    const url = opts.editNoKey ? path : `${path}/${encodeURIComponent(key)}`
    return apiFetch(url, { method: opts.editMethod || 'PUT', body })
  },
  remove: (path, key) => apiFetch(`${path}/${encodeURIComponent(key)}`, { method: 'DELETE' }),
  action: (path, key, act, body) => apiFetch(key ? `${path}/${encodeURIComponent(key)}/${act}` : `${path}/${act}`, { method: 'POST', body }),
}
