"use client";

import Link from "next/link";
import { useParams } from "next/navigation";
import { useCallback, useEffect, useRef, useState, type FormEvent } from "react";
import { api, ApiError } from "@/lib/api";
import { useAuth } from "@/lib/auth";
import { supabase } from "@/lib/supabase";
import { formatTime, formatDate } from "@/lib/format";
import type { ConversationSummary, Message, PagedResult } from "@/lib/types";
import { RequireAuth } from "@/components/RequireAuth";
import { Avatar } from "@/components/Avatar";
import { BackLink, ErrorBox, Loading } from "@/components/ui";

const PAGE = 30;

function Chat() {
  const { id } = useParams<{ id: string }>();
  const { profile } = useAuth();
  const me = profile!.id;

  const [convo, setConvo] = useState<ConversationSummary | null>(null);
  const [messages, setMessages] = useState<Message[]>([]);   // oldest first
  const [hasMore, setHasMore] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(true);
  const [text, setText] = useState("");
  const [sending, setSending] = useState(false);
  const bottomRef = useRef<HTMLDivElement>(null);

  const add = useCallback((incoming: Message[]) => {
    setMessages((cur) => {
      const seen = new Set(cur.map((m) => m.id));
      return [...cur, ...incoming.filter((m) => !seen.has(m.id))].sort((a, b) => a.createdAt.localeCompare(b.createdAt));
    });
  }, []);

  const markRead = useCallback(() => { api(`/conversations/${id}/read`, { method: "POST" }).catch(() => {}); }, [id]);

  // First load: the conversation, the newest messages, then mark it read.
  useEffect(() => {
    let active = true;
    (async () => {
      try {
        const inbox = await api<PagedResult<ConversationSummary>>("/conversations?pageSize=50");
        const found = inbox.items.find((c) => c.id === id) ?? null;
        const latest = await api<Message[]>(`/conversations/${id}/messages?limit=${PAGE}`);
        if (!active) return;
        setConvo(found);
        add(latest);
        setHasMore(latest.length === PAGE);
        markRead();
      } catch (e) {
        if (active) setError(e instanceof ApiError ? e.message : "Couldn't open this chat.");
      } finally {
        if (active) setLoading(false);
      }
    })();
    return () => { active = false; };
  }, [id, add, markRead]);

  // Live updates: Supabase Realtime pushes every new row in this conversation (RLS lets only participants see it).
  useEffect(() => {
    const channel = supabase
      .channel(`conversation:${id}`)
      .on("postgres_changes", { event: "INSERT", schema: "public", table: "messages", filter: `conversation_id=eq.${id}` }, (payload) => {
        const row = payload.new as { id: string; conversation_id: string; sender_id: string; body: string | null; created_at: string };
        add([{ id: row.id, conversationId: row.conversation_id, senderId: row.sender_id, senderName: "", body: row.body, createdAt: row.created_at }]);
        if (row.sender_id !== me) markRead();
      })
      .subscribe();
    return () => { void supabase.removeChannel(channel); };
  }, [id, me, add, markRead]);

  // Keep the newest message in view.
  useEffect(() => { bottomRef.current?.scrollIntoView({ block: "end" }); }, [messages.length]);

  async function loadEarlier() {
    const oldest = messages[0];
    if (!oldest) return;
    const older = await api<Message[]>(`/conversations/${id}/messages?limit=${PAGE}&before=${encodeURIComponent(oldest.createdAt)}`);
    add(older);
    setHasMore(older.length === PAGE);
  }

  async function send(e: FormEvent) {
    e.preventDefault();
    const body = text.trim();
    if (!body) return;
    setSending(true);
    try {
      const sent = await api<Message>(`/conversations/${id}/messages`, { method: "POST", body: { body } });
      add([sent]);
      setText("");
    } catch (err) {
      setError(err instanceof ApiError ? err.message : "Message not sent.");
    } finally {
      setSending(false);
    }
  }

  if (loading) return <Loading />;
  if (error && messages.length === 0) return <div className="mx-auto max-w-3xl px-5 py-12"><ErrorBox message={error} /></div>;

  const other = convo?.otherUserName ?? "Chat";

  return (
    <div className="mx-auto flex w-full max-w-3xl flex-1 flex-col px-5 py-6">
      <BackLink href="/messages">All messages</BackLink>
      <div className="card mt-4 flex min-h-[70vh] flex-1 flex-col overflow-hidden">
        <header className="flex items-center gap-3 border-b border-line px-5 py-4">
          <Avatar name={other} size={42} />
          <div className="min-w-0 flex-1">
            <h1 className="truncate text-lg">{other}</h1>
            {convo?.bookingId && <Link href={`/bookings/${convo.bookingId}`} className="text-sm font-semibold text-green-ink hover:underline">View booking</Link>}
          </div>
        </header>

        <div className="flex-1 space-y-2 overflow-y-auto bg-soft px-4 py-5" aria-live="polite">
          {hasMore && (
            <div className="text-center"><button type="button" className="btn btn-quiet min-h-9 text-sm" onClick={loadEarlier}>Load earlier messages</button></div>
          )}
          {messages.length === 0 && <p className="py-10 text-center text-muted">No messages yet. Say hello to {other.split(" ")[0]}.</p>}
          {messages.map((m, i) => {
            const mine = m.senderId === me;
            const newDay = i === 0 || formatDate(messages[i - 1].createdAt) !== formatDate(m.createdAt);
            return (
              <div key={m.id}>
                {newDay && <p className="py-2 text-center text-xs font-bold text-muted">{formatDate(m.createdAt)}</p>}
                <div className={`flex ${mine ? "justify-end" : "justify-start"}`}>
                  <div className={`max-w-[78%] rounded-[20px] px-4 py-2.5 ${mine ? "rounded-br-md bg-navy text-on-navy" : "rounded-bl-md bg-surface text-ink ring-1 ring-line"}`}>
                    <p className="whitespace-pre-wrap break-words">{m.body}</p>
                    <p className={`mt-1 text-right text-[11px] ${mine ? "opacity-75" : "text-muted"}`}>{formatTime(m.createdAt)}</p>
                  </div>
                </div>
              </div>
            );
          })}
          <div ref={bottomRef} />
        </div>

        <form onSubmit={send} className="flex items-end gap-2 border-t border-line p-3">
          <label htmlFor="msg" className="sr-only">Message</label>
          <textarea
            id="msg"
            rows={1}
            maxLength={2000}
            className="input max-h-40 min-h-12 flex-1 resize-none"
            placeholder={`Message ${other.split(" ")[0]}`}
            value={text}
            onChange={(e) => setText(e.target.value)}
            onKeyDown={(e) => { if (e.key === "Enter" && !e.shiftKey) { e.preventDefault(); e.currentTarget.form?.requestSubmit(); } }}
          />
          <button type="submit" className="btn btn-primary" disabled={sending || !text.trim()}>{sending ? "Sending…" : "Send"}</button>
        </form>
      </div>
      {error && messages.length > 0 && <p className="mt-2 text-sm text-bad" role="alert">{error}</p>}
    </div>
  );
}

export default function ChatPage() {
  return <RequireAuth roles={["Owner", "Caregiver"]}><Chat /></RequireAuth>;
}
