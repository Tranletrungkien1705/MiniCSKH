/**
 * MeetingRoomPage.jsx — Phòng họp Video/Voice WebRTC P2P & Chat Realtime SignalR (/#/meeting).
 * Kết nối trực tiếp trình duyệt↔trình duyệt cho Agent↔Agent hoặc Agent↔Khách hàng,
 * dùng STUN Cloudflare + Google để hoạt động ổn định trên Render Free.
 */
import React, { useEffect, useRef, useState } from 'react'
import { useSearchParams } from 'react-router-dom'
import * as signalR from '@microsoft/signalr'
import { api } from '../api'
import { Icon } from '../components/EnterprisePrimitives'
import { Flash } from '../components/UiKit'
import { useVinaPageExport } from '../vinacore-ui/components/VinaPageExportContext'

const RTC_CONFIG = {
  iceServers: [
    { urls: 'stun:stun.cloudflare.com:3478' },
    { urls: 'stun:stun.l.google.com:19302' }
  ]
}

function fmtClock(iso) {
  if (!iso) return ''
  const d = new Date(iso)
  if (Number.isNaN(d.getTime())) return ''
  return d.toLocaleTimeString('vi-VN', { hour: '2-digit', minute: '2-digit', second: '2-digit' })
}

export default function MeetingRoomPage({ currentUser }) {
  const [sp, setSp] = useSearchParams()
  const initialRoom = (sp.get('room') || 'cskh-room-1').trim()
  const [roomId, setRoomId] = useState(initialRoom)
  const [activeRoom, setActiveRoom] = useState(initialRoom)
  const [displayName, setDisplayName] = useState(
    currentUser?.userName || currentUser?.email || 'Nhân viên CSKH'
  )

  const [connState, setConnState] = useState('connecting')
  const [myConnId, setMyConnId] = useState('')
  const [peers, setPeers] = useState([])
  const [messages, setMessages] = useState([])
  const [chatInput, setChatInput] = useState('')
  const [msg, setMsg] = useState(null)

  const [callStatus, setCallStatus] = useState('Chưa bật camera/micro — bạn vẫn có thể chat realtime ngay.')
  const [mediaActive, setMediaActive] = useState(false)
  const [micMuted, setMicMuted] = useState(false)
  const [camOff, setCamOff] = useState(false)

  const hubRef = useRef(null)
  const pcRef = useRef(null)
  const localStreamRef = useRef(null)
  const localVideoRef = useRef(null)
  const remoteVideoRef = useRef(null)
  const chatEndRef = useRef(null)
  const activeRoomRef = useRef(activeRoom)
  activeRoomRef.current = activeRoom

  const flash = (ok, text) => {
    setMsg({ ok, text })
    if (ok) setTimeout(() => setMsg(null), 4000)
  }

  useEffect(() => {
    const r = (sp.get('room') || '').trim()
    if (r && r !== activeRoom) {
      setRoomId(r)
      setActiveRoom(r)
    }
  }, [sp])

  useEffect(() => {
    chatEndRef.current?.scrollIntoView({ behavior: 'smooth' })
  }, [messages])

  const closeMedia = () => {
    if (pcRef.current) {
      try { pcRef.current.close() } catch (err) { console.warn('[VinaCore]', err?.message || err); }
      pcRef.current = null
    }
    if (localStreamRef.current) {
      localStreamRef.current.getTracks().forEach(t => t.stop())
      localStreamRef.current = null
    }
    if (localVideoRef.current) localVideoRef.current.srcObject = null
    if (remoteVideoRef.current) remoteVideoRef.current.srcObject = null
    setMediaActive(false)
    setMicMuted(false)
    setCamOff(false)
  }

  const ensurePeerConnection = () => {
    if (pcRef.current) return pcRef.current
    const pc = new RTCPeerConnection(RTC_CONFIG)
    if (localStreamRef.current) {
      localStreamRef.current.getTracks().forEach(t => pc.addTrack(t, localStreamRef.current))
    }
    pc.ontrack = (e) => {
      if (remoteVideoRef.current && e.streams && e.streams[0]) {
        remoteVideoRef.current.srcObject = e.streams[0]
        setCallStatus('Đã kết nối Video/Voice P2P với đối phương!')
      }
    }
    pc.onicecandidate = (e) => {
      if (e.candidate && hubRef.current?.state === signalR.HubConnectionState.Connected) {
        hubRef.current.invoke('SendIceCandidate', activeRoomRef.current, JSON.stringify(e.candidate)).catch(() => {})
      }
    }
    pc.onconnectionstatechange = () => {
      if (pc.connectionState === 'connected') setCallStatus('Đang đàm thoại WebRTC P2P.')
      else if (pc.connectionState === 'disconnected' || pc.connectionState === 'failed') {
        setCallStatus('Kết nối media tạm gián đoạn — kiểm tra mạng hoặc thử gọi lại.')
      }
    }
    pcRef.current = pc
    return pc
  }

  // Kết nối SignalR tới /hubs/webrtc mỗi khi vào trang hoặc đổi phòng
  useEffect(() => {
    let cancelled = false
    setConnState('connecting')
    setMessages([])
    setPeers([])

    const conn = new signalR.HubConnectionBuilder()
      .withUrl('/hubs/webrtc')
      .withAutomaticReconnect()
      .configureLogging(signalR.LogLevel.Warning)
      .build()

    conn.on('ReceiveRoomMessage', (senderName, message, timestampIso, connectionId) => {
      setMessages(prev => [...prev, { senderName, message, timestampIso, connectionId }])
    })

    conn.on('PeerListUpdated', (list) => {
      setPeers(Array.isArray(list) ? list : [])
    })

    conn.on('PeerJoined', async () => {
      setCallStatus('Có thành viên mới tham gia phòng.')
      if (localStreamRef.current) {
        try {
          const pc = ensurePeerConnection()
          const offer = await pc.createOffer()
          await pc.setLocalDescription(offer)
          await conn.invoke('SendOffer', activeRoomRef.current, JSON.stringify(offer))
        } catch (err) {
          setCallStatus('Không thể gửi tín hiệu WebRTC: ' + err.message)
        }
      }
    })

    conn.on('ReceiveOffer', async (_from, sdpJson) => {
      try {
        const pc = ensurePeerConnection()
        await pc.setRemoteDescription(JSON.parse(sdpJson))
        const answer = await pc.createAnswer()
        await pc.setLocalDescription(answer)
        await conn.invoke('SendAnswer', activeRoomRef.current, JSON.stringify(answer))
      } catch (err) {
        setCallStatus('Lỗi nhận Offer WebRTC: ' + err.message)
      }
    })

    conn.on('ReceiveAnswer', async (_from, sdpJson) => {
      try {
        if (pcRef.current) await pcRef.current.setRemoteDescription(JSON.parse(sdpJson))
      } catch (err) { console.warn('[VinaCore]', err?.message || err); }
    })

    conn.on('ReceiveIceCandidate', async (_from, candJson) => {
      try {
        if (pcRef.current) await pcRef.current.addIceCandidate(JSON.parse(candJson))
      } catch (err) { console.warn('[VinaCore]', err?.message || err); }
    })

    conn.on('PeerLeft', () => {
      setCallStatus('Đối phương đã rời phòng.')
      if (remoteVideoRef.current) remoteVideoRef.current.srcObject = null
    })

    conn.onreconnecting(() => setConnState('connecting'))
    conn.onreconnected(async () => {
      setConnState('connected')
      setMyConnId(conn.connectionId || '')
      await conn.invoke('JoinRoom', activeRoom).catch(() => {})
      await conn.invoke('RegisterPeer', activeRoom, displayName).catch(() => {})
    })
    conn.onclose(() => { if (!cancelled) setConnState('disconnected') })

    hubRef.current = conn

    conn.start()
      .then(async () => {
        if (cancelled) return
        setConnState('connected')
        setMyConnId(conn.connectionId || '')
        await conn.invoke('JoinRoom', activeRoom)
        await conn.invoke('RegisterPeer', activeRoom, displayName)
      })
      .catch((err) => {
        if (!cancelled) {
          setConnState('disconnected')
          flash(false, 'Không kết nối được SignalR: ' + err.message)
        }
      })

    return () => {
      cancelled = true
      closeMedia()
      if (conn.state === signalR.HubConnectionState.Connected) {
        conn.invoke('LeaveRoom', activeRoom).catch(() => {}).finally(() => conn.stop().catch(() => {}))
      } else {
        conn.stop().catch(() => {})
      }
    }
  }, [activeRoom])

  const updatePeerName = async () => {
    if (hubRef.current?.state === signalR.HubConnectionState.Connected) {
      await hubRef.current.invoke('RegisterPeer', activeRoom, displayName).catch(() => {})
    }
  }

  const switchRoom = (e) => {
    e?.preventDefault()
    const clean = roomId.trim() || 'cskh-room-1'
    setRoomId(clean)
    setActiveRoom(clean)
    setSp({ room: clean })
  }

  const createRandomRoom = () => {
    const code = 'vinacore-' + Math.random().toString(36).slice(2, 8)
    setRoomId(code)
    setActiveRoom(code)
    setSp({ room: code })
    flash(true, `Đã mở phòng mới: ${code}`)
  }

  const copyInviteLink = async () => {
    const url = `${window.location.origin}/#/meeting?room=${encodeURIComponent(activeRoom)}`
    try {
      await navigator.clipboard.writeText(url)
      flash(true, `Đã copy link mời khách: ${url}`)
    } catch {
      flash(true, `Link mời khách: ${url}`)
    }
  }

  const startMediaAndCall = async () => {
    setCallStatus('Đang xin quyền Camera / Micro...')
    try {
      let stream
      try {
        stream = await navigator.mediaDevices.getUserMedia({ video: true, audio: true })
      } catch {
        stream = await navigator.mediaDevices.getUserMedia({ audio: true })
        setCamOff(true)
      }
      localStreamRef.current = stream
      if (localVideoRef.current) localVideoRef.current.srcObject = stream
      setMediaActive(true)
      setMicMuted(false)

      const pc = ensurePeerConnection()
      if (peers.length > 1 && hubRef.current?.state === signalR.HubConnectionState.Connected) {
        const offer = await pc.createOffer()
        await pc.setLocalDescription(offer)
        await hubRef.current.invoke('SendOffer', activeRoom, JSON.stringify(offer))
        setCallStatus('Đã phát tín hiệu gọi tới các thành viên trong phòng...')
      } else {
        setCallStatus('Camera/Micro đã sẵn sàng — đang chờ đối phương vào phòng.')
      }
    } catch (err) {
      setCallStatus('Không xin được quyền Camera/Micro: ' + err.message)
      flash(false, 'Trình duyệt không cấp quyền Camera/Mic (bạn vẫn chat realtime bình thường): ' + err.message)
    }
  }

  const toggleMute = () => {
    if (!localStreamRef.current) return
    const next = !micMuted
    localStreamRef.current.getAudioTracks().forEach(t => { t.enabled = !next })
    setMicMuted(next)
  }

  const toggleCam = () => {
    if (!localStreamRef.current) return
    const next = !camOff
    localStreamRef.current.getVideoTracks().forEach(t => { t.enabled = !next })
    setCamOff(next)
  }

  const hangup = () => {
    closeMedia()
    setCallStatus('Đã tắt Camera/Micro. Kênh chat phòng vẫn hoạt động.')
  }

  const sendMessage = async (e) => {
    e?.preventDefault()
    const text = chatInput.trim()
    if (!text) return
    if (hubRef.current?.state !== signalR.HubConnectionState.Connected) {
      flash(false, 'SignalR chưa kết nối, vui lòng chờ giây lát.')
      return
    }
    try {
      await hubRef.current.invoke('SendRoomMessage', activeRoom, displayName.trim() || 'Agent CSKH', text)
      setChatInput('')
    } catch (err) {
      flash(false, 'Gửi tin nhắn thất bại: ' + err.message)
    }
  }

  const statusBadge = connState === 'connected'
    ? <span className="badge success">SignalR Đã kết nối</span>
    : connState === 'connecting'
      ? <span className="badge warning">Đang kết nối SignalR...</span>
      : <span className="badge danger">Mất kết nối SignalR</span>

  const meetingExportRows = messages.length > 0
    ? messages.map((m, idx) => ({
        stt: idx + 1,
        senderName: m.senderName || 'Agent',
        message: m.message || '',
        time: fmtClock(m.timestampIso) || '—'
      }))
    : (peers.length > 0
        ? peers.map((p, idx) => ({
            stt: idx + 1,
            senderName: p.displayName || 'Thành viên',
            message: `Đang tham gia phòng ${activeRoom}`,
            time: new Date().toLocaleTimeString('vi-VN')
          }))
        : [{ stt: 1, senderName: displayName, message: `Phòng họp Video CSKH (${activeRoom})`, time: new Date().toLocaleTimeString('vi-VN') }])

  useVinaPageExport({
    label: `Phòng họp Video (${activeRoom})`,
    onExcel: () => api.exportTableXlsx({
      title: `BIÊN BẢN PHÒNG HỌP VIDEO CSKH — ${activeRoom}`,
      sheetName: 'PhongHop',
      fileName: `phong-hop-${activeRoom}.xlsx`,
      columns: [
        { header: 'STT', key: 'stt', width: 8 },
        { header: 'Người tham gia', key: 'senderName', width: 24 },
        { header: 'Nội dung / Trạng thái', key: 'message', width: 46 },
        { header: 'Thời gian', key: 'time', width: 16 }
      ],
      rows: meetingExportRows
    }),
    onPdf: () => api.exportTablePdf({
      title: `BIÊN BẢN PHÒNG HỌP VIDEO CSKH — ${activeRoom}`,
      subtitle: `${peers.length} thành viên · ${messages.length} tin nhắn`,
      fileName: `phong-hop-${activeRoom}.pdf`,
      columns: [
        { header: 'STT', key: 'stt', width: 8 },
        { header: 'Thành viên', key: 'senderName', width: 22 },
        { header: 'Nội dung / Trạng thái', key: 'message', width: 44 },
        { header: 'Thời gian', key: 'time', width: 16 }
      ],
      rows: meetingExportRows
    })
  }, [activeRoom, meetingExportRows, peers.length, messages.length])

  return (
    <div>
      <div className="card">
        <div className="card-header">
          <div>
            <h2 className="card-title">Phòng họp Video / Voice WebRTC & Chat Realtime</h2>
            <div className="muted">
              Kết nối P2P trình duyệt↔trình duyệt (STUN Cloudflare + Google) & Nhắn tin tức thời qua SignalR <span className="mono">/hubs/webrtc</span>
            </div>
          </div>
          <div className="row">
            {statusBadge}
            <span className="badge primary">{peers.length} người trong phòng</span>
          </div>
        </div>

        <Flash msg={msg} onClose={() => setMsg(null)} />

        <form onSubmit={switchRoom} className="filter-bar" style={{ marginBottom: 0 }}>
          <div className="f-item" style={{ maxWidth: 260 }}>
            <label htmlFor="meeting-room-input">Mã phòng (Room ID)</label>
            <input
              id="meeting-room-input"
              value={roomId}
              onChange={e => setRoomId(e.target.value)}
              placeholder="cskh-room-1"
            />
          </div>
          <div className="f-item" style={{ maxWidth: 240 }}>
            <label htmlFor="meeting-name-input">Tên hiển thị của bạn</label>
            <input
              id="meeting-name-input"
              value={displayName}
              onChange={e => setDisplayName(e.target.value)}
              onBlur={updatePeerName}
              placeholder="Tên Agent / Khách hàng"
            />
          </div>
          <button type="submit" className="btn sm">Vào phòng</button>
          <button type="button" className="btn ghost sm" onClick={createRandomRoom}>+ Tạo phòng mới</button>
          <button type="button" className="btn success sm" onClick={copyInviteLink}>Copy link mời khách</button>
        </form>
      </div>

      <div className="meeting-grid">
        {/* Cột trái: WebRTC Video / Audio Stage */}
        <div className="card" style={{ marginBottom: 0 }}>
          <div className="card-header">
            <div>
              <h3 className="card-title">Sân khấu Cuộc gọi Video / Voice (WebRTC P2P)</h3>
              <div className="muted">{callStatus}</div>
            </div>
            <span className="pill mono">Phòng: {activeRoom}</span>
          </div>

          <div className="video-grid">
            <div className="video-tile">
              <video ref={localVideoRef} autoPlay playsInline muted />
              <div className="video-label">Bạn ({displayName || 'Local'}) {micMuted ? '· Đã tắt mic' : ''}</div>
            </div>
            <div className="video-tile">
              <video ref={remoteVideoRef} autoPlay playsInline />
              <div className="video-label">Đối phương (Remote)</div>
            </div>
          </div>

          <div className="row" style={{ marginTop: 12 }}>
            {!mediaActive ? (
              <button type="button" className="btn success" onClick={startMediaAndCall}>
                <Icon name="phone" size={15} /> Bắt đầu Camera / Mic
              </button>
            ) : (
              <>
                <button type="button" className={`btn ${micMuted ? 'warning' : 'ghost'}`} onClick={toggleMute}>
                  {micMuted ? 'Bật lại Mic' : 'Tắt Mic (Mute)'}
                </button>
                <button type="button" className={`btn ${camOff ? 'warning' : 'ghost'}`} onClick={toggleCam}>
                  {camOff ? 'Bật Camera' : 'Tắt Camera'}
                </button>
                <button type="button" className="btn danger" onClick={hangup}>
                  Kết thúc cuộc gọi
                </button>
              </>
            )}
          </div>

          <div className="section-h">
            <span>Thành viên đang có mặt ({peers.length})</span>
          </div>
          <div className="row">
            {peers.length === 0 ? (
              <span className="muted">Đang chờ thành viên tham gia phòng...</span>
            ) : (
              peers.map(p => (
                <span key={p.connectionId} className={`badge ${p.connectionId === myConnId ? 'primary' : 'info'}`}>
                  {p.displayName} {p.connectionId === myConnId ? '(Bạn)' : ''}
                </span>
              ))
            )}
          </div>
        </div>

        {/* Cột phải: Realtime Chat Panel qua SignalR */}
        <div className="card chat-panel" style={{ marginBottom: 0 }}>
          <div className="card-header">
            <div>
              <h3 className="card-title">Chat Realtime theo Phòng (SignalR)</h3>
              <div className="muted">Trao đổi hai chiều tức thời giữa nhân viên & khách hàng</div>
            </div>
            {statusBadge}
          </div>

          <div className="chat-messages" data-testid="meeting-chat-messages">
            {messages.length === 0 ? (
              <div className="muted center" style={{ margin: 'auto 0', padding: 24 }}>
                Chưa có tin nhắn nào trong phòng <b className="mono">{activeRoom}</b>. Hãy gửi tin nhắn đầu tiên!
              </div>
            ) : (
              messages.map((m, idx) => {
                const mine = myConnId && m.connectionId === myConnId
                return (
                  <div key={idx} className={`chat-bubble ${mine ? 'mine' : ''}`}>
                    <div className="chat-bubble-meta">
                      <b>{m.senderName}</b>
                      <span className="mono">{fmtClock(m.timestampIso)}</span>
                    </div>
                    <div>{m.message}</div>
                  </div>
                )
              })
            )}
            <div ref={chatEndRef} />
          </div>

          <form onSubmit={sendMessage} className="row">
            <input
              id="meeting-chat-input"
              style={{ flex: 1 }}
              value={chatInput}
              onChange={e => setChatInput(e.target.value)}
              placeholder="Nhập tin nhắn gửi vào phòng..."
              disabled={connState !== 'connected'}
            />
            <button
              type="submit"
              id="meeting-chat-send"
              className="btn"
              disabled={connState !== 'connected' || !chatInput.trim()}
            >
              Gửi
            </button>
          </form>
        </div>
      </div>
    </div>
  )
}
