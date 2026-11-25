"use client";

import Link from "next/link";
import { RequireAuth } from "@/components/RequireAuth";
import { Avatar } from "@/components/Avatar";
import { EmptyState, ErrorBox, Loading, Page, PageHeader } from "@/components/ui";
import { useApi } from "@/lib/useApi";
import { timeAgo } from "@/lib/format";
import type { ConversationSummary, PagedResult } from "@/lib/types";

function Inbox() {
  const { data, error, loading, reload } = useApi<PagedResult<ConversationSummary>>("/conversations?pageSize=50");

  return (
    <Page narrow>
      <PageHeader title="Messages" intro="Each booking has its own chat between the owner and the caregiver." />
      <div className="mt-8">
        {loading && !data && <Loading />}
        {error && <ErrorBox message={error} onRetry={reload} />}
        {data && data.items.length === 0 && (
          <EmptyState title="No chats yet" text="Open a booking and choose Message to start talking about it." action={<Link href="/bookings" className="btn btn-primary">Go to bookings</Link>} />
        )}
        {data && data.items.length > 0 && (
          <ul className="card divide-y divide-line overflow-hidden">
            {data.items.map((c) => (
              <li key={c.id}>
                <Link href={`/messages/${c.id}`} className="flex items-center gap-4 px-5 py-4 hover:bg-soft">
                  <Avatar name={c.otherUserName} size={48} />
                  <div className="min-w-0 flex-1">
                    <div className="flex items-baseline justify-between gap-3">
                      <span className={`truncate ${c.unreadCount ? "font-extrabold" : "font-bold"} text-heading`}>{c.otherUserName}</span>
                      {c.lastMessageAt && <span className="shrink-0 text-sm text-muted">{timeAgo(c.lastMessageAt)}</span>}
                    </div>
                    <p className={`truncate ${c.unreadCount ? "font-semibold text-ink" : "text-muted"}`}>{c.lastMessage ?? "No messages yet. Say hello."}</p>
                  </div>
                  {c.unreadCount > 0 && (
                    <span className="grid h-6 min-w-6 place-items-center rounded-full bg-green px-1.5 text-xs font-extrabold text-white" aria-label={`${c.unreadCount} unread`}>{c.unreadCount}</span>
                  )}
                </Link>
              </li>
            ))}
          </ul>
        )}
      </div>
    </Page>
  );
}

export default function MessagesPage() {
  return <RequireAuth roles={["Owner", "Caregiver"]}><Inbox /></RequireAuth>;
}
